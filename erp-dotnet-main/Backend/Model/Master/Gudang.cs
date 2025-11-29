using System;
using System.ComponentModel.DataAnnotations;

namespace ERPMono.Model
{
    public class Gudang
    {
        public int id { get; set; }
        public string nama_gudang { get; set; }
        public string cabang { get; set; }
        public string keterangan { get; set; }
        public DateTime createddate { get; set; }
        public DateTime updateddate { get; set; }
        public int createdby { get; set; }
        public int updatedby { get; set; }
    }

   public class MsGudangCreate
    {
        [Required(ErrorMessage = "Nama Gudang wajib diisi.")]
        [MaxLength(200, ErrorMessage = "Nama Gudang tidak boleh lebih dari 200 karakter.")]
        public string nama_gudang { get; set; }

        [Required(ErrorMessage = "Cabang wajib diisi.")]
        [MaxLength(100, ErrorMessage = "Cabang tidak boleh lebih dari 100 karakter.")]
        public string cabang { get; set; }

        [MaxLength(200, ErrorMessage = "Keterangan tidak boleh lebih dari 200 karakter.")]
        public string keterangan { get; set; }
    }

    public class PaginatedSearchRequest

    {
        public string cabang { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public string SearchTerm { get; set; }
    }




}