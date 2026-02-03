using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SalesAndDistributionSystem.Reporting.Areas.Target.models
{
    public class ProductCustomerSalesTrend
    {
        public int TRAN_YEAR { get; set; }
        public int TRAN_MONTH { get; set; }
        public string MONTH_NAME { get; set; }

        public int CUSTOMER_ID { get; set; }
        public string CUSTOMER_CODE { get; set; }
        public string CUSTOMER_NAME { get; set; }

        public int TERRITORY_ID { get; set; }
        public string TERRITORY_CODE { get; set; }
        public string TERRITORY_NAME { get; set; }

        public int MARKET_ID { get; set; }
        public string MARKET_CODE { get; set; }
        public string MARKET_NAME { get; set; }

        public string SKU_CODE { get; set; }
        public string SKU_NAME { get; set; }
        public string PACK_SIZE { get; set; }

        public string SBU_NAME { get; set; }

        public decimal NET_SALES_QTY { get; set; }
        public decimal NET_SALES_VALUE { get; set; }
    }
}