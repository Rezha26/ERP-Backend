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
using static ERPMono.Model.Notif;

namespace ERPMono.Repository
{
    public class GeneralRepository
    {
        GeneralService general = new GeneralService();
        private readonly IConfigurationSection _googleSettings;
        public static IConfigurationRoot config { get; set; }

        private IDbConnection conn = null;
        private IDbTransaction trans = null;

        public async Task<ResultLogin> Login(loginRequest login) //Login user
        {
            var result = new ResultLogin();
            var user = new ms_user();

            try
            {
                using (conn = general.Connection)
                {
                    conn.Open();
                    //var usr = general.GetUserByToken(user);
                    user = conn.Query<ms_user>(@"SELECT u.* FROM ms_user u LEFT JOIN ms_role r ON u.role = r.id WHERE username = @username AND deleteddate IS NULL", new { username = login.username }).FirstOrDefault();

                    if (login.password == "" || login.username == "") { throw new Exception("username dan Password tidak boleh kosong"); }
                    if(user != null)
                    {
                        if (general.hash(Convert.FromBase64String(user.salt), login.password) == user.password)  //hash input password dengan salt yang sudah diambil oleh query diatas, lalu compare dengan password dari database;
                        {
                            var claims = new[]
                                {
                                new Claim("id", user.id.ToString()),
                                new Claim(ClaimTypes.Name,login.username),
                                new Claim(ClaimTypes.Role,user.role.ToString()),
                            }; //Membuat claim untuk menyimpan emailAddress dan roleId

                            var jwtResult = GenerateTokens(login.username, claims, DateTime.Now); //Generate Token
                            var query = @"update ms_user set refresh_token= @refreshToken WHERE id = @userId;";

                            conn.Execute(query, new
                            {
                                refreshToken = jwtResult.RefreshToken.TokenString,
                                userId = user.id
                            });
                            result.userId = user.id;
                            result.name = user.nama;
                            result.email = user.email;
                            result.accessToken = jwtResult.AccessToken;
                            result.refreshToken = jwtResult.RefreshToken.TokenString;
                            result.expiredDate = DateTime.Now.AddMinutes(15);
                            result.roleId = user?.role;
                            result.message = "Success";
                            result.success = true;
                        }
                        else
                        {
                            throw new Exception("Email atau password salah");
                        }

                    }
                    else
                    {
                        throw new Exception("Email belum terdaftar");
                    }
                    conn.Close();
                }

                return result;
            }
            catch (Exception ex)
            {
                if (conn.State == ConnectionState.Open) conn.Close();
                throw ex;
            }

        }

        public string UpdateToken(string token, string user) //Update token
        {
            try
            {
                var usr = general.GetUserByToken(user);
                using (IDbConnection conn = general.Connection)
                {

                    conn.Open();
                    var query = @"update tUserLoginInfo set updatedate=getdate(),token= @token WHERE userId = @userId;";
                    conn.Execute(query,
                        new {
                            token = token,
                            userId = usr.id
                        });
                    return "Success";
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Fail, " + ex.Message);
            }
        }

        public JwtAuthResult GenerateTokens(string Username, Claim[] claims, DateTime now) //Generate token
        {
            byte[] _secret = Encoding.ASCII.GetBytes("1234567890123456789");
            var shouldAddAudienceClaim = string.IsNullOrWhiteSpace(claims?.FirstOrDefault(x => x.Type == JwtRegisteredClaimNames.Aud)?.Value);
            var jwtToken = new JwtSecurityToken(
                "ERPMono",
                shouldAddAudienceClaim ? "ERPMonoUser" : string.Empty,
                claims,
                expires: now.AddHours(120),
                signingCredentials: new SigningCredentials(new SymmetricSecurityKey(_secret), SecurityAlgorithms.HmacSha256Signature));
            var accessToken = new JwtSecurityTokenHandler().WriteToken(jwtToken);

            var refreshToken = new Infrastructure.RefreshToken
            {
                UserName = Username,
                TokenString = GenerateRefreshTokenString(),
                ExpireAt = now.AddMinutes(720)
            };


            return new JwtAuthResult
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken
            };
        }
        private static string GenerateRefreshTokenString() //Generate refresh token
        {
            var randomNumber = new byte[32];
            using var randomNumberGenerator = RandomNumberGenerator.Create();
            randomNumberGenerator.GetBytes(randomNumber);
            return Convert.ToBase64String(randomNumber);
        }

        public async Task<ResultLogin> RefreshToken(RefreshLogin data) //Update refreshtoken berdasarkan data yang dikirim
        {
            using (IDbConnection conn = general.Connection)
                try
                {
                    conn.Open();
                    var result = new ResultLogin();
                    //var username = User.Claims.Where(x => x.Type == "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name").FirstOrDefault()?.Value;
                    var username = data.email;
                    Console.WriteLine(username);
                    string query = @"SELECT m.id userId,refreshToken FROM mUser m inner join tUserLoginInfo t on m.id=t.userId WHERE m.emailAddress = '" + data.email + "'";
                    var user = conn.Query<ResultLogin>(query).FirstOrDefault();

                    if (user == null)
                    {
                        throw new Exception("Email not found"); //invalid login
                    }
                    if (user.refreshToken.ToString() != data.refreshToken) //Membandingkan refreshToken yang dikirim dengan yang di database
                    {
                        ResultLogin x = new ResultLogin();
                        x.message = "Invalid refresh token";
                        x.accessToken = "";
                        x.refreshToken = "";
                        return x;
                    }

                    var claims = new[]
                        {
                        new Claim(ClaimTypes.Name,username),
                    };
                    var jwtResult = GenerateTokens(data.email, claims, DateTime.Now); //Generate token
                    result.message = "Success";
                    result.success = true;
                    result.email = username;
                    result.accessToken = jwtResult.AccessToken;
                    result.refreshToken = jwtResult.RefreshToken.TokenString;
                    result.expiredDate = DateTime.Now.AddMinutes(15);


                    query = @"update tUserLoginInfo set updatedate=getdate(),refreshtoken= @refreshToken WHERE userId = @userId;";
                    conn.Execute(query, new {
                        refreshToken=result.refreshToken,
                        userId=user.userId
                    });


                    return result;

                }
                catch (Exception e)
                {
                    Console.WriteLine(e.Message);
                    ResultLogin x = new ResultLogin();
                    x.message = e.Message;
                    x.success = false;
                    x.accessToken = "";
                    x.refreshToken = "";
                    return x;
                };
        }


        //public async Task<GeneralResponse> ForgetPassword(string Email)
        //{
        //   GeneralResponse response = new GeneralResponse();
        //   using (IDbConnection conn = general.Connection)
        //   {
        //       conn.Open();
        //       using (var transaction = conn.BeginTransaction())
        //       {
        //           try
        //           {
        //               string query = @"select * from pengguna where email=@email";
        //               var usr = conn.Query<Pengguna>(query, new { Email = Email }, transaction).FirstOrDefault();
        //               if (usr == null)
        //               {
        //                   return new GeneralResponse { status = "Error", message = "User email not found" };
        //               }
        //               string password = general.RandomString(15);
        //               salt pwd = general.salt(password);
        //               usr.salt = pwd.garem;
        //               usr.password = pwd.hashed;
        //               query = @"update pengguna set salt=@salt,password=@password where id=@id";
        //               conn.Execute(query, usr, transaction);
        //               try
        //               {
        //                   if (usr.emailAddress != null)
        //                   {
        //                       var Message = string.Format("Dear {0},\n\nAnda telah melakukan forget password pada aplikasi Digital Invitation.\nBerikut Nama Anda : {1}\n New Pasword:  {2}\n\n Anda dapat mengganti password Anda pada menu setting.\n\n\nEmail ini tergenerate automatis oleh system. Mohon tidak membalas ke alamat email ini.\n\nRegards,\nDIgital Invitation",
        //                      usr.fullName,
        //                      usr.emailAddress,
        //                      password);
        //                       await general.sendMail(usr.emailAddress, Message, usr.emailAddress, "Digital Invitations Reset Password");
        //                   }
        //               }
        //               catch (Exception ex)
        //               {
        //                   return new GeneralResponse { status = "Error", message = "Error send mail : " + ex.Message };
        //               }
        //               transaction.Commit();
        //               return new GeneralResponse { status = "Success Reset Password", message = "" };
        //           }
        //           catch (Exception ex)
        //           {
        //               transaction.Rollback();
        //               return new GeneralResponse { status = "Error", message = ex.Message };

        //           }
        //       }
        //   }
        //}


        public IEnumerable<notif> Pengguna() //Mengambil semua notif
        {
            using (IDbConnection conn = general.Connection)
            {
                string query = @"select * from tnotif";
                conn.Open();
                return conn.Query<notif>(query);
            }
        }

        public async Task<string> SendForgetPassword(string email)
        {
            using(conn = general.Connection)
            {
                conn.Open();
                try
                {

                    if (!general.IsValidEmail(email)) throw new Exception("Invalid Email");

                    var user = await conn.QueryFirstOrDefaultAsync<ms_user>("SELECT id,username FROM ms_user WHERE email = @email", new {email});
                    if (user == null) throw new Exception("Email not found");
                    
                    string code = general.RandomString(20);
                    int? userId = user?.id;
                    string username = user?.username;
                    string resetUrl = general.resetUrl + code;
                    
                    await conn.ExecuteAsync("UPDATE ms_user SET resetcode = @code, resetdate = NOW() + interval '30 minutes' WHERE id = @userId", new {userId, code});

                    string bodyEmail = String.Format(@"Hai {0}
Mohon click link dibawah ini untuk mengubah password anda
{1}



Email ini tergenerate otomatis oleh sistem. 
Mohon tidak membalas ke alamat email ini.
Regards,
ERP AA
",username,resetUrl);                   
                    await general.sendMail(email, bodyEmail, "", "Panduan Reset Password");
                    return "Sent forget passsword email";
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex);
                    throw new Exception("Error while send forget password email : " + ex.Message);
                }
                finally
                {
                    if (conn.State == ConnectionState.Open) conn.Close();
                }
            }
        }

        public async Task<string> ResetPassword(ResetPass data)
        {
            using (conn = general.Connection)
            {
                conn.Open();
                try
                {
                    int userId = await conn.QueryFirstOrDefaultAsync<int>("SELECT id FROM ms_user WHERE resetcode = @code AND resetdate > NOW()", new { data.code });
                    if(userId != 0)
                    {
                        var newPassword = general.salt(data.NewPassword);
                        await conn.ExecuteAsync("UPDATE ms_user SET salt = @garem, password = @hashed,resetcode = '' WHERE id = @userId", new { userId, newPassword.garem, newPassword.hashed });
                        return "Success resetting password";
                    }
                    throw new Exception("Incorrect/expired reset code");
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex);
                    throw new Exception("Error while resetting password : " + ex.Message);
                }
                finally
                {
                    if (conn.State == ConnectionState.Open) conn.Close();
                }
            }
        }

        public string CheckResetCode(string resetcode)
        {
            using (conn = general.Connection)
            {
                conn.Open();
                try
                {
                    int userId =  conn.QueryFirstOrDefault<int>("SELECT id FROM ms_user WHERE resetcode = @code", new { code = resetcode });
                    if (userId != 0)
                    {
                        DateTime resetData = conn.QueryFirstOrDefault<DateTime>("SELECT resetdate FROM ms_user WHERE id = @userId", new { userId });
                        if (resetData <= DateTime.Now) throw new Exception("Link yang anda gunakan sudah kadaluarsa");
                        return "Code valid";
                    }
                    throw new Exception("Incorrect reset code");
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex);
                    throw new Exception("Error while checking reset code : " + ex.Message);
                }
                finally
                {
                    if (conn.State == ConnectionState.Open) conn.Close();
                }
            }
        }

    }
}
