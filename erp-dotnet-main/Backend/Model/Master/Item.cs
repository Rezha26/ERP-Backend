using System;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace ERPMono.Model
{
    public class MsBarangBOM
        {
            // public int? id { get; set; }

            public int id_barang { get; set; }
            public string id_bahan { get; set; }
            public string nama_bahan { get; set; }
            public int qty { get; set; }
            public string satuan { get; set; }
            public string alternatif { get; set; }
            public DateTime? createdDate { get; set; }
            public int createdBy { get; set; }
            public DateTime? updateDate { get; set; }
            public int updateBy { get; set; }

        }

    public class Item
    {
        public int? id { get; set; }
        public string? kd_barang { get; set; }
        public string? nama_barang { get; set; }
        public string? jenis_barang { get; set; }
        public string? satuan { get; set; }
        public string? tipe_barang { get; set; }

        public int? id_kategori { get; set; }

        // [JsonConverter(typeof(DecimalFormatConverter))]
        public decimal? harga_jual { get; set; }

        // [JsonConverter(typeof(DecimalFormatConverter))]
        public decimal? hpp { get; set; }
        public DateTime? default_expired { get; set; }
        public string? lokasi_penyimpanan { get; set; }

        public string? verpak { get; set; }
        public int? id_brand { get; set; }
        public string? pita_cukai { get; set; }

        public DateTime? createddate { get; set; }
        public int? createdby { get; set; }
        public DateTime? updateddate { get; set; }
        public int? updatedby { get; set; }

        public List<MsBarangBOM> msBarangBOMs { get; set; }
        public List<MsBarangProses> msBarangProses { get; set; }

    }
    public class MsBarangCreateDto
    {
        [Required]
        [StringLength(15, ErrorMessage = "Kode barang tidak boleh lebih dari 15 karakter.")]
        public string kd_barang { get; set; }

        [Required]
        [StringLength(200, ErrorMessage = "Nama barang tidak boleh lebih dari 200 karakter.")]
        public string nama_barang { get; set; }

        [RegularExpression("^(Barang Baku|Barang Setengah Jadi|Barang Jadi)$", ErrorMessage = "Masukan Jenis yang sesuai.")]
        [StringLength(50, ErrorMessage = "Jenis barang tidak boleh lebih dari 50 karakter.")]
        public string jenis_barang { get; set; }

        [Required]
        [StringLength(20, ErrorMessage = "Satuan barang tidak boleh lebih dari 20 karakter.")]
        public string satuan { get; set; }

        [RegularExpression("^(SKT|SKM)$", ErrorMessage = "Masukan Tipe yang sesuai.")]
        [Required]
        [StringLength(50, ErrorMessage = "Tipe barang tidak boleh lebih dari 50 karakter.")]
        public string tipe_barang { get; set; }

        [Required]
        public int? id_kategori { get; set; }

        [Required]
        [Range(0, 999999999999.99, ErrorMessage = "Harga jual harus berada dalam rentang yang valid.")]
        public decimal? harga_jual { get; set; }

        [Required]
        [Range(0, 999999999999.99, ErrorMessage = "HPP harus berada dalam rentang yang valid.")]
        public decimal? hpp { get; set; }

        [Required]
        public DateTime? default_expired { get; set; }

        [Required]
        [StringLength(100, ErrorMessage = "Lokasi penyimpanan barang tidak boleh lebih dari 100 karakter.")]
        public string lokasi_penyimpanan { get; set; }


        [Required]
        [StringLength(100, ErrorMessage = "verpak barang tidak boleh lebih dari 100 karakter.")]
        public string verpak { get; set; }


        [Required]
        public int id_brand { get; set; }

        [Required]
        [StringLength(100, ErrorMessage = "pita cukai barang tidak boleh lebih dari 100 karakter.")]
        public string pita_cukai { get; set; }



        // // [Required]
        // [StringLength(20, ErrorMessage = "Created By tidak boleh lebih dari 20 karakter.")]
        // public string createdBy { get; set; }

        // // [Required]
        // [StringLength(20, ErrorMessage = "Updated By tidak boleh lebih dari 20 karakter.")]
        // public string updateBy { get; set; }
    }



    public class MsBarangBOMCreateDto
    {
        public int? id { get; set; }

        public int id_barang { get; set; } 

        [StringLength(15, ErrorMessage = "Kode Bahan tidak boleh lebih dari 15 karakter.")]
        public  string id_bahan { get; set; }

        [StringLength(200, ErrorMessage = "Nama Bahan tidak boleh lebih dari 200 karakter.")]
        public  string nama_bahan { get; set; }

        [Required]
        public  int qty { get; set; }

        [StringLength(20, ErrorMessage = "Satuan Bahan tidak boleh lebih dari 20 karakter.")]
        public  string satuan { get; set; }

        [StringLength(50, ErrorMessage = "Alternatif Bahan tidak boleh lebih dari 50 karakter.")]
        public  string alternatif { get; set; }
        // public  DateTime? createdDate { get; set; }
        // [StringLength(20, ErrorMessage = "Created By tidak boleh lebih dari 20 karakter.")]
        // public  int createdBy { get; set; }
        // public required DateTime? updateDate { get; set; }
        // [StringLength(20, ErrorMessage = "Updated By tidak boleh lebih dari 20 karakter.")]
        // public int updateBy { get; set; }
    }


    public class MsBarangProses
    {
        // public int? id { get; set; }
        public int id_barang { get; set; }
        public string kd_proses { get; set; }
        public string nama_proses { get; set; }
        public string kd_barang_hasil { get; set; }
        public string target_day { get; set; }
        public string satuan { get; set; }
        public string manpower { get; set; }
        public int? id_pekerjaan { get; set; }
        public bool? is_global  { get; set; }
        public long? upah  { get; set; }
        public DateTime? createddate  { get; set; }
        public string createdby  { get; set; }
        public DateTime? updatedate  { get; set; }
        public string updatedby  { get; set; }
    }

    public class MsBarangProsesCreateDto
    {

        public int? id { get; set; }
        public int id_barang {get; set; }

        [Required]
        [StringLength(15, ErrorMessage = "Kode Proses tidak boleh lebih dari 15 karakter.")]
        public string? kd_proses { get; set; }

        [Required]
        [StringLength(100, ErrorMessage = "Nama Proses tidak boleh lebih dari 100 karakter.")]

        public string? nama_proses { get; set; }

        [Required]
        [StringLength(15, ErrorMessage = "Kode Barang Hasil tidak boleh lebih dari 15 karakter.")]
        public string? kd_barang_hasil { get; set; }

        [Required]
        [StringLength(20, ErrorMessage = "Target Day tidak boleh lebih dari 20 karakter.")]
        public string? target_day { get; set; }

        [Required]
        [StringLength(20, ErrorMessage = "Satuan tidak boleh lebih dari 20 karakter.")]
        public string? satuan { get; set; }

        [Required]
        [StringLength(20, ErrorMessage = "Manpower tidak boleh lebih dari 20 karakter.")]
        public string? manpower { get; set; }


        public int? id_pekerjaan { get; set; }

        [Required]
        public bool? is_global  { get; set; }
        // public DateTime? createdDate  { get; set; }

        [Required]
        public long? upah  { get; set; }

        // [Required]
        // public int? createdBy  { get; set; }
        // public DateTime? updateDate  { get; set; }

        // [Required]
        // public int? updateBy  { get; set; }
    }

    public class CreateMsBarangRequest
    {
        public MsBarangCreateDto msBarangCreateDto { get; set; } = null!;
        public List<MsBarangBOMCreateDto> msBarangBOMs { get; set; } = new List<MsBarangBOMCreateDto>();
        public List<MsBarangProsesCreateDto> msBarangProses { get; set; } = new List<MsBarangProsesCreateDto>();
    }
    public class UpdateMsBarangRequest
    {
        public MsBarangCreateDto msBarangCreateDto { get; set; } = null!;
        public List<MsBarangBOMCreateDto> msBarangBOMs { get; set; } = new List<MsBarangBOMCreateDto>();
        public List<MsBarangProsesCreateDto> msBarangProses { get; set; } = new List<MsBarangProsesCreateDto>();
    }





    //  public class DecimalFormatConverter : JsonConverter<decimal?>
    // {
    //     public override void WriteJson(JsonWriter writer, decimal? value, JsonSerializer serializer)
    //     {
    //         writer.WriteValue(value.HasValue ? value.Value.ToString("F2") : "0.00");
    //     }

    //     public override decimal? ReadJson(JsonReader reader, Type objectType, decimal? existingValue, bool hasExistingValue, JsonSerializer serializer)
    //     {
    //         return decimal.Parse((string)reader.Value);
    //     }
    // }


    public class GetPaginatedRequest
    {
        public string SearchTerm { get; set; } = string.Empty;
        public int PageNumber { get; set; }
        public int PageSize { get; set; } = 10;
        public string jenis_barang { get; set; } = string.Empty;
        public string tipe_barang { get; set; } = string.Empty;
    }



}

