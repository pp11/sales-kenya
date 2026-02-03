using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SalesAndDistributionSystem.Reporting.Areas.Target.models
{
    public class ProductSalesTrandModel
    {
        public string SKU_CODE { get; set; }
        public string SKU_NAME { get; set; }
        public string PACK_SIZE { get; set; }

        public decimal January { get; set; }
        public decimal February { get; set; }
        public decimal March { get; set; }
        public decimal April { get; set; }
        public decimal May { get; set; }
        public decimal June { get; set; }
        public decimal July { get; set; }
        public decimal August { get; set; }
        public decimal September { get; set; }
        public decimal October { get; set; }
        public decimal November { get; set; }
        public decimal December { get; set; }
        public decimal JanuaryL { get; set; }
        public decimal FebruaryL { get; set; }
        public decimal MarchL { get; set; }
        public decimal AprilL { get; set; }
        public decimal MayL { get; set; }
        public decimal JuneL { get; set; }
        public decimal JulyL { get; set; }
        public decimal AugustL { get; set; }
        public decimal SeptemberL { get; set; }
        public decimal OctoberL { get; set; }
        public decimal NovemberL { get; set; }
        public decimal DecemberL { get; set; }

        public decimal Total { get; set; }
        public decimal LastYearTotal { get; set; }
        public string Growth { get; set; }
    }
}