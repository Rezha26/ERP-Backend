using System.ComponentModel.DataAnnotations;
using System;
using System.Collections.Generic;
namespace ERPMono.Model.Production
{
    public class ProductionPlan
    {
        public int id { get; set; }
    	public string no_production_plan { get; set; }
        public string  tanggal_pp { get; set; }
        public string keterangan { get; set; }
        public string status { get; set; }
        public int cabang_id { get; set; }
        public string created_at { get; set; }
        public string updated_at { get; set; }
        public List<ProductionPlanDetail> items { get; set; }

    }

    public class CreateProductionPlan
    {
        [Required]
        [StringLength(50)]
        public string no_production_plan { get; set; }

        [Required]
        public DateTime tanggal_pp { get; set; }

        [StringLength(255)]
        public string keterangan { get; set; }

        [Required]
        [RegularExpression(@"^(proses|approve|cancel)$", ErrorMessage = "Status tidak valid.")]
        public string status { get; set; }

        [Required]
        public int cabang_id { get; set; }
    }

}