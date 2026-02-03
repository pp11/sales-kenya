using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SalesAndDistributionSystem.Reporting.Areas.Target.models
{
    public class TargetAchievementModel
    {
        public int? TARGET_YEAR { get; set; }
        public int? TARGET_MONTH { get; set; }
        public string MONTH_NAME { get; set; }
        public int? TERRITORY_ID { get; set; }
        public string TERRITORY_CODE { get; set; }
        public string TERRITORY_NAME { get; set; }
        public int? MARKET_ID { get; set; }
        public string MARKET_CODE { get; set; }
        public string MARKET_NAME { get; set; }
        public decimal? NET_TARGET_VALUE { get; set; }
        public decimal? TARGET_QTY { get; set; }
        public decimal? SALES_VALUE { get; set; }
        public decimal? SALES_QTY { get; set; }
        public decimal? VALUE_ACHIV_PERCENT { get; set; }
        public decimal? QTY_ACHIV_PERCENT { get; set; }
        public decimal? GROWTH { get; set; }
    }
}