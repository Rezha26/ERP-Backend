using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using Dapper;
using ERPMono.Model.Purchase;
using ERPMono.Services;
using ERPMono.Repository.Purchase;
using ERPMono.Helpers;

namespace ERPMono.Repository.Purchase
{
    public class ReturPembelianRepository
    {
        private readonly GeneralService _generalService;

        public ReturPembelianRepository()
        {
            _generalService = new GeneralService();
        }

        // Get all retur pembelian
        public async Task<PaginatedResult<ReturPembelian>> GetAllReturAsync(
            string searchTerm = "", // Parameter untuk pencarian berdasarkan kata kunci
            DateTime? tanggal = null,
            int? supplierId = null,
            int? cabangId = null, // Parameter untuk filter cabang
            int pageNumber = 1, // Nomor halaman yang diminta
            int pageSize = 10 // Jumlah data per halaman
        )
        {
            // Hitung jumlah data yang dilewati berdasarkan halaman
            int skip = (pageNumber - 1) * pageSize;

            // Query untuk menghitung total jumlah data sesuai filter
            string countQuery = @"
                SELECT COUNT(*)
                FROM retur_pembelian mp
                WHERE (@SearchTerm = '' OR mp.no_rp ILIKE '%' || @SearchTerm || '%')
                AND (@CabangId IS NULL OR mp.idCabang = @CabangId)
                AND (@SupplierId IS NULL OR mp.idSupplier = @SupplierId)
                AND (@Tanggal IS NULL OR mp.tanggal::date = @Tanggal::date);
            ";

            // Query untuk mengambil data dengan filter dan paginasi
            string query = @"
                SELECT *
                FROM retur_pembelian mp
                WHERE (@SearchTerm = '' OR mp.no_rp ILIKE '%' || @SearchTerm || '%')
                AND (@CabangId IS NULL OR mp.idCabang = @CabangId)
                AND (@CabangId IS NULL OR mp.idSupplier = @SupplierId)
                AND (@Tanggal IS NULL OR mp.tanggal::date = @Tanggal::date)
                ORDER BY mp.id
                OFFSET @Skip ROWS FETCH NEXT @PageSize ROWS ONLY;
            ";

            try
            {
                using (var conn = _generalService.Connection) // Membuka koneksi database
                {
                    conn.Open();

                    // Parameter untuk menghitung total jumlah data
                    var countParams = new
                    {
                        SearchTerm = searchTerm,
                        CabangId = cabangId,
                        SupplierId = supplierId,
                        Tanggal = tanggal,
                    };

                    // Hitung total jumlah data sesuai filter
                    int totalCount = await conn.ExecuteScalarAsync<int>(countQuery, countParams);

                    // Parameter untuk mengambil data sesuai halaman dan filter
                    var queryParams = new
                    {
                        SearchTerm = searchTerm,
                        CabangId = cabangId,
                        SupplierId = supplierId,
                        Tanggal = tanggal,
                        Skip = skip,
                        PageSize = pageSize
                    };

                    // Ambil data sesuai filter dan paginasi
                    var items = await conn.QueryAsync<ReturPembelian>(query, queryParams);

                    // Mengembalikan hasil paginasi
                    return new PaginatedResult<ReturPembelian>
                    {
                        Items = items.ToList(), // Data untuk halaman saat ini
                        TotalCount = totalCount, // Total jumlah data yang memenuhi filter
                        PageNumber = pageNumber, // Halaman saat ini
                        PageSize = pageSize // Jumlah data per halaman
                    };
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error retrieving ReturPembelian data: " + ex.Message);
            }
        }
        // Get retur pembelian by ID with details
        public async Task<ReturPembelian> GetReturByIdAsync(int id)
        {
            const string query = @"
                SELECT rp.*, rpi.*
                FROM retur_pembelian rp
                LEFT JOIN detail_items rpi ON rp.id = rpi.retur_pembelian_id
                WHERE rp.id = @Id;
            ";

            try
            {
                using (var conn = _generalService.Connection)
                {
                    conn.Open();
                    var returPembelians = new Dictionary<int, ReturPembelian>();

                    await conn.QueryAsync<ReturPembelian, ReturPembelianItem, ReturPembelian>(
                        query,
                        (rp, rpi) =>
                        {
                            if (!returPembelians.TryGetValue(rp.id, out var returPembelian))
                            {
                                returPembelian = rp;
                                returPembelian.ItemDetails = new List<ReturPembelianItem>();
                                returPembelians.Add(rp.id, returPembelian);
                            }
                            if (rpi != null)
                                returPembelian.ItemDetails.Add(rpi);

                            return returPembelian;
                        },
                        new { Id = id },
                        splitOn: "id"
                    );

                    return returPembelians.Values.FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error retrieving retur pembelian by ID: {ex.Message}");
            }
        }

        // Create retur pembelian
            public async Task<int> CreateReturAsync(CreateReturPembelian data)
            {
                try
                {
                    const int createBy = 1;
                    using (var conn = _generalService.Connection)
                    {
                        conn.Open();

                        using (IDbTransaction trans = conn.BeginTransaction(IsolationLevel.ReadCommitted))
                        {
                            try
                            {
                                // Generate no_rp sesuai dengan format yang diinginkan
                                string no_rp = await Generateno_rp(conn);

                                // Konversi tanggal ke UTC
                                var utcTanggal = data.tanggal.ToUniversalTime();

                                // Insert ke retur_pembelian
                                const string insertReturPembelianQuery = @"
                                    INSERT INTO retur_pembelian 
                                    (no_rp, no_po, no_gr, tanggal, idSupplier, idCabang, keterangan, create_by) 
                                    VALUES 
                                    (@no_rp, @no_po, @no_gr, @tanggal, @idSupplier, @idCabang, @keterangan, @createBy)
                                    RETURNING id";

                                int newId = await conn.ExecuteScalarAsync<int>(
                                    insertReturPembelianQuery,
                                    new
                                    {
                                        no_rp,
                                        no_po = data.no_po,
                                        no_gr = data.no_gr,
                                        tanggal = utcTanggal,
                                        idSupplier = data.idSupplier,
                                        idCabang = data.idCabang,
                                        keterangan = data.keterangan,
                                        createBy=createBy
                                    },
                                    trans
                                );

                                // Insert ke detail_items
                                const string detailQuery = @"
                                    INSERT INTO detail_items 
                                    (retur_pembelian_id, item_id, qty_rp, harga, subtotal, batch, vat, vat_amount, total, created_at, updated_at)
                                    VALUES 
                                    (@retur_pembelian_id, @item_id, @qty_rp, @harga, @subtotal, @batch, @vat, @vat_amount, @total, CURRENT_TIMESTAMP, CURRENT_TIMESTAMP)";

                                foreach (var item in data.ItemDetails)
                                {
                                    var subtotal = item.qty_rp * item.harga;
                                    var vat_amount = subtotal * (item.vat / 100);
                                    var total = subtotal + vat_amount;

                                    await conn.ExecuteAsync(
                                        detailQuery,
                                        new
                                        {
                                            retur_pembelian_id = newId,
                                            item_id = item.item_id,
                                            qty_rp = item.qty_rp,
                                            harga = item.harga,
                                            subtotal,
                                            batch = item.batch,
                                            vat = item.vat,
                                            vat_amount,
                                            total
                                        },
                                        trans
                                    );
                                }

                                // Commit transaksi
                                trans.Commit();
                                return newId;
                            }
                            catch
                            {
                                trans.Rollback();
                                throw;
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception("Gagal menyimpan data ReturPembelian: " + ex.Message);
                }
            }

            private async Task<string> Generateno_rp(IDbConnection conn)
            {
                string prefix = "RTB";
                string datePart = DateTime.Now.ToString("yyyyMMdd");

                // Query untuk mendapatkan nomor terakhir pada hari tersebut
                const string query = @"
                    SELECT COALESCE(MAX(no_rp), '') 
                    FROM retur_pembelian 
                    WHERE no_rp LIKE @Pattern";

                // Pola untuk pencarian (RTBYYYYMMDD%)
                string pattern = $"{prefix}{datePart}%";
                string lastNoRp = await conn.QueryFirstOrDefaultAsync<string>(query, new { Pattern = pattern });

                // Jika tidak ada nomor, mulai dari 1; jika ada, increment
                int nextNumber = 1;
                if (!string.IsNullOrEmpty(lastNoRp))
                {
                    string lastNumberPart = lastNoRp.Substring(lastNoRp.Length - 5); // Ambil bagian angka terakhir
                    if (int.TryParse(lastNumberPart, out int lastNumber))
                    {
                        nextNumber = lastNumber + 1;
                    }
                }

                // Format nomor baru
                return $"{prefix}{datePart}{nextNumber:D5}";
            }

        public async Task<int> UpdateReturAsync(int id, CreateReturPembelian data)
        {
            try
            {
                using (var conn = _generalService.Connection)
                {
                    conn.Open();

                    using (IDbTransaction trans = conn.BeginTransaction(IsolationLevel.ReadCommitted))
                    {
                        try
                        {
                    const int updateBy = 1;
                            // Update data utama di retur_pembelian
                            const string updateQuery = @"
                                UPDATE retur_pembelian 
                                SET 
                                    no_rp = @no_rp,
                                    no_po = @no_po,
                                    no_gr = @no_gr,
                                    tanggal = @tanggal,
                                    idSupplier = @idSupplier,
                                    idCabang = @idCabang,
                                    keterangan = @keterangan,
                                    update_by = @updateBy
                                WHERE id = @id";

                            await conn.ExecuteAsync(updateQuery, new
                            {
                                data.no_rp,
                                data.no_po,
                                data.no_gr,
                                data.tanggal,
                                data.idSupplier,
                                data.idCabang,
                                data.keterangan,
                                updateBy=updateBy,
                                id
                            }, trans);

                            // Hapus detail lama di retur_pembelian_item
                            const string deleteQuery = @"
                                DELETE FROM detail_items 
                                WHERE retur_pembelian_id = @id";

                            await conn.ExecuteAsync(deleteQuery, new { id }, trans);

                            // Tambahkan detail baru
                            const string insertDetailQuery = @"
                                INSERT INTO detail_items 
                                (retur_pembelian_id, item_id, qty_rp, harga, subtotal, batch, vat, vat_amount, total, created_at, updated_at)
                                VALUES 
                                (@retur_pembelian_id, @item_id, @qty_rp, @harga, @subtotal, @batch, @vat, @vat_amount, @total, CURRENT_TIMESTAMP, CURRENT_TIMESTAMP)";

                            foreach (var item in data.ItemDetails)
                            {
                                var subtotal = item.qty_rp * item.harga;
                                var vat_amount = subtotal * (item.vat / 100);
                                var total = subtotal + vat_amount;

                                await conn.ExecuteAsync(insertDetailQuery, new
                                {
                                    retur_pembelian_id = id,
                                    item_id = item.item_id,
                                    qty_rp = item.qty_rp,
                                    harga = item.harga,
                                    subtotal = subtotal,
                                    batch = item.batch,
                                    vat = item.vat,
                                    vat_amount = vat_amount,
                                    total = total
                                }, trans);
                            }

                            // Commit transaksi
                            trans.Commit();
                            return 1;
                        }
                        catch
                        {
                            trans.Rollback();
                            throw;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Gagal memperbarui data ReturPembelian: " + ex.Message);
            }
        }
        // Delete retur pembelian
        public async Task<int> DeleteReturAsync(int id)
        {
            const string deletequery = "DELETE FROM detail_items WHERE retur_pembelian_id = @Id";
            const string query = "DELETE FROM retur_pembelian WHERE id = @id";
            try
            {
                using (var conn = _generalService.Connection)
                {
                    conn.Open(); // Menggunakan Open() yang sinkron

                    // Menggunakan transaksi untuk menjaga integritas data
                    using (var transaction = conn.BeginTransaction())
                    {
                        // Hapus items terlebih dahulu
                        await conn.ExecuteAsync(deletequery, new { Id = id }, transaction);

                        // Hapus purchase_request
                        int affectedRows = await conn.ExecuteAsync(query, new { Id = id }, transaction);

                        // Commit transaksi jika semua berhasil
                        transaction.Commit();

                        return affectedRows > 0 ? id : 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"suses delete retur pembelian with id {id}: " + ex.Message);
            }
        }
    }
    }
