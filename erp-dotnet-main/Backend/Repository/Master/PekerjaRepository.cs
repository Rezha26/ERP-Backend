using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using Dapper;
using ERPMono.Helpers;
using ERPMono.Model.Master;
using ERPMono.Services;

namespace ERPMono.Repository.Master
{
    public class PekerjaRepository
    {
        private readonly GeneralService _generalService;

        public PekerjaRepository(GeneralService generalService)
        {
            _generalService = generalService;
        }

        public async Task<PaginatedResult<Pekerja>> GetAllAsync(
            int pageNumber, 
            string searchTerm = "", 
            string cabang = null, 
            bool? isaktif = null, 
            int pageSize = 10
        )
        {
            int skip = (pageNumber - 1) * pageSize;

            string countQuery = @"
                SELECT COUNT(*)
                FROM ms_pekerja mp
                WHERE (@SearchTerm = '' OR mp.nama ILIKE '%' || @SearchTerm || '%')
                AND (@cabang IS NULL OR mp.cabang = @cabang)
                AND (@isaktif IS NULL OR mp.isaktif = @isaktif);
            ";

            string query = @"
                SELECT *
                FROM ms_pekerja mp
                WHERE (@SearchTerm = '' OR mp.nama ILIKE '%' || @SearchTerm || '%')
                AND (@cabang IS NULL OR mp.cabang = @cabang)
                AND (@isaktif IS NULL OR mp.isaktif = @isaktif)
                ORDER BY mp.id
                OFFSET @Skip ROWS FETCH NEXT @PageSize ROWS ONLY;
            ";

            try
            {
                using (var conn = _generalService.Connection)
                {
                    conn.Open();

                    var countParams = new
                    {
                        SearchTerm = searchTerm,
                        cabang,
                        isaktif
                    };

                    int totalCount = await conn.ExecuteScalarAsync<int>(countQuery, countParams);

                    var queryParams = new
                    {
                        SearchTerm = searchTerm,
                        cabang,
                        isaktif,
                        Skip = skip,
                        PageSize = pageSize
                    };

                    var items = await conn.QueryAsync<Pekerja>(query, queryParams);

                    return new PaginatedResult<Pekerja>
                    {
                        Items = items.ToList(),
                        TotalCount = totalCount,
                        PageNumber = pageNumber,
                        PageSize = pageSize
                    };
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error retrieving Pekerja data: " + ex.Message);
            }
        }

        public async Task<Pekerja> GetByIdAsync(int id)
        {
            try
            {
                using (IDbConnection conn = _generalService.Connection)
                {
                    string query = "SELECT * FROM ms_pekerja WHERE id = @id";
                    return await conn.QueryFirstOrDefaultAsync<Pekerja>(query, new { id });
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to retrieve worker by ID: {ex.Message}");
            }
        }

        public async Task<int> CreateAsync(CreatePekerjaDto pekerjaDto, string username)
        {
            try
            {
                var userId = _generalService.GetUserByToken(username)?.id;  
                using (var conn = _generalService.Connection)
                // using (IDbConnection conn = _generalService.Connection)
                {
                    conn.Open();
                    using (IDbTransaction trans = conn.BeginTransaction(IsolationLevel.ReadCommitted))
                    {
                        try
                        {
                            string query = @"
                                INSERT INTO ms_pekerja 
                                (nik, nama, telp, jenis_kelamin, tgl_lahir, cabang, id_pekerjaan, divisi, alamat, isaktif, createdby, createdate) 
                                VALUES 
                                (@nik, @nama, @telp, @jenis_kelamin, @tgl_lahir, @cabang, @id_pekerjaan, @divisi, @alamat, @isaktif, @createdby, @createdate)
                                RETURNING id;
                            ";

                            int newId = await conn.ExecuteScalarAsync<int>(query, new
                            {
                                pekerjaDto.nik,
                                pekerjaDto.nama,
                                pekerjaDto.telp,
                                pekerjaDto.jenis_kelamin,
                                pekerjaDto.tgl_lahir,
                                pekerjaDto.cabang,
                                pekerjaDto.id_pekerjaan,
                                pekerjaDto.divisi,
                                pekerjaDto.alamat,
                                pekerjaDto.isaktif,
                                createdby = userId,
                                createdate = DateTime.UtcNow
                            }, transaction: trans);

                            trans.Commit();
                            return newId;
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
                throw new Exception($"Failed to create worker: {ex.Message}");
            }
        }

        public async Task<int> UpdateAsync(int id, UpdatePekerjaDto pekerjaDto, string username)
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
                            string query = @"
                                UPDATE ms_pekerja SET 
                                    nik = @nik,
                                    nama = @nama,
                                    telp = @telp,
                                    jenis_kelamin = @jenis_kelamin,
                                    tgl_lahir = @tgl_lahir,
                                    cabang = @cabang,
                                    id_pekerjaan = @id_pekerjaan,
                                    divisi = @divisi,
                                    alamat = @alamat,
                                    isaktif = @isaktif,
                                    updatedby = @updatedby,
                                    updateDate = @updateDate
                                WHERE id = @id;
                            ";

                            int rowsAffected = await conn.ExecuteAsync(query, new
                            {
                                pekerjaDto.nik,
                                pekerjaDto.nama,
                                pekerjaDto.telp,
                                pekerjaDto.jenis_kelamin,
                                pekerjaDto.tgl_lahir,
                                pekerjaDto.cabang,
                                pekerjaDto.id_pekerjaan,
                                pekerjaDto.divisi,
                                pekerjaDto.alamat,
                                pekerjaDto.isaktif,
                                updatedby = userId,
                                updateDate = DateTime.UtcNow,
                                id
                            }, transaction: trans);

                            if (rowsAffected > 0)
                            {
                                trans.Commit();
                                return id;
                            }
                            else
                            {
                                trans.Rollback();
                                return 0;
                            }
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
                throw new Exception($"Failed to update worker: {ex.Message}");
            }
        }

        public async Task<int> DeleteAsync(int id)
        {
            try
            {
                using (var db = _generalService.Connection)
                {
                    db.Open(); // Open the connection

                    using (var transaction = db.BeginTransaction())
                    {
                        try
                        {
                            // Get the kd_barang for the given id
                            var getKdBarangSql = "SELECT id FROM ms_pekerja WHERE id = @Id";
                            var kdBarang = await db.QuerySingleOrDefaultAsync<string>(getKdBarangSql, new { Id = id }, transaction);

                            if (kdBarang != null)
                            {
                                // Delete from perorangan, sesuai dengan tabel id_pekerja yang berelasi dengan id pada tabel ms_pekerja
                                //var deleteBomSql = "DELETE FROM perorangan WHERE id_pekerja = @id_pekerja";
                                //await db.ExecuteAsync(deleteBomSql, new { id_pekerja = id }, transaction);

                                // // Delete from ms_items_process
                                // var deleteProsesSql = "DELETE FROM ms_items_process WHERE kd_barang = @kdBarang";
                                // await db.ExecuteAsync(deleteProsesSql, new { KdBarang = kdBarang }, transaction);

                                // Delete from ms_barang
                                var deleteMsBarangSql = "DELETE FROM ms_pekerja WHERE id = @Id";
                                var affectedRows = await db.ExecuteAsync(deleteMsBarangSql, new { Id = id }, transaction);

                                transaction.Commit(); // Commit the transaction
                                return affectedRows; // Return the number of rows affected
                            }
                            return 0; // Return 0 if kd_barang was not found
                        }
                        catch (Exception)
                        {
                            transaction.Rollback(); // Rollback the transaction on error
                            throw;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Failed to delete data: " + ex.Message); // Handle exceptions
            }
        }


    }
}
