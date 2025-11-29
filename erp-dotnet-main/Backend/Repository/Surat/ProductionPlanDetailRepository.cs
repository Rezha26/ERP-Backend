using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using Dapper;
using ERPMono.Model.Production;
using ERPMono.Services;
using System.Linq;

namespace ERPMono.Repository
{
    public class ProductionPlanDetailRepository
    {
        private readonly GeneralService _general = new GeneralService();

        // Method to create a new Production Plan Detail
        public async Task<int> CreateAsync(int planId, CreateProductionPlanDetailItem data)
        {
            try
            {
                using (IDbConnection conn = _general.Connection)
                {
                    conn.Open();

                    string insertQuery = @"
                        INSERT INTO production_plan_details
                        (production_plan_id, item_id, qty, satuan, start_date, keterangan)
                        VALUES (@ProductionPlanId, @ItemId, @Qty, @Satuan, @StartDate, @Keterangan)
                        RETURNING id";

                    int newId = await conn.ExecuteScalarAsync<int>(insertQuery, new
                    {
                        ProductionPlanId = planId,
                        ItemId = data.item_id,
                        Qty = data.qty,
                        Satuan = data.satuan,
                        StartDate = data.start_date,
                        Keterangan = data.keterangan
                    });

                    return newId;
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Failed to create production plan detail: " + ex.Message);
            }
        }

        // Method to retrieve Production Plan Details by production_plan_id
        public async Task<IEnumerable<ProductionPlanDetail>> GetByProductionPlanIdAsync(int productionPlanId)
        {
            const string query = @"
                SELECT *
                FROM production_plan_details
                WHERE production_plan_id = @ProductionPlanId";

            try
            {
                using (var conn = _general.Connection)
                {
                    conn.Open();

                    var list = await conn.QueryAsync<ProductionPlanDetail>(query, new { ProductionPlanId = productionPlanId });
                    return list;
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error retrieving production plan details: " + ex.Message);
            }
        }

        // Method to update a Production Plan Detail
        public async Task<bool> UpdateAsync(int id, CreateProductionPlanDetailItem data)
        {
            try
            {
                using (IDbConnection conn = _general.Connection)
                {
                    conn.Open();

                    string updateQuery = @"
                        UPDATE production_plan_details
                        SET
                            production_plan_id = @ProductionPlanId,
                            item_id = @ItemId,
                            qty = @Qty,
                            satuan = @Satuan,
                            start_date = @StartDate,
                            keterangan = @Keterangan,
                            updated_at = CURRENT_TIMESTAMP
                        WHERE id = @Id";

                    int affectedRows = await conn.ExecuteAsync(updateQuery, new
                    {
                        Id = id,
                        ProductionPlanId = data.production_plan_id,
                        ItemId = data.item_id,
                        Qty = data.qty,
                        Satuan = data.satuan,
                        StartDate = data.start_date,
                        Keterangan = data.keterangan
                    });

                    return affectedRows > 0;
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Failed to update production plan detail: " + ex.Message);
            }
        }

        // Method to delete a Production Plan Detail by ID
        public async Task<bool> DeleteAsync(int id)
        {
            try
            {
                using (IDbConnection conn = _general.Connection)
                {
                    conn.Open();



                    string deleteQuery = @"
                        DELETE FROM production_plan_details
                        WHERE id = @Id";


                    int affectedRows = await conn.ExecuteAsync(deleteQuery, new { Id = id });
                    return affectedRows > 0;
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Failed to delete production plan detail: " + ex.Message);
            }
        }

        // Method to delete multiple Production Plan Details by a list of IDs
        public async Task DeleteItemsAsync(IEnumerable<int> itemIds)
        {
            const string deleteQuery = @"
                DELETE FROM production_plan_details
                WHERE id = ANY(@ItemIds)";

            try
            {
                using (var conn = _general.Connection)
                {
                    conn.Open();

                    await conn.ExecuteAsync(deleteQuery, new { ItemIds = itemIds.ToArray() });
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Failed to delete production plan details: " + ex.Message);
            }
        }
    }
}
