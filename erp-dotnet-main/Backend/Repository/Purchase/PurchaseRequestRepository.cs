using ERPMono.Model;
using ERPMono.Services;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Dapper;
using System.Linq;
using ERPMono.Helpers;



namespace ERPMono.Repository
{
    public class PurchaseRequestRepository
    {
        private readonly GeneralService _generalService;

        public PurchaseRequestRepository()
        {
            _generalService = new GeneralService();
        }

        public async Task<PaginatedResult<PurchaseRequest>> GetAllAsync(
    string searchTerm = "",
    int? cabangId = null, // Tambahkan filter cabang_id
    string status = null,  // Tambahkan filter status
    DateTime? tanggal = null, // Tambahkan filter tanggal
    int pageNumber = 1,
    int pageSize = 10)
{
    // Hitung berapa banyak item yang dilewati
    int skip = (pageNumber - 1) * pageSize;

    // Query untuk menghitung total jumlah data
    string countQuery = @"
        SELECT COUNT(DISTINCT pr.id)
        FROM purchase_request pr
        LEFT JOIN detail_items pri ON pr.id = pri.purchase_request_id
        WHERE (@SearchTerm = '' OR pr.kode_request ILIKE '%' || @SearchTerm || '%')
        AND (@CabangId IS NULL OR pr.cabang_id = @CabangId)
        AND (@Status IS NULL OR pr.status = @Status)
        AND (@Tanggal IS NULL OR pr.tanggal = @Tanggal);
    ";

    // Query untuk mengambil data dengan pagination
    string query = @"
        SELECT pr.*, pri.*
        FROM purchase_request pr
        LEFT JOIN detail_items pri ON pr.id = pri.purchase_request_id
        WHERE (@SearchTerm = '' OR pr.kode_request ILIKE '%' || @SearchTerm || '%')
        AND (@CabangId IS NULL OR pr.cabang_id = @CabangId)
        AND (@Status IS NULL OR pr.status = @Status)
        AND (@Tanggal IS NULL OR pr.tanggal = @Tanggal)
        ORDER BY pr.id
        OFFSET @Skip ROWS FETCH NEXT @PageSize ROWS ONLY;
    ";

    try
    {
        using (var conn = _generalService.Connection)
        {
            conn.Open();

            // Hitung total jumlah data
            var countParameters = new
            {
                SearchTerm = searchTerm,
                CabangId = cabangId,
                Status = status,
                Tanggal = tanggal
            };
            int totalCount = await conn.ExecuteScalarAsync<int>(countQuery, countParameters);

            var purchaseRequests = new Dictionary<int, PurchaseRequest>();

            // Ambil data dengan pagination dan filter
            var result = await conn.QueryAsync<PurchaseRequest, PurchaseRequestItem, PurchaseRequest>(
                query,
                (pr, pri) =>
                {
                    if (!purchaseRequests.TryGetValue(pr.id, out var currentPurchaseRequest))
                    {
                        currentPurchaseRequest = pr;
                        currentPurchaseRequest.items = new List<PurchaseRequestItem>();
                        purchaseRequests.Add(currentPurchaseRequest.id, currentPurchaseRequest);
                    }

                    if (pri != null)
                    {
                        currentPurchaseRequest.items.Add(pri);
                    }

                    return currentPurchaseRequest;
                },
                new
                {
                    SearchTerm = searchTerm,
                    CabangId = cabangId,
                    Status = status,
                    Tanggal = tanggal,
                    Skip = skip,
                    PageSize = pageSize
                },
                splitOn: "id"
            );

            // Mengembalikan hasil paginasi
            return new PaginatedResult<PurchaseRequest>
            {
                Items = purchaseRequests.Values,
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }
    }
    catch (Exception ex)
    {
        throw new Exception("Error retrieving purchase requests: " + ex.Message);
    }
}



        public async Task<PurchaseRequest> GetByIdAsync(int id)
        {


            // Console.WriteLine($"Retrieving PurchaseRequest with ID: {id}");

            try
            {
                using (var conn = _generalService.Connection)
                {
                    const string query = @"
                        SELECT pr.*, pri.*
                        FROM purchase_request pr
                        LEFT JOIN detail_items pri ON pr.id = pri.purchase_request_id
                        WHERE pr.id = @Id;
                    ";
                    conn.Open();

                    var purchaseRequestDictionary = new Dictionary<int, PurchaseRequest>();

                    var result = await conn.QueryAsync<PurchaseRequest, PurchaseRequestItem, PurchaseRequest>(
                        query,
                        (pr, pri) =>
                        {
                            // Debugging output
                            Console.WriteLine($"PurchaseRequest ID: {pr.id}, KodeRequest: {pr.kode_request}");
                            if (pri != null)
                            {
                                Console.WriteLine($"PurchaseRequestItem ID: {pri.id}, PurchaseRequestID: {pri.purchase_request_id}");
                            }

                            if (!purchaseRequestDictionary.TryGetValue(pr.id, out var purchaseRequest))
                            {
                                purchaseRequest = pr;
                                purchaseRequest.items = new List<PurchaseRequestItem>();
                                purchaseRequestDictionary.Add(purchaseRequest.id, purchaseRequest);
                            }

                            if (pri != null && pri.purchase_request_id == purchaseRequest.id)
                            {
                                purchaseRequest.items.Add(pri);
                            }

                            return purchaseRequest;
                        },
                        new { Id = id },
                        splitOn: "id" // Use `id` as split point
                    );

                    // Convert to list and get the first item or null if not found
                    return purchaseRequestDictionary.Values.FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error retrieving purchase request by id: {ex.Message}");
            }
        }


        // Membuat data purchase_request baru
        public async Task<int> CreateAsync(PurchaseRequestCreate data, int requestBy)
        {
            const string insertQuery = @"
                INSERT INTO purchase_request
                (kode_request, status, tanggal, request_by, cabang_id, keterangan, created_at, updated_at)
                VALUES
                (@KodeRequest, @Status, @Tanggal, @RequestBy, @CabangId, @Keterangan, CURRENT_TIMESTAMP, CURRENT_TIMESTAMP)
                RETURNING id";

            try
            {
                using (var conn = _generalService.Connection)
                {
                    conn.Open(); // Menggunakan Open() yang sinkron

                    // Generate kode_request sesuai dengan format yang diinginkan
                    string kodeRequest = GenerateKodeRequest();

                    // Konversi tanggal ke UTC
                    var utcTanggal = data.tanggal.ToUniversalTime();

                    // Insert ke database
                    return await conn.ExecuteScalarAsync<int>(insertQuery, new
                    {
                        KodeRequest = kodeRequest,
                        Status = data.status,
                        Tanggal = utcTanggal, // Pastikan ini adalah UTC
                        RequestBy = requestBy,
                        CabangId = data.cabang_id, // Pastikan CabangId ada dalam data
                        Keterangan = data.keterangan,
                    });
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Failed to create purchase request: " + ex.Message);
            }
        }
        public async Task<int> UpdateAsync(int id, PurchaseRequestCreate data)
        {
            const string updateQuery = @"
                UPDATE purchase_request
                SET
                    status = @status,
                    tanggal = @tanggal,
                    cabang_id = @cabang_id,
                    keterangan = @keterangan,
                    updated_at = CURRENT_TIMESTAMP
                WHERE id = @Id
            ";

            try
            {
                using (var conn = _generalService.Connection)
                {
                    conn.Open(); // Menggunakan Open() yang sinkron

                    // Konversi tanggal ke UTC
                    var utcTanggal = data.tanggal.ToUniversalTime();

                    // Update ke database
                    int affectedRows = await conn.ExecuteAsync(updateQuery, new
                    {
                        id = id,
                        status = data.status,
                        tanggal = utcTanggal, // Pastikan ini adalah UTC
                        cabang_id = data.cabang_id,
                        keterangan = data.keterangan,
                    });

                    return affectedRows > 0 ? id : 0; // Return id if updated successfully, else return 0
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to update purchase request with id {id}: {ex.Message}");
            }
        }


        // Menghapus data purchase_request
        public async Task<int> DeleteAsync(int id)
        {
            const string deleteItemsQuery = "DELETE FROM detail_items WHERE purchase_request_id = @Id";
            const string deleteRequestQuery = "DELETE FROM purchase_request WHERE id = @Id";

            try
            {
                using (var conn = _generalService.Connection)
                {
                    conn.Open(); // Menggunakan Open() yang sinkron

                    // Menggunakan transaksi untuk menjaga integritas data
                    using (var transaction = conn.BeginTransaction())
                    {
                        // Hapus items terlebih dahulu
                        await conn.ExecuteAsync(deleteItemsQuery, new { Id = id }, transaction);

                        // Hapus purchase_request
                        int affectedRows = await conn.ExecuteAsync(deleteRequestQuery, new { Id = id }, transaction);

                        // Commit transaksi jika semua berhasil
                        transaction.Commit();

                        return affectedRows > 0 ? id : 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to delete purchase request with id {id}: " + ex.Message);
            }
        }


        // Contoh metode untuk generate kode_request (sesuaikan dengan format yang diinginkan)
        private string GenerateKodeRequest()
        {
            return "PR" + DateTime.Now.ToString("yyyyMMddHHmmss"); // Contoh format: REQ-20240708123045
        }


        public async Task<IEnumerable<PurchaseRequest>> GetPurchaseRequestWithItemsHavingQtyGrAsync()
        {
            var sql = @"
                SELECT pr.*, pri.*
                FROM purchase_request pr
                JOIN detail_items pri ON pr.id = pri.purchase_request_id
                WHERE pri.qty_gr = 0
                ORDER BY pr.id;";

            var purchaseRequestDictionary = new Dictionary<int, PurchaseRequest>();

            using (var connection = _generalService.Connection)
            {
                var result = await connection.QueryAsync<PurchaseRequest, PurchaseRequestItem, PurchaseRequest>(
                    sql,
                    (pr, pri) =>
                    {
                        if (!purchaseRequestDictionary.TryGetValue(pr.id, out var purchaseRequest))
                        {
                            purchaseRequest = pr;
                            purchaseRequest.items = new List<PurchaseRequestItem>();
                            purchaseRequestDictionary.Add(purchaseRequest.id, purchaseRequest);
                        }

                        purchaseRequest.items.Add(pri);
                        return purchaseRequest;
                    },
                    splitOn: "id"
                );

                return purchaseRequestDictionary.Values.ToList();
            }
        }


        public async Task<IEnumerable<PurchaseRequest>> GetPurchaseRequestWithItemsHavingQtyPOAsync()
        {
            var sql = @"
                SELECT pr.*, pri.*
                FROM purchase_request pr
                JOIN detail_items pri ON pr.id = pri.purchase_request_id
                WHERE pri.qty_po = 0
                ORDER BY pr.id;";

            var purchaseRequestDictionary = new Dictionary<int, PurchaseRequest>();

            using (var connection = _generalService.Connection)
            {
                var result = await connection.QueryAsync<PurchaseRequest, PurchaseRequestItem, PurchaseRequest>(
                    sql,
                    (pr, pri) =>
                    {
                        if (!purchaseRequestDictionary.TryGetValue(pr.id, out var purchaseRequest))
                        {
                            purchaseRequest = pr;
                            purchaseRequest.items = new List<PurchaseRequestItem>();
                            purchaseRequestDictionary.Add(purchaseRequest.id, purchaseRequest);
                        }

                        purchaseRequest.items.Add(pri);
                        return purchaseRequest;
                    },
                    splitOn: "id"
                );

                return purchaseRequestDictionary.Values.ToList();
            }
        }




    }
}
