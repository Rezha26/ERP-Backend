using ERPMono.Model.Production;
using ERPMono.Services;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Dapper;
using System.Linq;
using ERPMono.Helpers;

namespace ERPMono.Repository
{
    public class ProductionPlanRepository
    {
        private readonly GeneralService _generalService;

        public ProductionPlanRepository()
        {
            _generalService = new GeneralService();
        }

        public async Task<PaginatedResult<ProductionPlan>> GetAllAsync(
    string searchTerm = "",
    DateTime? tanggal = null,
    string status = null,
    int? cabangId = null,
    int pageNumber = 1,
    int pageSize = 10)
{
    int skip = (pageNumber - 1) * pageSize;
    var tanggalUtc = tanggal?.ToUniversalTime();

    // Query untuk menghitung total jumlah data
    string countQuery = @"
        SELECT COUNT(DISTINCT pp.id)
        FROM production_plan pp
        WHERE (@SearchTerm = '' OR pp.no_production_plan ILIKE '%' || @SearchTerm || '%')
        AND (@Status IS NULL OR pp.status = @Status)
        AND (@CabangId IS NULL OR pp.cabang_id = @CabangId)
        AND (@Tanggal IS NULL OR pp.tanggal_pp::date = @Tanggal::date);
    ";

    // Query untuk mengambil data dengan pagination dan relasi ke production_plan_detail
    string query = @"
        SELECT pp.*, ppd.*
        FROM production_plan pp
        LEFT JOIN production_plan_details ppd ON pp.id = ppd.production_plan_id
        WHERE (@SearchTerm = '' OR pp.no_production_plan ILIKE '%' || @SearchTerm || '%')
        AND (@Status IS NULL OR pp.status = @Status)
        AND (@CabangId IS NULL OR pp.cabang_id = @CabangId)
        AND (@Tanggal IS NULL OR pp.tanggal_pp::date = @Tanggal::date)
        ORDER BY pp.id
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
                Status = status,
                CabangId = cabangId,
                Tanggal = tanggalUtc
            };
            int totalCount = await conn.ExecuteScalarAsync<int>(countQuery, countParams);

            var productionPlans = new Dictionary<int, ProductionPlan>();

            // Ambil data dengan pagination dan filter, termasuk relasi dengan ProductionPlanDetail
            var result = await conn.QueryAsync<ProductionPlan, ProductionPlanDetail, ProductionPlan>(
                query,
                (pp, ppd) =>
                {
                    if (!productionPlans.TryGetValue(pp.id, out var currentProductionPlan))
                    {
                        currentProductionPlan = pp;
                        currentProductionPlan.items = new List<ProductionPlanDetail>();
                        productionPlans.Add(currentProductionPlan.id, currentProductionPlan);
                    }

                    if (ppd != null)
                    {
                        currentProductionPlan.items.Add(ppd);
                    }

                    return currentProductionPlan;
                },
                new
                {
                    SearchTerm = searchTerm,
                    Status = status,
                    CabangId = cabangId,
                    Tanggal = tanggalUtc,
                    Skip = skip,
                    PageSize = pageSize
                },
                splitOn: "id"
            );

            // Mengembalikan hasil paginasi
            return new PaginatedResult<ProductionPlan>
            {
                Items = productionPlans.Values.ToList(),
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }
    }
    catch (Exception ex)
    {
        throw new Exception("Error retrieving production plans: " + ex.Message);
    }
}

        // public async Task<PaginatedResult<ProductionPlan>> GetAllAsync(
        //     string searchTerm = "",
        //     DateTime? tanggal = null,
        //     string status = null,
        //     int pageNumber = 1,
        //     int pageSize = 10)
        // {
        //     int skip = (pageNumber - 1) * pageSize;
        //     var tanggalUtc = tanggal?.ToUniversalTime();

        //     // Query untuk menghitung total jumlah data
        //     string countQuery = @"
        //         SELECT COUNT(DISTINCT pp.id)
        //         FROM production_plan pp
        //         WHERE (@SearchTerm = '' OR pp.no_production_plan ILIKE '%' || @SearchTerm || '%')
        //         AND (@Status IS NULL OR pp.status = @Status)
        //         AND (@Tanggal IS NULL OR pp.tanggal_pp::date = @Tanggal::date);
        //     ";

        //     // Query untuk mengambil data dengan pagination
        //     string query = @"
        //         SELECT pp.*
        //         FROM production_plan pp
        //         WHERE (@SearchTerm = '' OR pp.no_production_plan ILIKE '%' || @SearchTerm || '%')
        //         AND (@Status IS NULL OR pp.status = @Status)
        //         AND (@Tanggal IS NULL OR pp.tanggal_pp::date = @Tanggal::date)
        //         ORDER BY pp.id
        //         OFFSET @Skip ROWS FETCH NEXT @PageSize ROWS ONLY;
        //     ";

        //     try
        //     {
        //         using (var conn = _generalService.Connection)
        //         {
        //             conn.Open();

        //             var countParams = new
        //             {
        //                 SearchTerm = searchTerm,
        //                 Status = status,
        //                 Tanggal = tanggalUtc
        //             };
        //             int totalCount = await conn.ExecuteScalarAsync<int>(countQuery, countParams);

        //             var productionPlans = await conn.QueryAsync<ProductionPlan>(query, new
        //             {
        //                 SearchTerm = searchTerm,
        //                 Status = status,
        //                 Tanggal = tanggalUtc,
        //                 Skip = skip,
        //                 PageSize = pageSize
        //             });

        //             return new PaginatedResult<ProductionPlan>
        //             {
        //                 Items = productionPlans.ToList(),
        //                 TotalCount = totalCount,
        //                 PageNumber = pageNumber,
        //                 PageSize = pageSize
        //             };
        //         }
        //     }
        //     catch (Exception ex)
        //     {
        //         throw new Exception("Error retrieving production plans: " + ex.Message);
        //     }
        // }

        public async Task<ProductionPlan> GetByIdAsync(int id)
{
    try
    {
        using (var conn = _generalService.Connection)
        {
            const string query = @"
                SELECT pp.*, ppd.*
                FROM production_plan pp
                LEFT JOIN production_plan_details ppd ON pp.id = ppd.production_plan_id
                WHERE pp.id = @Id;
            ";
            conn.Open();

            var productionPlanDictionary = new Dictionary<int, ProductionPlan>();

            var result = await conn.QueryAsync<ProductionPlan, ProductionPlanDetail, ProductionPlan>(
                query,
                (pp, ppd) =>
                {
                    if (!productionPlanDictionary.TryGetValue(pp.id, out var currentProductionPlan))
                    {
                        currentProductionPlan = pp;
                        currentProductionPlan.items = new List<ProductionPlanDetail>();
                        productionPlanDictionary.Add(currentProductionPlan.id, currentProductionPlan);
                    }

                    if (ppd != null)
                    {
                        currentProductionPlan.items.Add(ppd);
                    }

                    return currentProductionPlan;
                },
                new { Id = id },
                splitOn: "id"
            );

            return productionPlanDictionary.Values.FirstOrDefault();
        }
    }
    catch (Exception ex)
    {
        throw new Exception($"Error retrieving production plan by id: {ex.Message}");
    }
}


        public async Task<int> CreateAsync(CreateProductionPlan data, int createdBy)
{
    const string insertQuery = @"
        INSERT INTO production_plan
        (no_production_plan, tanggal_pp, keterangan, status, cabang_id, created_at, updated_at)
        VALUES
        (@NoProductionPlan, @TanggalPp, @Keterangan, @Status, @CabangId, CURRENT_TIMESTAMP, CURRENT_TIMESTAMP)
        RETURNING id;
    ";

    const string updateQuery = @"
        UPDATE production_plan
        SET no_production_plan = @NoProductionPlan
        WHERE id = @Id;
    ";

    string kodeRequest = GenerateKodeRequest();

    try
    {
        using (var conn = _generalService.Connection)
        {
            conn.Open();

            var utcTanggal = data.tanggal_pp.ToUniversalTime();

            // Step 1: Insert and get the generated ID
            var productionPlanId = await conn.ExecuteScalarAsync<int>(insertQuery, new
            {
                NoProductionPlan = "", // Initially blank, will be updated
                TanggalPp = utcTanggal,
                Keterangan = data.keterangan,
                Status = data.status,
                CabangId = data.cabang_id,
            });

            // Step 2: Generate the complete no_production_plan with kodeRequest + productionPlanId
            string noProductionPlan = kodeRequest + productionPlanId; // Using productionPlanId directly

            // Step 3: Update the production plan with the generated no_production_plan
            await conn.ExecuteAsync(updateQuery, new
            {
                NoProductionPlan = noProductionPlan,
                Id = productionPlanId
            });

            return productionPlanId;
        }
    }
    catch (Exception ex)
    {
        throw new Exception("Failed to create production plan: " + ex.Message);
    }
}


        public async Task<int> UpdateAsync(int productionPlanId, CreateProductionPlan data)
        {
            const string updateQuery = @"
                UPDATE production_plan
                SET
                    no_production_plan = @NoProductionPlan,
                    tanggal_pp = @TanggalPp,
                    keterangan = @Keterangan,
                    status = @Status,
                    cabang_id = @CabangId,
                    updated_at = CURRENT_TIMESTAMP
                WHERE id = @Id;
            ";

            try
            {
                using (var conn = _generalService.Connection)
                {
                    conn.Open();

                    var utcTanggal = data.tanggal_pp.ToUniversalTime();

                    return await conn.ExecuteAsync(updateQuery, new
                    {
                        Id = productionPlanId,
                        NoProductionPlan = data.no_production_plan,
                        TanggalPp = utcTanggal,
                        Keterangan = data.keterangan,
                        Status = data.status,
                        CabangId = data.cabang_id,
                    });
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to update production plan with ID {productionPlanId}: " + ex.Message);
            }
        }

        public async Task<int> DeleteAsync(int id)
{
    const string deleteDetailsQuery = "DELETE FROM production_plan_details WHERE production_plan_id = @Id;";
    const string deletePlanQuery = "DELETE FROM production_plan WHERE id = @Id;";

    try
    {
        using (var conn = _generalService.Connection)
        {
            conn.Open();

            using (var transaction = conn.BeginTransaction())
            {
                try
                {
                    // Hapus data dari production_plan_details terlebih dahulu
                    await conn.ExecuteAsync(deleteDetailsQuery, new { Id = id }, transaction);

                    // Kemudian hapus data dari production_plan
                    int rowsAffected = await conn.ExecuteAsync(deletePlanQuery, new { Id = id }, transaction);

                    // Commit transaksi
                    transaction.Commit();

                    return rowsAffected;
                }
                catch (Exception)
                {
                    // Rollback transaksi jika terjadi error
                    transaction.Rollback();
                    throw;
                }
            }
        }
    }
    catch (Exception ex)
    {
        throw new Exception($"Failed to delete production plan with id {id}: {ex.Message}");
    }
}


        private string GenerateKodeRequest()
        {
            return "PP" + DateTime.Now.ToString("yyMMdd");
        }
    }
}
