using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using Dapper;
using ERPMono.Helpers;
using ERPMono.Model.Stock;
using ERPMono.Services;

namespace ERPMono.Repository
{
    public class MutasiStockRepository
    {
        private readonly GeneralService _generalService;

        public MutasiStockRepository()
        {
            _generalService = new GeneralService(); // Menggunakan GeneralService untuk koneksi database
        }

        public async Task<PaginatedResult<TMutasiStockH>> GetAllAsync(FilterMutationStock filter)
        {
            using (IDbConnection conn = _generalService.Connection)
            {
                try
                {
                    conn.Open();

                    // Query untuk menghitung total data
                    string countQuery = @"
                        SELECT COUNT(DISTINCT h.id)
                        FROM t_mutasistockh h
                        LEFT JOIN t_mutasistockd d ON h.id = d.id_mutasih
                        WHERE
                            (@searchTerm IS NULL OR h.kd_mutasi LIKE @searchTerm) AND
                            (@Tanggal IS NULL OR CAST(h.tanggal AS DATE) = @Tanggal) AND
                            (@GudangAsal IS NULL OR h.id_gudang_asal = @GudangAsal) AND
                            (@GudangTujuan IS NULL OR h.id_gudang_tujuan = @GudangTujuan) AND
                            (@Status IS NULL OR h.status = @Status);";

                    // Query untuk mengambil data dengan pagination
                    string dataQuery = @"
                            SELECT h.*, d.*
                            FROM t_mutasistockh h
                            LEFT JOIN t_mutasistockd d ON h.id = d.id_mutasih
                            WHERE
                                (@searchTerm IS NULL OR h.kd_mutasi LIKE @searchTerm) AND
                                (@Tanggal IS NULL OR CAST(h.tanggal AS DATE) = @Tanggal) AND
                                (@GudangAsal IS NULL OR h.id_gudang_asal = @GudangAsal) AND
                                (@GudangTujuan IS NULL OR h.id_gudang_tujuan = @GudangTujuan) AND
                                (@Status IS NULL OR h.status = @Status)
                            ORDER BY h.id ASC, d.id ASC
                            OFFSET @offset ROWS FETCH NEXT @pageSize ROWS ONLY;";


                    int offset = (filter.PageNumber - 1) * filter.PageSize;

                    // Hitung total data
                    var totalCount = await conn.ExecuteScalarAsync<int>(
                        countQuery,
                        new
                        {
                            searchTerm = string.IsNullOrWhiteSpace(filter.searchTerm) ? null : $"%{filter.searchTerm}%",
                            filter.Tanggal,
                            GudangAsal = filter.GudangAsal,
                            GudangTujuan = filter.GudangTujuan,
                            filter.Status
                        }
                    );

                    // Ambil data dengan filter dan pagination
                    var mutasiStockDictionary = new Dictionary<int, TMutasiStockH>();

                    var items = await conn.QueryAsync<TMutasiStockH, TMutasiStockD, TMutasiStockH>(
                        dataQuery,
                        (header, items) =>
                        {
                            if (!mutasiStockDictionary.TryGetValue(header.id, out var currentHeader))
                            {
                                currentHeader = header;
                                currentHeader.items = new List<TMutasiStockD>();
                                mutasiStockDictionary.Add(header.id, currentHeader);
                            }

                            if (items != null)
                            {
                                currentHeader.items.Add(items);
                            }

                            return currentHeader;
                        },
                        new
                        {
                            searchTerm = string.IsNullOrWhiteSpace(filter.searchTerm) ? null : $"%{filter.searchTerm}%",
                            filter.Tanggal,
                            GudangAsal = filter.GudangAsal,
                            GudangTujuan = filter.GudangTujuan,
                            filter.Status,
                            offset,
                            pageSize = filter.PageSize
                        },
                        splitOn: "id"
                    );

                    // Kembalikan hasil dalam bentuk PaginatedResult
                    return new PaginatedResult<TMutasiStockH>
                    {
                        Items = mutasiStockDictionary.Values.ToList(),
                        TotalCount = totalCount,
                        PageNumber = filter.PageNumber,
                        PageSize = filter.PageSize
                    };
                }
                catch (Exception ex)
                {
                    throw new Exception($"Failed to fetch data: {ex.Message}");
                }
                finally
                {
                    conn.Close();
                }
            }
        }

        public async Task<TMutasiStockH> GetByIdAsync(long id)
        {
            try
            {
                string query = @"
                    SELECT
                        h.*,
                        d.*
                    FROM
                        t_mutasistockh h
                    LEFT JOIN
                        t_mutasistockd d ON h.id = d.id_mutasih
                    WHERE
                        h.id = @id
                    ORDER BY
                        d.id ASC";

                using (IDbConnection conn = _generalService.Connection)
                {
                    var mutasiDict = new Dictionary<long, TMutasiStockH>();

                    var result = await conn.QueryAsync<TMutasiStockH, TMutasiStockD, TMutasiStockH>(
                        query,
                        (mutasiH, mutasiD) =>
                        {
                            if (!mutasiDict.TryGetValue(mutasiH.id, out var currentMutasiStockH))
                            {
                                currentMutasiStockH = mutasiH;
                                currentMutasiStockH.items = new List<TMutasiStockD>();
                                mutasiDict.Add(mutasiH.id, currentMutasiStockH);
                            }

                            if (mutasiD != null)
                            {
                                currentMutasiStockH.items.Add(mutasiD);
                            }

                            return currentMutasiStockH;
                        },
                        new { id }, // Gunakan parameter dengan nama yang sesuai dengan query
                        splitOn: "id" // Kolom `id` harus sesuai dengan kolom split dalam tabel
                    );

                    // Pastikan hasil dikembalikan dengan benar
                    return mutasiDict.Values.FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error fetching TMutasiStockH with ID {id}: {ex.Message}");
            }
        }






        public async Task<string> CreateAsync(TMutasiStockHCreate data, int userId)
        {
            try
            {
                using (IDbConnection conn = _generalService.Connection)
                {
                    conn.Open();
                    using (IDbTransaction transaction = conn.BeginTransaction(IsolationLevel.ReadCommitted))
                    {
                        // Validasi input
                        if (data.items == null || data.items.Count == 0)
                        {
                            throw new Exception("Items tidak ditemukan. Pastikan ada data items yang valid.");
                        }


                        if (data.status == "Belum Posting" && string.IsNullOrEmpty(data.keterangan_revisi))
                        {
                            throw new Exception("Keterangan revisi harus diisi.");
                        }
                        if(data.id_gudang_asal == data.id_gudang_tujuan){
                            throw new ArgumentException("mutasi stock harus dengan gudang yg berbeda");
                        }
                        ValidateDuplicationLineProses(data.items);

                        // Validasi gudang dan data terkait
                        var gudangIds = new[] { data.id_gudang_asal ?? 0, data.id_gudang_tujuan ?? 0 };
                        var barangIds = data.items.Select(item => item.id_barang).Distinct().ToList();
                        var prosesIds = data.items.Select(item => item.kd_proses).Distinct().ToList();
                        await ValidateDataAsync(conn, transaction, gudangIds, barangIds, prosesIds,data.id_mr);

                        // Generate nomor mutasi
                        string prefix = $"MS{DateTime.UtcNow:yyyyMMdd}";
                        string generateKdMutasiQuery = @"
                            SELECT COALESCE(MAX(CAST(SUBSTRING(kd_mutasi, 11, 4) AS INTEGER)), 0) + 1
                            FROM t_mutasistockh
                            WHERE kd_mutasi LIKE @prefix || '%'";
                        int newSequence = await conn.ExecuteScalarAsync<int>(generateKdMutasiQuery, new { prefix }, transaction);
                        string kdMutasi = $"{prefix}{newSequence:D4}";

                        // Insert ke `t_mutasistockh`
                        string insertHeaderQuery = @"
                            INSERT INTO t_mutasistockh
                            (kd_mutasi, status, tanggal, id_mr, cabang, id_gudang_asal, id_gudang_tujuan, keterangan, keterangan_revisi, createby, createdate, updateby, updatedate)
                            VALUES
                            (@kd_mutasi, @status, @tanggal, @id_mr, @cabang, @id_gudang_asal, @id_gudang_tujuan, @keterangan, @keterangan_revisi, @createby, @createdate, @updateby, @updatedate)
                            RETURNING id"; // RETURNING id untuk mendapatkan ID baru

                        var newId = await conn.ExecuteScalarAsync<int>(insertHeaderQuery, new
                        {
                            kd_mutasi = kdMutasi,
                            status = data.status,
                            tanggal = data.tanggal,
                            id_mr = data.id_mr,
                            cabang = data.cabang,
                            id_gudang_asal = data.id_gudang_asal,
                            id_gudang_tujuan = data.id_gudang_tujuan,
                            keterangan = data.keterangan,
                            keterangan_revisi = data.keterangan_revisi,
                            createby = userId,
                            createdate = DateTime.UtcNow,
                            updateby = userId,
                            updatedate = DateTime.UtcNow
                        }, transaction);

                        // Insert ke `t_mutasistockd`
                        await InsertMutasiStockDetailsAsync(conn, transaction, newId, data.items, userId);
                        // TODO: Tambahan logika khusus untuk status "Posting"
                        if(data.status == "Selesai"){
                            await TransferStock(conn, transaction, data.items, data.id_gudang_asal.Value, data.id_gudang_tujuan.Value);
                            await ManageKartuStock(conn, transaction, "Selesai", kdMutasi, data.items, data.id_gudang_tujuan.Value);
                            await HistoryMutasi(conn, transaction, data, kdMutasi, userId);
                        }


                        // Commit transaksi
                        transaction.Commit();
                        return "Sukses";
                    }
                }
            }
            catch (Exception ex)
            {
                // Logging error jika diperlukan
                Console.WriteLine($"Error: {ex.Message}");
                return $"Failed: {ex.Message}";
            }
        }


        public async Task<string> UpdateAsync(int idMutasi, TMutasiStockHCreate data, int userId)
        {
            try
            {
                using (IDbConnection conn = _generalService.Connection)
                {
                    conn.Open();
                    using (IDbTransaction transaction = conn.BeginTransaction(IsolationLevel.ReadCommitted))
                    {
                        // Validasi data awal
                        if (data.items == null || data.items.Count == 0)
                        {
                            throw new Exception("Items tidak ditemukan. Pastikan ada data items yang valid.");
                        }

                        if (data.status == "Belum Posting" && string.IsNullOrEmpty(data.keterangan_revisi))
                        {
                            throw new Exception("Keterangan revisi harus diisi.");
                        }


                        var findMutasi = @"SELECT status, kd_mutasi FROM t_mutasistockh WHERE id = @id";
                        var result = await conn.QuerySingleOrDefaultAsync<(string status, string kd_mutasi)>(
                                findMutasi,
                                new { id = idMutasi },
                                transaction
                            );

                            // Jika tidak ada data ditemukan, result akan null
                            if (result.status == null)
                            {
                                throw new Exception($"Failed to update data: ID '{idMutasi}' tidak ditemukan");
                            }

                            // Mengakses nilai `status` dan `kd_mutasi`
                            var previousStatus = result.status;
                            var kdMutasi = result.kd_mutasi;



                        if(previousStatus == "Selesai"){
                            throw new Exception("silahkan lakukan unposting terlebih dahulu");
                        }

                        ValidateDuplicationLineProses(data.items);

                        // Validasi gudang dan data terkait
                        var gudangIds = new[] { data.id_gudang_asal ?? 0, data.id_gudang_tujuan ?? 0 };
                        var barangIds = data.items.Select(item => item.id_barang).Distinct().ToList();
                        var prosesIds = data.items.Select(item => item.kd_proses).Distinct().ToList();
                        await ValidateDataAsync(conn, transaction, gudangIds, barangIds, prosesIds,data.id_mr);


                        // Update header `t_mutasistockh`
                        string updateHeaderQuery = @"
                            UPDATE t_mutasistockh
                            SET status = @status,
                                tanggal = @tanggal,
                                id_mr = @id_mr,
                                cabang = @cabang,
                                id_gudang_asal = @id_gudang_asal,
                                id_gudang_tujuan = @id_gudang_tujuan,
                                keterangan = @keterangan,
                                keterangan_revisi = @keterangan_revisi,
                                updateby = @updateby,
                                updatedate = @updatedate
                            WHERE id = @id";

                        await conn.ExecuteAsync(updateHeaderQuery, new
                        {
                            id = idMutasi,
                            status = data.status,
                            tanggal = data.tanggal,
                            id_mr = data.id_mr,
                            cabang = data.cabang,
                            id_gudang_asal = data.id_gudang_asal,
                            id_gudang_tujuan = data.id_gudang_tujuan,
                            keterangan = data.keterangan,
                            keterangan_revisi = data.keterangan_revisi,
                            updateby = userId,
                            updatedate = DateTime.UtcNow
                        }, transaction);

                        // Hapus detail lama
                        string deleteDetailsQuery = "DELETE FROM t_mutasistockd WHERE id_mutasih = @id_mutasih";
                        await conn.ExecuteAsync(deleteDetailsQuery, new { id_mutasih = idMutasi }, transaction);

                        // Tambahkan detail baru
                        await InsertMutasiStockDetailsAsync(conn, transaction, idMutasi, data.items, userId);
                        if(data.status == "Selesai"){
                            await TransferStock(conn, transaction, data.items, data.id_gudang_asal.Value, data.id_gudang_tujuan.Value);
                            await ManageKartuStock(conn, transaction, "Selesai", kdMutasi, data.items, data.id_gudang_tujuan.Value);
                            // await SyncStock(data.status,conn,transaction,data.items,kdMutasi,userId,data.id_gudang_asal.Value,data.id_gudang_tujuan.Value);
                            await HistoryMutasi(conn, transaction, data, kdMutasi, userId);
                        }


                        // Commit transaksi
                        transaction.Commit();
                        return "Sukses";
                    }
                }
            }
            catch (Exception ex)
            {
                // Logging error jika diperlukan
                Console.WriteLine($"Error: {ex.Message}");
                return $"Failed: {ex.Message}";
            }
        }


        public async Task<string> DeleteAsync(int id, int userId)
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
                            var findMutasiStock = "SELECT status FROM t_mutasistockh WHERE id = @id";
                            var previousStatus = await conn.ExecuteScalarAsync<string>(findMutasiStock, new { id = id }, transaction);

                                // Jika status tidak ditemukan (ID tidak ada di database), lemparkan exception
                            if (string.IsNullOrEmpty(previousStatus))
                            {
                                throw new Exception($"Failed to update data:  '{id}' tidak ditemukan");
                            }
                            if(previousStatus != "Open"){
                                throw new Exception("Status selesai/belum selesai tidak bisa dihapus");
                            }




                            // Hapus data detail yang terkait dengan header
                            string deleteDetailQuery = @"
                                DELETE FROM t_mutasistockd
                                WHERE id_mutasih =  @id";

                            await conn.ExecuteAsync(deleteDetailQuery, new { id }, transaction);

                            // Hapus data header
                            string deleteHeaderQuery = "DELETE FROM t_mutasistockh WHERE id = @id";
                            await conn.ExecuteAsync(deleteHeaderQuery, new { id }, transaction);

                            // Commit transaksi
                            transaction.Commit();
                            conn.Close();
                            return "Sukses";
                        }
                        catch (Exception ex)
                        {
                            // Rollback transaksi jika terjadi kesalahan
                            transaction.Rollback();
                            if (conn.State == ConnectionState.Open) conn.Close();
                            return $"Failed: {ex.Message}";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return $"Failed: {ex.Message}";
            }
        }



        public async Task SetStatusUnpostingAsync(long id,TMutasiStockHCreateRevisi data, int idUser)
        {

            DateTime time = DateTime.UtcNow;
            const string query = @"
                UPDATE t_mutasistockh
                SET status = 'Belum Posting',
                    unpostingdate = @unpostingdate,
                    unpostingby = @unpostingby,
                    keterangan_revisi = @keterangan_revisi,
                    updatedate = @updatedate,
                    updateby = @updateby
                WHERE id = @id";

            var parameters = new
            {
                id,
                unpostingdate = time,
                unpostingby = idUser,
                keterangan_revisi = data.keterangan_revisi,
                updatedate = time,
                updateby = idUser
            };

            try
            {
                using (IDbConnection conn = _generalService.Connection)
                {
                    conn.Open();

                    using (IDbTransaction transaction = conn.BeginTransaction(IsolationLevel.ReadCommitted))
                    {
                        try
                        {
                            // Periksa apakah data dengan ID yang dimaksud ada
                            var result = await GetByIdAsync(id);
                            if (result == null)
                            {
                                 throw new Exception($"Mutasi stock dengan ID {id} tidak ditemukan.");
                            }
                            if (result.status != "Selesai")
                            {
                                 throw new Exception($"Current status Mutasi {result.status}");
                            }

                            // Update status menjadi "Belum Posting "
                            await TransferStock(conn, transaction, result.items, result.id_gudang_tujuan,result.id_gudang_asal);
                            await ManageKartuStock(conn, transaction, "Belum Posting", result.kd_mutasi, result.items, result.id_gudang_tujuan);

                            // await SyncStock("Belum Posting",conn,transaction,result.items,result.kd_mutasi,idUser,result.id_gudang_asal,result.id_gudang_tujuan);
                            var newdResult = new TMutasiStockHCreate
                            {
                                status = result.status,
                                tanggal = result.tanggal,
                                id_mr = result.id_mr,
                                cabang = result.cabang,
                                id_gudang_asal = result.id_gudang_asal,
                                id_gudang_tujuan = result.id_gudang_tujuan,
                                keterangan = result.keterangan,
                                keterangan_revisi = result.keterangan_revisi,
                                items = result.items.Select(item => new TMutasiStockDCreate
                                {
                                    kd_proses = item.kd_proses,
                                    id_barang = item.id_barang,
                                    batch = item.batch,
                                    qty = item.qty,
                                    satuan = item.satuan
                                }).ToList()
                            };

                            await HistoryMutasi(conn, transaction, newdResult, result.kd_mutasi, idUser);

                            int affectedRows = await conn.ExecuteAsync(query, parameters, transaction);

                            if (affectedRows == 0)
                            {
                                throw new Exception($"Mutasi stock dengan ID {id} tidak dapat diupdate.");
                            }

                            // Commit transaksi jika semua operasi berhasil
                            transaction.Commit();
                        }
                        catch (Exception)
                        {
                            // Rollback transaksi jika terjadi kesalahan
                            transaction.Rollback();
                            throw;
                        }
                        finally
                        {
                            if (conn.State == ConnectionState.Open) conn.Close();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error saat mengubah status mutasi stock dengan ID {id}: {ex.Message}", ex);
            }
        }
















        public static void ValidateDuplicationLineProses(IEnumerable<TMutasiStockDCreate> items)
        {
            var duplicateKdProses = items
                .GroupBy(b => b.kd_proses)
                .Where(g => g.Count() > 1)
                .Select(g => g.Key)
                .ToList();

            if (duplicateKdProses.Any())
            {
                throw new Exception($"Failed to update data: Duplikasi kd_proses terdeteksi: {string.Join(", ", duplicateKdProses)}");
            }
        }


        public async Task TransferStock(
            IDbConnection conn,
            IDbTransaction transaction,
            IEnumerable<dynamic> items,
            int gudangAsal,
            int gudangTujuan)
        {
            if (items == null || !items.Any())
                throw new ArgumentException("Items tidak boleh kosong.");

            const string findStockQuery = @"SELECT id_barang, stock FROM stock WHERE id_barang = ANY(@id_barang) AND id_gudang = @id_gudang";
            const string upsertStockQuery = @"INSERT INTO stock (id_gudang, id_barang, stock)
                                            VALUES (@id_gudang, @id_barang, @stock)
                                            ON CONFLICT (id_gudang, id_barang)
                                            DO UPDATE SET stock = stock.stock + EXCLUDED.stock";

            var itemList = items.ToList();
            var idBarang = itemList.Select(item => (int)item.id_barang).ToArray();

            // Ambil stok dari gudang asal
            var stockAsal = (await conn.QueryAsync<dynamic>(findStockQuery, new
            {
                id_barang = idBarang,
                id_gudang = gudangAsal
            }, transaction)).ToDictionary(
                row => (int)row.id_barang,
                row => (int)row.stock
            );

            // Simulasikan perubahan stok untuk gudang asal
            var calculatedStockAsal = new Dictionary<int, int>(stockAsal);

            foreach (var item in itemList)
            {
                int idBarangItem = (int)item.id_barang;
                int qty = (int)item.qty;

                if (!calculatedStockAsal.TryGetValue(idBarangItem, out int stokAsal))
                {
                    throw new InvalidOperationException($"Barang {idBarangItem} tidak ditemukan di gudang {gudangAsal}.");
                }

                // Hitung stok baru
                int newStockAsal = stokAsal - qty;
                if (newStockAsal < 0)
                {
                    throw new InvalidOperationException($"Stok untuk barang {idBarangItem} di gudang {gudangAsal} tidak cukup.");
                }

                // Simpan stok baru ke dictionary untuk simulasi
                calculatedStockAsal[idBarangItem] = newStockAsal;
            }

            // Jika semua validasi lolos, lanjutkan dengan memperbarui database
            // Kurangi stok dari gudang asal
            await conn.ExecuteAsync(upsertStockQuery, itemList.Select(item => new
            {
                id_gudang = gudangAsal,
                id_barang = item.id_barang,
                stock = -item.qty
            }), transaction);

            // Tambahkan stok ke gudang tujuan
            await conn.ExecuteAsync(upsertStockQuery, itemList.Select(item => new
            {
                id_gudang = gudangTujuan,
                id_barang = item.id_barang,
                stock = item.qty
            }), transaction);
        }

        public async Task ManageKartuStock(
            IDbConnection conn,
            IDbTransaction transaction,
            string status,
            string kdMutasi,
            IEnumerable<dynamic> items,
            int gudang)
        {
            if (status == "Belum Posting")
            {
                // Hapus kartu stok jika status "Belum Posting"
                const string kartuStockDeleteQuery = @"DELETE FROM kartu_stock WHERE kd_transaksi = @kd_transaksi AND id_barang = ANY(@id_barang) AND id_gudang = @id_gudang";

                var idBarang = items.Select(item => (int)item.id_barang).ToArray();

                Console.WriteLine("Menghapus kartu_stock dengan kdMutasi: " + kdMutasi);
                Console.WriteLine("Menghapus kartu_stock dengan id barang: " + idBarang);
                Console.WriteLine("Menghapus kartu_stock dengan gudang: " + gudang);
                await conn.ExecuteAsync(kartuStockDeleteQuery, new
                {
                    kd_transaksi = kdMutasi,
                    id_barang = idBarang,
                    id_gudang = gudang
                }, transaction);

                var deletedRows = await conn.ExecuteScalarAsync<int>(
                    "SELECT COUNT(*) FROM kartu_stock WHERE kd_transaksi = @kd_transaksi AND id_gudang = @id_gudang",
                    new { kd_transaksi = kdMutasi, id_gudang = gudang }, transaction
                );

                Console.WriteLine("Jumlah row tersisa setelah penghapusan: " + deletedRows);

                if (deletedRows > 0)
                {
                    throw new Exception("Penghapusan kartu_stock gagal dilakukan.");
                }

                Console.WriteLine("Penghapusan kartu_stock berhasil.");
            }
            else if (status == "Selesai")
            {
                // Buat kartu stok jika status "Selesai"
                const string kartuStockInsertQuery = @"
                    INSERT INTO kartu_stock
                    (id_barang, id_gudang, tanggal, kd_transaksi, tipe_transaksi, masuk, keluar, satuan, keterangan, batch, tanggal_produksi, createdate, updatedate)
                    VALUES
                    (@id_barang, @id_gudang, CURRENT_DATE, @kd_transaksi, 't_mutasistockh', @masuk, @keluar, @satuan, @keterangan, @batch, @tanggal_produksi, CURRENT_DATE, CURRENT_DATE);";

                await conn.ExecuteAsync(kartuStockInsertQuery, items.Select(item => new
                {
                    id_barang = item.id_barang,
                    id_gudang = gudang,
                    kd_transaksi = kdMutasi,
                    masuk = item.qty,
                    keluar = 0,
                    satuan = item.satuan,
                    keterangan = "Penerimaan Barang",
                    batch = item.batch,
                    tanggal_produksi = DateTime.UtcNow
                }), transaction);

                Console.WriteLine("Pembuatan kartu_stock berhasil untuk kdMutasi: " + kdMutasi);
            }
            else
            {
                throw new ArgumentException("Status tidak valid. Harus 'Selesai' atau 'Belum Posting'.");
            }
        }

        public async Task InsertMutasiStockDetailsAsync(IDbConnection conn,IDbTransaction transaction,int newId,IEnumerable<TMutasiStockDCreate> items,int userId)
        {
            if (items == null || !items.Any())
            {
                throw new ArgumentException("Data detail tidak boleh kosong.", nameof(items));
            }

            DateTime time = DateTime.UtcNow;

            string query = @"
                INSERT INTO t_mutasistockd
                (id_mutasih, kd_proses, id_barang, batch, qty, satuan, createby, createdate, updateby, updatedate)
                VALUES
                (@id_mutasih, @kd_proses, @id_barang, @batch, @qty, @satuan, @createby, @createdate, @updateby, @updatedate)";

            // Siapkan data batch
            var dataToInsert = items.Select(item => new
            {
                id_mutasih = newId,
                kd_proses = item.kd_proses,
                id_barang = item.id_barang,
                batch = item.batch,
                qty = item.qty,
                satuan = item.satuan,
                createby = userId,
                createdate = time,
                updateby = userId,
                updatedate = time
            });

            // Jalankan batch insert
            await conn.ExecuteAsync(query, dataToInsert, transaction);
        }

        public async Task HistoryMutasi(IDbConnection conn, IDbTransaction transaction, TMutasiStockHCreate data, string kdMutasi, int userId)
        {
            DateTime time = DateTime.UtcNow;

            const string insertHeaderQuery = @"
                INSERT INTO t_mutasistockh_log
                (kd_mutasi, status, tanggal, id_mr, cabang, id_gudang_asal, id_gudang_tujuan, keterangan, keterangan_revisi, createdate,createby)
                VALUES
                (@kd_mutasi, @status, @tanggal, @id_mr, @cabang, @id_gudang_asal, @id_gudang_tujuan, @keterangan, @keterangan_revisi, @createdate, @createby)
                RETURNING id"; // RETURNING id untuk mendapatkan ID baru

            var newId = await conn.ExecuteScalarAsync<int>(insertHeaderQuery, new
            {
                kd_mutasi = kdMutasi,
                status = data.status,
                tanggal = data.tanggal.ToUniversalTime(),
                id_mr = data.id_mr,
                cabang = data.cabang,
                id_gudang_asal = data.id_gudang_asal,
                id_gudang_tujuan = data.id_gudang_tujuan,
                keterangan = data.keterangan,
                keterangan_revisi = data.keterangan_revisi,
                createby = userId,
                createdate = time
            }, transaction);


            string query = @"
                INSERT INTO t_mutasistockd_log
                (id_mutasih, kd_proses, id_barang, batch, qty, satuan, createby, createdate)
                VALUES
                (@id_mutasih, @kd_proses, @id_barang, @batch, @qty, @satuan, @createby, @createdate)";

            // Siapkan data batch
            var dataToInsert = data.items.Select(item => new
            {
                id_mutasih = newId,
                kd_proses = item.kd_proses,
                id_barang = item.id_barang,
                batch = item.batch,
                qty = item.qty,
                satuan = item.satuan,
                createby = userId,
                createdate = time,
                updateby = userId
            });

            // Jalankan batch insert
            await conn.ExecuteAsync(query, dataToInsert, transaction);
        }


        public async Task ValidateDataAsync(IDbConnection conn, IDbTransaction transaction, IEnumerable<int> gudangIds, IEnumerable<int> barangIds, IEnumerable<string> prosesIds, int? idMr)
        {
            // Return early if there is nothing to validate
            if ((gudangIds == null || !gudangIds.Any()) &&
                (barangIds == null || !barangIds.Any()) &&
                (prosesIds == null || !prosesIds.Any()) &&
                idMr == null)
            {
                return;
            }

            // Distinct values for validation
            var distinctGudangIds = gudangIds?.Distinct().ToArray();
            var distinctBarangIds = barangIds?.Distinct().ToArray();
            var distinctProsesIds = prosesIds?.Distinct().ToArray();

            // Query to validate all fields including single id_mr
            string query = $@"
            SELECT id AS ValidGudangId, NULL::int AS ValidIdBarang, NULL::text AS ValidKdProses, NULL::int AS ValidIdMr
            FROM ms_gudang WHERE id = ANY (@distinctGudangIds)
            UNION ALL
            SELECT NULL::int AS ValidGudangId, id AS ValidIdBarang, NULL::text AS ValidKdProses, NULL::int AS ValidIdMr
            FROM ms_barang WHERE id = ANY (@distinctBarangIds)
            UNION ALL
            SELECT NULL::int AS ValidGudangId, NULL::int AS ValidIdBarang, kd_proses AS ValidKdProses, NULL::int AS ValidIdMr
            FROM ms_barang_proses WHERE kd_proses = ANY (@distinctProsesIds)
            UNION ALL
            SELECT NULL::int AS ValidGudangId, NULL::int AS ValidIdBarang, NULL::text AS ValidKdProses, id AS ValidIdMr
            FROM t_materialreqh WHERE id = @idMr";


            // Execute query
            var results = await conn.QueryAsync<ValidationResult>(
                query,
                new { distinctGudangIds, distinctBarangIds, distinctProsesIds, idMr },
                transaction
            );

            // Filter results for validation
            var validGudangIds = results.Where(r => r.ValidGudangId.HasValue).Select(r => r.ValidGudangId.Value).ToHashSet();
            var validBarangIds = results.Where(r => r.ValidIdBarang.HasValue).Select(r => r.ValidIdBarang.Value).ToHashSet();
            var validProsesIds = results.Where(r => !string.IsNullOrEmpty(r.ValidKdProses)).Select(r => r.ValidKdProses).ToHashSet();
            var validIdMr = results.Any(r => r.ValidIdMr.HasValue);

            // Validate Gudang IDs
            if (distinctGudangIds != null)
            {
                foreach (var id in distinctGudangIds)
                {
                    if (!validGudangIds.Contains(id))
                    {
                        throw new Exception($"Failed to create data: id_gudang '{id}' tidak ditemukan.");
                    }
                }
            }

            // Validate Barang IDs
            if (distinctBarangIds != null)
            {
                foreach (var idBarang in distinctBarangIds)
                {
                    if (!validBarangIds.Contains(idBarang))
                    {
                        throw new Exception($"Failed to create data: id_barang '{idBarang}' tidak ditemukan.");
                    }
                }
            }

            // Validate Proses IDs
            if (distinctProsesIds != null)
            {
                foreach (var kdProses in distinctProsesIds)
                {
                    if (!validProsesIds.Contains(kdProses))
                    {
                        throw new Exception($"Failed to create data: kd_proses '{kdProses}' tidak ditemukan.");
                    }
                }
            }

            // Validate single id_mr
            if (!validIdMr && idMr.HasValue)
            {
                throw new Exception($"Failed to create data: id_mr '{idMr}' tidak ditemukan.");
            }
        }


        public class ValidationResult
        {
            public int? ValidGudangId { get; set; }
            public int? ValidIdBarang { get; set; }
            public string ValidKdProses { get; set; }
            public int? ValidIdMr { get; set; } // Menggunakan int? sesuai perubahan kolom di tabel t_materialreqh
        }

        // end modular library



    }
}
