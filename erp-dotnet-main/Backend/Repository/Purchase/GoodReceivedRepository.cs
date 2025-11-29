// using ERPMono.Model.Master;
using ERPMono.Services;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using Dapper;
using ERPMono.Model;
using ERPMono.Helpers;

namespace ERPMono.Repository
{
    public class GoodReceivedRepository
    {
        private readonly GeneralService _generalService;

        public GoodReceivedRepository()
        {
            _generalService = new GeneralService();
        }



        public async Task<TGoodReceivedH> GetByIdAsync(long id)
        {
            try
            {
                string query = @"
                    SELECT
                        h.*,
                        d.*
                    FROM t_goodreceivedh h
                    LEFT JOIN t_goodreceivedd d ON h.id = d.id_grh
                    WHERE h.id = @id_good_received
                    ORDER BY d.id ASC";

                using (IDbConnection conn = _generalService.Connection)
                {
                    var goodReceivedDictionary = new Dictionary<long, TGoodReceivedH>();

                    var result = await conn.QueryAsync<TGoodReceivedH, TGoodReceivedD, TGoodReceivedH>(
                        query,
                        (goodReceivedH, goodReceivedD) =>
                        {
                            if (!goodReceivedDictionary.TryGetValue(goodReceivedH.id, out var currentGoodReceivedH))
                            {
                                currentGoodReceivedH = goodReceivedH;
                                currentGoodReceivedH.items = new List<TGoodReceivedD>();
                                goodReceivedDictionary.Add(goodReceivedH.id, currentGoodReceivedH);
                            }

                            if (goodReceivedD != null)
                            {
                                currentGoodReceivedH.items.Add(goodReceivedD);
                            }

                            return currentGoodReceivedH;
                        },
                        new { id_good_received = id },
                        splitOn: "id" // Pastikan kolom `id` adalah titik pemisah data
                    );

                    return goodReceivedDictionary.Values.FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error fetching GoodReceived with ID {id}: {ex.Message}");
            }
        }


        public async Task<PaginatedResult<TGoodReceivedH>> GetAllAsync(GRFilterDto filter)
        {
            using (IDbConnection conn = _generalService.Connection)
            {
                try
                {
                    conn.Open();

                    // Query untuk menghitung total data
                    string countQuery = @"
                        SELECT COUNT(DISTINCT h.id)
                        FROM t_goodreceivedh h
                        LEFT JOIN t_goodreceivedd d ON h.id = d.id_grh
                        WHERE
                            (@searchTerm IS NULL OR h.kd_gr LIKE @searchTerm) AND
                            (@Tanggal IS NULL OR CAST(h.tanggal AS DATE) = @Tanggal) AND
                            (@Cabang IS NULL OR h.cabang = @Cabang) AND
                            (@Gudang IS NULL OR h.id_gudang = @Gudang);";

                    // Query untuk mengambil data dengan pagination
                    string dataQuery = @"
                    SELECT h.*, d.*
                    FROM t_goodreceivedh h
                    LEFT JOIN (
                        SELECT *
                        FROM t_goodreceivedd
                        ORDER BY id ASC
                    ) d ON h.id = d.id_grh
                    WHERE
                        (@searchTerm IS NULL OR h.kd_gr LIKE @searchTerm) AND
                        (@Tanggal IS NULL OR CAST(h.tanggal AS DATE) = @Tanggal) AND
                        (@Cabang IS NULL OR h.cabang = @Cabang) AND
                        (@Gudang IS NULL OR h.id_gudang = @Gudang)
                    ORDER BY h.id ASC
                    OFFSET @offset ROWS FETCH NEXT @pageSize ROWS ONLY;";


                    int offset = (filter.PageNumber - 1) * filter.PageSize;

                    // Hitung total data
                    var totalCount = await conn.ExecuteScalarAsync<int>(
                        countQuery,
                        new
                        {
                            searchTerm = string.IsNullOrWhiteSpace(filter.searchTerm) ? null : $"%{filter.searchTerm}%",
                            filter.Tanggal,
                            filter.Cabang,
                            filter.Gudang
                        }
                    );

                    // Ambil data dengan filter dan pagination
                    var grDictionary = new Dictionary<long, TGoodReceivedH>();

                    var items = await conn.QueryAsync<TGoodReceivedH, TGoodReceivedD, TGoodReceivedH>(
                        dataQuery,
                        (header, barang) =>
                        {
                            if (!grDictionary.TryGetValue(header.id, out var currentHeader))
                            {
                                currentHeader = header;
                                currentHeader.items = new List<TGoodReceivedD>();
                                grDictionary.Add(header.id, currentHeader);
                            }

                            if (barang != null)
                            {
                                currentHeader.items.Add(barang);
                            }

                            return currentHeader;
                        },
                        new
                        {
                            searchTerm = string.IsNullOrWhiteSpace(filter.searchTerm) ? null : $"%{filter.searchTerm}%",
                            filter.Tanggal,
                            filter.Cabang,
                            filter.Gudang,
                            offset,
                            pageSize = filter.PageSize
                        },
                        splitOn: "id"
                    );

                    // Kembalikan hasil dalam bentuk PaginatedResult
                    return new PaginatedResult<TGoodReceivedH>
                    {
                        Items = grDictionary.Values.ToList(),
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



        public async Task<int> UpdateAsync(int id, TGoodReceivedHCreateDTO data, int userId)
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
                            // Validasi apakah header ada
                            var findGoodReceivedQuery = @"SELECT status, kd_gr FROM t_goodreceivedh WHERE id = @id";
                            var result = await conn.QuerySingleAsync<(string status, string kd_gr)>(
                                findGoodReceivedQuery,
                                new { id },
                                transaction
                            );

                            // Mengakses nilai `status` dan `kd_gr`
                            var previousStatus = result.status;
                            var kdGr = result.kd_gr;


                            // Jika status tidak ditemukan (ID tidak ada di database), lemparkan exception
                            if (string.IsNullOrEmpty(previousStatus))
                            {
                                throw new Exception($"Failed to update data: id good received '{id}' tidak ditemukan");
                            }
                            if (previousStatus == "Selesai")
                            {
                                throw new Exception("good received dengan status selesai tidak bisa di edit");
                            }


                            if (data.items == null || data.items.Count == 0)
                            {
                                throw new Exception("Detail tidak ditemukan. Pastikan ada data detail yang valid.");
                            }


                            // Validasi data header
                            ValidateBarangDuplication(data.items);
                            var barangIds = data.items.Select(item => item.id_barang).Distinct().ToList();
                            var idGudangs = data.items.Select(item => item.id_gudang).Distinct().ToList();
                            await ValidateGudangAndPoAsync(conn,transaction,data.id_gudang,idGudangs,data.id_po,barangIds);
                            const string updateHeaderQuery = @"
                                UPDATE t_goodreceivedh
                                SET tanggal = @tanggal,
                                    id_po = @id_po,
                                    no_sj = @no_sj,
                                    cabang = @cabang,
                                    id_gudang = @id_gudang,
                                    keterangan = @keterangan,
                                    updateby = @updateby,
                                    updatedate = @updatedate,
                                    status = @status
                                WHERE id = @id";

                            var headerParams = new
                            {
                                id,
                                data.tanggal,
                                data.id_po,
                                data.no_sj,
                                data.cabang,
                                data.id_gudang,
                                data.keterangan,
                                updateby = userId,
                                updatedate = DateTime.UtcNow,
                                data.status
                            };

                            await conn.ExecuteAsync(updateHeaderQuery, headerParams, transaction);

                            // Step 3: Hapus detail barang setelah stok diperbarui
                            const string deleteOldDetailsQuery = "DELETE FROM t_goodreceivedd WHERE id_grh = @id";
                            await conn.ExecuteAsync(deleteOldDetailsQuery, new { id }, transaction);
                            await InsertGoodReceivedDetailsAsync(conn, transaction, id, data.items, userId);
                            await IncrementStockWhenStatusSelesai(data.status, conn, transaction, data.items, kdGr);



                            transaction.Commit();
                            return id;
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
                throw new Exception($"Failed to update data: {ex.Message}", ex);
            }
        }




        public async Task<int> CreateAsync(TGoodReceivedHCreateDTO data, int userId)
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
                            // Validasi data header
                            if (data.items == null || data.items.Count == 0)
                            {
                                throw new Exception("Detail tidak ditemukan. Pastikan ada data detail yang valid.");
                            }

                            // Validasi duplikasi `id_barang` dalam input
                            ValidateBarangDuplication(data.items);
                            var barangIds = data.items.Select(item => item.id_barang).Distinct().ToList();
                            var idGudangs = data.items.Select(item => item.id_gudang).Distinct().ToList();
                            // await ValidateGudangAndPoAsync(conn, transaction, data.id_gudang, idGudangs, data.id_po, barangIds);
                            await ValidateGudangAndPoAsync(conn,transaction,data.id_gudang,idGudangs,data.id_po,barangIds);

                            // Generate nomor GR
                            string prefix = $"GR{DateTime.UtcNow:yyyyMMdd}";
                            string generateNoGRQuery = @"
                                SELECT COALESCE(MAX(CAST(SUBSTRING(kd_gr, 11, 4) AS INTEGER)), 0) + 1
                                FROM t_goodreceivedh
                                WHERE kd_gr LIKE @prefix || '%'";
                            int newSequence = await conn.ExecuteScalarAsync<int>(generateNoGRQuery, new { prefix }, transaction);
                            string kdGr = $"{prefix}{newSequence:D4}";


                            // Insert header
                            const string insertHeaderQuery = @"
                                INSERT INTO t_goodreceivedh
                                (kd_gr,tanggal, id_po, no_sj, cabang, id_gudang, keterangan, createby, createdate, updateby, updatedate, status)
                                VALUES
                                (@kd_gr,@tanggal, @id_po, @no_sj, @cabang, @id_gudang, @keterangan, @createby, @createdate, @updateby, @updatedate, @status)
                                RETURNING id";

                            var headerParams = new
                            {
                                kd_gr = kdGr,
                                data.tanggal,
                                data.id_po,
                                data.no_sj,
                                data.cabang,
                                data.id_gudang,
                                data.keterangan,
                                createby = userId,
                                createdate = DateTime.UtcNow,
                                updateby = userId,
                                updatedate = DateTime.UtcNow,
                                data.status
                            };

                            int goodReceivedId = await conn.ExecuteScalarAsync<int>(insertHeaderQuery, headerParams, transaction);
                            await InsertGoodReceivedDetailsAsync(conn, transaction, goodReceivedId, data.items, userId);
                            await historyGoodRecevied(data.status,conn, transaction, kdGr, data, userId);



                            // Update stok jika status selesai
                            await IncrementStockWhenStatusSelesai(data.status, conn, transaction, data.items, kdGr);
                            transaction.Commit();
                            return goodReceivedId;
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
                throw new Exception($"Failed to create data: {ex.Message}", ex);
            }
        }




        public async Task<int> SetStatusUnpostingAsync(int id, int userId)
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
                            var result = await GetByIdAsync(id);
                            if (result == null)
                            {
                                 throw new Exception($"good recevied stock dengan ID {id} tidak ditemukan.");
                            }
                            var previousStatus = result.status;

                                // Jika status tidak ditemukan (ID tidak ada di database), lemparkan exception
                            if (string.IsNullOrEmpty(previousStatus))
                            {
                                throw new Exception($"Failed to update data: id good received '{id}' tidak ditemukan");
                            }

                            if(previousStatus != "Selesai"){
                                throw new Exception($" the current status is {previousStatus}");
                            }

                            // Update status menjadi Unposting
                            string updateStatusQuery = @"
                                UPDATE t_goodreceivedh
                                SET status = 'Belum Posting',
                                    updateby = @updateby,
                                    updatedate = @updatedate
                                WHERE id = @id";

                            int rowsAffected = await conn.ExecuteAsync(updateStatusQuery, new
                            {
                                id,
                                updateby = userId,
                                updatedate = DateTime.UtcNow
                            }, transaction);

                            await SetUnposting(conn, transaction, result.items, result.kd_gr);
                            var newdResult = new TGoodReceivedHCreateDTO
                            {
                                tanggal = result.tanggal,
                                id_po = result.id_po,
                                no_sj = result.no_sj,
                                cabang = result.cabang,
                                id_gudang = result.id_gudang,
                                keterangan = result.keterangan,
                                status = result.status,
                                items = result.items.Select(item => new TGoodReceivedDCreateDTO
                                {
                                    id_barang = item.id_barang,
                                    batch = item.batch,
                                    qty_gr = item.qty_gr,
                                    qty_po = item.qty_po,
                                    satuan = item.satuan,
                                    id_gudang = item.id_gudang,
                                    expired = item.expired
                                }).ToList()
                            };
                            await historyGoodRecevied("Belum Posting",conn, transaction, result.kd_gr, newdResult, userId);
                            transaction.Commit();
                            conn.Close();
                            return rowsAffected;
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
                throw new Exception("Failed to set status to Unposting: " + ex.Message);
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
                        // Ambil kd_gr berdasarkan id dari t_goodreceivedh
                        var findGoodReceivedQuery = "SELECT status FROM t_goodreceivedh WHERE id = @id";
                        var previousStatus = await conn.ExecuteScalarAsync<string>(findGoodReceivedQuery, new { id }, transaction);

                            // Jika status tidak ditemukan (ID tidak ada di database), lemparkan exception
                        if (string.IsNullOrEmpty(previousStatus))
                        {
                            throw new Exception($"Failed to update data: id good received '{id}' tidak ditemukan");
                        }

                        if(previousStatus != "Open"){
                            throw new Exception("only good received dengan status Open yg bisa delete");
                        }

                        // Hapus data di t_goodreceivedd berdasarkan kd_gr
                        string deleteDetailQuery = "DELETE FROM t_goodreceivedd WHERE id_grh = @id";
                        await conn.ExecuteAsync(deleteDetailQuery, new { id = id }, transaction);

                        // Hapus data di t_goodreceivedh berdasarkan id
                        string deleteHeaderQuery = "DELETE FROM t_goodreceivedh WHERE id = @id";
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









        // library

        public async Task InsertGoodReceivedDetailsAsync(IDbConnection conn,IDbTransaction transaction,int goodReceivedId,IEnumerable<dynamic> items,int userId)
        {
            const string insertDetailQuery = @"
                INSERT INTO t_goodreceivedd
                (id_grh, id_barang, batch, qty_gr, qty_po, satuan, id_gudang, expired, createby, createdate, updateby, updatedate)
                VALUES
                (@id_grh, @id_barang, @batch, @qty_gr, @qty_po, @satuan, @id_gudang, @expired, @createby, @createdate, @updateby, @updatedate)";

            var detailParams = items.Select(item => new
            {
                id_grh = goodReceivedId,
                item.id_barang,
                item.batch,
                item.qty_gr,
                item.qty_po,
                item.satuan,
                item.id_gudang,
                item.expired,
                createby = userId,
                createdate = DateTime.UtcNow,
                updateby = userId,
                updatedate = DateTime.UtcNow
            });

            await conn.ExecuteAsync(insertDetailQuery, detailParams, transaction);
        }

        public async Task IncrementStockWhenStatusSelesai(
            string status,
            IDbConnection conn,
            IDbTransaction transaction,
            IEnumerable<dynamic> items,
            string kd_transaksi)
        {
            if (status == "Selesai")
            {
                // Buat parameter dalam bentuk array
                var parameters = items.Select(item => new
                {
                    id_barang = item.id_barang,
                    stock = item.qty_gr,
                    id_gudang = item.id_gudang,
                    batch = item.batch,
                    tanggal_produksi = DateTime.UtcNow,
                    satuan = item.satuan // Pastikan item memiliki properti satuan
                }).ToList();

                // Query UPSERT untuk tabel stock
                const string upsertQuery = @"
                    INSERT INTO stock (id_barang, stock, id_gudang, batch, tanggal_produksi)
                    VALUES (@id_barang, @stock, @id_gudang, @batch, @tanggal_produksi)
                    ON CONFLICT (id_gudang, id_barang)
                    DO UPDATE SET
                        stock = stock.stock + EXCLUDED.stock,
                        batch = EXCLUDED.batch,
                        tanggal_produksi = EXCLUDED.tanggal_produksi;
                ";

                // Query INSERT untuk tabel kartu_stock
                const string kartuStockQuery = @"
                    INSERT INTO kartu_stock (
                        id_barang, id_gudang, tanggal, kd_transaksi, tipe_transaksi,
                        masuk, keluar, satuan, keterangan, batch, tanggal_produksi, createdate, updatedate
                    )
                    VALUES (
                        @id_barang, @id_gudang, CURRENT_DATE, @kd_transaksi, 't_goodreceivedh',
                        @stock, 0, @satuan, 'Penerimaan Barang', @batch, @tanggal_produksi, CURRENT_DATE, CURRENT_DATE
                    );
                ";

                // Eksekusi UPSERT untuk tabel stock
                await conn.ExecuteAsync(upsertQuery, parameters, transaction);

                // Eksekusi INSERT untuk tabel kartu_stock
                var kartuStockParameters = parameters.Select(p => new
                {
                    id_barang = p.id_barang,
                    id_gudang = p.id_gudang,
                    kd_transaksi = kd_transaksi, // Gunakan UUID atau kode transaksi unik
                    stock = p.stock,
                    satuan = p.satuan, // Masukkan nilai satuan
                    batch = p.batch,
                    tanggal_produksi = p.tanggal_produksi
                }).ToList();

                await conn.ExecuteAsync(kartuStockQuery, kartuStockParameters, transaction);
            }
        }

        public async Task SetUnposting(
            IDbConnection conn,
            IDbTransaction transaction,
            IEnumerable<dynamic> items,
            string kd_transaksi)
        {
                // Siapkan parameter untuk batch operasi
                var parameters = items.Select(item => new
                {
                    id_barang = (int)item.id_barang,
                    stock = (int)item.qty_gr, // Jumlah yang sebelumnya masuk
                    id_gudang = (int)item.id_gudang
                }).ToList();

                // Ekstrak data untuk query batch
                var id_barang = parameters.Select(p => p.id_barang).ToArray();
                var id_gudang = parameters.Select(p => p.id_gudang).ToArray();
                var stock = parameters.Select(p => p.stock).ToArray();

                // **Query untuk menghapus data dari kartu_stock**
                const string deleteKartuStockQuery = @"
                    DELETE FROM kartu_stock
                    WHERE kd_transaksi = @kd_transaksi
                    AND (id_barang, id_gudang) IN (
                        SELECT UNNEST(@id_barang), UNNEST(@id_gudang)
                    );
                ";

                // Eksekusi penghapusan kartu_stock
                await conn.ExecuteAsync(deleteKartuStockQuery, new
                {
                    kd_transaksi,
                    id_barang = id_barang,
                    id_gudang = id_gudang
                }, transaction);

                // **Query untuk mengurangi stok di tabel stock**
                const string decrementStockQuery = @"
                    UPDATE stock
                    SET stock = stock.stock - input.stock
                    FROM (
                        SELECT UNNEST(@id_barang) AS id_barang,
                            UNNEST(@id_gudang) AS id_gudang,
                            UNNEST(@stock) AS stock
                    ) AS input
                    WHERE stock.id_barang = input.id_barang
                    AND stock.id_gudang = input.id_gudang;
                ";

                // Eksekusi pengurangan stok
                await conn.ExecuteAsync(decrementStockQuery, new
                {
                    id_barang = id_barang,
                    id_gudang = id_gudang,
                    stock = stock
                }, transaction);

        }


        public async Task historyGoodRecevied(
        string status, IDbConnection conn, IDbTransaction transaction,
        string kdGr, TGoodReceivedHCreateDTO data, int userId)
    {
        DateTime time = DateTime.UtcNow;
        const string insertHeaderQuery = @"
            INSERT INTO t_goodreceivedh_log
            (kd_gr, tanggal, id_po, no_sj, cabang, id_gudang, keterangan, createby, createdate, status)
            VALUES
            (@kd_gr, @tanggal, @id_po, @no_sj, @cabang, @id_gudang, @keterangan, @createby, @createdate, @status)
            RETURNING id";

        var headerParams = new
        {
            kd_gr = kdGr,
            tanggal = data.tanggal.ToUniversalTime(),
            data.id_po,
            data.no_sj,
            data.cabang,
            data.id_gudang,
            data.keterangan,
            createby = userId,
            createdate = time,
            status = status
        };

        int goodReceivedId = await conn.ExecuteScalarAsync<int>(insertHeaderQuery, headerParams, transaction);

        const string insertDetailQuery = @"
            INSERT INTO t_goodreceivedd_log
            (id_grh, id_barang, batch, qty_gr, qty_po, satuan, id_gudang, expired, createby, createdate)
            VALUES
            (@id_grh, @id_barang, @batch, @qty_gr, @qty_po, @satuan, @id_gudang, @expired, @createby, @createdate)";

        var detailParams = data.items.Select(item => new
        {
            id_grh = goodReceivedId,
            item.id_barang,
            item.batch,
            item.qty_gr,
            item.qty_po,
            item.satuan,
            item.id_gudang,
            expired = item.expired.ToUniversalTime(),
            createby = userId,
            createdate = time
        });

        await conn.ExecuteAsync(insertDetailQuery, detailParams, transaction);
    }





        public static void ValidateBarangDuplication(IEnumerable<TGoodReceivedDCreateDTO> barang)
        {
            var duplicateBarang = barang
                .GroupBy(b => b.id_barang)
                .Where(g => g.Count() > 1)
                .Select(g => g.Key)
                .ToList();

            if (duplicateBarang.Any())
            {
                throw new Exception($"Failed to update data: Duplikasi id_barang terdeteksi: {string.Join(", ", duplicateBarang)}");
            }
        }


        public async Task ValidateGudangAndPoAsync(
            IDbConnection conn,
            IDbTransaction transaction,
            int idGudangHeader,
            IEnumerable<int> idGudangArray,
            int? idPo, // Nullable untuk fleksibilitas
            IEnumerable<int> idBarangArray)
        {
            // Hilangkan duplikasi pada array input
            var distinctIdGudangArray = idGudangArray?.Distinct().ToArray();
            var distinctIdBarangArray = idBarangArray?.Distinct().ToArray();

            // Jika array kosong atau null, tidak perlu melakukan query untuk data tersebut
            bool hasGudang = distinctIdGudangArray != null && distinctIdGudangArray.Any();
            bool hasBarang = distinctIdBarangArray != null && distinctIdBarangArray.Any();
            bool hasPo = idPo.HasValue;

            // Query SQL untuk memvalidasi entitas di database
            string query = @"
                SELECT
                    id AS ValidGudangId,
                    NULL::INTEGER AS ValidIdPo,
                    NULL::INTEGER AS ValidIdBarang
                FROM ms_gudang
                WHERE @hasGudang AND id = ANY (@distinctIdGudangArray)
                UNION ALL
                SELECT
                    id AS ValidGudangId,
                    NULL::INTEGER AS ValidIdPo,
                    NULL::INTEGER AS ValidIdBarang
                FROM ms_gudang
                WHERE id = @idGudangHeader
                UNION ALL
                SELECT
                    NULL::INTEGER AS ValidGudangId,
                    id AS ValidIdPo,
                    NULL::INTEGER AS ValidIdBarang
                FROM t_purchaseorderh
                WHERE @hasPo AND id = @idPo
                UNION ALL
                SELECT
                    NULL::INTEGER AS ValidGudangId,
                    NULL::INTEGER AS ValidIdPo,
                    id AS ValidIdBarang
                FROM ms_barang
                WHERE @hasBarang AND id = ANY (@distinctIdBarangArray)";

            // Eksekusi query dengan parameter
            var results = await conn.QueryAsync<ValidationResult>(
                query,
                new
                {
                    distinctIdGudangArray,
                    idGudangHeader,
                    idPo,
                    distinctIdBarangArray,
                    hasGudang,
                    hasBarang,
                    hasPo
                },
                transaction
            );

            // Debugging: Tampilkan hasil query jika diperlukan
            // Console.WriteLine($"Query Results: {JsonConvert.SerializeObject(results)}");

            // Proses hasil query
            var validGudangIds = results
                .Where(r => r.ValidGudangId.HasValue)
                .Select(r => r.ValidGudangId.Value)
                .ToHashSet();

            var validIdPo = results.Any(r => r.ValidIdPo.HasValue);

            var validIdBarang = results
                .Where(r => r.ValidIdBarang.HasValue)
                .Select(r => r.ValidIdBarang.Value)
                .ToHashSet();

            // Validasi id_gudang header
            if (!validGudangIds.Contains(idGudangHeader))
            {
                throw new InvalidOperationException(
                    $"Validation failed: id_gudang header '{idGudangHeader}' tidak ditemukan di database.");
            }

            // Validasi setiap id_gudang dalam array (detail)
            if (hasGudang)
            {
                var invalidGudang = distinctIdGudangArray.Except(validGudangIds).ToArray();
                if (invalidGudang.Any())
                {
                    throw new InvalidOperationException(
                        $"Validation failed: id_gudang detail berikut tidak ditemukan: {string.Join(", ", invalidGudang)}.");
                }
            }

            // Validasi id_po
            if (hasPo && !validIdPo)
            {
                throw new InvalidOperationException(
                    $"Validation failed: id_po '{idPo}' tidak ditemukan di database.");
            }

            // Validasi setiap id_barang dalam array
            if (hasBarang)
            {
                var invalidBarang = distinctIdBarangArray.Except(validIdBarang).ToArray();
                if (invalidBarang.Any())
                {
                    throw new InvalidOperationException(
                        $"Validation failed: id_barang berikut tidak ditemukan: {string.Join(", ", invalidBarang)}.");
                }
            }
        }

        // Model untuk hasil validasi
        public class ValidationResult
        {
            public int? ValidGudangId { get; set; }
            public int? ValidIdPo { get; set; }
            public int? ValidIdBarang { get; set; }
        }








        // end library

    }
}
