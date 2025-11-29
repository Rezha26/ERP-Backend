using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using Dapper;
using ERPMono.Model.Master;
using ERPMono.Services;

namespace ERPMono.Repository.Master
{
    public class WorkRepository
    {
        private readonly GeneralService _generalService;

        public WorkRepository(GeneralService generalService)
        {
            _generalService = generalService;
        }

        public async Task<IEnumerable<Work>> GetAllAsync()
        {
            try
            {
                using (IDbConnection conn = _generalService.Connection)
                {
                    string query = "SELECT * FROM ms_work";
                    return await conn.QueryAsync<Work>(query);
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to retrieve works: {ex.Message}");
            }
        }

        public async Task<Work> GetByIdAsync(int id)
        {
            try
            {
                using (IDbConnection conn = _generalService.Connection)
                {
                    string query = "SELECT * FROM ms_work WHERE id = @id";
                    return await conn.QueryFirstOrDefaultAsync<Work>(query, new { id = id });
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to retrieve work by kode: {ex.Message}");
            }
        }
                public async Task<int> CreateAsync(WorkDto workDto)
        {
            try
            {
                using (IDbConnection conn = _generalService.Connection)
                {
                    conn.Open(); // Membuka koneksi database
                    using (IDbTransaction trans = conn.BeginTransaction(IsolationLevel.ReadCommitted)) // Memulai transaksi
                    {
                        try
                        {
                            string query = @"
                                INSERT INTO ms_work (jenis_pekerjaan) 
                                VALUES (@jenis_pekerjaan)
                                RETURNING id;"; // Query untuk menambahkan data dan mengembalikan ID baru

                            // Menjalankan query INSERT dengan menggunakan transaksi
                            int newId = await conn.ExecuteScalarAsync<int>(query, new { workDto.jenis_pekerjaan }, transaction: trans);

                            trans.Commit(); // Commit transaksi jika semua berjalan lancar
                            return newId; // Mengembalikan ID yang baru saja dibuat
                        }
                        catch
                        {
                            trans.Rollback(); // Rollback jika terjadi kesalahan
                            throw; // Meneruskan exception untuk penanganan lebih lanjut
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to insert division: {ex.Message}"); // Menangkap kesalahan utama
            }
        }

        public async Task<int> UpdateAsync(int id, WorkDto workDto)
        {
            try
            {
                using (IDbConnection conn = _generalService.Connection)
                {
                    conn.Open(); // Membuka koneksi database
                    using (IDbTransaction trans = conn.BeginTransaction(IsolationLevel.ReadCommitted)) // Memulai transaksi
                    {
                        try
                        {
                            string query = @"
                                UPDATE ms_work SET 
                                    jenis_pekerjaan = @jenis_pekerjaan
                                WHERE id = @id";

                            int rowsAffected = await conn.ExecuteAsync(query, new
                            {
                                workDto.jenis_pekerjaan,
                                id
                            }, transaction: trans);

                            if (rowsAffected > 0)
                            {
                                trans.Commit(); // Commit jika sukses
                                return id; // Kembalikan ID
                            }
                            else
                            {
                                trans.Rollback(); // Rollback jika tidak ada perubahan
                                return 0; // Tidak ditemukan
                            }
                        }
                        catch
                        {
                            trans.Rollback(); // Rollback jika error
                            throw; // Meneruskan exception
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to update worker: {ex.Message}");
            }
        }

        public async Task<bool> DeleteAsync(string id)
        {
            try
            {
                using (IDbConnection conn = _generalService.Connection)
                {
                    string query = "DELETE FROM ms_work WHERE id = @id";
                    int rowsAffected = await conn.ExecuteAsync(query, new { id = id });
                    return rowsAffected > 0;
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to delete work: {ex.Message}");
            }
        }
    }
}
