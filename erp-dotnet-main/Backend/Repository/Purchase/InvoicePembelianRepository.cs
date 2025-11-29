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
using System.Runtime.InteropServices;


namespace ERPMono.Repository.Purchase
{
    public class InvoicePembelianRepository
    {
        private readonly GeneralService _generalService;

        public InvoicePembelianRepository()
        {
            _generalService = new GeneralService(); // Menggunakan GeneralService untuk mendapatkan koneksi database
        }

        public async Task<PaginatedResult<InvoicePembelian>> GetFilteredAsync(InvoicePembelianFilterDto filter, int pageNumber, int pageSize)
        {
            using (IDbConnection conn = _generalService.Connection)
            {

                var offset = (pageNumber - 1) * pageSize;
                var query = @"
                    SELECT * 
                    FROM invoice_pembelian
                    WHERE 
                        (@Tanggal IS NULL OR tanggal <= @Tanggal) AND
                        (@Cabang IS NULL OR cabang = @Cabang) AND
                        (@Supplier IS NULL OR supplier = @Supplier)
                        ORDER BY tanggal DECS
                        LIMIT @PageSize OFFSET @Offset";

                // Query untuk menghitung total data yang sesuai dengan filter
                string countQuery = @"
                            SELECT COUNT(*)
                            FROM invoice_pembelian
                            WHERE 
                                (@Tanggal IS NULL OR tanggal <= @Tanggal) AND
                                (@Cabang IS NULL OR cabang = @Cabang) AND
                                (@Supplier IS NULL OR supplier = @Supplier)";

                var parameters = new
                {
                    Tanggal = filter.Tanggal?.ToUniversalTime(), // Convert ke UTC
                    filter.Cabang,
                    filter.Supplier,
                    pageSize = pageSize,
                    Offset = offset
                };

                // Mengambil data dengan pagination
                var result = await conn.QueryAsync<InvoicePembelian>(query, parameters);

                // Menghitung total jumlah data yang memenuhi filter
                var totalCount = await conn.ExecuteScalarAsync<int>(countQuery, parameters);

                return new PaginatedResult<InvoicePembelian>
                {
                    Items = result.ToList(),
                    TotalCount = totalCount,
                    PageNumber = pageNumber,
                    PageSize = pageSize
                };
            }
        }


        public async Task<InvoicePembelian> GetByIdAsync(int id)
        {
            try
            {
                using (IDbConnection conn = _generalService.Connection)
                {
                    string query = @"
                    SELECT * FROM invoice_pembelian WHERE id = @id;
                    SELECT * FROM detail_items WHERE id_ip = @id;";

                    using (var multi = await conn.QueryMultipleAsync(query, new { id }))
                    {
                        var invoicePembelian = await multi.ReadFirstOrDefaultAsync<InvoicePembelian>();
                        if (invoicePembelian != null)
                        {
                            invoicePembelian.Barang = (await multi.ReadAsync<DetailIp>()).ToList();
                        }
                        return invoicePembelian;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to fetch InvoicePembelian with ID {id}: {ex.Message}");
            }
        }


        public async Task<IEnumerable<InvoicePembelian>> GetAllAsync(int pageNumber, int pageSize)
        {
            using (IDbConnection conn = _generalService.Connection)
            {
                string query = @"
                        SELECT ip.*, di.*
                        FROM invoice_pembelian ip
                        LEFT JOIN detail_items di ON ip.id = di.id_ip
                        ORDER BY ip.id
                        LIMIT @PageSize OFFSET @Offset";

                // Menghitung offset berdasarkan pageNumber dan pageSize
                int offset = (pageNumber - 1) * pageSize;

                var invoiceDictionary = new Dictionary<int, InvoicePembelian>();

                var result = await conn.QueryAsync<InvoicePembelian, DetailIp, InvoicePembelian>(
                    query,
                    (ip, dip) =>
                    {
                        if (!invoiceDictionary.TryGetValue(ip.id, out var currentInvoice))
                        {
                            currentInvoice = ip;
                            currentInvoice.Barang = new List<DetailIp>();
                            invoiceDictionary.Add(currentInvoice.id, currentInvoice);
                        }

                        if (dip != null) // Menambahkan hanya jika detailnya tidak null
                        {
                            currentInvoice.Barang.Add(dip);
                        }

                        return currentInvoice;
                    },
                    new { PageSize = pageSize, Offset = offset }
                );

                return invoiceDictionary.Values.ToList();
            }
        }



        // CREATE
        public async Task<int> CreateAsync(InvoicePembelianDTO data)
        {
            using (IDbConnection conn = _generalService.Connection)
            {
                conn.Open();

                using (IDbTransaction transaction = conn.BeginTransaction(IsolationLevel.ReadCommitted))
                {
                    try
                    {
                        // Generate nomor invoice pembelian (no_ip) otomatis
                        string prefix = $"IP{DateTime.UtcNow:yyyyMMdd}";
                        string generateNoIpQuery = @"
                        SELECT COALESCE(MAX(CAST(SUBSTRING(no_ip, 11, 4) AS INTEGER)), 0) + 1
                        FROM invoice_pembelian
                        WHERE no_ip LIKE @prefix || '%'";
                        int newSequence = await conn.ExecuteScalarAsync<int>(generateNoIpQuery, new { prefix }, transaction);
                        string noIp = $"{prefix}{newSequence:D4}";

                        // Validasi: Pastikan barang tidak memiliki kd_barang atau nama_barang yang kosong
                        foreach (var item in data.Barang)
                        {
                            var itemDetails = await conn.QueryFirstOrDefaultAsync<Item>(
                                "SELECT * FROM ms_items WHERE id = @item_id", new { item_id = item.item_id });

                            if (itemDetails == null)
                            {
                                throw new Exception($"Item ID {item.item_id} tidak ditemukan.");
                            }

                            if (string.IsNullOrEmpty(itemDetails.kd_barang) || string.IsNullOrEmpty(itemDetails.nama_barang))
                            {
                                throw new Exception($"Kode barang atau nama barang kosong untuk Item ID {item.item_id}.");
                            }

                            // Cek apakah barang sudah digunakan
                            var isItemUsed = await conn.ExecuteScalarAsync<bool>(
                                "SELECT COUNT(1) FROM detail_items WHERE item_id = @item_id", new { item_id = item.item_id });

                            if (isItemUsed)
                            {
                                throw new Exception($"Barang dengan Kode: {itemDetails.kd_barang} sudah digunakan.");
                            }
                        }

                        // Query untuk validasi
                        const string checkSupplierQuery = @"
                        SELECT COUNT(1) FROM ms_supplierh WHERE nama_supplier = @supplier";
                        const string checkTopQuery = @"
                        SELECT COUNT(1) FROM ms_top WHERE id = @top_id";
                        const string checkCabangQuery = @"
                        SELECT COUNT(1) FROM ms_branch WHERE cabang = @cabang";
                        const string checkGRQuery = @"
                        SELECT COUNT(1) FROM good_received WHERE no_gr = @no_gr";

                        // Validasi data
                        int supplierExists = await conn.ExecuteScalarAsync<int>(checkSupplierQuery, new { supplier = data.supplier }, transaction);
                        int topExists = await conn.ExecuteScalarAsync<int>(checkTopQuery, new { top_id = data.top_id }, transaction);
                        int cabangExists = await conn.ExecuteScalarAsync<int>(checkCabangQuery, new { cabang = data.cabang }, transaction);
                        int noGrExists = await conn.ExecuteScalarAsync<int>(checkGRQuery, new { no_gr = data.no_gr }, transaction);

                        if (supplierExists == 0) throw new Exception("Supplier yang dimasukkan tidak tersedia.");
                        if (topExists == 0) throw new Exception("Top yang dimasukkan tidak tersedia.");
                        if (cabangExists == 0) throw new Exception("Cabang yang dimasukkan tidak tersedia.");
                        if (noGrExists == 0) throw new Exception("No GoodReceived yang dimasukkan tidak tersedia.");

                        // Insert ke tabel invoice_pembelian
                        string insertInvoiceQuery = @"
                        INSERT INTO invoice_pembelian (
                            no_ip, no_po, supplier, top_id, dp, tanggal, no_gr, no_faktur, 
                            jatuh_tempo, cabang, keterangan, created_by, updated_by
                        )
                        VALUES (
                            @no_ip, 
                            (SELECT no_po FROM purchase_order WHERE no_po = @no_po),
                            @supplier, @top_id, @dp, @tanggal, @no_gr, @no_faktur, 
                            @jatuh_tempo, @cabang, @keterangan,1 ,1 
                        )
                        RETURNING id";

                        int newInvoiceId = await conn.ExecuteScalarAsync<int>(insertInvoiceQuery, new
                        {

                            no_ip = noIp,
                            no_po = data.no_po,
                            supplier = data.supplier,
                            top_id = data.top_id,
                            dp = data.dp,
                            tanggal = data.tanggal,
                            no_gr = data.no_gr,
                            no_faktur = data.no_faktur,
                            jatuh_tempo = data.jatuh_tempo,
                            cabang = data.cabang,
                            keterangan = data.keterangan
                        }, transaction);

                        // Insert detail items ke tabel detail_ip
                        string insertDetailQuery = @"
                        INSERT INTO detail_items (
                            id_ip, item_id, qty_ip, satuan, harga, total, 
                            subtotal, vat, grand_total, created_at, updated_at
                        )
                        VALUES (
                            @id_ip, @item_id,
                            @qty_ip, @satuan, @harga, @total, 
                            @subtotal, @vat, @grand_total, NOW(), NOW()
                        )";

                        foreach (var item in data.Barang)
                        {
                            // Fetch details from ms_items based on item_id
                            var itemDetails = await conn.QueryFirstOrDefaultAsync<Item>(
                                "SELECT kd_barang, nama_barang FROM ms_items WHERE id = @item_id", new { item_id = item.item_id });

                            // Jika item ditemukan
                            if (itemDetails != null)
                            {
                                await conn.ExecuteAsync(insertDetailQuery, new
                                {
                                    id_ip = newInvoiceId,
                                    item_id = item.item_id,
                                    qty_ip = item.qty_ip,
                                    satuan = item.satuan,
                                    harga = item.harga,
                                    total = item.total,
                                    subtotal = item.subtotal,
                                    vat = item.vat,
                                    grand_total = item.grand_total
                                }, transaction);
                            }
                            else
                            {
                                throw new Exception($"Item ID {item.item_id} tidak ditemukan di tabel ms_items.");
                            }
                        }
                        transaction.Commit();
                        conn.Close();
                        return 1;
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }


        // UPDATE
        public async Task<int> UpdateAsync(int id, InvoicePembelianDTO data)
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
                            // Update invoice pembelian
                            string updateInvoiceQuery = @"
                    UPDATE invoice_pembelian
                    SET no_po = @no_po,
                        supplier = (SELECT nama_supplier FROM ms_supplierh WHERE nama_supplier = @supplier),
                        top_id = (SELECT id FROM ms_top WHERE id = @top_id),
                        dp = @dp,
                        tanggal = @tanggal,
                        no_gr = (SELECT no_gr FROM good_received WHERE no_gr = @no_gr),
                        no_faktur = @no_faktur,
                        jatuh_tempo = @jatuh_tempo,
                        cabang = (SELECT cabang FROM ms_branch WHERE cabang = @cabang),
                        keterangan = @keterangan
                    WHERE id = @id";

                            await conn.ExecuteAsync(updateInvoiceQuery, new
                            {
                                id,
                                no_po = data.no_po,
                                supplier = data.supplier,
                                top_id = data.top_id,
                                dp = data.dp,
                                tanggal = data.tanggal,
                                no_gr = data.no_gr,
                                no_faktur = data.no_faktur,
                                jatuh_tempo = data.jatuh_tempo,
                                cabang = data.cabang,
                                keterangan = data.keterangan
                            }, transaction);

                            // Delete existing detail items
                            string deleteDetailQuery = "DELETE FROM detail_items WHERE id_ip = @id_ip";
                            await conn.ExecuteAsync(deleteDetailQuery, new { id_ip = id });

                            // Insert updated detail items
                            string insertDetailQuery = @"
                    INSERT INTO detail_items (
                        id_ip, item_id, qty_ip, satuan, harga, total, 
                        subtotal, vat, grand_total, created_at, updated_at
                    )
                    VALUES (
                        @id_ip, @item_id,
                        @qty_ip, @satuan, @harga, @total, 
                        @subtotal, @vat, @grand_total, NOW(), NOW()
                    )";

                            foreach (var item in data.Barang)
                            {
                                await conn.ExecuteAsync(insertDetailQuery, new
                                {
                                    id_ip = id,
                                    item_id = item.id,
                                    qty_ip = item.qty_ip,
                                    satuan = item.satuan,
                                    harga = item.harga,
                                    total = item.total,
                                    subtotal = item.subtotal,
                                    vat = item.vat,
                                    grand_total = item.grand_total
                                }, transaction);
                            }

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
                throw new Exception("Failed to update invoice pembelian: " + ex.Message);
            }
        }

        // DELETE
        public async Task<int> DeleteAsync(int id)
        {
            try
            {
                using (IDbConnection conn = _generalService.Connection)
                {
                    conn.Open();

                    // Delete detail items
                    string deleteDetailQuery = "DELETE FROM detail_items WHERE id_ip = @id_ip";
                    await conn.ExecuteAsync(deleteDetailQuery, new { id_ip = id });

                    // Delete invoice pembelian
                    string deleteInvoiceQuery = "DELETE FROM invoice_pembelian WHERE id = @id";
                    await conn.ExecuteAsync(deleteInvoiceQuery, new { id });

                    return 1;
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Failed to delete invoice pembelian: " + ex.Message);
            }
        }
    }
}



