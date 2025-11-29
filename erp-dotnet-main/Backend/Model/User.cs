using Microsoft.OpenApi.Writers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace ERPMono.Model
{
    public class User
        {
            public int id { get; set; }
            public string username { get; set; }
            public string email { get; set; }
            public string nik { get; set; }
            public string nama { get; set; }
            public string no_telp { get; set; }
            public int role { get; set; }
            public string roleName { get; set; }

            public char? jenis_kelamin { get; set; }
            public string divisi { get; set; }
            public string alamat { get; set; }
            public DateTime? tgl_lahir { get; set; }
            public int? cabang_id { get; set; }
            public string cabang { get; set; }
            public bool? IsAktif { get; set; }

            public int? createdby { get; set; }
            public string createdat { get; set; }
            public int? updatedby { get; set; }
            public string updatedat { get; set; }

        }

        public class GetAllUsersRequest
{
    public string Search { get; set; } 
    public int PageNumber { get; set; }
    public int PageSize { get; set; } 
    public string? divisi { get; set; }
    public int? role { get; set; }
    public bool? IsAktif { get; set; }
    public int? cabang_id { get; set; }
}


}
