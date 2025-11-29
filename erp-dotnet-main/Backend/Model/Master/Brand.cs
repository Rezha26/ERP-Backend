using System;
using System.ComponentModel.DataAnnotations;

namespace ERPMono.Model
{


    public class CreateBrandDto
    {
        [Required(ErrorMessage = "Nomor sekuensial tidak boleh kosong.")]
        public string no_seq { get; set; } 


        [Required(ErrorMessage = "Nama brand tidak boleh kosong.")]
        [StringLength(100, ErrorMessage = "Nama brand maksimal 100 karakter.")]
        public string? nama_brand { get; set; } // VARCHAR(100) NOT NULL

        public int? isi { get; set; } // INTEGER (nullable)

        [Required(ErrorMessage = "Harga jual tidak boleh kosong.")]
        public decimal? hje { get; set; } // BIGINT

        [Required(ErrorMessage = "Tarif tidak boleh kosong.")]
        public string? tarif { get; set; } // BIGINT

        [StringLength(100, ErrorMessage = "Seri maksimal 100 karakter.")]
        public string? seri { get; set; } // VARCHAR(100)

        [Required(ErrorMessage = "Nomor keputusan tidak boleh kosong.")]
        public string? no_keputusan { get; set; } // INTEGER
    }

    public class Brand
    {
        public int id { get; set; }
        public string? no_seq { get; set; }
        public string? nama_brand { get; set; }
        public int? isi { get; set; }
        public decimal? hje { get; set; }
        public string? tarif { get; set; }
        public string? seri { get; set; }
        public string? no_keputusan { get; set; }
        public DateTime? createddate { get; set; }
        public int? createdby { get; set; }
        public DateTime? updateddate { get; set; }
        public int? updatedby { get; set; }
    }

    

}