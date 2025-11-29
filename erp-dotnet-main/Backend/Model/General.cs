using Microsoft.AspNetCore.Http;
using Org.BouncyCastle.Asn1.X509;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Net;
using System.Threading.Tasks;

namespace ERPMono.Model
{
    public class RefreshToken
    {
        public string accessToken { get; set; }
        public string refreshToken { get; set; }
    }
    public class RefreshLogin
    {
        public string email { get; set; }
        public string refreshToken { get; set; }
    }
    
    public class SearchParam
    {
        public DateTime tanggalMulai { get; set; }
        public DateTime tanggalSampai { get; set; }
        public string type { get; set; }
        public string statusRegistrasi { get; set; }
    }
    public class requestAlamat
    {
        public string eq { get; set; }
        public string email { get; set; }


    }
    public class GeneralResponse
    {
        public string status { get; set; }
        public string message { get; set; }
    }
    public class salt
    {
        public string garem { get; set; }
        public string hashed { get; set; }
    }
    public class ChangePass
    {
        public string OldPassword { get; set; }
        public string NewPassword { get; set; }
    }
   

    public class ResetPass
    { 
        public string code { get; set; }
        public string NewPassword { get; set; }
    
    }

    public class Pengguna
    {
        [Key]
        public int id { get; set; }
        public string fullName { get; set; }
        public string emailAddress { get; set; }
        public string telp { get; set; }
        public int role { get; set; }
        public string salt { get; set; }
        public string password { get; set; }
    }

    public class ResultLogin
    {
        public string message { get; set; }
        public bool success { get; set; }
        public int userId { get; set; }
        public string name { get; set; }
        public string email { get; set; }
        public int? roleId { get; set; }
        public string accessToken { get; set; }
        public string refreshToken { get; set; }
        public DateTime expiredDate { get; set; }
    }
    public class loginWeb
    {
        public string email { get; set; }
        public string password { get; set; }
    }

    public class RequestReadParam
    {
        public int status { get; set; }
        public int skip { get; set; }
        public int rowcount { get; set; }
    }

}
