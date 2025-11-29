using ERPMono.Services;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Data;
using Dapper;
using ERPMono.Model.Master;

namespace ERPMono.Repository.Master
{
    public class CategoryRepository
    {
        GeneralService general = new GeneralService();

        public IEnumerable<MasterCategory> GetAll()
        {
            try
            {
                using (IDbConnection conn = general.Connection)
                {
                    string query = @"SELECT * FROM ms_category";

                    conn.Open();
                    var list = conn.Query<MasterCategory>(query);

                    return list;
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public async Task<MasterCategory> GetByIdAsync(int id)
        {
            try
            {
                using (IDbConnection conn = general.Connection)
                {
                    string query = "SELECT * FROM ms_category WHERE id = @id";
                    conn.Open();
                    var finance = await conn.QueryFirstOrDefaultAsync<MasterCategory>(query, new { id = id });

                    return finance;
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error retrieving Category by id: {ex.Message}");
            }
        }

        public async Task<int> CreateAsync(CreateMasterCategoryDTO data)
        {
            try
            {
                using (IDbConnection conn = general.Connection)
                {
                    conn.Open();

                    // Memulai transaksi
                    using (IDbTransaction transaction = conn.BeginTransaction(IsolationLevel.ReadCommitted))
                    {
                        try
                        {
                            string insertQuery = @"
                                    INSERT INTO ms_category (kategori)
                                    VALUES (@kategori)
                                    ";

                            int newId = await conn.ExecuteAsync(insertQuery, new
                            {
                                kategori = data.kategori
                            }, transaction: transaction); // Pastikan transaksi dilewatkan di sini

                            // Commit transaksi jika semua berhasil
                            transaction.Commit();
                            conn.Close();
                            return 1;
                        }
                        catch
                        {
                            // Rollback transaksi jika terjadi error
                            transaction.Rollback();
                            if (conn.State == ConnectionState.Open) conn.Close();
                            throw; // Lanjutkan melempar error agar bisa ditangani di level atas
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                throw new Exception("Failed to save data: " + ex.Message);
            }
        }

        public async Task<int> UpdateAsync(int id, CreateMasterCategoryDTO data)
        {
            try
            {
                using (IDbConnection conn = general.Connection)
                {
                    conn.Open();
                    using (IDbTransaction transaction = conn.BeginTransaction(IsolationLevel.ReadCommitted))
                    {
                        try
                        {

                            string updateQuery = @"
                        UPDATE ms_category
                        SET
                            kategori = @kategori
                        WHERE id = @id";

                            int affectedRows = await conn.ExecuteAsync(updateQuery, new
                            {
                                id = id,
                                kategori = data.kategori
                            }, transaction);

                            transaction.Commit();
                            conn.Close();
                            return 1;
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
                throw new Exception("Failed to update data: " + ex.Message);
            }
        }

        public async Task<int> DeleteAsync(int id)
        {
            try
            {
                using (IDbConnection conn = general.Connection)
                {
                    conn.Open();

                    string deleteQuery = "DELETE FROM ms_category WHERE id = @id";
                    int affectedRows = await conn.ExecuteAsync(deleteQuery, new { id = id });

                    return affectedRows > 0 ? id : 0;
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Failed to delete data: " + ex.Message);
            }
        }
    }
}