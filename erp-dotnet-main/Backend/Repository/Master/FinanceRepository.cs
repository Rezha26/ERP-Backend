using ERPMono.Services;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Data;
using Dapper;
using ERPMono.Model.Master;
using ERPMono.Helpers;
using System.Linq;

namespace ERPMono.Repository
{
    public class FinanceRepository
    {
        GeneralService general = new GeneralService();

        public async Task<MasterFinance> GetByKdKeuanganAsync(string kdKeuangan)
        {
            using (IDbConnection conn = general.Connection)
            {
                string query = "SELECT * FROM ms_finance WHERE kd_keuangan = @kd_keuangan";
                return await conn.QueryFirstOrDefaultAsync<MasterFinance>(query, new { kd_keuangan = kdKeuangan });
            }
        }

        public async Task<PaginatedResult<MasterFinance>> GetAllAsync(int pageNumber, int pageSize)
        {
            try
            {
                using (IDbConnection conn = general.Connection)
                {
                    pageNumber = pageNumber <= 0 ? 1 : pageNumber;
                    pageSize = pageSize <= 0 ? 10 : pageSize;
                    var offset = (pageNumber - 1) * pageSize;

                    // Query data dengan paginasi
                    string query = @"
                SELECT * 
                FROM ms_finance
                ORDER BY id
                LIMIT @PageSize OFFSET @Offset;";

                    // Query untuk menghitung total data
                    string countQuery = @"
                SELECT COUNT(*) 
                FROM ms_finance;";

                    // Membuka koneksi
                    conn.Open();

                    // Mengambil data dengan paginasi
                    var result = await conn.QueryAsync<MasterFinance>(query, new { PageSize = pageSize, Offset = offset });

                    // Menghitung total jumlah data
                    var totalCount = await conn.ExecuteScalarAsync<int>(countQuery);

                    // Mengembalikan hasil dalam bentuk paginated result
                    return new PaginatedResult<MasterFinance>
                    {
                        Items = result.ToList(),
                        TotalCount = totalCount,
                        PageNumber = pageNumber,
                        PageSize = pageSize
                    };
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error in GetAllAsync: {ex.Message}", ex);
            }
        }


        public async Task<MasterFinance> GetByIdAsync(int id)
        {
            try
            {
                using (IDbConnection conn = general.Connection)
                {
                    string query = "SELECT * FROM ms_finance WHERE id = @id";
                    conn.Open();
                    var finance = await conn.QueryFirstOrDefaultAsync<MasterFinance>(query, new { id = id });

                    return finance;
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error retrieving Finance by id: {ex.Message}");
            }
        }

        public async Task<int> CreateAsync(CreateMasterFinanceDTO data)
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

                            string insertQuery = @"
                                    INSERT INTO ms_finance (kd_keuangan, nama, jenis_transaksi, kategori, isLabaRugi)
                                    VALUES (@kd_keuangan, @nama, @jenis_transaksi, @kategori, @isLabaRugi)
                                    ";

                            int newId = await conn.ExecuteAsync(insertQuery, new
                            {
                                kd_keuangan = data.kd_keuangan,
                                nama = data.nama,
                                jenis_transaksi = data.jenis_transaksi,
                                kategori = data.kategori,
                                isLabaRugi = data.isLabaRugi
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
                throw new Exception("Failed to save data: " + ex.Message);
            }
        }

        public async Task<int> UpdateAsync(int id, CreateMasterFinanceDTO data)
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
                                    UPDATE ms_finance
                                    SET
                                        kd_keuangan = @kd_keuangan,
                                        nama = @nama,
                                        jenis_transaksi = @jenis_transaksi,
                                        kategori = @kategori,
                                        isLabaRugi = @isLabaRugi
                                    WHERE id = @id";

                            int affectedRows = await conn.ExecuteAsync(updateQuery, new
                            {
                                id = id,
                                kd_keuangan = data.kd_keuangan,
                                nama = data.nama,
                                jenis_transaksi = data.jenis_transaksi,
                                kategori = data.kategori,
                                isLabaRugi = data.isLabaRugi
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

                    string deleteQuery = "DELETE FROM ms_finance WHERE id = @id";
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
