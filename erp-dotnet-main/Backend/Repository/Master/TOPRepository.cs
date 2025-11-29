using ERPMono.Services;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Data;
using Dapper;
using ERPMono.Model.Master;
using ERPMono.Helpers;
using System.Linq;
using Microsoft.AspNetCore.Identity;

namespace ERPMono.Repository
{
    public class TOPRepository
    {
        GeneralService general = new GeneralService();

        public IEnumerable<MasterTOP> GetAll()
        {
            try
            {
                using (IDbConnection conn = general.Connection)
                {
                    string query = @"SELECT * FROM ms_top
                    WHERE (isdeleted = false OR isdeleted IS NULL)
                    ORDER BY term_of_payment ASC";

                    conn.Open();
                    var list = conn.Query<MasterTOP>(query);

                    return list;
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public async Task<PaginatedResult<MasterTOP>> GetAllAsync(int pageNumber, int pageSize, string searchTerm = "")
        {
            try
            {
                using (IDbConnection conn = general.Connection)
                {
                    pageNumber = pageNumber <= 0 ? 1 : pageNumber;
                    pageSize = pageSize <= 0 ? 10 : pageSize;
                    var offset = (pageNumber - 1) * pageSize;

                    // Query utama dengan kondisi pencarian
                    string query = @"
                            SELECT * 
                            FROM ms_top
                            WHERE 
                            (isdeleted = false OR isdeleted IS NULL) AND
                            (@SearchTerm = '' OR term_of_payment ILIKE '%' || @SearchTerm || '%')
                            ORDER BY term_of_payment ASC
                            LIMIT @PageSize OFFSET @Offset;";

                    // Query untuk menghitung total jumlah data dengan kondisi pencarian
                    string countQuery = @"
                            SELECT COUNT(*)
                            FROM ms_top
                            WHERE (isdeleted = false OR isdeleted IS NULL) AND
                            (@SearchTerm = '' OR term_of_payment ILIKE '%' || @SearchTerm || '%');";

                    conn.Open();

                    //  query untuk mendapatkan data
                    var result = await conn.QueryAsync<MasterTOP>(query, new { PageSize = pageSize, Offset = offset, SearchTerm = searchTerm });

                    //  query untuk menghitung total jumlah data
                    var totalCount = await conn.ExecuteScalarAsync<int>(countQuery, new { SearchTerm = searchTerm });

                    return new PaginatedResult<MasterTOP>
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


        public async Task<MasterTOP> GetByIdAsync(int id)
        {
            try
            {
                using (IDbConnection conn = general.Connection)
                {
                    string query = "SELECT * FROM ms_top WHERE (isdeleted = false OR isdeleted IS NULL) AND id = @id";
                    conn.Open();
                    var top = await conn.QueryFirstOrDefaultAsync<MasterTOP>(query, new { Id = id });

                    return top;
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error retrieving TOP by id: {ex.Message}");
            }
        }

        public async Task<int> CreateAsync(int iduser, CreateMasterTOPDto data)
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
                        INSERT INTO ms_top (term_of_payment, jangka_waktu, satuan,createddate,createdby,updateddate,updatedby, isdeleted)
                        VALUES (@term_of_payment, @jangkawaktu, @satuan, now(), @userId, now(), @userId, false);
                        INSERT INTO ms_top_log (term_of_payment, jangka_waktu, satuan,createddate,createdby)
                        VALUES (@term_of_payment, @jangkawaktu, @satuan, now(), @userId)
                        ";

                            int newId = await conn.ExecuteAsync(insertQuery, new
                            {
                                term_of_payment = data.term_of_payment,
                                jangkawaktu = data.jangka_waktu,
                                satuan = data.satuan,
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
                throw new Exception("Failed to save data: " + ex.Message);
            }
        }

        public async Task<int> UpdateAsync(int id, int iduser, CreateMasterTOPDto data)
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
                                    UPDATE ms_top
                                    SET
                                        term_of_payment = @term_of_payment,
                                        jangka_waktu = @jangka_waktu,
                                        satuan = @satuan,
                                        updateddate = now(),
                                        updatedby = @userId,
                                        isdeleted = false
                                    WHERE (isdeleted = false OR isdeleted IS NULL) AND id = @id;
                                    INSERT INTO ms_top_log (term_of_payment, jangka_waktu, satuan,createddate,createdby)
                        VALUES (@term_of_payment, @jangkawaktu, @satuan, now(), @userId)";

                            int affectedRows = await conn.ExecuteAsync(updateQuery, new
                            {
                                id = id,
                                term_of_payment = data.term_of_payment,
                                jangka_waktu = data.jangka_waktu,
                                satuan = data.satuan,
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
                    var exists = await conn.ExecuteScalarAsync<int>(
                                "SELECT COUNT(1) FROM ms_top WHERE (isdeleted = false OR isdeleted IS NULL) AND id = @id",
                                new { id });

                    if (exists == 0)
                        throw new InvalidOperationException("Data not found or already deleted.");

                    string deleteQuery = @"
                                    WITH check_references AS (
                                        SELECT EXISTS (SELECT 1 FROM invoice_dp WHERE top_id = @id) AS dp_exists,
                                        EXISTS (SELECT 1 FROM t_purchaseorderh WHERE id_top = @id) AS po_exists,
                                        EXISTS (SELECT 1 FROM invoice_pembelian WHERE top_id = @id) AS ip_exists
                                            
                                    )
                                    UPDATE ms_top
                                    SET isdeleted = true , 
                                        deleteddate = CURRENT_TIMESTAMP, 
                                        deletedby = @userId
                                    WHERE
                                    id = @id
                                    AND NOT EXISTS (
                                        SELECT 1 
                                        FROM check_references 
                                        WHERE  dp_exists OR po_exists OR ip_exists
                                    );
                                ";
                    int affectedRows = await conn.ExecuteAsync(deleteQuery, new { id = id, userId = iduser });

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
