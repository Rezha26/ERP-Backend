using ERPMono.Model;
using ERPMono.Services;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Data;
using Dapper;
using ERPMono.Helpers;
using System.Linq;

namespace ERPMono.Repository
{
    public class GudangRepository
    {
        GeneralService general = new GeneralService();

        public IEnumerable<Gudang> GetAll()
        {
            try
            {
                using (IDbConnection conn = general.Connection)
                {
                    string query = @"SELECT * FROM ms_gudang
                    WHERE
                    (isdeleted = false OR isdeleted IS NULL)
                    ORDER BY nama_gudang ASC";

                    conn.Open();
                    var list = conn.Query<Gudang>(query);

                    return list;
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public async Task<PaginatedResult<Gudang>> GetAllAsync(string cabang, int pageNumber, int pageSize, string searchTerm = "")
        {
            try
            {
                using (IDbConnection conn = general.Connection)
                {
                    pageNumber = pageNumber <= 0 ? 1 : pageNumber;
                    pageSize = pageSize <= 0 ? 10 : pageSize;
                    var offset = (pageNumber - 1) * pageSize;

                    // SQL query to get paginated and searched results
                    string query = @"
                        SELECT *
                        FROM ms_gudang
                        WHERE 
                            (isdeleted = false OR isdeleted IS NULL) AND
                            (@cabang = '' OR cabang = @cabang) AND
                            (@SearchTerm = '' OR nama_gudang ILIKE '%' || @SearchTerm || '%')
                        ORDER BY 
                            nama_gudang
                        LIMIT @PageSize OFFSET @Offset;
                        ";

                    // SQL query to get total count for searched results
                    string countQuery = @"
                        SELECT COUNT(*)
                        FROM ms_gudang
                        WHERE 
                        (isdeleted = false OR isdeleted IS NULL) AND
                        (@cabang = '' OR cabang = @cabang) AND
                        (@SearchTerm = '' OR nama_gudang ILIKE '%' || @SearchTerm || '%')
                        ;";

                    conn.Open();

                    // Fetch paginated and searched items
                    var parameters = new
                    {
                        cabang = cabang,
                        PageSize = pageSize,
                        Offset = offset,
                        SearchTerm = searchTerm
                    };

                    // Eksekusi query untuk data dan total count
                    var result = await conn.QueryAsync<Gudang>(query, parameters);
                    var totalCount = await conn.ExecuteScalarAsync<int>(countQuery, parameters);

                    // Return paginated result with search
                    return new PaginatedResult<Gudang>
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
                throw new Exception("Error retrieving all gudang: " + ex.Message);
            }
        }


        // Mendapatkan gudang berdasarkan ID
        public async Task<Gudang> GetByIdAsync(int id)
        {
            try
            {
                using (IDbConnection conn = general.Connection)
                {
                    string query = "SELECT * FROM ms_gudang WHERE (isdeleted = false OR isdeleted IS NULL) AND id = @Id";
                    conn.Open();
                    var gudang = await conn.QueryFirstOrDefaultAsync<Gudang>(query, new { Id = id });
                    return gudang;
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error retrieving gudang by id: {ex.Message}");
            }
        }

        // Menambahkan gudang baru
        public async Task<int> CreateAsync(MsGudangCreate data, int iduser)
        {
            try
            {
                using (IDbConnection conn = general.Connection)
                {
                    conn.Open();

                    string insertQuery = @"
                        INSERT INTO ms_gudang (nama_gudang, cabang, keterangan, createddate, updateddate, createdby, updatedby, isdeleted)
                        VALUES (@Nama, @Cabang, @Keterangan, CURRENT_TIMESTAMP, CURRENT_TIMESTAMP, @userId, @userId, false);
                        INSERT INTO ms_gudang_log (nama_gudang, cabang, keterangan, createddate, createdby)
                        VALUES (@Nama, @Cabang, @Keterangan, CURRENT_TIMESTAMP, @userId)
                        ";

                    int newId = await conn.ExecuteScalarAsync<int>(insertQuery, new
                    {
                        Nama = data.nama_gudang,
                        Cabang = data.cabang,
                        Keterangan = data.keterangan,
                        userId = iduser
                    });

                    return newId;
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Failed to save data: " + ex.Message);
            }
        }

        // Memperbarui gudang berdasarkan ID
        public async Task<int> UpdateAsync(int id, MsGudangCreate data, int iduser)
        {
            try
            {
                using (IDbConnection conn = general.Connection)
                {
                    conn.Open();

                    string updateQuery = @"
                        UPDATE ms_gudang
                        SET
                            nama_gudang = @Nama,
                            cabang = @Cabang,
                            keterangan = @Keterangan,
                            updateddate = CURRENT_TIMESTAMP,
                            updatedby = @userId,
                            isdeleted = false
                        WHERE (isdeleted = false OR isdeleted IS NULL) AND id = @Id;
                         INSERT INTO ms_gudang_log (nama_gudang, cabang, keterangan, createddate, createdby)
                        VALUES (@Nama, @Cabang, @Keterangan, CURRENT_TIMESTAMP, @userId)
                        ";

                    int affectedRows = await conn.ExecuteAsync(updateQuery, new
                    {
                        Id = id,
                        Nama = data.nama_gudang,
                        Cabang = data.cabang,
                        Keterangan = data.keterangan,
                        userId = iduser
                    });

                    return affectedRows > 0 ? id : 0;
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Failed to update data: " + ex.Message);
            }
        }

        // Menghapus gudang berdasarkan ID
        public async Task<int> DeleteAsync(int id, int iduser)
        {
            try
            {
                using (IDbConnection conn = general.Connection)
                {
                    conn.Open();
                    var exists = await conn.ExecuteScalarAsync<int>(
                        "SELECT COUNT(1) FROM ms_gudang WHERE id = @id AND (isdeleted = false OR isdeleted IS NULL)",
                        new { id });

                    if (exists == 0)
                        throw new InvalidOperationException("Data not found or already deleted.");

                    string deleteQuery = @"UPDATE ms_gudang 
                                        SET isdeleted = true , 
                                        deleteddate = CURRENT_TIMESTAMP, 
                                        deletedby = @userId
                                        WHERE id = @id";

                    int affectedRows = await conn.ExecuteAsync(deleteQuery, new { Id = id, userId = iduser });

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
