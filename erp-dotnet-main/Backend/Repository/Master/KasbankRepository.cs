using ERPMono.Services;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Data;
using Dapper;
using ERPMono.Model.Master;
using ERPMono.Helpers;
using System.Linq;

namespace ERPMono.Repository.Master
{
    public class KasbankRepository
    {
        GeneralService general = new GeneralService();


        public  async Task<PaginatedResult<MasterKasbank>> GetAllAsync(int pageNumber, int pageSize)
        {
            try
            {
                using (IDbConnection conn = general.Connection)
                {
                    pageNumber = pageNumber <= 0 ? 1 : pageNumber;
                    pageSize = pageSize <= 0 ? 10 : pageSize;
                    var offset = (pageNumber - 1) * pageSize;
                    
                    string query = @"SELECT * FROM ms_kasbank
                    ORDER BY id DESC
                    LIMIT @PageSize OFFSET @Offset";

                     // Query untuk menghitung total data
                    string countQuery = @"
                            SELECT COUNT(*) 
                            FROM ms_kasbank;";

                    conn.Open();
                    var result =  await conn.QueryAsync<MasterKasbank>(query, new { PageSize = pageSize, Offset = offset});

                    // Menghitung total jumlah data
                    var totalCount = await conn.ExecuteScalarAsync<int>(countQuery);

                    // Mengembalikan hasil dalam bentuk paginated result
                    return new PaginatedResult<MasterKasbank>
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
                throw new Exception(ex.Message);
            }
        }

        public async Task<MasterKasbank> GetByIdAsync(int id)
        {
            try
            {
                using (IDbConnection conn = general.Connection)
                {
                    string query = "SELECT * FROM ms_kasbank WHERE id = @id";
                    conn.Open();
                    var kasbank = await conn.QueryFirstOrDefaultAsync<MasterKasbank>(query, new { id = id });

                    return kasbank;
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error retrieving Kas/Bank by id: {ex.Message}");
            }
        }

        public async Task<int> CreateAsync(CreateMasterKasbankDTO data)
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
                                    INSERT INTO ms_kasbank (kd_kasbank, nama, jenis, atas_nama, nama_bank, no_rekening, saldo) 
                                    VALUES (@kd_kasbank, @nama, @jenis, @atas_nama, @nama_bank, @no_rekening, @saldo)
                                    ";

                            int newId = await conn.ExecuteAsync(insertQuery, new
                            {
                                kd_kasbank = data.kd_kasbank,
                                nama = data.nama,
                                jenis = data.jenis,
                                atas_nama = data.atas_nama,
                                nama_bank = data.nama_bank,
                                no_rekening = data.no_rekening,
                                saldo = data.saldo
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

        public async Task<int> UpdateAsync(int id, CreateMasterKasbankDTO data)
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
                        UPDATE ms_kasbank
                        SET
                            kd_kasbank = @kd_kasbank, 
                            nama = @nama, 
                            jenis = @jenis, 
                            atas_nama = @atas_nama, 
                            nama_bank = @nama_bank, 
                            no_rekening = @no_rekening, 
                            saldo = @saldo
                        WHERE id = @id";

                            int affectedRows = await conn.ExecuteAsync(updateQuery, new
                            {
                                id = id,
                                kd_kasbank = data.kd_kasbank,
                                nama = data.nama,
                                jenis = data.jenis,
                                atas_nama = data.atas_nama,
                                nama_bank = data.nama_bank,
                                no_rekening = data.no_rekening,
                                saldo = data.saldo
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

                    string deleteQuery = "DELETE FROM ms_kasbank WHERE id = @id";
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