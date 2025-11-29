using ERPMono.Model.Master;
using ERPMono.Services;
using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using Dapper;

namespace ERPMono.Repository.Master
{
    public class BranchRepository
    {
        private readonly GeneralService _generalService;

        public BranchRepository(GeneralService generalService)
        {
            _generalService = generalService;
        }

        public async Task<IEnumerable<Branch>> GetAllAsync()
        {
            try
            {
                using (IDbConnection conn = _generalService.Connection)
                {
                    string query = "SELECT * FROM ms_branch";
                    return await conn.QueryAsync<Branch>(query);
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to retrieve branches: {ex.Message}");
            }
        }

        public async Task<Branch> GetByIdAsync(int id)
        {
            try
            {
                using (IDbConnection conn = _generalService.Connection)
                {
                    string query = "SELECT * FROM ms_branch WHERE id = @id";
                    return await conn.QueryFirstOrDefaultAsync<Branch>(query, new { id });
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to retrieve branch by ID: {ex.Message}");
            }
        }

public async Task<int> CreateAsync(CreateBranchDto cabangDto)
{
    try
    {
        using (IDbConnection conn = _generalService.Connection)
        {
            conn.Open(); // Pastikan koneksi dibuka sebelum transaksi

            using (IDbTransaction trans = conn.BeginTransaction(IsolationLevel.ReadCommitted))
            {
                try
                {
                    string query = @"
                        INSERT INTO ms_branch (cabang, nama, alamat)
                        VALUES (@cabang, @nama, @alamat)
                        RETURNING id;";

                    int newId = await conn.ExecuteScalarAsync<int>(query, new
                    {
                        cabangDto.cabang,
                        cabangDto.nama,
                        cabangDto.alamat
                    }, trans);

                    // Commit transaksi jika operasi berhasil
                    trans.Commit();
                    return newId;
                }
                catch
                {
                    // Rollback transaksi jika terjadi error
                    trans.Rollback();
                    throw;
                }
            }
        }
    }
    catch (Exception ex)
    {
        throw new Exception($"Failed to create branch: {ex.Message}");
    }
}

        public async Task<int> UpdateAsync(int id, UpdateBranchDto cabangDto)
        {
            try
            {
                using (IDbConnection conn = _generalService.Connection)
                {
                    conn.Open(); // Pastikan koneksi dibuka sebelum transaksi

                    using (IDbTransaction trans = conn.BeginTransaction(IsolationLevel.ReadCommitted))
                    {
                        try
                        {
                            // Update data branch
                            const string updateQuery = @"
                                UPDATE ms_branch
                                SET
                                    cabang = @cabang,
                                    nama = @nama,
                                    alamat = @alamat
                                WHERE id = @id";

                            int rowsAffected = await conn.ExecuteAsync(updateQuery, new
                            {
                                cabangDto.cabang,
                                cabangDto.nama,
                                cabangDto.alamat,
                                id
                            }, trans);

                            if (rowsAffected > 0)
                            {
                                // Commit transaksi jika operasi berhasil
                                trans.Commit();
                                return id;
                            }
                            else
                            {
                                // Rollback transaksi jika tidak ada baris yang diperbarui
                                trans.Rollback();
                                throw new Exception("No rows updated. Rolling back transaction.");
                            }
                        }
                        catch
                        {
                            // Rollback transaksi jika terjadi error
                            trans.Rollback();
                            throw;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to update branch: {ex.Message}");
            }
        }


        public async Task<int> DeleteAsync(int id)
        {
            try
            {
                using (IDbConnection conn = _generalService.Connection)
                {
                    string query = "DELETE FROM ms_branch WHERE id = @id";
                    int rowsAffected = await conn.ExecuteAsync(query, new { id });

                    return rowsAffected > 0 ? id : 0;
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to delete branch: {ex.Message}");
            }
        }
    }
}
