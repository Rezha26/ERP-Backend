using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace ERPMono.Model.Master

{
    public class Pekerja
{
    public int id { get; set; }
    public string nik { get; set; }
    public string nama { get; set; }
    public string telp { get; set; }
    public string jenis_kelamin { get; set; }
    public DateTime? tgl_lahir { get; set; }
    public string cabang { get; set; }
    public int id_pekerjaan { get; set; }
    public string alamat { get; set; }
    public int divisi { get; set; }
    public bool isaktif { get; set; }
    // public int createby { get; set; }
    public DateTime createdate { get; set; }
    // public int updateby { get; set; }
    public DateTime? updatedate { get; set; }
}
public class CreatePekerjaDto
    {
    // public int id { get; set; }
    public string nik { get; set; }
    public string nama { get; set; }
    public string telp { get; set; }
    public string jenis_kelamin { get; set; }
    public DateTime? tgl_lahir { get; set; }
    public string cabang { get; set; }
    public int id_pekerjaan { get; set; }
    public string alamat { get; set; }
    public int divisi { get; set; }
    public bool isaktif { get; set; }
    // public int createby { get; set; }
    }
public class UpdatePekerjaDto
    {
    public string nik { get; set; }
    public string nama { get; set; }
    public string telp { get; set; }
    public string jenis_kelamin { get; set; }
    public DateTime? tgl_lahir { get; set; }
    public string cabang { get; set; }
    public int id_pekerjaan { get; set; }
    public string alamat { get; set; }
    public int divisi { get; set; }
    public bool isaktif { get; set; }
    // public int updateby { get; set; }

    }
        public class PekerjaFilterRequest
    {
        [DefaultValue("")]
        public string SearchTerm { get; set; } = ""; // Kata kunci pencarian
        [DefaultValue(null)]
        public string Cabang { get; set; } = null; // Filter ID cabang
        [DefaultValue(null)]
        public bool? Status { get; set; } = null; // Filter status aktif/nonaktif
        [DefaultValue(1)]
        public int PageNumber { get; set; } = 1; // Nomor halaman
        [DefaultValue(10)]
        public int PageSize { get; set; } = 10; // Jumlah data per halaman
    }

}
