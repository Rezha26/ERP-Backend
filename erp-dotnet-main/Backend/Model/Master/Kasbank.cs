using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ERPMono.Model.Master
{
    public class MasterKasbank
    {
        public int id { get; set; }
        public string kd_kasbank { get; set; }
        public string nama { get; set; }
        public string jenis { get; set; }
        public string atas_nama { get; set; }
        public string nama_bank { get; set; }
        public string no_rekening { get; set; }
        public decimal saldo { get; set; }
    
    }

    public class CreateMasterKasbankDTO{
        public string kd_kasbank { get; set; }
        public string nama { get; set; }
        public string jenis { get; set; }
        public string atas_nama { get; set; }
        public string nama_bank { get; set; }
        public string no_rekening { get; set; }
        public decimal saldo { get; set; }
    }
}