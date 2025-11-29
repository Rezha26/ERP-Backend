using ERPMono.Model;
using ERPMono.Services;
using ERPMono.Helpers;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Data;
using Dapper;
using System.Linq;

namespace ERPMono.Repository
{
    public class ItemRepository
    {
        private readonly GeneralService _general;

        public ItemRepository(GeneralService general)
        {
            _general = general;
        }

        public async Task<IEnumerable<Item>> GetAllAsync()
        {
            try
            {
                using (IDbConnection conn = _general.Connection)
                {
                    conn.Open();

                    string query = @"
                SELECT * FROM ms_barangh
                WHERE (isdeleted IS FALSE OR isdeleted IS NULL)
                ORDER BY nama_barang;
            ";

                    var items = await conn.QueryAsync<Item>(query);

                    foreach (var item in items)
                    {


                        item.msBarangBOMs = await GetMsBarangListAsync(item.kd_barang);
                        item.msBarangProses = await GetMsBarangProsesListAsync(item.kd_barang);
                    }

                    return items;
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Failed to retrieve data: " + ex.Message);
            }
        }


        public async Task<PaginatedResult<Item>> GetAllAsync(
            int pageNumber,
            string searchTerm = "",
            int pageSize = 10,
            string jenis_barang = "",
            string tipe_barang = "")
        {
            try
            {
                using (IDbConnection conn = _general.Connection)
                {
                    conn.Open();
                    pageNumber = pageNumber <= 0 ? 1 : pageNumber;
                    pageSize = pageSize <= 0 ? 10 : pageSize;
                    int skip = (pageNumber - 1) * pageSize;

                    string countQuery = @"
                        SELECT COUNT(*) FROM ms_barangh
                        WHERE (isdeleted IS FALSE OR isdeleted IS NULL) 
                        AND (@SearchTerm = '' OR nama_barang LIKE '%' || @SearchTerm || '%')
                        AND (@jenis_barang = '' OR jenis_barang = @jenis_barang)
                        AND (@tipe_barang = '' OR tipe_barang = @tipe_barang)
                    ";

                    var countParameters = new
                    {
                        SearchTerm = searchTerm,
                        jenis_barang = jenis_barang,
                        tipe_barang = tipe_barang
                    };

                    int totalCount = await conn.ExecuteScalarAsync<int>(countQuery, countParameters);

                    string query = @"
                        SELECT * FROM ms_barangh
                        WHERE (isdeleted IS FALSE OR isdeleted IS NULL) 
                        AND (@SearchTerm = '' OR nama_barang ILIKE '%' || @SearchTerm || '%')
                        AND (@jenis_barang = '' OR jenis_barang = @jenis_barang)
                        AND (@tipe_barang = '' OR tipe_barang = @tipe_barang)
                        ORDER BY nama_barang
                        OFFSET @Skip ROWS
                        FETCH NEXT @PageSize ROWS ONLY;
                    ";

                    var parameters = new
                    {
                        SearchTerm = searchTerm,
                        Skip = skip,
                        PageSize = pageSize,
                        jenis_barang = jenis_barang,
                        tipe_barang = tipe_barang
                    };

                    var items = await conn.QueryAsync<Item>(query, parameters);
                    foreach (var item in items)
                    {
                        item.msBarangBOMs = await GetMsBarangListAsync(item.kd_barang);
                        item.msBarangProses = await GetMsBarangProsesListAsync(item.kd_barang);
                    }

                    return new PaginatedResult<Item>
                    {
                        Items = items.ToList(),
                        TotalCount = totalCount,
                        PageNumber = pageNumber,
                        PageSize = pageSize
                    };
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Failed to retrieve data: " + ex.Message);
            }
        }

        public async Task<Item> GetByKdAsync(string kd_barang)
        {

            try
            {
                using (IDbConnection conn = _general.Connection)
                {
                    conn.Open();
                    string query = "SELECT * FROM ms_barangh WHERE (isdeleted IS FALSE OR isdeleted IS NULL) AND kd_barang = @kd_barang";
                    var barang = await conn.QueryFirstOrDefaultAsync<Item>(query, new { kd_barang = kd_barang });

                    return barang;
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error retrieving barang by id: {ex.Message}");
            }
        }


        public async Task<Item> GetByIdAsync(int id)
        {
            try
            {
                using (IDbConnection conn = _general.Connection)
                {
                    conn.Open();
                    string query = "SELECT * FROM ms_barangh WHERE (isdeleted IS FALSE OR isdeleted IS NULL) AND id = @Id";
                    var barang = await conn.QueryFirstOrDefaultAsync<Item>(query, new { Id = id });
                    if (barang != null)
                    {
                        barang.msBarangBOMs = await GetMsBarangListAsync(barang.kd_barang);
                        barang.msBarangProses = await GetMsBarangProsesListAsync(barang.kd_barang);
                        return barang;
                    }
                    return null!;
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error retrieving barang by id: {ex.Message}");
            }
        }
        public async Task<string> CreateWithValidationAndTransactionAsync(int iduser, CreateMsBarangRequest request)
        {
            try
            {
                using (IDbConnection conn = _general.Connection) //menggunakan koneksi untuk terhubung ke database
                {
                    conn.Open();//membuka koneksi
                    using (var transaction = conn.BeginTransaction())//membungkus program create dengan transaksi
                    {
                        try
                        {
                            // Cek kode barang unik
                            var existingItem = await conn.QueryFirstOrDefaultAsync<object>(
                                "SELECT * FROM ms_barangh WHERE kd_barang = @kd_barang",
                                new { request.msBarangCreateDto.kd_barang },
                                transaction);

                            if (existingItem != null)
                            {
                                throw new Exception("Kode barang sudah ada.");
                            }

                            // Insert barang
                            string barangSql = @"
                                INSERT INTO ms_barangh (
                                    kd_barang, nama_barang, jenis_barang, satuan, tipe_barang, id_kategori, harga_jual, hpp,
                                    default_expired, lokasi_penyimpanan, verpak, id_brand, pita_cukai,
                                    createddate, createdby, isdeleted
                                )
                                VALUES (
                                    @kd_barang, @nama_barang, @jenis_barang, @satuan, @tipe_barang, @id_kategori, @harga_jual, @hpp,
                                    @default_expired, @lokasi_penyimpanan, @verpak, @id_brand, @pita_cukai,
                                    @createddate, @userId, false
                                );
                                INSERT INTO ms_barangh_log (
                                    kd_barang, nama_barang, jenis_barang, satuan, tipe_barang, id_kategori, harga_jual, hpp,
                                    default_expired, lokasi_penyimpanan, verpak, id_brand, pita_cukai,
                                    createddate, createdby
                                )
                                VALUES (
                                    @kd_barang, @nama_barang, @jenis_barang, @satuan, @tipe_barang, @id_kategori, @harga_jual, @hpp,
                                    @default_expired, @lokasi_penyimpanan, @verpak, @id_brand, @pita_cukai,
                                    @createddate, @userId
                                );";

                            int newItems = await conn.ExecuteAsync(barangSql, new
                            {
                                request.msBarangCreateDto.kd_barang,
                                request.msBarangCreateDto.nama_barang,
                                request.msBarangCreateDto.jenis_barang,
                                request.msBarangCreateDto.satuan,
                                request.msBarangCreateDto.tipe_barang,
                                request.msBarangCreateDto.id_kategori,
                                request.msBarangCreateDto.harga_jual,
                                request.msBarangCreateDto.hpp,
                                request.msBarangCreateDto.default_expired,
                                request.msBarangCreateDto.lokasi_penyimpanan,
                                request.msBarangCreateDto.verpak,
                                request.msBarangCreateDto.id_brand,
                                request.msBarangCreateDto.pita_cukai,
                                createddate = DateTime.UtcNow,
                                userId = iduser
                            }, transaction);

                            // Validasi BOM dan proses
                            if ((request.msBarangCreateDto.jenis_barang == "Barang Jadi" || request.msBarangCreateDto.jenis_barang == "Barang Setengah Jadi") &&
                                (request.msBarangBOMs.Count == 0 || request.msBarangProses.Count == 0))
                            {
                                throw new Exception("Harus ada minimal 1 barang BOM dan Line Proses.");
                            }

                            // Insert BOM jika ada
                            if (request.msBarangBOMs.Count > 0)
                            {
                                string bomSql = @"
                                INSERT INTO ms_barang_bom (id_barang, id_bahan, nama_bahan, qty, satuan, alternatif, createddate, createdby, isdeleted)
                                VALUES {0};";

                                var bomValues = request.msBarangBOMs
                                    .Select(bom => $"(@id_barang, @id_bahan_{bom.id_bahan}, @nama_bahan_{bom.id_bahan}, @qty_{bom.id_bahan}, @satuan_{bom.id_bahan}, @alternatif_{bom.id_bahan}, @createddate, @userId, false)")
                                    .ToList();

                                var query = string.Format(bomSql, string.Join(", ", bomValues));

                                var param = new DynamicParameters();
                                param.Add("@id_barang", newItems);
                                param.Add("@createddate", DateTime.UtcNow);
                                param.Add("@userId", iduser);
                                

                                foreach (var bom in request.msBarangBOMs)
                                {
                                    param.Add($"@id_bahan_{bom.id_bahan}", bom.id_bahan);
                                    param.Add($"@nama_bahan_{bom.id_bahan}", bom.nama_bahan);
                                    param.Add($"@qty_{bom.id_bahan}", bom.qty);
                                    param.Add($"@satuan_{bom.id_bahan}", bom.satuan);
                                    param.Add($"@alternatif_{bom.id_bahan}", bom.alternatif);
                                }

                                await conn.ExecuteAsync(query, param, transaction);

                            }

                            // Insert proses jika ada
                            if (request.msBarangProses.Count > 0)
                            {
                                string prosesSql = @"
                                    INSERT INTO ms_barang_proses (
                                        id_barang, kd_barang, kd_proses, nama_proses, kd_barang_hasil, target_day, satuan, manpower, id_pekerjaan, is_global, upah, createddate, createdby, isdeleted)
                                    VALUES (
                                        @kd_barang, @kd_proses, @nama_proses, @kd_barang_hasil, @target_day, @satuan, @manpower, @id_pekerjaan, @is_global, @upah, @createddate, @userId, false
                                    );
                                    INSERT INTO ms_barang_proses_log (
                                        id_barang, kd_barang, kd_proses, nama_proses, kd_barang_hasil, target_day, satuan, manpower, id_pekerjaan, is_global, upah, createddate, createdby, isdeleted)
                                    VALUES (
                                        @kd_barang, @kd_proses, @nama_proses, @kd_barang_hasil, @target_day, @satuan, @manpower, @id_pekerjaan, @is_global, @upah, @createddate, @userId, false
                                    );";
                                foreach (var proses in request.msBarangProses)
                                {
                                    await conn.ExecuteAsync(prosesSql, new
                                    {
                                        id_barang = newItems,
                                        request.msBarangCreateDto.kd_barang,
                                        proses.kd_proses,
                                        proses.nama_proses,
                                        proses.kd_barang_hasil,
                                        proses.target_day,
                                        proses.satuan,
                                        proses.manpower,
                                        proses.id_pekerjaan,
                                        proses.is_global,
                                        proses.upah,
                                        createddate = DateTime.UtcNow,
                                        userId = iduser
                                    }, transaction);
                                }
                            }

                            // Commit transaction
                            transaction.Commit();
                            conn.Close();// menutup koneksi

                            return "Success";
                        }
                        catch
                        {
                            transaction.Rollback();// rollback transaksi jika terjadi kesalahan
                            throw;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Transaction failed: " + ex.Message);
            }
        }

        public async Task<bool> UpdateAsync(int iduser, int id, CreateMsBarangRequest request)
        {
            try
            {
                using (IDbConnection conn = _general.Connection)
                {
                    conn.Open();
                    using (var transaction = conn.BeginTransaction())
                    {
                        try
                        {
                            // Update barang utama
                            string updateBarangSql = @"
                                UPDATE ms_barangh
                                SET
                                    kd_barang = @kd_barang,
                                    nama_barang = @nama_barang,
                                    jenis_barang = @jenis_barang,
                                    satuan = @satuan,
                                    tipe_barang = @tipe_barang,
                                    id_kategori = @id_kategori,
                                    harga_jual = @harga_jual,
                                    hpp = @hpp,
                                    default_expired = @default_expired,
                                    lokasi_penyimpanan = @lokasi_penyimpanan,
                                    verpak = @verpak,
                                    id_brand = @id_brand,
                                    pita_cukai = @pita_cukai,
                                    updateddate = @updatedate,
                                    updatedby = @userId,
                                    isdeleted = false
                                WHERE (isdeleted IS FALSE OR isdeleted IS NULL) AND id = @id;
                                
                                INSERT INTO ms_barangh_log (
                                    kd_barang, nama_barang, jenis_barang, satuan, tipe_barang, id_kategori, harga_jual, hpp,
                                    default_expired, lokasi_penyimpanan, verpak, id_brand, pita_cukai,
                                    createddate, createdby
                                )
                                VALUES (
                                    @kd_barang, @nama_barang, @jenis_barang, @satuan, @tipe_barang, @id_kategori, @harga_jual, @hpp,
                                    @default_expired, @lokasi_penyimpanan, @verpak, @id_brand, @pita_cukai,
                                    @createddate, @userId
                                );";

                            var rowsAffected = await conn.ExecuteAsync(updateBarangSql, new
                            {
                                id,
                                request.msBarangCreateDto.kd_barang,
                                request.msBarangCreateDto.nama_barang,
                                request.msBarangCreateDto.jenis_barang,
                                request.msBarangCreateDto.satuan,
                                request.msBarangCreateDto.tipe_barang,
                                request.msBarangCreateDto.id_kategori,
                                request.msBarangCreateDto.harga_jual,
                                request.msBarangCreateDto.hpp,
                                request.msBarangCreateDto.default_expired,
                                request.msBarangCreateDto.lokasi_penyimpanan,
                                request.msBarangCreateDto.verpak,
                                request.msBarangCreateDto.id_brand,
                                request.msBarangCreateDto.pita_cukai,
                                updateddate = DateTime.UtcNow,
                                userId = iduser
                            }, transaction);

                            if (rowsAffected == 0)
                            {
                                throw new Exception("Update barang gagal.");
                            }

                            // **Update BOM**
                            await UpdateBOMAsync(iduser, conn, transaction, request);

                            // **Update Process**
                            await UpdateProcessAsync(iduser, conn, transaction, request);

                            transaction.Commit();
                            return true;
                        }
                        catch
                        {
                            transaction.Rollback();
                            throw;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Update failed: {ex.Message}");
            }
        }

        private async Task UpdateBOMAsync(int iduser, IDbConnection conn, IDbTransaction transaction, CreateMsBarangRequest request)
        {
            // Ambil daftar BOM yang ada di database
            var existingBomIds = (await conn.QueryAsync<int?>(
                "SELECT id FROM ms_barang_bom WHERE (isdeleted IS FALSE OR isdeleted IS NULL) AND id_barang = @id",
                new { request.msBarangCreateDto.kd_barang }, transaction)).ToList();

            foreach (var bom in request.msBarangBOMs)
            {
                if (bom.id > 0)
                {
                    string updateBOMSql = @"
                        UPDATE ms_barang_bom
                        SET
                            id_bahan = @id_bahan,
                            nama_bahan = @nama_bahan,
                            qty = @qty,
                            satuan = @satuan,
                            alternatif = @alternatif,
                            updateddate = @updateddate,
                            updatedby = @userId,
                            isdeleted = false
                        WHERE (isdeleted IS FALSE OR isdeleted IS NULL) AND id = @id;
                        INSERT INTO ms_barang_bom_log (
                            id_barang, id_bahan, nama_bahan, qty, satuan, alternatif, createddate, createdby
                        )
                        VALUES (
                            @id_barang, @id_bahan, @nama_bahan, @qty, @satuan, @alternatif, @createddate, @userId
                        );
                        ";

                    await conn.ExecuteAsync(updateBOMSql, new
                    {
                        bom.id,
                        bom.id_bahan,
                        bom.nama_bahan,
                        bom.qty,
                        bom.satuan,
                        bom.alternatif,
                        updateddate = DateTime.UtcNow,
                        userId = iduser
                    }, transaction);
                }
                else
                {
                    string insertBOMSql = @"
                        INSERT INTO ms_barang_bom (
                            id_barang, id_bahan, nama_bahan, qty, satuan, alternatif, createddate, createdby, updateddate, updatedby, isdeleted
                        )
                        VALUES (
                            @id_barang, @id_bahan, @nama_bahan, @qty, @satuan, @alternatif, @createddate, @userId, @updateddate, @userId, false
                        );
                        INSERT INTO ms_barang_bom_log (
                            id_barang, id_bahan, nama_bahan, qty, satuan, alternatif, createddate, createdby
                        )
                        VALUES (
                            @id_barang, @id_bahan, @nama_bahan, @qty, @satuan, @alternatif, @createddate, @userId
                        );";

                    await conn.ExecuteAsync(insertBOMSql, new
                    {
                        id_barang = request.msBarangCreateDto.kd_barang,
                        bom.id_bahan,
                        bom.nama_bahan,
                        bom.qty,
                        bom.satuan,
                        bom.alternatif,
                        createddate = DateTime.UtcNow,
                        updateddate = DateTime.UtcNow,
                        userId = iduser
                    }, transaction);
                }
            }

            // Hapus BOM yang tidak dikirim dari FE
            var incomingBomIds = request.msBarangBOMs.Select(b => b.id).Where(id => id > 0).ToList();
            var bomIdsToDelete = existingBomIds.Except(incomingBomIds).ToList();
            if (bomIdsToDelete.Any())
            {
                await conn.ExecuteAsync("DELETE FROM ms_barang_bom WHERE id = ANY(@ids)",
                    new { ids = bomIdsToDelete.ToArray() }, transaction);
            }
        }

        private async Task UpdateProcessAsync(int iduser, IDbConnection conn, IDbTransaction transaction, CreateMsBarangRequest request)
        {
            // Ambil daftar Proses yang ada di database
            var existingProcessIds = (await conn.QueryAsync<int?>(
                "SELECT id FROM ms_barang_proses WHERE (isdeleted IS FALSE OR isdeleted IS NULL) AND kd_barang = @kd_barang",
                new { request.msBarangCreateDto.kd_barang }, transaction)).ToList();

            foreach (var proses in request.msBarangProses)
            {
                if (proses.id > 0)
                {
                    string updateProsesSql = @"
                        UPDATE ms_barang_proses
                        SET
                            kd_proses = @kd_proses,
                            nama_proses = @nama_proses,
                            kd_barang_hasil = @kd_barang_hasil,
                            target_day = @target_day,
                            satuan = @satuan,
                            manpower = @manpower,
                            id_pekerjaan = @id_pekerjaan,
                            is_global = @is_global,
                            upah = @upah,
                            updateddate = @updateddate,
                            updatedby = @userId,
                            isdeleted = false
                        WHERE (isdeleted IS FALSE OR isdeleted IS NULL) AND id = @id;
                        INSERT INTO ms_barang_proses_log (
                            id_barang, kd_proses, nama_proses, kd_barang_hasil, target_day, satuan, manpower, id_pekerjaan, is_global, upah, createddate, createdby
                        )
                        VALUES (
                            @id_barang, @kd_proses, @nama_proses, @kd_barang_hasil, @target_day, @satuan, @manpower, @id_pekerjaan, @is_global, @upah, @createddate, @userId
                        );";

                    int currentId = await conn.ExecuteAsync(updateProsesSql, new
                    {
                        proses.id,
                        proses.kd_proses,
                        proses.nama_proses,
                        proses.kd_barang_hasil,
                        proses.target_day,
                        proses.satuan,
                        proses.manpower,
                        proses.id_pekerjaan,
                        proses.is_global,
                        proses.upah,
                        updateddate = DateTime.UtcNow,
                        userId = iduser
                    }, transaction);
                }
                else
                {
                    string insertProsesSql = @"
                        INSERT INTO ms_barang_proses (
                            id_barang, kd_proses, nama_proses, kd_barang_hasil, target_day, satuan, manpower, id_pekerjaan, is_global, upah, createddate, createdby, updateddate, updatedby, isdeleted
                        )
                        VALUES (
                            @id_barang, @kd_proses, @nama_proses, @kd_barang_hasil, @target_day, @satuan, @manpower, @id_pekerjaan, @is_global, @upah, @createddate, @userId, @updateddate, @userId, false
                        );
                        INSERT INTO ms_barang_proses_log (
                            id_barang, kd_proses, nama_proses, kd_barang_hasil, target_day, satuan, manpower, id_pekerjaan, is_global, upah, createddate, createdby
                        )
                        VALUES (
                            @id_barang, @kd_proses, @nama_proses, @kd_barang_hasil, @target_day, @satuan, @manpower, @id_pekerjaan, @is_global, @upah, @createddate, @userId
                        );";

                    await conn.ExecuteAsync(insertProsesSql, new
                    {
                        id_barang = proses.id,
                        proses.kd_proses,
                        proses.nama_proses,
                        proses.kd_barang_hasil,
                        proses.target_day,
                        proses.satuan,
                        proses.manpower,
                        proses.id_pekerjaan,
                        proses.is_global,
                        proses.upah,
                        createddate = DateTime.UtcNow,
                        updateddate = DateTime.UtcNow,
                        userId = iduser,

                    }, transaction);
                }
            }

            var incomingProcessIds = request.msBarangProses.Select(p => p.id).Where(id => id > 0).ToList();
            var processIdsToDelete = existingProcessIds.Except(incomingProcessIds).ToList();
            if (processIdsToDelete.Any())
            {
                await conn.ExecuteAsync("DELETE FROM ms_items_process WHERE id = ANY(@ids)",
                    new { ids = processIdsToDelete.ToArray() }, transaction);
            }
        }

        public async Task<int> DeleteAsync(int iduser, int id)
        {
            try
            {
                using (var db = _general.Connection)
                {
                    db.Open(); // Open the connection

                    using (var transaction = db.BeginTransaction())
                    {
                        try
                        {
                            // Get the kd_barang for the given id
                            var getKdBarangSql = "SELECT kd_barang FROM ms_items WHERE (isdeleted IS FALSE OR isdeleted IS NULL) AND id = @Id";
                            var kdBarang = await db.QuerySingleOrDefaultAsync<string>(getKdBarangSql, new { Id = id }, transaction);

                            if (kdBarang != null)
                            {
                                // Delete from ms_items_bom
                                var deleteBomSql = @"UPDATE ms_items_bom set
                                isdeleted = true , 
                                        deleteddate = CURRENT_TIMESTAMP, 
                                        deletedby = @userId
                                WHERE  kd_barang = @KdBarang";
                                await db.ExecuteAsync(deleteBomSql, new { KdBarang = kdBarang, userId = iduser }, transaction);

                                // Delete from ms_items_process
                                var deleteProsesSql = @"Update ms_items_process set 
                                isdeleted = true , 
                                        deleteddate = CURRENT_TIMESTAMP, 
                                        deletedby = @userId 
                                        WHERE kd_barang = @KdBarang";
                                await db.ExecuteAsync(deleteProsesSql, new { KdBarang = kdBarang, userId = iduser }, transaction);

                                // Delete from ms_barang
                                var deleteMsBarangSql = @"UPDATE ms_items set 
                                isdeleted = true , 
                                        deleteddate = CURRENT_TIMESTAMP, 
                                        deletedby = @userId
                                        WHERE id = @Id";
                                var affectedRows = await db.ExecuteAsync(deleteMsBarangSql, new { Id = id, userId = iduser }, transaction);

                                transaction.Commit(); // Commit the transaction
                                return affectedRows; // Return the number of rows affected
                            }
                            return 0; // Return 0 if kd_barang was not found
                        }
                        catch (Exception)
                        {
                            transaction.Rollback(); // Rollback the transaction on error
                            throw;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Failed to delete data: " + ex.Message); // Handle exceptions
            }
        }


        private async Task<List<MsBarangBOM>> GetMsBarangListAsync(string kd_barang)
        {
            var sql = "SELECT * FROM ms_items_bom WHERE (isdeleted IS FALSE OR isdeleted IS NULL) AND kd_barang = @kd_barang";
            using (var db = _general.Connection)
            {
                return (await db.QueryAsync<MsBarangBOM>(sql, new { kd_barang })).ToList();
            }
        }



        private async Task<List<MsBarangProses>> GetMsBarangProsesListAsync(string kd_barang)
        {
            var sql = "SELECT * FROM ms_items_process WHERE (isdeleted IS FALSE OR isdeleted IS NULL) AND kd_barang = @kd_barang";
            using (var db = _general.Connection)
            {
                return (await db.QueryAsync<MsBarangProses>(sql, new { kd_barang })).ToList();
            }
        }

    }
}
