using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using Dapper;
using ERPMono.Helpers;
using ERPMono.Model;
using ERPMono.Model.Purchase;
using ERPMono.Services;
using Microsoft.AspNetCore.Http;
namespace ERPMono.Repository.Purchase
{
    public class PurchaseOrderRepository
    {
        private readonly GeneralService _generalService;
        public PurchaseOrderRepository()
        {
            _generalService = new GeneralService();
        }
        // Get all purchase orders
 public async Task<PaginatedResult<PurchaseOrder>> GetAllOrderAsync(
    string searchTerm = "", 
    DateTime? tanggal = null,
    string kd_supplier = "",
    string cabang = "", 
    string status = "", 
    int pageNumber = 1, 
    int pageSize = 10 
)
{
    int skip = (pageNumber - 1) * pageSize;
    string countQuery = @"
        SELECT COUNT(*)
        FROM t_purchaseorderh mp
        WHERE (@SearchTerm = '' OR mp.kd_po ILIKE '%' || @SearchTerm || '%')
          AND (@Cabang = '' OR mp.cabang = @Cabang)
          AND (@Supplier = '' OR mp.kd_supplier = @Supplier)
          AND (@Status = '' OR mp.status = @Status)
          AND (@Tanggal IS NULL OR mp.tanggal::date = @Tanggal::date);
    ";

    // Query untuk mengambil data dengan filter dan paginasi
    string query = @"
        SELECT *
        FROM t_purchaseorderh mp
        WHERE (@SearchTerm = '' OR mp.kd_po ILIKE '%' || @SearchTerm || '%')
          AND (@Cabang = '' OR mp.cabang = @Cabang)
          AND (@Supplier = '' OR mp.kd_supplier = @Supplier)
          AND (@Status = '' OR mp.status = @Status)
          AND (@Tanggal IS NULL OR mp.tanggal::date = @Tanggal::date)
        ORDER BY mp.id
        OFFSET @Skip LIMIT @PageSize;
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
                Cabang = cabang,
                Supplier = kd_supplier,
                Tanggal = tanggal,
                Status = status
            };

            // Hitung total jumlah data sesuai filter
            int totalCount = await conn.ExecuteScalarAsync<int>(countQuery, countParams);

            // Parameter untuk mengambil data sesuai halaman dan filter
            var queryParams = new
            {
                SearchTerm = searchTerm,
                Cabang = cabang,
                Supplier = kd_supplier,
                Tanggal = tanggal,
                Status = status,
                Skip = skip,
                PageSize = pageSize
            };

            // Ambil data sesuai filter dan paginasi
            var items = await conn.QueryAsync<PurchaseOrder>(query, queryParams);

            // Mengembalikan hasil paginasi
            return new PaginatedResult<PurchaseOrder>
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
        throw new Exception("Error retrieving PurchaseOrder data: " + ex.Message);
    }
}

        // Get purchase order by ID with details
        public async Task<PurchaseOrder> GetOrderByIdAsync(int id)
        {
            const string query = @"
                SELECT po.*, poi.*
                FROM t_purchaseorderh po
                LEFT JOIN t_purchaseorderd poi ON po.id = poi.id
                WHERE po.id = @Id;
            ";
            try
            {
                using (var conn = _generalService.Connection)
                {
                    conn.Open();
                    var purchaseOrders = new Dictionary<int, PurchaseOrder>();

                    await conn.QueryAsync<PurchaseOrder, PurchaseOrderItems, PurchaseOrder>(
                        query,
                        (po, poi) =>
                        {
                            if (!purchaseOrders.TryGetValue(po.id, out var purchaseOrder))
                            {
                                purchaseOrder = po;
                                purchaseOrder.Details = new List<PurchaseOrderItems>();
                                purchaseOrders.Add(po.id, purchaseOrder);
                            }
                            if (poi != null)
                                purchaseOrder.Details.Add(poi);

                            return purchaseOrder;
                        },
                        new { Id = id },
                        splitOn: "id"
                    );

                    return purchaseOrders.Values.FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error retrieving purchase order by ID: {ex.Message}");
            }
        }

        // Create new purchase order
public async Task<int> CreateOrderAsync(PurchaseOrderCreate data, string username)
{
    try
    {
        var userId = _generalService.GetUserByToken(username)?.id;  
        using (var conn = _generalService.Connection)
        {
            conn.Open();

            using (IDbTransaction trans = conn.BeginTransaction(IsolationLevel.ReadCommitted))
            {
                
                try
                {
                    // Generate automatic kd_po
                    const string lastNoPoQuery = @"
                        SELECT kd_po 
                        FROM t_purchaseorderh 
                        WHERE kd_po LIKE @Prefix || '%' 
                        ORDER BY kd_po DESC 
                        LIMIT 1";

                    string prefix = $"PO{DateTime.Now:yyyyMMdd}";
                    string lastNoPo = await conn.ExecuteScalarAsync<string>(
                        lastNoPoQuery, 
                        new { Prefix = prefix }, 
                        trans
                    );

                    int nextNumber = 1;
                    if (!string.IsNullOrEmpty(lastNoPo))
                    {
                        string lastNumberStr = lastNoPo.Substring(prefix.Length);
                        if (int.TryParse(lastNumberStr, out int lastNumber))
                        {
                            nextNumber = lastNumber + 1;
                        }
                    }
                    string newNoPo = $"{prefix}{nextNumber:D5}";
                    data.kd_po = newNoPo;
                    

                    // Insert ke t_purchaseorderh
                    const string insertQuery = @"
                        INSERT INTO t_purchaseorderh 
                        (kd_po, tanggal, kd_supplier, id_top, eta, kurs_idr, status, cabang, mata_uang, keterangan,vat, createdby)
                        VALUES 
                        (@kd_po, @tanggal, @kd_supplier, @id_top, @eta, @kurs_idr, @status, @cabang, @mata_uang, @keterangan,@vat, @createdby)
                        RETURNING id;";
                        
                    int newId = await conn.ExecuteScalarAsync<int>(insertQuery, new
                    {
                        kd_po = data.kd_po,
                        tanggal = data.tanggal,
                        kd_supplier = data.kd_supplier,
                        id_top = data.id_top,
                        eta = data.eta,
                        kurs_idr = data.kurs_idr,
                        status = data.status,
                        cabang = data.cabang,
                        mata_uang = data.mata_uang,
                        keterangan = data.keterangan,
                        vat = data.vat,
                        createdby = userId
                    }, trans);

                    // Set status ke "Draft" setelah berhasil membuat t_purchaseorderh
                    const string updateStatusQuery = @"
                        UPDATE t_purchaseorderh
                        SET status = 'Draft', createdby = @createdby
                        WHERE id = @id AND status != 'Draft';";

                    await conn.ExecuteAsync(updateStatusQuery, new
                    {
                        id = newId,

                    }, trans);

                    // Insert ke t_purchaseorderd untuk setiap detail
                    const string detailQuery = @"
                        INSERT INTO t_purchaseorderd 
                        (kd_po, kd_pr, kd_barang, nama_barang, qty_po, qty_pr, qty_gr, qty_outstanding, harga, satuan, total, status, vat, urutan,createdby)
                        VALUES 
                        (@kd_po, @kd_pr, @kd_barang, @nama_barang, @qty_po, @qty_pr, @qty_gr, @qty_outstanding, @harga, @satuan, @total, @status, @vat,@urutan,@createdby);";


                    int Urutan = 1;
                    // int urutan = Urutan; 
                    foreach (var item in data.Details)
                    {
                        await conn.ExecuteAsync(detailQuery, new
                        {
                            kd_po = data.kd_po,
                            kd_pr = item.kd_pr,
                            kd_barang = item.kd_barang,
                            nama_barang = item.nama_barang,
                            qty_po = item.qty_po,
                            qty_pr = item.qty_pr,
                            qty_gr = item.qty_gr,
                            qty_outstanding = item.qty_outstanding,
                            harga = item.harga,
                            satuan = item.satuan,
                            total = item.total,
                            status = item.status,
                            vat = item.vat,
                            urutan = Urutan++,
                            createdby=userId
                        }, trans);
                    }
                    // Commit transaksi
                    trans.Commit();
                    return newId;
                }
                catch(Exception ex)
                {
                    trans.Rollback();
                    throw ex;
                }
            }
        }
    }
    catch (Exception ex)
    {
        throw new Exception($"Gagal menyimpan data PurchaseOrder: {ex.Message}");
    }
}

        public async Task<int> UpdateOrderAsync(int id, PurchaseOrderCreate data, string username)
        {
            try
            {
        var userId = _generalService.GetUserByToken(username)?.id;

                using (var conn = _generalService.Connection)
                {
                    conn.Open();

                    using (IDbTransaction trans = conn.BeginTransaction(IsolationLevel.ReadCommitted))
                    {
                        try
                        {
                            // Update t_purchaseorderh
                            const string updateQuery = @"
                                UPDATE t_purchaseorderh 
                                SET tanggal = @tanggal, kd_supplier = @kd_supplier, id_top = @id_top, 
                                    eta = @eta, kurs_idr = @kurs_idr, status = @status, 
                                    cabang = @cabang, mata_uang = @mata_uang, keterangan = @keterangan,@vat, updatedby = @updatedby
                                WHERE id = @id;
                            ";
                            await conn.ExecuteAsync(updateQuery, new
                            {
                                data.kd_po, data.tanggal, data.kd_supplier, data.id_top,
                                data.eta, data.kurs_idr, data.status,
                                data.cabang, data.mata_uang, data.keterangan,data.vat,updatedby=userId,
                                id
                            }, trans);

                            // Delete existing t_purchaseorderd
                            const string deleteQuery = "DELETE FROM t_purchaseorderd WHERE kd_po = @kd_po";
                            await conn.ExecuteAsync(deleteQuery, new { id }, trans);

                            // Re-insert updated details
                            const string insertDetailQuery = @"
                                INSERT INTO t_purchaseorderd 
                                (kd_po, kd_pr, kd_barang, nama_barang, qty_po,qty_pr,qty_gr,qty_outstanding, harga, satuan, total, status,vat,updatedby)
                                VALUES 
                                (@kd_po, @kd_pr, @kd_barang, @nama_barang, @qty_po,@qty_pr,@qty_gr,@qty_outstanding,@harga, @satuan, @total, @status,@vat,@updatedby);
                            ";

                            foreach (var item in data.Details)
                            {
                                await conn.ExecuteAsync(insertDetailQuery, new
                                {
                                    kd_po = item.kd_po,
                                    kd_pr = item.kd_pr,
                                    kd_barang=item.kd_barang,
                                    nama_barang=item.nama_barang,
                                    qty_po=item.qty_po,
                                    qty_pr=item.qty_pr,
                                    qty_gr=item.qty_gr,
                                    qty_outstanding=item.qty_outstanding,
                                    harga=item.harga,
                                    satuan=item.satuan,
                                    total=item.total, status=item.status,vat=item.vat,updatedby=userId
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
                throw new Exception("Gagal memperbarui data PurchaseOrder: " + ex.Message);
            }
        }
        // Delete purchase order
public async Task<int> DeleteOrderAsync(int id)
{
    // Query untuk menghapus data detail (t_purchaseorderd)
    const string deleteDetailsQuery = "DELETE FROM t_purchaseorderd WHERE id = @Id";
    
    // Query untuk menghapus data header (t_purchaseorderh)
    const string deleteHeaderQuery = "DELETE FROM t_purchaseorderh WHERE id = @Id";
    
    try
    {
        using (var conn = _generalService.Connection)
        {
            conn.Open(); // Buka koneksi database

            // Menggunakan transaksi untuk menjaga konsistensi data
            using (var transaction = conn.BeginTransaction())
            {
                try
                {
                    // Hapus data detail terlebih dahulu
                    await conn.ExecuteAsync(deleteDetailsQuery, new { Id = id }, transaction);

                    // Hapus data header
                    int affectedRows = await conn.ExecuteAsync(deleteHeaderQuery, new { Id = id }, transaction);

                    // Commit transaksi jika semua proses berhasil
                    transaction.Commit();

                    // Jika tidak ada baris yang terpengaruh, berarti ID tidak ditemukan
                    if (affectedRows <= 0)
                    {
                        throw new Exception($"Purchase Order dengan ID {id} tidak ditemukan.");
                    }

                    return id; // Mengembalikan ID yang berhasil dihapus
                }
                catch (Exception ex)
                {
                    // Rollback transaksi jika terjadi kesalahan
                    transaction.Rollback();
                    throw new Exception($"Gagal menghapus Purchase Order dengan ID {id}: {ex.Message}", ex);
                }
            }
        }
    }
    catch (Exception ex)
    {
        // Tangani kesalahan koneksi atau eksekusi
        throw new Exception($"Terjadi kesalahan saat menghapus Purchase Order: {ex.Message}", ex);
    }
}

        public async Task<int> SaveDraftAsync(int id)
        {
            const string submitQuery = @"
                UPDATE t_purchaseorderh
                SET status = 'Open', updatedby = @updatedBy, updatedate = CURRENT_TIMESTAMP
                WHERE id = @id AND status = 'Draft';
            ";

            try
            {
                using (var conn = _generalService.Connection)
                {
                    conn.Open();
                    int affectedRows = await conn.ExecuteAsync(submitQuery, new { id });
                    return affectedRows > 0 ? id : 0;
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error submitting Purchase Order with ID {id}: {ex.Message}");
            }
        }
        public async Task<int> SubmitOrderAsync(int id)
        {
            const string submitQuery = @"
                UPDATE t_purchaseorderh
                SET status = 'Proses', updatedby = @updatedBy, updatedate = CURRENT_TIMESTAMP
                WHERE id = @id AND status = 'Open';
            ";

            try
            {
                using (var conn = _generalService.Connection)
                {
                    conn.Open();
                    int affectedRows = await conn.ExecuteAsync(submitQuery, new { id });
                    return affectedRows > 0 ? id : 0;
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error submitting Purchase Order with ID {id}: {ex.Message}");
            }
        }

        public async Task<int> ApproveOrderAsync(int id)
        {
            const string getStatusQuery = @"
                SELECT status 
                FROM t_purchaseorderh 
                WHERE id = @id;
            ";

            const string ApproveQuery = @"
                UPDATE t_purchaseorderh
                SET status = 'Approve', updatedby = @updatedBy, updatedate = CURRENT_TIMESTAMP
                WHERE id = @id;
            ";

            try
            {
                using (var conn = _generalService.Connection)
                {
                    conn.Open();

                    // Ambil status saat ini
                    string currentStatus = await conn.QueryFirstOrDefaultAsync<string>(getStatusQuery, new { id });

                    // Validasi status
                    if (string.IsNullOrEmpty(currentStatus))
                    {
                        throw new Exception($"Purchase Order dengan ID {id} tidak ditemukan.");
                    }

                    if (currentStatus == "Reject" || currentStatus == "Cancel")
                    {
                        throw new Exception("Tidak dapat meng-approve Purchase Order yang sudah ditolak atau dibatalkan.");
                    }

                    if (currentStatus != "Proses")
                    {
                        throw new Exception("Purchase Order harus dalam status 'Proses' untuk dapat di-approve.");
                    }

                    // Jika validasi lolos, lakukan approve
                    int affectedRows = await conn.ExecuteAsync(ApproveQuery, new { id });
                    return affectedRows > 0 ? id : 0;
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error meng-approve Purchase Order dengan ID {id}: {ex.Message}");
            }
        }

public async Task<int> RejectOrderAsync(int id, string keterangan, string username)
{
    try
    {
        var userId = _generalService.GetUserByToken(username)?.id;
        using (var conn = _generalService.Connection)
        {
            conn.Open();

            // Query untuk mendapatkan status saat ini
            const string getStatusQuery = @"
                SELECT status 
                FROM t_purchaseorderh 
                WHERE id = @id;
            ";

            // Ambil status saat ini
            string currentStatus = await conn.QueryFirstOrDefaultAsync<string>(
                getStatusQuery,
                new { id }
            );

            // Validasi status
            if (string.IsNullOrEmpty(currentStatus))
            {
                throw new Exception($"Purchase Order dengan ID {id} tidak ditemukan.");
            }

            if (currentStatus == "Approve" || currentStatus == "Cancel")
            {
                throw new Exception("Tidak dapat meng-Reject Purchase Order yang sudah disetujui atau dibatalkan.");
            }

            if (currentStatus != "Proses")
            {
                throw new Exception("Purchase Order harus dalam status 'Proses' untuk dapat di-Reject.");
            }

            // Query untuk meng-update status menjadi Reject
            const string rejectQuery = @"
                UPDATE t_purchaseorderh
                SET 
                    status = 'Reject', 
                    keterangan_reject = @keterangan, 
                    rejectedby = @rejectedby, 
                    rejectdate = CURRENT_TIMESTAMP
                WHERE id = @id;
            ";

            int affectedRows = await conn.ExecuteAsync(
                rejectQuery,
                new
                {
                    id,
                    keterangan,
                    rejectedby=userId
                }
            );

            if (affectedRows <= 0)
            {
                throw new Exception("Gagal mengupdate status Purchase Order menjadi 'Reject'.");
            }

            return id;
        }
    }
    catch (Exception ex)
    {
        throw new Exception($"Gagal meng-Reject Purchase Order: {ex.Message}");
    }
}

        public async Task<int> CancelOrderAsync(int id)
        {
            // Query untuk mendapatkan status Purchase Order saat ini
            const string getStatusQuery = @"
                SELECT status 
                FROM t_purchaseorderh 
                WHERE id = @id;
            ";

            // Query untuk mendapatkan status GRS yang terkait dengan PO
            const string checkGRSStatusQuery = @"
                SELECT status
                FROM t_good_receivedh
                WHERE kd_po = (SELECT kd_po FROM t_purchaseorderh WHERE id = @id)
                AND status = 'Selesai';
            ";

            // Query untuk mengupdate status Purchase Order menjadi 'Cancel'
            const string cancelQuery = @"
                UPDATE t_purchaseorderh
                SET status = 'Cancel', updatedby = @updatedBy, updatedate = CURRENT_TIMESTAMP
                WHERE id = @id;
            ";

            try
            {
                using (var conn = _generalService.Connection)
                {
                    conn.Open();

                    // Ambil status PO saat ini
                    string currentStatus = await conn.QueryFirstOrDefaultAsync<string>(getStatusQuery, new { id });

                    // Validasi status PO
                    if (string.IsNullOrEmpty(currentStatus))
                    {
                        throw new Exception($"Purchase Order dengan ID {id} tidak ditemukan.");
                    }

                    // Jika PO statusnya sudah 'Reject' atau 'Approve', tidak bisa dibatalkan
                    if (currentStatus == "Reject" || currentStatus == "Approve")
                    {
                        throw new Exception("Tidak dapat membatalkan Purchase Order yang sudah ditolak atau disetujui.");
                    }

                    // Cek apakah PO dalam status 'Proses'
                    if (currentStatus != "Proses")
                    {
                        throw new Exception("Purchase Order harus dalam status 'Proses' untuk dapat dibatalkan.");
                    }

                    // Cek apakah ada GRS yang sudah selesai (status 'Selesai')
                    var grsStatus = await conn.QueryFirstOrDefaultAsync<string>(checkGRSStatusQuery, new { id });

                    if (!string.IsNullOrEmpty(grsStatus) && grsStatus == "Selesai")
                    {
                        throw new Exception("GRS sudah selesai. Harus dilakukan unposting GRS terlebih dahulu sebelum membatalkan PO.");
                    }

                    // Jika semua validasi lolos, lanjutkan dengan pembatalan PO
                    int affectedRows = await conn.ExecuteAsync(cancelQuery, new { id });

                    return affectedRows > 0 ? id : 0;
                }
            }
            catch (Exception ex)
            {
                // Tangani error dan lemparkan ulang dengan pesan yang lebih jelas
                throw new Exception($"Error membatalkan Purchase Order dengan ID {id}: {ex.Message}");
            }
        }
    public async Task<PurchaseOrderDto> PrintByIdAsync(int id)
        {
            const string headerQuery = @"
                SELECT 
                    kd_po, 
                    tanggal, 
                    cabang, 
                    eta,
                    id_top,
                    keterangan
                FROM t_purchaseorderh 
                WHERE id = @Id";

            const string detailQuery = @"
                SELECT 
                    pod.kd_barang, 
                    pod.nama_barang, 
                    pod.qty_po, 
                    pod.satuan, 
                    pod.harga, 
                    pod.total,
                    pod.vat
                FROM t_purchaseorderd pod
                WHERE pod.kd_po = @kd_po";
                                try
                {
            // using (var conn = _generalService.Connection())
        using (var conn = _generalService.Connection)
            {
            conn.Open();
                    // Ambil header Purchase Order
                    var header = await conn.QueryFirstOrDefaultAsync<PurchaseOrderDto>(headerQuery, new { Id = id });

                    if (header == null)
                    {
                        throw new KeyNotFoundException($"Data Purchase Order dengan ID {id} tidak ditemukan.");
                    }

                    // Ambil detail Purchase Order
                    var details = await conn.QueryAsync<PurchaseOrderItemsDto>(detailQuery, new { kd_po = header.kd_po });
                    header.Details = details.ToList();

                    return header;
                }
                }
                catch (Exception ex)
                {
                    // Logging dapat ditambahkan di sini
                    throw new Exception($"Error saat mengambil Purchase Order: {ex.Message}", ex);
                }
                    }
public async Task<int> CompleteOrderIfReadyAsync(int id)
{
    // Query untuk mendapatkan status PO
    const string getStatusQuery = @"
        SELECT status 
        FROM t_purchaseorderh
        WHERE id = @id;
    ";

    // Query untuk mengecek apakah semua item PO sudah selesai
    const string checkItemsStatusQuery = @"
        SELECT COUNT(1)
        FROM t_purchaseorderd
        WHERE id = (SELECT id FROM t_purchaseorderh WHERE id = @id) AND status != 'Selesai';
    ";

    // Query untuk mengecek apakah status Good Received sudah selesai
    const string checkGRSStatusQuery = @"
        SELECT COUNT(1)
        FROM good_received
        WHERE id = (SELECT id FROM t_purchaseorderh WHERE id = @id) AND status != 'Selesai';
    ";

    // Query untuk memperbarui status PO menjadi 'Selesai'
    const string updatePOStatusQuery = @"
        UPDATE t_purchaseorderh
        SET status = 'Selesai', updatedby = @updatedBy, updatedate = CURRENT_TIMESTAMP
        WHERE id = @id AND status = 'Approve' AND NOT EXISTS (
            SELECT 1 FROM t_purchaseorderd WHERE id = (SELECT id FROM t_purchaseorderh WHERE id = @id) AND status != 'Selesai'
        );
    ";

    try
    {
        using (var conn = _generalService.Connection)
        {
            conn.Open();

            // Mengecek status PO
            var currentStatus = await conn.QueryFirstOrDefaultAsync<string>(getStatusQuery, new { id = id });

            // Validasi apakah status PO adalah 'Approve'
            if (string.IsNullOrEmpty(currentStatus))
            {
                throw new Exception($"Purchase Order dengan ID {id} tidak ditemukan.");
            }

            if (currentStatus != "Approve")
            {
                // Jika PO tidak dalam status 'Approve', tidak bisa diselesaikan
                return 0; // Atau bisa melempar exception tergantung logika Anda
            }

            // Mengecek apakah semua item di PO sudah selesai
            var itemsNotCompleted = await conn.QueryFirstOrDefaultAsync<int>(checkItemsStatusQuery, new { id = id });
            if (itemsNotCompleted > 0)
            {
                return 0; // Item PO belum selesai, tidak bisa diselesaikan
            }

            // Mengecek apakah status Good Received sudah selesai
            var grsNotCompleted = await conn.QueryFirstOrDefaultAsync<int>(checkGRSStatusQuery, new { id = id });
            if (grsNotCompleted > 0)
            {
                return 0; // Good Received belum selesai, tidak bisa diselesaikan
            }

            // Jika sudah semua selesai, perbarui status PO menjadi 'Selesai'
            int affectedRows = await conn.ExecuteAsync(updatePOStatusQuery, new { id = id});

            // Mengembalikan ID jika PO berhasil diselesaikan
            return affectedRows > 0 ? id : 0;
        }
    }
    catch (Exception ex)
    {
        // Menangani kesalahan dan memberikan pesan error yang lebih jelas
        throw new Exception($"Error saat menyelesaikan PO dengan ID {id}: {ex.Message}", ex);
    }
}


    }
}
