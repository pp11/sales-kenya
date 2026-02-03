using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SalesAndDistributionSystem.Reporting.Areas.Target.models
{
    public class SalesTargetModel
    {
        public int TARGET_YEAR { get; set; }
        public int TARGET_MONTH { get; set; }
        public string MONTH_NAME { get; set; }
        public string SKU_CODE { get; set; }
        public string SKU_NAME { get; set; }
        public string PACK_SIZE { get; set; }
        public decimal TARGET { get; set; }
        public decimal SALES { get; set; }
        public decimal ACHIV_PERCENT { get; set; }
        public decimal LastYearTotal { get; set; }
        public decimal Growth { get; set; }
    }

}