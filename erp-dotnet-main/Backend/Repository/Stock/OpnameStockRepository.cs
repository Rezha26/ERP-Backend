using ERPMono.Model.Stock;
using ERPMono.Services;
using System;
using System.Data;
using System.Collections.Generic;
using System.Threading.Tasks;
using Dapper;
using System.Linq;
using ERPMono.Helpers;

namespace ERPMono.Repository
{
    public class OpnameStockRepository
    {
        private readonly GeneralService _generalService;

        public OpnameStockRepository()
        {
            _generalService = new GeneralService();
        }


        public async Task<PaginatedResult<TStockOpnameH>> GetAllAsync(
        string searchTerm = "",
        DateTime? tanggal = null,
        int? gudangAsal = null,
        string cabangId = null,
        string jenisBarang = null,
        string status = null,
        int pageNumber = 1,
        int pageSize = 10)
        {
            // Hitung berapa banyak item yang dilewati
            int skip = (pageNumber - 1) * pageSize;
            var tanggalUtc = tanggal?.ToUniversalTime();

            // Query untuk menghitung total jumlah data
            string countQuery = @"
                SELECT COUNT(DISTINCT sm.id)
                FROM t_stockopnameh sm
                LEFT JOIN t_stockopnamed smi ON sm.id = smi.id_opnameh
                WHERE (@SearchTerm = '' OR sm.kd_opname ILIKE '%' || @SearchTerm || '%')
                AND (@GudangAsal IS NULL OR sm.id_gudang = @GudangAsal)
                AND (@CabangId IS NULL OR sm.cabang = @cabangId)
                AND (@JenisBarang IS NULL OR sm.jenis_barang = @JenisBarang)
                AND (@Status IS NULL OR sm.status = @Status)
                AND (@Tanggal IS NULL OR sm.tanggal::date = @Tanggal::date);
            ";

            // Query untuk mengambil data dengan pagination
            string query = @"
                SELECT sm.*, smi.*
                FROM t_stockopnameh sm
                LEFT JOIN t_stockopnamed smi ON sm.id = smi.id_opnameh
                WHERE (@SearchTerm = '' OR sm.kd_opname ILIKE '%' || @SearchTerm || '%')
                AND (@GudangAsal IS NULL OR sm.id_gudang = @GudangAsal)
                AND (@CabangId IS NULL OR sm.cabang = @CabangId)
                AND (@JenisBarang IS NULL OR sm.jenis_barang = @JenisBarang)
                AND (@Status IS NULL OR sm.status = @Status)
                AND (@Tanggal IS NULL OR sm.tanggal::date = @Tanggal::date)

                ORDER BY sm.id
                OFFSET @Skip ROWS FETCH NEXT @PageSize ROWS ONLY;
            ";

            try
            {
                using (var conn = _generalService.Connection)
                {
                    conn.Open();

                    // Hitung total jumlah data
                    var countParams = new
                    {
                        SearchTerm = searchTerm,
                        GudangAsal = gudangAsal,
                        CabangId = cabangId,
                        JenisBarang = jenisBarang,
                        Status = status,
                        Tanggal = tanggalUtc
                    };
                    int totalCount = await conn.ExecuteScalarAsync<int>(countQuery, countParams);

                    var stockopnames = new Dictionary<int, TStockOpnameH>();

                    // Ambil data dengan pagination dan filter
                    var result = await conn.QueryAsync<TStockOpnameH, TStockOpnameD, TStockOpnameH>(
                        query,
                        (sm, smi) =>
                        {
                            if (!stockopnames.TryGetValue(sm.id, out var currentStockopname))
                            {
                                currentStockopname = sm;
                                currentStockopname.items = new List<TStockOpnameD>();
                                stockopnames.Add(currentStockopname.id, currentStockopname);
                            }

                            if (smi != null)
                            {
                                currentStockopname.items.Add(smi);
                            }

                            return currentStockopname;
                        },
                        new
                        {
                            SearchTerm = searchTerm,
                            GudangAsal = gudangAsal,
                            JenisBarang = jenisBarang,
                            CabangId = cabangId,
                            Status = status,
                            Tanggal = tanggalUtc,
                            Skip = skip,
                            PageSize = pageSize
                        },
                        splitOn: "id"
                    );

                    // Mengembalikan hasil paginasi
                    return new PaginatedResult<TStockOpnameH>
                    {
                        Items = stockopnames.Values.ToList(),
                        TotalCount = totalCount,
                        PageNumber = pageNumber,
                        PageSize = pageSize
                    };
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error retrieving stock opnames: " + ex.Message);
            }
        }

        public async Task<TStockOpnameH> GetByIdAsync(int id)
        {
            const string query = @"
                SELECT sm.*, smi.*
                FROM t_stockopnameh sm
                LEFT JOIN t_stockopnamed smi ON sm.id = smi.id_opnameh
                WHERE sm.id = @Id
                ORDER BY smi.id ASC;
            ";


            try
            {
                using (var conn = _generalService.Connection)
                {
                    conn.Open();

                    // Dictionary untuk menyimpan data utama dan relasi
                    var stockOpnames = new Dictionary<int, TStockOpnameH>();

                    var result = await conn.QueryAsync<TStockOpnameH, TStockOpnameD, TStockOpnameH>(
                        query,
                        (sm, smi) =>
                        {
                            if (!stockOpnames.TryGetValue(sm.id, out var currentStockOpname))
                            {
                                currentStockOpname = sm;
                                currentStockOpname.items = new List<TStockOpnameD>();
                                stockOpnames.Add(currentStockOpname.id, currentStockOpname);
                            }

                            if (smi != null)
                            {
                                currentStockOpname.items.Add(smi);
                            }

                            return currentStockOpname;
                        },
                        new { Id = id },
                        splitOn: "id"
                    );

                    // Jika data tidak ditemukan
                    if (!stockOpnames.Any())
                    {
                        throw new Exception($"Data dengan id '{id}' tidak ditemukan.");
                    }

                    // Mengembalikan data utama
                    return stockOpnames.Values.First();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error retrieving stock opname by ID: " + ex.Message);
            }
        }


        public async Task<bool> DeleteAsync(int id, int userId)
        {
            try
            {
                using (IDbConnection conn = _generalService.Connection)
                {
                    conn.Open();

                    using (var transaction = conn.BeginTransaction())
                    {
                        // Ambil kd_gr berdasarkan id dari t_good_receivedh
                        var findGoodReceivedQuery = "SELECT status FROM t_stockopnameh WHERE id = @id";
                        var previousStatus = await conn.ExecuteScalarAsync<string>(findGoodReceivedQuery, new { id }, transaction);

                            // Jika status tidak ditemukan (ID tidak ada di database), lemparkan exception
                        if (string.IsNullOrEmpty(previousStatus))
                        {
                            throw new Exception($"Failed to update data: id good received '{id}' tidak ditemukan");
                        }

                        // Hapus data di t_good_receivedd berdasarkan kd_gr
                        string deleteDetailQuery = "DELETE FROM t_stockopnamed WHERE id_opnameh = @id";
                        await conn.ExecuteAsync(deleteDetailQuery, new { id = id }, transaction);

                        // Hapus data di t_good_receivedh berdasarkan id
                        string deleteHeaderQuery = "DELETE FROM t_stockopnameh WHERE id = @id";
                        await conn.ExecuteAsync(deleteHeaderQuery, new { id }, transaction);

                        // Commit transaction jika semua berhasil
                        transaction.Commit();
                    }

                    return true;
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Failed to delete GoodReceived and related items: " + ex.Message);
            }
        }





        public async Task<int> CreateStockOpnameAsync(TStockOpnameHCreate data, int userId)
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
                            if (data.status != "Open" && data.status != "Proses")
                            {
                                throw new Exception("Users Gudang only maked status Open and Proses ");
                            }
                            // Validasi data detail
                            if (data.items == null || data.items.Count == 0)
                            {
                                throw new Exception("Detail tidak ditemukan. Pastikan ada data detail yang valid.");
                            }

                            // Validasi duplikasi `kd_barang` dalam input
                            ValidateBarangDuplication(data.items);
                            var barangIds = data.items.Select(item => item.kd_barang).Distinct().ToList();
                            await ValidateGudangAndKdBarang(conn,transaction,data.id_gudang,barangIds);

                            // Generate nomor stock opname
                            string prefix = $"SO{DateTime.UtcNow:yyyyMMdd}";
                            string generateNoSOQuery = @"
                                SELECT COALESCE(MAX(CAST(SUBSTRING(kd_opname, 11, 4) AS INTEGER)), 0) + 1
                                FROM t_stockopnameh
                                WHERE kd_opname LIKE @prefix || '%'";
                            int newSequence = await conn.ExecuteScalarAsync<int>(generateNoSOQuery, new { prefix }, transaction);
                            string kdOpname = $"{prefix}{newSequence:D4}";

                            // Insert header
                            const string insertHeaderQuery = @"
                                INSERT INTO t_stockopnameh
                                (kd_opname, cabang, status, id_gudang, jenis_barang, tanggal, tanggal_opname, keterangan, keterangan_revisi, createby, createdate, updateby, updatedate)
                                VALUES
                                (@kd_opname, @cabang, @status, @id_gudang, @jenis_barang, @tanggal, @tanggal_opname, @keterangan, @keterangan_revisi, @createby, @createdate, @updateby, @updatedate)
                                RETURNING id";

                            var headerParams = new
                            {
                                kd_opname = kdOpname,
                                data.cabang,
                                data.status,
                                data.id_gudang,
                                data.jenis_barang,
                                data.tanggal,
                                data.tanggal_opname,
                                data.keterangan,
                                data.keterangan_revisi,
                                createby = userId,
                                createdate = DateTime.UtcNow,
                                updateby = userId,
                                updatedate = DateTime.UtcNow
                            };

                            int stockOpnameId = await conn.ExecuteScalarAsync<int>(insertHeaderQuery, headerParams, transaction);

                            // Insert details
                            await InsertStockOpnameDetailsAsync(conn, transaction, stockOpnameId, data.items, userId);

                            // Commit transaksi
                            transaction.Commit();
                            return stockOpnameId;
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
                throw new Exception($"Failed to create stock opname: {ex.Message}", ex);
            }
        }

        public async Task UpdateStockOpnameAsync(int stockOpnameId, TStockOpnameHCreate data, int userId)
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
                            if (data.status != "Open" && data.status != "Proses" && data.status != "Cancel")
                            {
                                throw new Exception("Users Gudang only maked status Open and Proses Cancel ");
                            }
                            // Validasi data detail
                            if (data.items == null || data.items.Count == 0)
                            {
                                throw new Exception("Detail tidak ditemukan. Pastikan ada data detail yang valid.");
                            }
                            var findStockOpname = "SELECT status FROM t_good_receivedh WHERE id = @id";
                            var previousStatus = await conn.ExecuteScalarAsync<string>(findStockOpname, new { id = stockOpnameId }, transaction);
                            if (string.IsNullOrEmpty(previousStatus))
                            {
                                throw new Exception($"Failed to update data: id stock opname '{stockOpnameId}' tidak ditemukan");
                            }

                            if(previousStatus == "Selesai"){
                                throw new Exception("stock opname dengan status selesai tidak bisa di update");
                            }

                            // Validasi duplikasi `kd_barang` dalam input
                            ValidateBarangDuplication(data.items);
                            var barangIds = data.items.Select(item => item.kd_barang).Distinct().ToList();
                            await ValidateGudangAndKdBarang(conn, transaction, data.id_gudang, barangIds);

                            // Perbarui header, tanpa mengubah `kd_opname`
                            const string updateHeaderQuery = @"
                                UPDATE t_stockopnameh
                                SET
                                    cabang = @cabang,
                                    status = @status,
                                    id_gudang = @id_gudang,
                                    jenis_barang = @jenis_barang,
                                    tanggal = @tanggal,
                                    tanggal_opname = @tanggal_opname,
                                    keterangan = @keterangan,
                                    keterangan_revisi = @keterangan_revisi,
                                    updateby = @updateby,
                                    updatedate = @updatedate
                                WHERE id = @stockOpnameId";

                            var headerParams = new
                            {
                                data.cabang,
                                data.status,
                                data.id_gudang,
                                data.jenis_barang,
                                data.tanggal,
                                data.tanggal_opname,
                                data.keterangan,
                                data.keterangan_revisi,
                                updateby = userId,
                                updatedate = DateTime.UtcNow,
                                stockOpnameId
                            };

                            await conn.ExecuteAsync(updateHeaderQuery, headerParams, transaction);

                            // Hapus semua detail yang ada terlebih dahulu
                            const string deleteDetailsQuery = "DELETE FROM t_stockopnamed WHERE id_opnameh = @stockOpnameId";
                            await conn.ExecuteAsync(deleteDetailsQuery, new { stockOpnameId }, transaction);

                            // Insert ulang detail baru
                            await InsertStockOpnameDetailsAsync(conn, transaction, stockOpnameId, data.items, userId);

                            // Commit transaksi
                            transaction.Commit();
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
                throw new Exception($"Failed to update stock opname: {ex.Message}", ex);
            }
        }

        public async Task<int> SetStatusCancel(int id, int userId)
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
                            // Periksa status sebelumnya
                            const string findStockOpname = "SELECT status FROM t_stockopnameh WHERE id = @id";
                            var previousStatus = await conn.ExecuteScalarAsync<string>(findStockOpname, new { id }, transaction);

                            // Jika ID tidak ditemukan
                            if (string.IsNullOrEmpty(previousStatus))
                            {
                                throw new Exception($"Data dengan id '{id}' tidak ditemukan.");
                            }

                            // Jika status sudah "Selesai"
                            if (previousStatus != "Proses" && previousStatus != "Revisi")
                            {
                                throw new Exception($"Status bisa di cancel jika status sebelumnya proses/revisi.");
                            }

                            // Update status menjadi "Selesai"
                            const string updateStatusQuery = @"
                                UPDATE t_stockopnameh
                                SET status = 'Cancel',
                                    updateby = @updateby,
                                    updatedate = @updatedate
                                WHERE id = @id";

                            int rowsAffected = await conn.ExecuteAsync(updateStatusQuery, new
                            {
                                id,
                                updateby = userId,
                                updatedate = DateTime.UtcNow
                            }, transaction);

                            // Commit transaksi
                            transaction.Commit();
                            return rowsAffected;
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
                throw new Exception($"Gagal mengubah status menjadi 'Cncel': {ex.Message}", ex);
            }
        }


        // admin PPIC ONLY UPDATE STATUS IN THIS
        public async Task<int> SetStatusSelesai(int id, int userId)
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
                            // Periksa status sebelumnya
                            const string findStockOpname = "SELECT status FROM t_stockopnameh WHERE id = @id";
                            var previousStatus = await conn.ExecuteScalarAsync<string>(findStockOpname, new { id }, transaction);

                            // Jika ID tidak ditemukan
                            if (string.IsNullOrEmpty(previousStatus))
                            {
                                throw new Exception($"Data dengan id '{id}' tidak ditemukan.");
                            }

                            // Jika status sudah "Selesai"
                            if (previousStatus == "Selesai")
                            {
                                throw new Exception($"Status saat ini sudah '{previousStatus}', tidak dapat diubah.");
                            }

                            // Update status menjadi "Selesai"
                            const string updateStatusQuery = @"
                                UPDATE t_stockopnameh
                                SET status = 'Selesai',
                                    updateby = @updateby,
                                    updatedate = @updatedate
                                WHERE id = @id";

                            int rowsAffected = await conn.ExecuteAsync(updateStatusQuery, new
                            {
                                id,
                                updateby = userId,
                                updatedate = DateTime.UtcNow
                            }, transaction);

                            // Commit transaksi
                            transaction.Commit();
                            return rowsAffected;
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
                throw new Exception($"Gagal mengubah status menjadi 'Selesai': {ex.Message}", ex);
            }
        }


        // admin PPIC ONLY UPDATE STATUS IN THIS
        public async Task<int> SetStatusRevisi(int id, int userId, TStockOpnameHCreateRevisi data)
        {
            // Validasi input keterangan_revisi
            if (string.IsNullOrWhiteSpace(data.keterangan_revisi))
            {
                throw new ArgumentException("Keterangan revisi wajib diisi.", nameof(data.keterangan_revisi));
            }

            try
            {
                using (IDbConnection conn = _generalService.Connection)
                {
                    conn.Open();
                    using (IDbTransaction transaction = conn.BeginTransaction(IsolationLevel.ReadCommitted))
                    {
                        try
                        {
                            // Periksa status sebelumnya
                            const string findStockOpname = "SELECT status FROM t_stockopnameh WHERE id = @id";
                            var previousStatus = await conn.ExecuteScalarAsync<string>(findStockOpname, new { id }, transaction);

                            // Jika ID tidak ditemukan
                            if (string.IsNullOrEmpty(previousStatus))
                            {
                                throw new Exception($"Data dengan id '{id}' tidak ditemukan.");
                            }

                            // Jika status sudah "Revisi", lemparkan exception
                            if (previousStatus == "Revisi")
                            {
                                throw new Exception($"Status saat ini sudah '{previousStatus}', tidak dapat diubah.");
                            }

                            // Update status menjadi "Revisi" dan isi keterangan_revisi
                            const string updateStatusQuery = @"
                                UPDATE t_stockopnameh
                                SET status = 'Revisi',
                                    keterangan_revisi = @keteranganRevisi,
                                    updateby = @updateby,
                                    updatedate = @updatedate
                                WHERE id = @id";

                            int rowsAffected = await conn.ExecuteAsync(updateStatusQuery, new
                            {
                                id,
                                keteranganRevisi = data.keterangan_revisi,
                                updateby = userId,
                                updatedate = DateTime.UtcNow
                            }, transaction);

                            // Commit transaksi jika berhasil
                            transaction.Commit();
                            return rowsAffected;
                        }
                        catch
                        {
                            // Rollback jika terjadi error
                            transaction.Rollback();
                            throw;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Gagal mengubah status menjadi 'Revisi': {ex.Message}", ex);
            }
        }
























        private async Task InsertStockOpnameDetailsAsync(IDbConnection conn, IDbTransaction transaction, int stockOpnameId, List<TStockOpnameDCreate> items, int userId)
        {
            const string insertDetailQuery = @"
                INSERT INTO t_stockopnamed
                (id_opnameh, kd_barang, batch, qty_fisik, satuan, keterangan, createby, createdate, updateby, updatedate)
                VALUES
                (@id_opnameh, @kd_barang, @batch, @qty_fisik, @satuan, @keterangan, @createby, @createdate, @updateby, @updatedate)";

            foreach (var item in items)
            {
                var detailParams = new
                {
                    id_opnameh = stockOpnameId,
                    item.kd_barang,
                    item.batch,
                    item.qty_fisik,
                    item.satuan,
                    item.keterangan,
                    createby = userId,
                    createdate = DateTime.UtcNow,
                    updateby = userId,
                    updatedate = DateTime.UtcNow
                };

                await conn.ExecuteAsync(insertDetailQuery, detailParams, transaction);
            }
        }


        public static void ValidateBarangDuplication(IEnumerable<TStockOpnameDCreate> items)
        {
            var duplicateBarang = items
                .GroupBy(b => b.kd_barang)
                .Where(g => g.Count() > 1)
                .Select(g => g.Key)
                .ToList();

            if (duplicateBarang.Any())
            {
                throw new Exception($"Failed to update data: Duplikasi kd_barang terdeteksi: {string.Join(", ", duplicateBarang)}");
            }
        }


        public async Task ValidateGudangAndKdBarang(IDbConnection conn, IDbTransaction transaction, int idGudang, IEnumerable<string> kdBarangArray)
        {
            // Cek apakah semua parameter untuk validasi kosong/null
            if (string.IsNullOrEmpty(idGudang.ToString()) && (kdBarangArray == null || !kdBarangArray.Any()))
            {
                return;
            }

            // Ambil nilai unik untuk validasi
            var distinctKdBarangArray = kdBarangArray?.Distinct().ToArray();

            // Query SQL untuk memvalidasi semua entitas
            string query = @"
            SELECT id AS ValidGudangId, NULL AS ValidKdBarang
            FROM ms_gudang WHERE id = @idGudang
            UNION ALL
            SELECT NULL AS ValidGudangId, kd_barang AS ValidKdBarang
            FROM ms_barang WHERE kd_barang = ANY (@distinctKdBarangArray)";

            // Eksekusi query
            var results = await conn.QueryAsync<ValidationResult>(
                query,
                new { idGudang, distinctKdBarangArray },
                transaction
            );

            // Memetakan hasil query
            var validGudangIds = results
                .Where(r => r.ValidGudangId.HasValue)
                .Select(r => r.ValidGudangId.Value)
                .ToHashSet();
            var validKdBarang = results
                .Where(r => !string.IsNullOrEmpty(r.ValidKdBarang))
                .Select(r => r.ValidKdBarang)
                .ToHashSet();

            // Validasi id_gudang
            if (!validGudangIds.Contains(idGudang))
            {
                throw new Exception($"Failed to create data: id_gudang '{idGudang}' tidak ditemukan.");
            }

            // Validasi kd_barang dari array
            if (distinctKdBarangArray != null)
            {
                foreach (var kdBarang in distinctKdBarangArray)
                {
                    if (!validKdBarang.Contains(kdBarang))
                    {
                        throw new Exception($"Failed to create data: kd_barang '{kdBarang}' tidak ditemukan.");
                    }
                }
            }
        }

        // Model untuk hasil validasi
        public class ValidationResult
        {
            public int? ValidGudangId { get; set; }
            public string ValidKdBarang { get; set; }
        }

    }

}
