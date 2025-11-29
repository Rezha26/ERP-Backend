using ERPMono.Services;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using Dapper;
using ERPMono.Model;
using ERPMono.Model.Purchase;
using ERPMono.Helpers;
using System.Linq.Expressions;

namespace ERPMono.Repository.Purchase
{
    public class InvoiceDPRepository
    {

        private readonly GeneralService _generalService;

        public InvoiceDPRepository()
        {
            _generalService = new GeneralService(); // Menggunakan GeneralService untuk mendapatkan koneksi database
        }

        public async Task<PaginatedResult<InvoiceDP>> GetFilteredAsync(InvoiceDPFilterDto filter, int pageNumber, int pageSize)
        {
            using (IDbConnection conn = _generalService.Connection)
            {

                // Hitung OFFSET dan LIMIT
                var offset = (pageNumber - 1) * pageSize;
                var query = @"
                    SELECT * 
                    FROM invoice_dp
                    WHERE 
                        (@Tanggal IS NULL OR tanggal <= @Tanggal) AND
                        (@Cabang IS NULL OR cabang = @Cabang) AND
                        (@Supplier IS NULL OR supplier = @Supplier)
                        ORDER BY tanggal DESC
                        LIMIT @PageSize OFFSET @Offset";

                // Query untuk menghitung total data yang sesuai dengan filter
                string countQuery = @"
                            SELECT COUNT(*)
                            FROM invoice_dp
                            WHERE 
                                (@Tanggal IS NULL OR tanggal <= @Tanggal) AND
                                (@Cabang IS NULL OR cabang = @Cabang) AND
                                (@Supplier IS NULL OR supplier = @Supplier)";

                var parameters = new
                {
                    Tanggal = filter.Tanggal?.ToUniversalTime(), // Convert ke UTC
                    filter.Cabang,
                    filter.Supplier,
                    PageSize = pageSize,
                    Offset = offset
                };

                // Mengambil data dengan pagination
                var result = await conn.QueryAsync<InvoiceDP>(query, parameters);

                // Menghitung total jumlah data yang memenuhi filter
                var totalCount = await conn.ExecuteScalarAsync<int>(countQuery, parameters);

                return new PaginatedResult<InvoiceDP>
                {
                    Items = result.ToList(),
                    TotalCount = totalCount,
                    PageNumber = pageNumber,
                    PageSize = pageSize
                };
            }
        }

        public async Task<int> CreateAsync(InvoiceDPDTO invoiceDP)
        {
            try
            {

                using (IDbConnection conn = _generalService.Connection)
                {
                    conn.Open();
                    using (IDbTransaction transaction = conn.BeginTransaction(IsolationLevel.ReadCommitted))
                    {
                        try
                        {
                            // Generate nomor invoice (no_idp) otomatis
                        string prefix = $"INVDP{DateTime.UtcNow:yyyyMMdd}";
                        string generateNoIdpQuery = @"
                        SELECT COALESCE(MAX(CAST(SUBSTRING(no_invoice_dp, 11, 4) AS INTEGER)), 0) + 1
                        FROM invoice_dp
                        WHERE no_invoice_dp LIKE @prefix || '%'";
                        int newSequence = await conn.ExecuteScalarAsync<int>(generateNoIdpQuery, new { prefix }, transaction);
                        string noIdp = $"{prefix}{newSequence:D4}";

                            // Cek apakah no_idp sudah ada
                            string checkQuery = "SELECT COUNT(1) FROM invoice_dp WHERE no_invoice_dp = @no_invoice_dp";
                            int count = await conn.ExecuteScalarAsync<int>(checkQuery, new { no_invoice_dp = invoiceDP.no_invoice_dp });

                            if (count > 0)
                            {
                                throw new Exception("No Invoice DP sudah digunakan.");
                            }

                            // Query untuk mengecek keberadaan nama_supplier
                            const string checkSupplierQuery = @"
                                        SELECT COUNT(1)
                                        FROM ms_supplierh
                                        WHERE nama_supplier = @supplier";

                            // Query untuk mengecek keberadaan top_id
                            const string checkTopQuery = @"
                                        SELECT COUNT(1)
                                        FROM ms_top
                                        WHERE id = @top_id";

                            // Query untuk mengecek keberadaan cabang_id
                            const string checkCabangQuery = @"
                                        SELECT COUNT(1)
                                        FROM ms_branch
                                        WHERE cabang = @cabang";

                            // Parameter untuk pengecekan
                            var checkParams = new
                            {
                                supplier = invoiceDP.supplier,
                                top_id = invoiceDP.top_id,
                                cabang = invoiceDP.cabang
                            };

                            // Mengecek apakah supplier, top_id, dan cabang_id valid
                            int supplierExists = await conn.ExecuteScalarAsync<int>(checkSupplierQuery, new { checkParams.supplier }, transaction);
                            int topExists = await conn.ExecuteScalarAsync<int>(checkTopQuery, new { checkParams.top_id }, transaction);
                            int cabangExists = await conn.ExecuteScalarAsync<int>(checkCabangQuery, new { checkParams.cabang }, transaction);

                            if (supplierExists == 0)
                            {
                                throw new Exception("Supplier yang dimasukkan tidak tersedia.");
                            }
                            if (topExists == 0)
                            {
                                throw new Exception("Top yang dimasukkan tidak tersedia.");
                            }
                            if (cabangExists == 0)
                            {
                                throw new Exception("Cabang yang dimasukkan tidak tersedia.");
                            }

                            const string query = @"
                                    INSERT INTO invoice_dp (no_invoice_dp, no_po, supplier, top_id, dp, cabang, tanggal, tipe, no_faktur, jatuh_tempo, vat, keterangan, created_by, updated_by)
                                    SELECT @no_invoice_dp, @no_po, s.nama_supplier, t.id, @dp, b.cabang, @tanggal, @tipe, @no_faktur, @jatuh_tempo, @vat, @keterangan, 1, 1
                                    FROM ms_supplierh s
                                    JOIN ms_top t ON t.id = @top_id
                                    JOIN ms_branch b ON b.cabang = @cabang
                                    WHERE s.nama_supplier = @supplier;";

                            int affectedRows = await conn.ExecuteAsync(query, new
                            {
                                no_invoice_dp = noIdp,
                                invoiceDP.no_po,
                                supplier = invoiceDP.supplier, // Assuming Supplier is a code matching `kd_supplier`
                                top_id = invoiceDP.top_id, // Assuming TopId is provided in invoiceDP
                                cabang = invoiceDP.cabang,
                                invoiceDP.dp,
                                invoiceDP.tanggal,
                                invoiceDP.tipe,
                                invoiceDP.no_faktur,
                                invoiceDP.jatuh_tempo,
                                invoiceDP.vat,
                                invoiceDP.keterangan
                            }, transaction);

                            transaction.Commit();
                            conn.Close();
                            return 1;
                        }
                        catch
                        {
                            transaction.Rollback();
                            if (conn.State == ConnectionState.Open) conn.Close();
                            throw;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Failed to save data: " + ex.Message);
            }
        }




        public async Task<InvoiceDP> GetByIdAsync(int id)
        {
            using (IDbConnection conn = _generalService.Connection)
            {
                const string query = "SELECT * FROM invoice_dp WHERE id = @Id;";
                return await conn.QueryFirstOrDefaultAsync<InvoiceDP>(query, new { Id = id });
            }
        }

        public async Task<PaginatedResult<InvoiceDP>> GetAllAsync(int pageNumber, int pageSize)
        {
            using (IDbConnection conn = _generalService.Connection)
            {

                var offset = (pageNumber - 1) * pageSize;
                const string query = @"SELECT * FROM invoice_dp
                                        ORDER BY id DESC
                                        LIMIT @PageSize OFFSET @Offset;";

                // Query untuk menghitung total data
                string countQuery = @"
                        SELECT COUNT(*)
                        FROM invoice_dp";

                var result = await conn.QueryAsync<InvoiceDP>(query);

                // Menghitung total jumlah data
                var totalCount = await conn.ExecuteScalarAsync<int>(countQuery);

                return new PaginatedResult<InvoiceDP>
                {
                    Items = result.ToList(),
                    TotalCount = totalCount,
                    PageNumber = pageNumber,
                    PageSize = pageSize
                };

                // return await conn.QueryAsync<InvoiceDP>(query);
            }
        }

        public async Task<int> UpdateAsync(int id, InvoiceDPDTO invoiceDP)
        {
            try
            {
                using (IDbConnection conn = _generalService.Connection)
                {
                    conn.Open();
                    using (IDbTransaction transaction = conn.BeginTransaction(IsolationLevel.ReadCommitted))
                    {
                        try
                        {

                            // Cek apakah noinvoice sudah digunakan
                            string checkQuery = "SELECT COUNT(1) FROM invoice_dp WHERE no_invoice_dp = @no_invoice_dp AND id != @id";
                            int count = await conn.ExecuteScalarAsync<int>(checkQuery, new { no_invoice_dp = invoiceDP.no_invoice_dp, id });

                            if (count > 0)
                            {
                                throw new Exception("NO Invoice sudah digunakan.");
                            }


                            const string query = @"
                                        UPDATE invoice_dp
                                        SET no_invoice_dp = @no_invoice_dp,
                                            no_po = @no_po,
                                            supplier = (SELECT s.nama_supplier FROM ms_supplierh s WHERE s.kd_supplier = @SupplierCode),
                                            top = (SELECT t.term_of_payment FROM ms_top t WHERE t.id = @TopId),
                                            dp = @dp,
                                            cabang_id = (SELECT b.cabang FROM ms_branch b WHERE b.id = @CabangId),
                                            tanggal = @tanggal,
                                            tipe = @tipe,
                                            no_faktur = @no_faktur,
                                            jatuh_tempo = @jatuh_tempo,
                                            vat = @vat,
                                            keterangan = @keterangan
                                        WHERE id = @id;";

                            int affectedRows = await conn.ExecuteScalarAsync<int>(query, new
                            {
                                invoiceDP.no_invoice_dp,
                                invoiceDP.no_po,
                                SupplierCode = invoiceDP.supplier, // Assuming Supplier is a code matching `kd_supplier`
                                TopId = invoiceDP.top_id, // Assuming TopId is provided in invoiceDP
                                CabangId = invoiceDP.cabang, // Assuming CabangId is provided in invoiceDP
                                invoiceDP.dp,
                                invoiceDP.tanggal,
                                invoiceDP.tipe,
                                invoiceDP.no_faktur,
                                invoiceDP.jatuh_tempo,
                                invoiceDP.vat,
                                invoiceDP.keterangan,
                                id
                            }, transaction);

                            transaction.Commit();
                            conn.Close();
                            return 1;
                        }
                        catch
                        {
                            transaction.Rollback();
                            if (conn.State == ConnectionState.Open) conn.Close();
                            throw;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Failed to save data: " + ex.Message);
            }
        }




        public async Task<int> DeleteAsync(int id)
        {
            using (IDbConnection conn = _generalService.Connection)
            {
                const string query = "DELETE FROM invoice_dp WHERE id = @Id;";
                return await conn.ExecuteAsync(query, new { Id = id });
            }
        }
    }
}