using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SalesAndDistributionSystem.Reporting.Areas.Target.models
{
    public class SalesSummary
    {
        public int Year { get; set; }
        public string Month { get; set; }
        public string CUSTOMER_CODE { get; set; }
        public string CUSTOMER_NAME { get; set; }

        public string TERRITORY_CODE { get; set; }
        public string TERRITORY_NAME { get; set; }

        public string MARKET_CODE { get; set; }
        public string MARKET_NAME { get; set; }

        public string PRODUCT_CODE { get; set; }
        public string PRODUCT_NAME { get; set; }

        public string SBU { get; set; }

        public decimal NET_SALE_QTY { get; set; }
        public decimal NET_SALE_AMT { get; set; }

        public decimal VALUE_GROWTH { get; set; }

        public decimal AVG_SALES_QTY { get; set; }
        public decimal AVG_SALE_VALUE { get; set; }

        public decimal HIGH_SALES_QTY { get; set; }
        public decimal HIGH_SALE_VALUE { get; set; }
        public string HIGH_MONTH { get; set; }

        public decimal LOW_SALES_QTY { get; set; }
        public decimal LOW_SALE_VALUE { get; set; }
        public string LOW_MONTH { get; set; }

        public decimal CUM_SALES_QTY { get; set; }
        public decimal CUM_SALE_VALUE { get; set; }

        public decimal LAST_YEAR_SALES_QTY { get; set; }
        public decimal LAST_YEAR_SALE_VALUE { get; set; }

        public decimal GROWTH_SALES_QTY { get; set; }
        public decimal GROWTH_SALE_VALUE { get; set; }
    }
}