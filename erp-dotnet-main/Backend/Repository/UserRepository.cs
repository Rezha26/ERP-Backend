using Dapper;
using System.Net.Http;
using ERPMono.Services;
using ERPMono.Infrastructure;
using ERPMono.Model;
using Microsoft.Extensions.Configuration;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using static ERPMono.Model.Login;
using System.Security.Claims;
using System;
using RestSharp;
using System.Net;
using System.Xml.Linq;
using System.Xml.Serialization;
using System.Text;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using Microsoft.IdentityModel.Tokens;
using System.Security.Cryptography;
using System.Data;
using System.Collections.Generic;
using System.Web;
using Jose.native;
using RestSharp.Authenticators;
using Microsoft.AspNetCore.Mvc;
using Org.BouncyCastle.Crypto.Agreement;
using ERPMono.Helpers;

namespace ERPMono.Repository
{
    public class UserRepository
    {
        //Inisialisasi service General
        GeneralService general = new GeneralService();
        //Variabel untuk menyimpan koneksi, agar dapat di close saat catch error
        private IDbConnection conn = null;


        public IEnumerable<User> GetAll()
        {
            try
            {
                using (IDbConnection conn = general.Connection)
                {

                    string query = @"SELECT * FROM ms_user
                    WHERE (isdeleted = false OR isdeleted IS NULL)
                    ORDER BY nama ASC";
                    conn.Open();
                    var result = conn.QueryAsync<User>(query);
                    return result.Result;

                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public async Task<PaginatedResult<User>> GetAllFilter(
    GetAllUsersRequest filter, int pageNumber,
    int pageSize,
    string search = ""
    )
        {
            try
            {
                using (IDbConnection conn = general.Connection)
                {
                    // Validasi input pagination
                    pageNumber = pageNumber <= 0 ? 1 : pageNumber;
                    pageSize = pageSize <= 0 ? 10 : pageSize;

                    var offset = (pageNumber - 1) * pageSize;

                    conn.Open();

                    // Query untuk mengambil data pengguna dengan pagination
                    var sql = @"
                SELECT *
                FROM ms_user u
                LEFT JOIN ms_role r ON u.role = r.id
                LEFT JOIN ms_lainnya
                WHERE 
                (isdeleted = false OR isdeleted IS NULL) AND
                    (@IsAktif IS NULL OR u.isaktif = @IsAktif) AND
                    (@cabang_id = 0 OR u.cabang_id = @cabang_id) AND
                    (@role = 0 OR u.role = @role) AND
                    (@divisi = '' OR u.divisi = @divisi) AND

                    (@SearchTerm = '' OR u.nama LIKE '%' || @SearchTerm || '%')
                ORDER BY u.nama
                OFFSET @Offset LIMIT @PageSize;

            ";

                    // Query untuk menghitung jumlah total data 
                    var countSql = @"
                SELECT COUNT(*)
                FROM ms_user u
                WHERE 
                (isdeleted = false OR isdeleted IS NULL) AND
                    (@IsAktif IS NULL OR u.isaktif = @IsAktif) AND
                    (@cabang_id = 0 OR u.cabang_id = @cabang_id) AND
                    (@role = 0 OR u.role = @role) AND
                    (@divisi = '' OR u.divisi = @divisi) AND
                    (@SearchTerm = '' OR u.nama LIKE '%' || @SearchTerm || '%');
            ";

                    var parameters = new
                    {
                        SearchTerm = search,
                        PageSize = pageSize,
                        Offset = offset,
                        filter.IsAktif,
                        filter.divisi,
                        filter.role,
                        filter.cabang_id
                    };

                    // Mendapatkan total jumlah data
                    var totalCount = await conn.ExecuteScalarAsync<int>(countSql, parameters);

                    // Mengambil data pengguna dengan pagination
                    var users = await conn.QueryAsync<User>(sql, parameters);

                    // Mengembalikan data dengan pagination
                    return new PaginatedResult<User>
                    {
                        Items = users.ToList(),
                        TotalCount = totalCount,
                        PageNumber = pageNumber,
                        PageSize = pageSize
                    };
                }
            }
            catch (Exception ex)
            {
                // Log error untuk debugging
                Console.WriteLine($"Error Message: {ex.Message}");
                Console.WriteLine($"Stack Trace: {ex.StackTrace}");

                // Lempar ulang exception asli
                throw new Exception("An error occurred while retrieving users.", ex);
            }
        }


        //Mengambil user sesuai id
        public User GetById(int id)
        {
            try
            {
                using (conn = general.Connection)
                {
                    conn.Open();

                    // Query untuk mendapatkan data user berdasarkan ID
                    var data = conn.Query<User>(@"
                        SELECT u.*,r.role roleName
                        FROM ms_user u
                        LEFT JOIN ms_role r ON u.role = r.id
                        WHERE (isdeleted = false OR isdeleted IS NULL) AND u.id = @id", new { id }).FirstOrDefault();

                    conn.Close();

                    // Jika data null, kembalikan null
                    return data;
                }
            }
            catch (Exception ex)
            {
                if (conn.State == ConnectionState.Open) conn.Close(); // Menutup koneksi jika terjadi error
                throw ex; // Melempar exception ke controller
            }
        }
        public async Task<int> Create(ms_user_create data, int iduser)
        {
            // Generate password random dan hash
            string randomString = general.RandomString(8);
            salt salt = general.salt(randomString);

            try
            {
                using (conn = general.Connection)
                {
                    conn.Open(); // Membuka koneksi
                    using (IDbTransaction transaction = conn.BeginTransaction(IsolationLevel.ReadCommitted))
                    {
                        try
                        {
                            // Validasi email
                            if (!general.IsValidEmail(data.email))
                            {
                                throw new Exception("Email tidak valid!");
                            }

                            // Validasi nama
                            if (string.IsNullOrWhiteSpace(data.nama))
                            {
                                throw new Exception("Nama tidak boleh kosong!");
                            }
                            if (string.IsNullOrWhiteSpace(data.username))
                            {
                                throw new Exception("Username tidak boleh kosong!");
                            }
                            if (data.jenis_kelamin.HasValue && data.jenis_kelamin != 'l' && data.jenis_kelamin != 'p')
                            {
                                throw new Exception("jenis kelamin tidak valid!");
                            }
                            else if (!data.jenis_kelamin.HasValue)
                            {
                                throw new Exception("jenis kelamin tidak boleh kosong!");
                            }
                            if (data.tgl_lahir.HasValue)
                            {
                                data.tgl_lahir = data.tgl_lahir.Value.ToUniversalTime();
                            }

                            // Validasi apakah username, email, atau NIK sudah digunakan
                            var existingData = conn.QueryFirstOrDefault(
                                "SELECT * FROM ms_user WHERE (username = @username OR email = @email OR nik = @nik) AND deleteddate IS NULL",
                                new { data.username, data.email, data.nik });

                            if (existingData != null)
                            {
                                if (existingData.username == data.username)
                                {
                                    throw new Exception("Username sudah digunakan oleh pengguna lain.");
                                }

                                if (existingData.email == data.email)
                                {
                                    throw new Exception("Email sudah digunakan oleh pengguna lain.");
                                }

                                if (existingData.nik == data.nik)
                                {
                                    throw new Exception("NIK sudah digunakan oleh pengguna lain.");
                                }
                            }

                            // Insert data jika validasi lolos
                            int result = conn.Execute(
                                @"INSERT INTO ms_user(username, email, password, nama, nik, no_telp, salt, role, jenis_kelamin, divisi, alamat, tgl_lahir, cabang_id, isaktif,  createdby, updatedby, isdeleted) VALUES(@username, @email, @password, @nama, @nik, @no_telp, @salt, @role, @jenis_kelamin, @divisi, @alamat, @tgl_lahir, @cabang_id,  @isaktif, @userId, @userId, false);
                                   INSERT INTO ms_user_log(username, email, password, nama, nik, no_telp, salt, role, jenis_kelamin, divisi, alamat, tgl_lahir, cabang_id, isaktif,  createdby) VALUES(@username, @email, @password, @nama, @nik, @no_telp, @salt, @role, @jenis_kelamin, @divisi, @alamat, @tgl_lahir, @cabang_id,  @isaktif, @userId)",
                                new
                                {
                                    data.username,
                                    data.email,
                                    password = salt.hashed,
                                    data.nama,
                                    data.nik,
                                    data.no_telp,
                                    salt = salt.garem,
                                    data.role,
                                    data.jenis_kelamin,
                                    data.divisi,
                                    data.alamat,
                                    data.tgl_lahir,
                                    data.cabang_id,
                                    userId = iduser,
                                    data.isaktif
                                }, transaction);

                            transaction.Commit();
                            conn.Close();


                            if (result > 0) // Berhasil menambahkan data
                            {
                                // conn.Close(); // Tutup koneksi

                                // Format pesan email untuk user baru
                                var message = string.Format(
                                    "Dear {0},\n\nBerikut akun anda yang telah didaftarkan di aplikasi ERP AA.\r\nUsername: {1}\r\nPassword: {2}\r\n\nAnda dapat mengganti password Anda pada menu profil.\r\n\n\nEmail ini tergenerate otomatis oleh sistem. \nMohon tidak membalas ke alamat email ini.\n\nRegards,\nERP AA",
                                    data.nama, data.username, randomString);

                                // Kirim email ke user
                                await general.sendMail(data.email, message, data.email, "Registrasi Akun Baru");
                                return 1;
                            }
                        }
                        catch (Exception ex)

                        {
                            transaction.Rollback();

                        }
                    }
                    throw new Exception("Gagal menyimpan data pengguna.");
                }
            }
            catch (Exception ex)
            {
                if (conn.State == ConnectionState.Open) conn.Close(); // Tutup koneksi jika ada error
                throw new Exception($"Terjadi kesalahan: {ex.Message}"); // Tambahkan informasi error
            }
        }

        public (int StatusCode, string Message) Delete(int id, int iduser)
        {
            using (conn = general.Connection)
            {
                conn.Open(); // Membuka koneksi
                try
                {
                    // Periksa apakah user dengan ID tersebut ada
                    var userExists = conn.QuerySingleOrDefault<int>(
                        "SELECT COUNT(*) FROM ms_user WHERE id = @id",
                        new { id });

                    if (userExists == 0)
                    {
                        return (404, "User tidak ditemukan.");
                    }

                    // Hapus user jika ditemukan
                    conn.Execute(@"UPDATE ms_user SET
                                        isdeleted = true , 
                                        deleteddate = CURRENT_TIMESTAMP, 
                                        deletedby = @userId 
                                        WHERE (isdeleted = false OR isdeleted IS NULL) AND id = @id;", new { id, userId = iduser });

                    return (200, "User berhasil dihapus.");


                }
                catch (Exception ex)
                {
                    return (500, $"Terjadi kesalahan: {ex.Message}"); // Mengembalikan error dengan status 500
                }
                finally
                {
                    if (conn.State == ConnectionState.Open) conn.Close(); // Menutup koneksi
                }
            }
        }




        public async Task<int> UpdateAsync(ms_user_create data, int iduser)
        {
            using (conn = general.Connection)
            {
                conn.Open(); // Membuka koneksi
                using (IDbTransaction transaction = conn.BeginTransaction(IsolationLevel.ReadCommitted))
                {
                    try
                    {
                        if (!general.IsValidEmail(data.email))
                        {
                            throw new Exception("Email tidak valid!");
                        }

                        // Validasi nama
                        if (string.IsNullOrWhiteSpace(data.nama))
                        {
                            throw new Exception("Nama tidak boleh kosong!");
                        }
                        if (string.IsNullOrWhiteSpace(data.username))
                        {
                            throw new Exception("Username tidak boleh kosong!");
                        }
                        if (data.jenis_kelamin.HasValue && data.jenis_kelamin != 'l' && data.jenis_kelamin != 'p')
                        {
                            throw new Exception("Jenis kelamin tidak valid!");
                        }
                        else if (!data.jenis_kelamin.HasValue)
                        {
                            throw new Exception("Jenis kelamin tidak boleh kosong!");
                        }
                        if (data.tgl_lahir.HasValue)
                        {
                            data.tgl_lahir = data.tgl_lahir.Value.ToUniversalTime();
                        }

                        // Ambil data user berdasarkan username
                        var dataUser = conn.Query<ms_user>("SELECT * FROM ms_user WHERE (isdeleted = false OR isdeleted IS NULL) AND id = @id",
                            new {id = data.id}).FirstOrDefault();

                        if (dataUser == null)
                            throw new Exception("User tidak ditemukan.");

                        // Validasi perubahan username
                        if (!string.Equals(data.username, dataUser.username, StringComparison.OrdinalIgnoreCase))
                        {
                            var usernameExists = conn.QuerySingle<int>(
                                "SELECT COUNT(*) FROM ms_user WHERE username = @username AND deleteddate IS NULL",
                                new { username = data.username });

                            if (usernameExists > 0)
                                throw new Exception("Username sudah digunakan oleh pengguna lain.");
                        }

                        // Validasi perubahan email
                        if (!string.Equals(data.email, dataUser.email, StringComparison.OrdinalIgnoreCase))
                        {
                            var emailExists = conn.QuerySingle<int>(
                                "SELECT COUNT(*) FROM ms_user WHERE email = @email AND deleteddate IS NULL",
                                new { email = data.email });

                            if (emailExists > 0)
                                throw new Exception("Email sudah digunakan oleh pengguna lain.");
                        }

                        // Validasi perubahan NIK
                        if (!string.Equals(data.nik, dataUser.nik, StringComparison.OrdinalIgnoreCase))
                        {
                            var nikExists = conn.QuerySingle<int>(
                                "SELECT COUNT(*) FROM ms_user WHERE nik = @nik AND deleteddate IS NULL",
                                new { nik = data.nik });

                            if (nikExists > 0)
                                throw new Exception("NIK sudah digunakan oleh pengguna lain.");
                        }

                        // Melakukan update data
                        int result = conn.Execute(
                            @"UPDATE ms_user SET 
                            username = @username, 
                            email = @email, 
                            nama = @nama, 
                            nik = @nik, 
                            no_telp = @no_telp, 
                            role = @role, 
                            jenis_kelamin = @jenis_kelamin, 
                            divisi = @divisi, 
                            alamat = @alamat, 
                            tgl_lahir = @tgl_lahir, 
                            cabang_id = @cabang_id, 
                            updatedby = @userId, 
                            isaktif = @isaktif, 
                            isdeleted = false 
                            WHERE (isdeleted = false OR isdeleted IS NULL) AND username = @currentUsername;
                            INSERT INTO ms_user_log(username, email, nama, nik, no_telp, role, jenis_kelamin, divisi, alamat, tgl_lahir, cabang_id, isaktif,  createdby) VALUES(@username, @email, @nama, @nik, @no_telp, @role, @jenis_kelamin, @divisi, @alamat, @tgl_lahir, @cabang_id,  @isaktif, @userId)
                            ",
                            new
                            {
                                data.username,
                                data.nama,
                                data.nik,
                                data.no_telp,
                                data.role,
                                data.jenis_kelamin,
                                data.divisi,
                                data.alamat,
                                data.tgl_lahir,
                                data.cabang_id,
                                updatedat = DateTime.UtcNow,
                                userId = iduser,
                                data.isaktif,
                                currentUsername = dataUser.username,
                                dataUser.email
                            }, transaction);

                        transaction.Commit();
                        conn.Close();
                        return 1;
                    }
                    catch (Exception Ex)
                    {
                        transaction.Rollback();
                        throw new Exception($"Terjadi kesalahan di dalam transaksi: {Ex.Message}");
                    }
                    finally
                    {
                        if (conn.State == ConnectionState.Open)
                            conn.Close();
                    }
                }
            }
        }


        public string ChangePassword(ChangePass ChangePass, string user)
        {
            try
            {
                using (conn = general.Connection)
                {
                    var usr = general.GetUserByToken(user);//Mengambil data user yang sedang terlogin

                    conn.Open();//Membuka koneksi

                    if (usr != null && usr.username != user)//Membandingkan user yang terlogin apakah non-null dan sesuai
                    {
                        throw new Exception("Invalid id");
                    }

                    //Validasi char password
                    if (!JwtAuthManager.ValidatePassword(ChangePass.NewPassword, user))//Memvalidasi password baru apakah sesuai kriteria
                    {
                        throw new Exception("* Need to be atleast 6 character\n" +
                        "* Need to contain atleast one UpperCase and lowerCase \n" +
                        "* Need to contain atleast one number\n" +
                        "* Need to contain atleast one special character\n");
                    }


                    string hashOldPassword = general.hash(Convert.FromBase64String(usr.salt), ChangePass.OldPassword);//Hashing password lama

                    if (hashOldPassword != usr.password) //Membandingkan passwordLama dengan password yang ada di database
                    {
                        throw new Exception("Old password incorrect");
                    }

                    salt newPassword = general.salt(ChangePass.NewPassword); //Hashing password baru

                   string query = @"update ms_user set salt=@garem,password=@hashed ,updateddate=NOW() where id=@id;";
                    conn.Execute(query, new { newPassword.garem, newPassword.hashed, usr.id });//Execute query
                    conn.Close();//Menutup koneksi

                    return "Success change password";
                }
            }
            catch (Exception ex)
            {
                if (conn.State == ConnectionState.Open) conn.Close();//Menutup koneksi
                throw ex;
            }
        }


    }
}

