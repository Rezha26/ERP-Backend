using ERPMono.Model;
using ERPMono.Services;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Dapper;
using System.Linq;

namespace ERPMono.Repository
{
    public class PurchaseRequestItemRepository
    {
        private readonly GeneralService _generalService;

        public PurchaseRequestItemRepository()
        {
            _generalService = new GeneralService();
        }

        // Mengambil semua data detail_items
        public async Task<IEnumerable<PurchaseRequestItem>> GetAllAsync()
        {
            const string query = "SELECT * FROM detail_items";

            try
            {
                using (var conn = _generalService.Connection)
                {
                    conn.Open(); // Menggunakan Open() yang sinkron
                    var list = await conn.QueryAsync<PurchaseRequestItem>(query);
                    return list;
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error retrieving purchase request items: " + ex.Message);
            }
        }
        public async Task<IEnumerable<PurchaseRequestItem>> GetByPurchaseRequestIdAsync(int purchaseRequestId)
{
    const string query = @"
        SELECT id, purchase_request_id, item_id, qty_pr, qty_po, qty_gr, qty_outstanding, satuan, tanggal_target, status, keterangan_revisi, created_at, updated_at
        FROM detail_items
        WHERE purchase_request_id = @PurchaseRequestId
    ";

    try
    {
        using (var conn = _generalService.Connection)
        {
            conn.Open(); // Menggunakan Open() yang sinkron

            // Mengambil data berdasarkan parameter purchaseRequestId
            var list = await conn.QueryAsync<PurchaseRequestItem>(query, new { PurchaseRequestId = purchaseRequestId });
            return list;
        }
    }
    catch (Exception ex)
    {
        // Log or handle the exception as needed
        throw new Exception("Error retrieving purchase request items: " + ex.Message);
    }
}


        // Mengambil data detail_items berdasarkan ID
        public async Task<PurchaseRequestItem> GetByIdAsync(int id)
        {
            const string query = "SELECT * FROM detail_items WHERE id = @Id";

            try
            {
                using (var conn = _generalService.Connection)
                {
                    conn.Open(); // Menggunakan Open() yang sinkron
                    return await conn.QueryFirstOrDefaultAsync<PurchaseRequestItem>(query, new { Id = id });
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error retrieving purchase request item by id: {ex.Message}");
            }
        }

        // Membuat data purchase_request_item baru
        public async Task<int> CreateAsync(int newId, PurchaseRequestItemCreate data)
        {
            const string insertQuery = @"
                INSERT INTO detail_items
                (purchase_request_id, item_id, qty_pr, qty_po, qty_gr, qty_outstanding, satuan, tanggal_target, status, keterangan_revisi, created_at, updated_at)
                VALUES
                (@PurchaseRequestId, @ItemId, @Qty, @QtyPo, @QtyGr, @QtyOutstanding, @Satuan, @TanggalTarget, @Status, @KeteranganRevisi, CURRENT_TIMESTAMP, CURRENT_TIMESTAMP)
                RETURNING id
            ";

            try
            {
                using (var conn = _generalService.Connection)
                {
                    conn.Open(); // Menggunakan Open() yang sinkron

                    // Insert ke database
                    return await conn.ExecuteScalarAsync<int>(insertQuery, new
                    {
                        PurchaseRequestId = newId,
                        ItemId = data.item_id,
                        Qty = data.qty_pr,
                        QtyPo = data.qty_po,
                        QtyGr = data.qty_gr,
                        QtyOutstanding = data.qty_outstanding,
                        Satuan = data.satuan,
                        TanggalTarget = data.tanggal_target,
                        Status = data.status,
                        KeteranganRevisi = data.keterangan_revisi
                    });
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Failed to create purchase request item: " + ex.Message);
            }
        }



        // Mengupdate data purchase_request_item
        public async Task UpdatePurchaseRequestItemsOptimizedBatchAsync(int purchaseRequestId, List<PurchaseRequestItem> items)
        {
            using (var conn = _generalService.Connection)
            {
                using (var transaction = conn.BeginTransaction())
                {
                    try
                    {
                        // Ambil semua item yang sudah ada berdasarkan purchase_request_id
                        string existingItemsQuery = "SELECT id FROM detail_items WHERE purchase_request_id = @PurchaseRequestId";
                        var existingItems = (await conn.QueryAsync<int>(existingItemsQuery, new { PurchaseRequestId = purchaseRequestId }, transaction)).AsList();
                        var existingItemIds = existingItems.ToHashSet();

                        var newItems = new List<dynamic>();
                        var updateItems = new List<dynamic>();

                        foreach (var item in items)
                        {
                            if (item.id == 0)
                            {
                                // Tambahkan item baru
                                newItems.Add(new
                                {
                                    item.purchase_request_id,
                                    item.item_id,
                                    item.qty_pr,
                                    item.qty_po,
                                    item.qty_gr,
                                    item.qty_outstanding,
                                    item.satuan,
                                    item.tanggal_target,
                                    item.status,
                                    item.keterangan_revisi,
                                    created_at = DateTime.UtcNow,
                                    updated_at = DateTime.UtcNow
                                });
                            }
                            else
                            {
                                // Update item yang sudah ada
                                updateItems.Add(new
                                {
                                    item.id,
                                    item.item_id,
                                    item.qty_pr,
                                    item.qty_po,
                                    item.qty_gr,
                                    item.qty_outstanding,
                                    item.satuan,
                                    item.tanggal_target,
                                    item.status,
                                    item.keterangan_revisi,
                                    updated_at = DateTime.UtcNow
                                });
                                existingItemIds.Remove(item.id); // Hapus dari existing item yang sudah diupdate
                            }
                        }

                        // Batch INSERT untuk item baru
                        if (newItems.Any())
                        {
                            string insertQuery = @"
                                INSERT INTO detail_items
                                (purchase_request_id, item_id, qty_pr, qty_po, qty_gr, qty_outstanding, satuan, tanggal_target, status, keterangan_revisi, created_at, updated_at)
                                VALUES
                                (@purchase_request_id, @item_id, @qty, @qty_po, @qty_gr, @qty_outstanding, @satuan, @tanggal_target, @status, @keterangan_revisi, @created_at, @updated_at)
                            ";
                            await conn.ExecuteAsync(insertQuery, newItems, transaction);
                        }

                        // Batch UPDATE untuk item yang diupdate
                        if (updateItems.Any())
                        {
                            string updateQuery = @"
                                UPDATE detail_items SET
                                    item_id = @item_id,
                                    qty_pr = @qty,
                                    qty_po = @qty_po,
                                    qty_gr = @qty_gr,
                                    qty_outstanding = @qty_outstanding,
                                    satuan = @satuan,
                                    tanggal_target = @tanggal_target,
                                    status = @status,
                                    keterangan_revisi = @keterangan_revisi,
                                    updated_at = @updated_at
                                WHERE id = @id
                            ";
                            await conn.ExecuteAsync(updateQuery, updateItems, transaction);
                        }

                        // Hapus item yang tidak ada di data frontend
                        if (existingItemIds.Any())
                        {
                            string deleteQuery = "DELETE FROM detail_items WHERE id = ANY(@ItemIds)";
                            await conn.ExecuteAsync(deleteQuery, new { ItemIds = existingItemIds.ToArray() }, transaction);
                        }

                        // Commit transaction
                        transaction.Commit();
                    }
                    catch
                    {
                        // Rollback jika ada error
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }


        public async Task<int> UpdateAsync(int id, PurchaseRequestItemCreate data)
        {
            const string updateQuery = @"
                UPDATE detail_items
                SET
                    item_id = @item_id,
                    qty_pr = @qty,
                    qty_po = @qty_po,
                    qty_gr = @qty_gr,
                    qty_outstanding = @qty_outstanding,
                    satuan = @satuan,
                    tanggal_target = @tanggal_target,
                    status = @status,
                    keterangan_revisi = @keterangan_revisi,
                    updated_at = CURRENT_TIMESTAMP
                WHERE id = @id";

            try
            {
                using (var conn = _generalService.Connection)
                {
                    conn.Open(); // Menggunakan Open() yang sinkron

                    // Update ke database
                    return await conn.ExecuteAsync(updateQuery, new
                    {
                        id = id,
                        item_id = data.item_id,
                        qty = data.qty_pr,
                        qty_po = data.qty_po,
                        qty_gr = data.qty_gr,
                        qty_outstanding = data.qty_outstanding,
                        satuan = data.satuan,
                        tanggal_target = data.tanggal_target,
                        status = data.status,
                        keterangan_revisi = data.keterangan_revisi
                        // `updated_at` diatur oleh `CURRENT_TIMESTAMP` di query
                    });
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Failed to update purchase request item: " + ex.Message);
            }
        }

        public async Task DeleteItemsAsync(IEnumerable<int> itemIds)
        {
            const string deleteQuery = @"
                DELETE FROM detail_items
                WHERE id = ANY(@ItemIds)";

            try
            {
                using (var conn = _generalService.Connection)
                {
                    conn.Open(); // Menggunakan Open() yang sinkron

                    // Hapus item dari database
                    await conn.ExecuteAsync(deleteQuery, new { ItemIds = itemIds.ToArray() });
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Failed to delete purchase request items: " + ex.Message);
            }
        }



        // Menghapus data purchase_request_item
        public async Task<int> DeleteAsync(int id)
        {
            const string deleteQuery = "DELETE FROM detail_items WHERE id = @Id";

            try
            {
                using (var conn = _generalService.Connection)
                {
                    conn.Open(); // Menggunakan Open() yang sinkron
                    int affectedRows = await conn.ExecuteAsync(deleteQuery, new { Id = id });

                    return affectedRows > 0 ? id : 0;
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to delete purchase request item with id {id}: " + ex.Message);
            }
        }
    }
}
