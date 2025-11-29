using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace ERPMono.Model.Production
{
    public class MaterialRequest
    {

        public class Material_ReqPrint
        {
            public string kd_mr { get; set; }
            public DateTime? tanggal { get; set; }
            public string cabang { get; set; }
            public string nama_gudang_asal { get; set; }
            public string nama_gudang_tujuan { get; set; }
            public string kd_spk { get; set; }
            public string createdBy { get; set; }
            public List<Material_ReqDetailPrint> items { get; set; }
        }

        public class Material_ReqDetailPrint
        {
            public int id { get; set; }
            public string nama_proses { get; set; }
            public string kd_barang { get; set; }
            public string nama_barang { get; set; }
            public string batch { get; set; }
            public decimal qty_mr { get; set; }
            public string satuan { get; set; }
            public int order { get; set; }
        }

        public class Material_ReqIndex
        {
            public string kd_mr { get; set; }
            public DateTime? tanggal { get; set; }
            public string cabang { get; set; }
            public string nama_gudang_asal { get; set; }
            public string nama_gudang_tujuan { get; set; }
            public string kd_spk { get; set; }
            public string status { get; set; }
        }

        public class Material_ReqH
        {
            public int id { get; set; }
            public string kd_mr { get; set; }
            public string status { get; set; }
            public string kd_spk { get; set; }
            public string cabang { get; set; }
            public int id_gudang_asal { get; set; }

            [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
            public int id_gudang_tujuan { get; set; }

            [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
            public DateTime tanggal { get; set; }
            public DateTime tanggal_butuh { get; set; }
            public int createdby { get; set; }
            public int updatedby { get; set; }
            public DateTime createddate { get; set; }
            public DateTime updateddate { get; set; }
        }

        public class Material_ReqD
        {
            public int id { get; set; }
            public int id_mr { get; set; }
            public string kd_proses { get; set; }
            public string kd_barang { get; set; }
            public string batch { get; set; }
            public decimal qty_mr { get; set; }
            public string satuan { get; set; }
            public int order { get; set; }
        }

        public class MaterialReq_Dto
        {
            public Material_ReqH material_request { get; set; }
            public List<Material_ReqD> items { get; set; }
        }

        public class MRFilter_Dto
        {
            public string? search { get; set; }
            public DateTime? tanggal_dari { get; set; }
            public DateTime? tanggal_sampai { get; set; }
            public string cabang { get; set; }
            public int? gudang_asal { get; set; }
            public int? gudang_tujuan { get; set; }
            public string status { get; set; }
            public int pageSize { get; set; }
            public int pageNumber { get; set; }
        }

    }
}
