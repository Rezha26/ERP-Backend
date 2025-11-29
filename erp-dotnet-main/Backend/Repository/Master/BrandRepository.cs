using ERPMono.Model;
using ERPMono.Services;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Data;
using Dapper;
using Microsoft.AspNetCore.Identity;
using ERPMono.Helpers;
using System.Linq;

namespace ERPMono.Repository
{
    public class BrandRepository
    {
        GeneralService general = new GeneralService();
        public IEnumerable<Brand> GetAll() //Mengambil semua data brand
        {
            try
            {
                using (IDbConnection conn = general.Connection)
                {
                    // var usr = general.GetUserByToken(user);
                    string query = @"SELECT * FROM ms_brand
                    WHERE (isdeleted = false OR isdeleted IS NULL)
                    ORDER BY nama_brand ASC";

                    conn.Open();
                    var list = conn.Query<Brand>(query);

                    return list;


                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public async Task<PaginatedResult<Brand>> GetAllAsync(int pageNumber, int pageSize, string searchTerm = "")
        {
            try
            {
                using (IDbConnection conn = general.Connection)
                {
                    pageNumber = pageNumber <= 0 ? 1 : pageNumber;
                    pageSize = pageSize <= 0 ? 10 : pageSize;
                    var offset = (pageNumber - 1) * pageSize;

                    // Query untuk data dengan paginasi dan pencarian
                    string query = @"
                    SELECT * 
                    FROM ms_brand
                    WHERE (isdeleted = false OR isdeleted IS NULL) AND
                        (@SearchTerm = '' OR nama_brand ILIKE '%' || @SearchTerm || '%')
                    ORDER BY nama_brand ASC
                    LIMIT @PageSize OFFSET @Offset;";

                    // Query untuk menghitung total data
                    string countQuery = @"
                    SELECT COUNT(*) 
                    FROM ms_brand
                    WHERE 
                    (isdeleted = false OR isdeleted IS NULL) AND
                        (@SearchTerm = '' OR nama_brand ILIKE '%' || @SearchTerm || '%');";

                    // Parameter untuk query
                    var parameters = new
                    {
                        PageSize = pageSize,
                        Offset = offset,
                        SearchTerm = searchTerm
                    };

                    // Eksekusi query untuk data dan total count
                    var result = await conn.QueryAsync<Brand>(query, parameters);
                    var totalCount = await conn.ExecuteScalarAsync<int>(countQuery, parameters);

                    // Mengembalikan hasil dengan paginasi
                    return new PaginatedResult<Brand>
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

        public async Task<Brand> GetByIdAsync(int id)
        {
            try
            {
                using (IDbConnection conn = general.Connection)
                {
                    string query = "SELECT * FROM ms_brand WHERE isdeleted = false AND id = @id";
                    conn.Open();
                    var brand = await conn.QueryFirstOrDefaultAsync<Brand>(query, new { Id = id });

                    return brand;
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error retrieving brand by id: {ex.Message}");
            }
        }

        public async Task<int> CreateAsync(int iduser, CreateBrandDto data)
        {
            try
            {
                using (IDbConnection conn = general.Connection)
                {
                    conn.Open(); // Membuka koneksi
                    using (IDbTransaction transaction = conn.BeginTransaction(IsolationLevel.ReadCommitted))
                    {
                        try
                        {

                            if (string.IsNullOrWhiteSpace(data.nama_brand))
                            {
                                throw new ArgumentException("Name cannot be empty!");
                            }

                            // memeriksa apakah no_seq atau no_keputusan sudah ada di database
                            string checkQuery = @"
                            SELECT COUNT(1) 
                            FROM ms_brand 
                            WHERE no_seq = @no_seq OR no_keputusan = @no_keputusan;
                            ";

                            int existingCount = conn.ExecuteScalar<int>(checkQuery, new { no_seq = data.no_seq, no_keputusan = data.no_keputusan });

                            if (existingCount > 0)
                            {
                                throw new InvalidOperationException("The no_seq or no_keputusan is already in use.");
                            }


                            string insertQuery = @"
                            INSERT INTO ms_brand (no_seq, nama_brand, isi, hje, tarif, seri, no_keputusan, createdby, createddate, isdeleted)
                            VALUES (@no_seq, @nama_brand, @isi, @hje, @tarif, @seri, @no_keputusan, @userId, CURRENT_TIMESTAMP, false);
                            INSERT INTO ms_brand_log (no_seq, nama_brand, isi, hje, tarif, seri, no_keputusan, createdby, createddate)
                            VALUES (@no_seq, @nama_brand, @isi, @hje, @tarif, @seri, @no_keputusan, @userId, CURRENT_TIMESTAMP)
                            ";

                            int newId = await conn.ExecuteScalarAsync<int>(insertQuery, new
                            {
                                no_seq = data.no_seq,
                                nama_brand = data.nama_brand,
                                isi = data.isi,
                                hje = data.hje,
                                tarif = data.tarif,
                                seri = data.seri,
                                no_keputusan = data.no_keputusan,
                                userId = iduser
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
                throw new Exception("Failed to save data: " + ex.Message); // Melempar exception ke controller
            }
        }


        public async Task<int> UpdateAsync(int iduser, int id, CreateBrandDto data)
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
                            string checkQuery = @"
                            SELECT COUNT(1) 
                            FROM ms_brand 
                            WHERE no_seq = @no_seq OR no_keputusan = @no_keputusan;
                            ";

                            int existingCount = conn.ExecuteScalar<int>(checkQuery, new { no_seq = data.no_seq, no_keputusan = data.no_keputusan });

                            if (existingCount > 0)
                            {
                                throw new InvalidOperationException("The no_seq or no_keputusan is already in use.");
                            }

                            string updateQuery = @"
                        UPDATE ms_brand
                        SET
                            no_seq = @no_seq,
                            nama_brand = @nama_brand,
                            isi = @isi,
                            hje = @hje,
                            tarif = @tarif,
                            seri = @seri,
                            no_keputusan = @no_keputusan,
                            updatedby = @userId,
                            updateddate = CURRENT_TIMESTAMP,
                            isdeleted = false
                        WHERE (isdeleted = false OR isdeleted IS NULL) AND id = @id;
                        
                        INSERT INTO ms_brand_log (no_seq, nama_brand, isi, hje, tarif, seri, no_keputusan, createdby, createddate)
                            VALUES (@no_seq, @nama_brand, @isi, @hje, @tarif, @seri, @no_keputusan, @userId, CURRENT_TIMESTAMP)";

                            int affectedRows = await conn.ExecuteAsync(updateQuery, new
                            {
                                id = id,
                                no_seq = data.no_seq,
                                nama_brand = data.nama_brand,
                                isi = data.isi,
                                hje = data.hje,
                                tarif = data.tarif,
                                seri = data.seri,
                                no_keputusan = data.no_keputusan,
                                userId = iduser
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

        public async Task<int> DeleteAsync(int iduser, int id)
        {
            try
            {
                using (IDbConnection conn = general.Connection)
                {
                    conn.Open();

                    // Validasi: Cek apakah data ada dan belum dihapus
                    var exists = await conn.ExecuteScalarAsync<int>(
                        "SELECT COUNT(1) FROM ms_brand WHERE (isdeleted = false OR isdeleted IS NULL) AND id = @id",
                        new { id });

                    if (exists == 0)
                        throw new InvalidOperationException("Data not found or already deleted.");

                    string deleteQuery = @"UPDATE ms_brand 
                                        SET isdeleted = true , 
                                        deleteddate = CURRENT_TIMESTAMP, 
                                        deletedby = @userId
                                        WHERE id = @id";
                    int affectedRows = await conn.ExecuteAsync(deleteQuery, new { id = id, userId = iduser });

                    return 1;
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Gagal menghapus data: " + ex.Message);
            }
        }


    }
}
