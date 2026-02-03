using System;

namespace SalesAndDistributionSystem.Reporting.Areas.Target.models
{
    public class SalesData
    {
        public string SKU_CODE { get; set; }
        public string SKU_NAME { get; set; }
        public string PACK_SIZE { get; set; }
        public string SBU_CODE { get; set; }
        public string MTYPE_GROUP { get; set; }
        public string PRODUCT_SEASON_NAME { get; set; }

        public decimal PASSED_QTY { get; set; }
        public decimal NET_TARGET_VALUE { get; set; }
        public decimal TARGET_QTY { get; set; }
        public decimal SALES_VALUE { get; set; }
        public decimal AS_ON_INVOICE_QTY { get; set; }
        public decimal INVOICE_QTY { get; set; }
        public decimal ACHIV_PERCENT { get; set; }
        public decimal QTY_ACHIV_PERCENT { get; set; }
        public decimal DAY_UPTO { get; set; }
        public decimal GROWTH { get; set; }
    }

}