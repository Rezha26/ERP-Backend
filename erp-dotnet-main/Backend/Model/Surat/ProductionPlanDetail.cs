using System.ComponentModel.DataAnnotations;
using System;
namespace ERPMono.Model.Production
{
    public class ProductionPlanDetail
    {
        public int id { get; set; }
        public int production_plan_id { get; set; }
        public int item_id { get; set; }
        public int qty { get; set; }
        public string satuan { get; set; }
        public DateTime start_date { get; set; }
        public string keterangan { get; set; }
        public DateTime created_at { get; set; }
        public DateTime updated_at { get; set; }
    }

    public class CreateProductionPlanDetailItem
    {
        public int? id { get; set; }

        [Required]
        public int production_plan_id { get; set; }

        [Required]
        public int item_id { get; set; }

        [Required]
        [Range(0, float.MaxValue, ErrorMessage = "Quantity must be a positive number.")]
        public float qty { get; set; }


        [Required]
        [RegularExpression(@"^(kg|hg|dag|g|dg|cg|mg|ton|ons)$", ErrorMessage = "Satuan tidak valid.")]
        public string satuan { get; set; }

        [Required]
        public DateTime start_date { get; set; }

        [StringLength(255)]
        public string keterangan { get; set; }

    }


}

