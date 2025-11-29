using ERPMono.Model.Master;
using ERPMono.Services;
using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using Dapper;
using ERPMono.Helpers;
using System.Linq;
using ERPMono.Model;
using Microsoft.AspNetCore.Mvc;
// using System.Transactions;

namespace ERPMono.Repository
{
    public class CustomerRepository
    {
        private readonly GeneralService _generalService;

        public CustomerRepository()
        {
            _generalService = new GeneralService(); // Menggunakan GeneralService untuk mendapatkan koneksi database
        }

        public IEnumerable<MasterCustomer> GetAll()
        {
            try
            {
                using (IDbConnection conn = _generalService.Connection)
                {
                    string query = @"SELECT * FROM ms_customer
                    WHERE (isdeleted = false OR isdeleted IS NULL)
                    ORDER BY kd_customer ASC";

                    conn.Open();
                    var list = conn.Query<MasterCustomer>(query);

                    return list;
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public async Task<PaginatedResult<MasterCustomer>> GetAllAsync(MsCustomerFilterDto filter, int pageNumber, int pageSize, string searchTerm = "")
        {
            try
            {
                using (IDbConnection conn = _generalService.Connection)
                {
                    pageNumber = pageNumber <= 0 ? 1 : pageNumber;
                    pageSize = pageSize <= 0 ? 10 : pageSize;
                    var offset = (pageNumber - 1) * pageSize;

                    // Query untuk data dengan paginasi dan pencarian
                    string query = @"
                    SELECT * 
                    FROM ms_customer
                    WHERE 
                        (isdeleted = false OR isdeleted IS NULL) AND
                        (@isAktif IS NULL OR isAktif = @isAktif) AND
                        (@SearchTerm = '' OR nama_customer ILIKE '%' || @SearchTerm || '%')
                    ORDER BY kd_customer ASC
                    LIMIT @PageSize OFFSET @Offset;";

                    // Query untuk menghitung total data
                    string countQuery = @"
                    SELECT COUNT(*) 
                    FROM ms_customer
                    WHERE 
                    (isdeleted = false OR isdeleted IS NULL) AND
                        (@isAktif IS NULL OR isAktif = @isAktif) AND
                        (@SearchTerm = '' OR nama_customer ILIKE '%' || @SearchTerm || '%');";

                    // Parameter untuk query
                    var parameters = new
                    {
                        filter.isAktif,
                        PageSize = pageSize,
                        Offset = offset,
                        SearchTerm = searchTerm
                    };

                    // Eksekusi query untuk data dan total count
                    var result = await conn.QueryAsync<MasterCustomer>(query, parameters);
                    var totalCount = await conn.ExecuteScalarAsync<int>(countQuery, parameters);

                    // Mengembalikan hasil dengan paginasi
                    return new PaginatedResult<MasterCustomer>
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



        public async Task<MasterCustomer> GetByIdAsync(int id)
        {
            try
            {
                using (IDbConnection conn = _generalService.Connection)
                {
                    string query = "SELECT * FROM ms_customer WHERE (isdeleted = false OR isdeleted IS NULL) AND id = @id";
                    conn.Open();
                    var customer = await conn.QueryFirstOrDefaultAsync<MasterCustomer>(query, new { id });
                    return customer;
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error retrieving Customer by id: {ex.Message}");
            }
        }

        public async Task<int> CreateAsync(int iduser, CreateMasterCustomerDTO data)
        {
            try
            {
                using (IDbConnection conn = _generalService.Connection)
                {
                    conn.Open();
                    using (var transaction = conn.BeginTransaction(IsolationLevel.ReadCommitted))
                    {
                        try
                        {
                            // Cek apakah kd_customer sudah ada
                            // Query untuk memeriksa apakah kd_customer, email_customer, atau telp_customer sudah digunakan
                            string checkkdQuery = "SELECT COUNT(1) FROM ms_customer WHERE kd_customer = @kd_customer";
                            int count = await conn.ExecuteScalarAsync<int>(checkkdQuery, new { kd_customer = data.kd_customer });

                            if (count > 0)
                            {
                                throw new Exception("kode Customer sudah digunakan.");
                            }
                            string checkemailQuery = "SELECT COUNT(1) FROM ms_customer WHERE email_customer = @email_customer";
                            int countemail = await conn.ExecuteScalarAsync<int>(checkemailQuery, new { email_customer = data.email_customer });

                            if (countemail > 0)
                            {
                                throw new Exception("Email Customer sudah digunakan.");
                            }
                            string checktelpQuery = "SELECT COUNT(1) FROM ms_customer WHERE telp_customer = @telp_customer";
                            int counttelp = await conn.ExecuteScalarAsync<int>(checktelpQuery, new { telp_customer = data.telp_customer });

                            if (counttelp > 0)
                            {
                                throw new Exception("Telp Customer sudah digunakan.");
                            }

                            // Insert ke tabel ms_customer
                            string insertQuery = @"
                                    INSERT INTO ms_customer 
                                    (kd_customer, nama_customer, kontak_person, nama_penagihan, telp_customer, 
                                    fax_customer, email_customer, alamat_customer, isAktif, keterangan, createddate, createdby, 
                                    updateddate, updatedby, isdeleted) 
                                    VALUES 
                                    (@kd_customer, @nama_customer, @kontak_person, @nama_penagihan, @telp_customer, 
                                    @fax_customer, @email_customer, @alamat_customer, @isAktif, @keterangan, NOW(), @userId, NOW(), @userId, false);

                                    INSERT INTO ms_customer_log
                                    (kd_customer, nama_customer, kontak_person, nama_penagihan, telp_customer, 
                                    fax_customer, email_customer, alamat_customer, isAktif, keterangan, createddate, createdby) 
                                    VALUES 
                                    (@kd_customer, @nama_customer, @kontak_person, @nama_penagihan, @telp_customer, 
                                    @fax_customer, @email_customer, @alamat_customer, @isAktif, @keterangan, NOW(), @userId)
                                    ";

                            int rowsAffected = await conn.ExecuteAsync(insertQuery, new
                            {
                                data.kd_customer,
                                data.nama_customer,
                                data.kontak_person,
                                data.nama_penagihan,
                                data.telp_customer,
                                data.fax_customer,
                                data.email_customer,
                                data.alamat_customer,
                                data.isAktif,
                                data.keterangan,
                                userId = iduser
                            }, transaction);

                            if (rowsAffected == 0)
                            {
                                throw new Exception("Insert operation failed.");
                            }

                            // Commit transaction jika semua berhasil
                            transaction.Commit();
                            conn.Close();
                            return 1;
                        }
                        catch
                        {
                            // Rollback transaction jika terjadi error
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


        public async Task<int> UpdateAsync(int id, int iduser, CreateMasterCustomerDTO data)
        {
            try
            {
                using (IDbConnection conn = _generalService.Connection)
                {
                    conn.Open();
                    using (IDbTransaction transaction = conn.BeginTransaction(IsolationLevel.ReadCommitted))
                    {
                        try
                        {
                            // Query untuk memeriksa apakah kd_customer, email_customer, atau telp_customer sudah digunakan
                            string checkkdQuery = "SELECT COUNT(1) FROM ms_customer WHERE kd_customer = @kd_customer";
                            int count = await conn.ExecuteScalarAsync<int>(checkkdQuery, new { kd_customer = data.kd_customer });

                            if (count > 0)
                            {
                                throw new Exception("kode Customer sudah digunakan.");
                            }
                            string checkemailQuery = "SELECT COUNT(1) FROM ms_customer WHERE email_customer = @email_customer";
                            int countemail = await conn.ExecuteScalarAsync<int>(checkemailQuery, new { email_customer = data.email_customer });

                            if (countemail > 0)
                            {
                                throw new Exception("Email Customer sudah digunakan.");
                            }
                            string checktelpQuery = "SELECT COUNT(1) FROM ms_customer WHERE telp_customer = @telp_customer";
                            int counttelp = await conn.ExecuteScalarAsync<int>(checktelpQuery, new { telp_customer = data.telp_customer });

                            if (counttelp > 0)
                            {
                                throw new Exception("Telp Customer sudah digunakan.");
                            }

                            string updateQuery = @"
                        UPDATE ms_customer
                        SET
                            kd_customer = @kd_customer,
                            nama_customer = @nama_customer,
                            kontak_person = @kontak_person,
                            nama_penagihan = @nama_penagihan,
                            telp_customer = @telp_customer,
                            fax_customer = @fax_customer,
                            email_customer = @email_customer,
                            alamat_customer = @alamat_customer,
                            isAktif = @isAktif,
                            keterangan = @keterangan,
                            updateddate = NOW(),
                            updatedby = @userId,
                            isdeleted = false
                        WHERE (isdeleted = false OR isdeleted IS NULL) AND id = @id;
                        
                        INSERT INTO ms_customer_log
                                    (kd_customer, nama_customer, kontak_person, nama_penagihan, telp_customer, 
                                    fax_customer, email_customer, alamat_customer, isAktif, keterangan, createddate, createdby) 
                                    VALUES 
                                    (@kd_customer, @nama_customer, @kontak_person, @nama_penagihan, @telp_customer, 
                                    @fax_customer, @email_customer, @alamat_customer, @isAktif, @keterangan, NOW(), @userId)
                                    ";

                            int affectedRows = await conn.ExecuteAsync(updateQuery, new
                            {
                                data.kd_customer,
                                data.nama_customer,
                                data.kontak_person,
                                data.nama_penagihan,
                                data.telp_customer,
                                data.fax_customer,
                                data.email_customer,
                                data.alamat_customer,
                                data.isAktif,
                                data.keterangan,
                                userId = iduser,
                                id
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
                using (IDbConnection conn = _generalService.Connection)
                {
                    conn.Open();
                    var exists = await conn.ExecuteScalarAsync<int>(
                                "SELECT COUNT(1) FROM ms_customer WHERE id = @id AND (isdeleted = false OR isdeleted IS NULL)",
                                new { id });

                    if (exists == 0)
                        throw new InvalidOperationException("Data not found or already deleted.");

                    string deleteQuery = @"UPDATE ms_customer 
                                        SET isdeleted = true , 
                                        deleteddate = CURRENT_TIMESTAMP, 
                                        deletedby = @userId
                                        WHERE id = @id";
                    int affectedRows = await conn.ExecuteAsync(deleteQuery, new { id, userId = iduser });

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
