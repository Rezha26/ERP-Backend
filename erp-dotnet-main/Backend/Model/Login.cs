using Microsoft.OpenApi.Writers;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace ERPMono.Model
{
    public class Login
    {
        public class loginRequest
        {
            public string username { get; set; }
            public string password { get; set; }
        }
        public class UserFilterRequest
        {
            public string? Search { get; set; } = "";
            public int PageNumber { get; set; } = 1;
            public int PageSize { get; set; } = 10;
            public int? Division { get; set; }
            public bool? Status { get; set; }
            public int? KdRole { get; set; }
        }
        public class ms_user_create
        {
            public int id { get; set; }
            public string username { get; set; }
            public string email { get; set; }
            public string nik { get; set; }
            // public string password { get; set; }
            public string nama { get; set; }
            public string no_telp { get; set; }
            // public string reset_code { get; set; }
            // public string refresh_token { get; set; }
            // public string salt { get; set; }
            public int role { get; set; }
            // public string role { get; set; }


            public char? jenis_kelamin { get; set; }
            public int divisi { get; set; }
            public string alamat { get; set; }
            public DateTime? tgl_lahir { get; set; }
            public int? cabang_id { get; set; }
            public bool isaktif { get; set; }

        }



        public class ms_user
        {
            public int id { get; set; }
            public string username { get; set; }
            public string email { get; set; }
            public string nik { get; set; }
            public string password { get; set; }
            public string nama { get; set; }
            public string no_telp { get; set; }
            public string reset_code { get; set; }
            public string refresh_token { get; set; }
            public string salt { get; set; }
            public int role { get; set; }


            public char? jenis_kelamin { get; set; }
            public string divisi { get; set; }
            public string alamat { get; set; }
            public DateTime? tanggal_lahir { get; set; }
            public int? cabang_id { get; set; }
            public bool? isaktif { get; set; }

            public int? createdby { get; set; }
            public string createdat { get; set; }
            public int? updatedby { get; set; }
            public string updatedat { get; set; }

        }

        public class tUserLoginInfo
        {
            public int id { get; set; }
            public int userId { get; set; }
            public decimal longitude { get; set; }
            public decimal latitude { get; set; }
            public string token { get; set; }
            public string refreshToken { get; set; }
        }
    }
}
