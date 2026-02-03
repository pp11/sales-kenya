using NUnit.Framework.Internal.Execution;
using Oracle.ManagedDataAccess.Client;
using SalesAndDistributionSystem.Domain.Common;
using SalesAndDistributionSystem.Domain.Models.ReportModels.Common.ProductReports;
using SalesAndDistributionSystem.Reporting.Areas.Target.models;
using SalesAndDistributionSystem.Services.Common;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;

namespace SalesAndDistributionSystem.Reporting.Areas.Target.Data
{
    public class TargetReport
    {
        private readonly CommonServices commonServices = new CommonServices();
        public string GetPageHeaderReport_Query() => @"SELECT C.COMPANY_NAME, C.COMPANY_ADDRESS1 COMPANY_ADDRESS, R.REPORT_TITLE
FROM COMPANY_INFO C,REPORT_CONFIGURATION R
WHERE C.COMPANY_ID = :param1 AND R.REPORT_ID= :param2
GROUP BY C.COMPANY_NAME, C.COMPANY_ADDRESS1, R.REPORT_TITLE";
        public DataTable GetPageHeaderReport(ReportParams reportParameters)
        {
            var dt = commonServices.GetDataTable(ConfigurationManager.ConnectionStrings[reportParameters.DB_SECURITY].ConnectionString, GetPageHeaderReport_Query(), commonServices.AddParameter(new string[] { reportParameters.COMPANY_ID.ToString(), reportParameters.REPORT_ID.ToString() }));
            dt.Columns.Add("UNIT_NAME");
            dt.Columns.Add("DATE_FROM");
            dt.Columns.Add("DATE_TO");
            dt.Rows[0]["UNIT_NAME"] = reportParameters.UNIT_NAME;
            dt.Rows[0]["DATE_FROM"] = reportParameters.DATE_FROM;
            dt.Rows[0]["DATE_TO"] = reportParameters.DATE_TO;
            return dt;
        }
        //public DataTable TargetData(ReportParams reportParameters)
        //{
        //    string query = @" begin  :param1 := FN_MONTH_TARGET_REPORT ( :param2, :param3, :param4,:param5); end;";


        //    var parameters = new List<string> {
        //        OracleDbType.RefCursor.ToString(),
        //        reportParameters.COMPANY_ID.ToString(),
        //        reportParameters.YEAR,
        //        reportParameters.MONTH_CODE,
        //        reportParameters.MARKET_ID
        //        };

        //    return commonServices.GetDataTable(ConfigurationManager.ConnectionStrings[reportParameters.DB].ConnectionString, query, commonServices.AddParameter(parameters.ToArray()));
        //}


        //** Month Wise Target Report	47
        public DataTable TargetData(ReportParams reportParameters)
        {
            // Setting parameters
            reportParameters.DIVISION_ID =
                !string.IsNullOrEmpty(reportParameters.DIVISION_ID) && reportParameters.DIVISION_ID != "ALL" && reportParameters.DIVISION_ID != "undefined" && reportParameters.DIVISION_ID != "null"
                ? reportParameters.DIVISION_ID
                : "";

            reportParameters.REGION_ID =
                !string.IsNullOrEmpty(reportParameters.REGION_ID) && reportParameters.REGION_ID != "ALL" && reportParameters.REGION_ID != "undefined" && reportParameters.REGION_ID != "null"
                ? reportParameters.REGION_ID
                : "";

            reportParameters.AREA_ID =
                !string.IsNullOrEmpty(reportParameters.AREA_ID) && reportParameters.AREA_ID != "ALL" && reportParameters.AREA_ID != "undefined" && reportParameters.AREA_ID != "null"
                ? reportParameters.AREA_ID
                : "";

            reportParameters.TERRITORY_ID =
                !string.IsNullOrEmpty(reportParameters.TERRITORY_ID) && reportParameters.TERRITORY_ID != "ALL" && reportParameters.TERRITORY_ID != "undefined" && reportParameters.TERRITORY_ID != "null"
                ? reportParameters.TERRITORY_ID
                : "";

            reportParameters.MARKET_ID =
                !string.IsNullOrEmpty(reportParameters.MARKET_ID) && reportParameters.MARKET_ID != "ALL" && reportParameters.MARKET_ID != "undefined" && reportParameters.MARKET_ID != "null"
                ? reportParameters.MARKET_ID
                : "";
            reportParameters.SKU_CODE =
                !string.IsNullOrEmpty(reportParameters.SKU_CODE) && reportParameters.SKU_CODE != "ALL" && reportParameters.SKU_CODE != "undefined" && reportParameters.SKU_CODE != "null"
                ? reportParameters.SKU_CODE
                : "";

            string query = @" begin  :param1 := FN_RPT_MONTHLY_SOURCE_TARGET( :param2, :param3, TO_DATE(:param4, 'DD/MM/YYYY'),TO_DATE(:param5, 'DD/MM/YYYY'),:param6,:param7,:param8,:param9,:param10,:param11,:param12,:param13); end;";

            var parameters = new List<string> {
                OracleDbType.RefCursor.ToString(),
                reportParameters.COMPANY_ID.ToString(),
                "1",
                //reportParameters.MONTH_CODE,
                //reportParameters.YEAR,
                reportParameters.DATE_FROM,
                reportParameters.DATE_TO,
                reportParameters.DIVISION_ID,
                reportParameters.REGION_ID,
                reportParameters.AREA_ID,
                reportParameters.TERRITORY_ID,
                reportParameters.MARKET_ID,
                reportParameters.SKU_CODE,
                reportParameters.PRODUCT_SEASON_ID,
                reportParameters.Type == "true"? "1000000":"1"
                };

            return commonServices.GetDataTable(ConfigurationManager.ConnectionStrings[reportParameters.DB].ConnectionString, query, commonServices.AddParameter(parameters.ToArray()));


        }

        //** Target Vs Achievement (Details)	90
        public DataTable TargetVsAchiveDetailsReport(ReportParams reportParameters)
        {
            reportParameters.MARKET_CODE =
                !string.IsNullOrEmpty(reportParameters.MARKET_CODE) && reportParameters.MARKET_CODE != "ALL" && reportParameters.MARKET_CODE != "undefined" && reportParameters.MARKET_CODE != "null"
                ? reportParameters.MARKET_CODE
                : "";
            reportParameters.SKU_CODE =
                !string.IsNullOrEmpty(reportParameters.SKU_CODE) && reportParameters.SKU_CODE != "ALL" && reportParameters.SKU_CODE != "undefined" && reportParameters.SKU_CODE != "null"
                ? reportParameters.SKU_CODE
                : "";
            string query = @" begin  :param1 := FN_RPT_MKT_TARGET_SOURCE_DTL( :param2, :param3, TO_DATE(:param4, 'DD/MM/YYYY'),TO_DATE(:param5, 'DD/MM/YYYY'),:param6,:param7,:param8,:param9); end;";



            var parameters = new List<string> {
                OracleDbType.RefCursor.ToString(),
                reportParameters.COMPANY_ID.ToString(),
                "1",
                //reportParameters.MONTH_CODE,
                //reportParameters.YEAR,
                reportParameters.DATE_FROM,
                reportParameters.DATE_TO,
                reportParameters.MARKET_CODE,
                reportParameters.SKU_CODE,
                reportParameters.PRODUCT_SEASON_ID,
                reportParameters.Type == "true"? "1000000":"1"
                };

            return commonServices.GetDataTable(ConfigurationManager.ConnectionStrings[reportParameters.DB].ConnectionString, query, commonServices.AddParameter(parameters.ToArray()));
        }

        //** Product-wise Daily Sales/Ach.	49
        public DataTable ProductWiseDailySalesVsAch(ReportParams reportParameters)
        {
            reportParameters.MARKET_CODE =
                !string.IsNullOrEmpty(reportParameters.MARKET_CODE) && reportParameters.MARKET_CODE != "ALL" && reportParameters.MARKET_CODE != "undefined" && reportParameters.MARKET_CODE != "null"
                ? reportParameters.MARKET_CODE
                : "";
            reportParameters.SKU_CODE =
                !string.IsNullOrEmpty(reportParameters.SKU_CODE) && reportParameters.SKU_CODE != "ALL" && reportParameters.SKU_CODE != "undefined" && reportParameters.SKU_CODE != "null"
                ? reportParameters.SKU_CODE
                : "";
            // FIXED: Added :param9 and :param10 to the query
            string query = @"begin :param1 := FN_RPT_PROD_WISE_DAILY_SALES(:param2, :param3, TO_DATE(:param4, 'DD/MM/YYYY'), TO_DATE(:param5, 'DD/MM/YYYY'), :param6, :param7, :param8, :param9, :param10, :param11, :param12); end;";



            var parameters = new List<string> {
                OracleDbType.RefCursor.ToString(),
                reportParameters.COMPANY_ID.ToString(),
                reportParameters.UNIT_ID =="" || reportParameters.UNIT_ID == "undefined" || reportParameters.UNIT_ID == "NULL"?"1":reportParameters.UNIT_ID,
                reportParameters.DATE_FROM,
                reportParameters.DATE_TO,
                reportParameters.SKU_CODE,
                reportParameters.PRODUCT_SEASON_ID,
                reportParameters.Type == "true"? "1000000":"1",
                reportParameters.SBU_CODE ?? "ALL",  // Added: param9
                reportParameters.FOCUS_BRAND_STATUS ?? "Yes",  // Added: param10
                reportParameters.SALES_TYPE??"ALL",
                reportParameters.PRODUCT_TYPE_ID??"ALL",
            };

            return commonServices.GetDataTable(ConfigurationManager.ConnectionStrings[reportParameters.DB].ConnectionString, query, commonServices.AddParameter(parameters.ToArray()));
        }

        //** Sbu-wise Daily Sales/Ach.	49
        //** SBU Market-wise Daily Sales
        public DataTable SbuMarketWiseDailySale(ReportParams reportParameters)
        {
            // Handle SBU_CODE parameter - support multiple SBU codes separated by comma/semicolon
            reportParameters.SBU_CODE =
                !string.IsNullOrEmpty(reportParameters.SBU_CODE) &&
                reportParameters.SBU_CODE != "ALL" &&
                reportParameters.SBU_CODE != "undefined" &&
                reportParameters.SBU_CODE != "null"
                ? reportParameters.SBU_CODE
                : "";

            string query = @"BEGIN 
                        :param1 := FN_RPT_SBU_MARKET_SALES(
                            :param2, 
                            :param3, 
                            TO_DATE(:param4, 'DD/MM/YYYY'),
                            TO_DATE(:param5, 'DD/MM/YYYY'),
                            :param6,
                            :param7,
                            :param8,
                            :param9
                        ); 
                     END;";

            var parameters = new List<string> {
                OracleDbType.RefCursor.ToString(),
                reportParameters.COMPANY_ID.ToString(),
                reportParameters.UNIT_ID == "" || reportParameters.UNIT_ID == "undefined" || reportParameters.UNIT_ID == "NULL" ? "1" : reportParameters.UNIT_ID,
                reportParameters.DATE_FROM,  // vDATE parameter (single date)
                reportParameters.DATE_TO,  // vDATE parameter (single date)
                reportParameters.SBU_CODE, // Can be comma/semicolon separated like "SBU001,SBU002"
                reportParameters.PRODUCT_SEASON_ID,
                reportParameters.SALES_TYPE,
                reportParameters.PRODUCT_TYPE_ID
            };

            return commonServices.GetDataTable(
                ConfigurationManager.ConnectionStrings[reportParameters.DB].ConnectionString,
                query,
                commonServices.AddParameter(parameters.ToArray())
            );
        }

        //** SBU Market-wise Daily Sales
        public DataTable MonthlyProductWiseTvsA(ReportParams reportParameters)
        {
            // Oracle PL/SQL block calling the FN_RPT_MONTH_PROD_TAR_ACHIV function
            string query = @"
            BEGIN 
                :param1 := SPA_KENYA.FN_RPT_MONTH_PROD_TAR_ACHIV(
                    :param2,    -- vCOMPANY_ID
                    :param3,    -- vUNIT_ID
                    :param4,    -- vYEAR
                    :param5,    -- vMONTH_CODE
                    :param6,    -- vSKU_CODE
                    :param7     -- vSOURCE_ID
                ); 
            END;";
            var skuCode = string.IsNullOrEmpty(reportParameters.SKU_CODE)
              || reportParameters.SKU_CODE.Equals("undefined", StringComparison.OrdinalIgnoreCase)
              || reportParameters.SKU_CODE.Equals("null", StringComparison.OrdinalIgnoreCase)
              ? "ALL"
              : reportParameters.SKU_CODE;

            // Prepare parameters list (in order)
            var parameters = new List<string>
            {
                OracleDbType.RefCursor.ToString(),
                reportParameters.COMPANY_ID.ToString(),
                string.IsNullOrEmpty(reportParameters.UNIT_ID)
                    || reportParameters.UNIT_ID == "undefined"
                    || reportParameters.UNIT_ID == "NULL" ? "1" : reportParameters.UNIT_ID,
                reportParameters.YEAR.ToString(),
                reportParameters.MONTH_CODE,
                skuCode,   // clean version here
                "1"
            };


            // Execute and return DataTable
            return commonServices.GetDataTable(
                ConfigurationManager.ConnectionStrings[reportParameters.DB].ConnectionString,
                query,
                commonServices.AddParameter(parameters.ToArray())
            );
        }


        //** Target Vs Achievement (SUB Wise)	93
        public DataTable TargetVsSbuAchieveDetailsReport(ReportParams reportParameters)
        {
            string query = @" begin  :param1 := FN_RPT_SBU_TARGET_DETAILS ( :param2, :param3, TO_DATE(:param4, 'DD/MM/YYYY')); end;";


            var parameters = new List<string> {
                OracleDbType.RefCursor.ToString(),
                reportParameters.COMPANY_ID.ToString(),
                reportParameters.UNIT_ID =="" || reportParameters.UNIT_ID == "undefined" || reportParameters.UNIT_ID == "NULL"?"1":reportParameters.UNIT_ID,
                reportParameters.DATE_TO
                };

            return commonServices.GetDataTable(ConfigurationManager.ConnectionStrings[reportParameters.DB].ConnectionString, query, commonServices.AddParameter(parameters.ToArray()));
        }

        //** Target Vs Achievement (SUB Wise)- v.2	98
        public DataTable TargetVsSbuAchieveDetailsReportV2(ReportParams reportParameters)
        {
            string query = @" begin  :param1 := FN_RPT_PROD_SOURCE_TARGET ( :param2, :param3, TO_DATE(:param4, 'DD/MM/YYYY'),:param5); end;";
            var parameters = new List<string> {
                OracleDbType.RefCursor.ToString(),
                reportParameters.COMPANY_ID.ToString(),
                reportParameters.UNIT_ID =="" || reportParameters.UNIT_ID == "undefined" || reportParameters.UNIT_ID == "NULL"?"1":reportParameters.UNIT_ID,
                reportParameters.DATE_TO,
                reportParameters.PRODUCT_SEASON_ID
                };
            return commonServices.GetDataTable(ConfigurationManager.ConnectionStrings[reportParameters.DB].ConnectionString, query, commonServices.AddParameter(parameters.ToArray()));
        }
        public DataTable GetSalesRegisterReport(ReportParams reportParameters)
        {
            //string Query = GetSalesRegisterReport_Query();
            string Query = @"begin  :param1 := FN_DAILY_SOURCE_SALES_REPORT(TO_DATE(:param2, 'DD/MM/YYYY'), :param3, :param4,:param5); end;";

            //if (reportParameters.MST_ID != "undefined" && !String.IsNullOrWhiteSpace(reportParameters.MST_ID))
            //{
            //    Query = Query + " and M.MST_ID IN(" + reportParameters.MST_ID + ")";
            //}

            return commonServices.GetDataTable(ConfigurationManager.ConnectionStrings[reportParameters.DB].ConnectionString, Query, commonServices.AddParameter(new string[] { OracleDbType.RefCursor.ToString(), reportParameters.DATE_TO, "1", reportParameters.COMPANY_ID.ToString(), reportParameters.PRODUCT_SEASON_ID }));
        }

        //** Target Vs Achievement(M-SBU Summary)   91
        public DataTable TargetVsAchieveSummaryReport(ReportParams reportParameters)
        {
            reportParameters.MARKET_CODE =
                !string.IsNullOrEmpty(reportParameters.MARKET_CODE) && reportParameters.MARKET_CODE != "ALL" && reportParameters.MARKET_CODE != "undefined" && reportParameters.MARKET_CODE != "null"
                ? reportParameters.MARKET_CODE
                : "";
            reportParameters.SKU_CODE =
                !string.IsNullOrEmpty(reportParameters.SKU_CODE) && reportParameters.SKU_CODE != "ALL" && reportParameters.SKU_CODE != "undefined" && reportParameters.SKU_CODE != "null"
                ? reportParameters.SKU_CODE
                : "";
            string query = @" begin  :param1 := FN_RPT_MKT_SBU_TARGET_SOURCE( :param2,:param3, TO_DATE(:param4, 'DD/MM/YYYY'),TO_DATE(:param5, 'DD/MM/YYYY'),:param6,:param7,:param8,:param9); end;";
            var parameters = new List<string> {
                OracleDbType.RefCursor.ToString(),
                reportParameters.COMPANY_ID.ToString(),
                "1",
                //reportParameters.MONTH_CODE,
                //reportParameters.YEAR,
                reportParameters.DATE_FROM,
                reportParameters.DATE_TO,
                reportParameters.MARKET_CODE,
                reportParameters.SKU_CODE,
                reportParameters.PRODUCT_SEASON_ID,
                reportParameters.Type == "true"? "1000000":"1"
                };

            return commonServices.GetDataTable(ConfigurationManager.ConnectionStrings[reportParameters.DB].ConnectionString, query, commonServices.AddParameter(parameters.ToArray()));



            //string query = @" begin  :param1 := FN_RPT_TARGET_SUMMARY ( :param2, :param3, :param4,:param5,:param6,:param7); end;";

            //if(string.IsNullOrEmpty(reportParameters.MARKET_CODE) || reportParameters.MARKET_CODE.ToLower() == "undefined")
            //{
            //    reportParameters.MARKET_CODE = "ALL";
            //}

            //var parameters = new List<string> {
            //    OracleDbType.RefCursor.ToString(),
            //    reportParameters.COMPANY_ID.ToString(),
            //    "1",
            //    reportParameters.MONTH_CODE,
            //    reportParameters.YEAR,
            //    reportParameters.MARKET_CODE,
            //    ""
            //    };

            //return commonServices.GetDataTable(ConfigurationManager.ConnectionStrings[reportParameters.DB].ConnectionString, query, commonServices.AddParameter(parameters.ToArray()));
        }

        //** Target Vs Achievement (Employee)	99
        public DataTable TargetVsAchieveEmployeeReport(ReportParams reportParameters)
        {
            reportParameters.MARKET_CODE =
                !string.IsNullOrEmpty(reportParameters.MARKET_CODE) && reportParameters.MARKET_CODE != "ALL" && reportParameters.MARKET_CODE != "undefined" && reportParameters.MARKET_CODE != "null"
                ? reportParameters.MARKET_CODE
                : "";
            reportParameters.SKU_CODE =
                !string.IsNullOrEmpty(reportParameters.SKU_CODE) && reportParameters.SKU_CODE != "ALL" && reportParameters.SKU_CODE != "undefined" && reportParameters.SKU_CODE != "null"
                ? reportParameters.SKU_CODE
                : "";
            string query = @" begin  :param1 := FN_RPT_MKT_EMP_TARGET_SOURCE( :param2, :param3, TO_DATE(:param4, 'DD/MM/YYYY'),TO_DATE(:param5, 'DD/MM/YYYY'),:param6,:param7,:param8,:param9); end;";
            var parameters = new List<string> {
                OracleDbType.RefCursor.ToString(),
                reportParameters.COMPANY_ID.ToString(),
                "1",
                //reportParameters.MONTH_CODE,
                //reportParameters.YEAR,
                reportParameters.DATE_FROM,
                reportParameters.DATE_TO,
                reportParameters.MARKET_CODE,
                reportParameters.SKU_CODE,
                reportParameters.PRODUCT_SEASON_ID,
                reportParameters.Type == "true"? "1000000":"1"
                };

            return commonServices.GetDataTable(ConfigurationManager.ConnectionStrings[reportParameters.DB].ConnectionString, query, commonServices.AddParameter(parameters.ToArray()));
        }

        //** Product-wise Daily Sales/Ach.	76
        public DataTable TargetDetail(ReportParams reportParameters)
        {
            reportParameters.MARKET_CODE =
                !string.IsNullOrEmpty(reportParameters.MARKET_CODE) && reportParameters.MARKET_CODE != "ALL" && reportParameters.MARKET_CODE != "undefined" && reportParameters.MARKET_CODE != "null"
                ? reportParameters.MARKET_CODE
                : "";
            reportParameters.SKU_CODE =
                !string.IsNullOrEmpty(reportParameters.SKU_CODE) && reportParameters.SKU_CODE != "ALL" && reportParameters.SKU_CODE != "undefined" && reportParameters.SKU_CODE != "null"
                ? reportParameters.SKU_CODE
                : "";
            string query = @" begin  :param1 := FN_RPT_PROD_WISE_TAR_ACHI( :param2, :param3, TO_DATE(:param4, 'DD/MM/YYYY'),TO_DATE(:param5, 'DD/MM/YYYY'),:param6, :param7, :param8, :param9, :param10); end;";

            string[] GetparamByDate(string fromDate, string toDate)
            {
                var parameters = new List<string> {
                    OracleDbType.RefCursor.ToString(),
                    reportParameters.COMPANY_ID.ToString(),
                    reportParameters.UNIT_ID =="" || reportParameters.UNIT_ID == "undefined" || reportParameters.UNIT_ID == "NULL"?"1":reportParameters.UNIT_ID,
                    fromDate,
                    toDate,
                    reportParameters.SKU_CODE,
                    reportParameters.PRODUCT_SEASON_ID,
                    reportParameters.Type == "true"? "1000000":"1",
                    reportParameters.SALES_TYPE??"All",
                    reportParameters.PRODUCT_TYPE_ID
                };

                return parameters.ToArray();
            }

            var l1 = commonServices.GetDataTable(ConfigurationManager.ConnectionStrings[reportParameters.DB].ConnectionString,
                 query, commonServices.AddParameter(GetparamByDate(reportParameters.DATE_FROM, reportParameters.DATE_TO))).ToList<SalesData>();

            var dtArr1 = reportParameters.DATE_FROM.Split('/');
            var dt1 = dtArr1[0] + "/" + dtArr1[1] + "/" + (Convert.ToInt32(dtArr1[2]) - 1).ToString();

            var dtArr2 = reportParameters.DATE_TO.Split('/');
            var dt2 = dtArr2[0] + "/" + dtArr2[1] + "/" + (Convert.ToInt32(dtArr2[2]) - 1).ToString();

            var l2 = commonServices.GetDataTable(ConfigurationManager.ConnectionStrings[reportParameters.DB].ConnectionString,
                 query, commonServices.AddParameter(GetparamByDate(dt1, dt2))).ToList<SalesData>();

            foreach (var item in l1)
            {
                var lastYearSales = l2.Where(e => e.SKU_CODE == item.SKU_CODE
                    && e.PRODUCT_SEASON_NAME == item.PRODUCT_SEASON_NAME
                    && e.SBU_CODE == item.SBU_CODE
                    && e.MTYPE_GROUP == item.MTYPE_GROUP
                ).FirstOrDefault();

                if (lastYearSales != null)
                {
                    item.GROWTH = item.QTY_ACHIV_PERCENT - lastYearSales.QTY_ACHIV_PERCENT;
                }
                else
                {
                    continue;
                }
            }

            return l1.ToDataTable();
        }

        public DataTable GetInMarketSales(ReportParams reportParameters)
        {
            string Query = @"SELECT M.MST_ID,
       TO_CHAR(M.ENTRY_DATE,'DD/MM/YYYY') ENTRY_DATE,
       M.YEAR,
       M.MONTH_CODE,
       M.MARKET_ID,
       I.MARKET_NAME,
       M.MARKET_CODE,
       M.COMPANY_ID,
       M.UNIT_ID,
       M.ENTERED_BY,
       M.ENTERED_DATE,
       D.DTL_ID,
       D.SKU_ID,
       D.SKU_CODE,
       P.SKU_NAME,
       D.UNIT_TP,
       D.MRP,
       D.SALES_QTY,
       D.SALES_VALUE
    FROM IN_MARKET_SALES_MST M, IN_MARKET_SALES_DTL D, PRODUCT_INFO P, MARKET_INFO I 
    WHERE     D.MST_ID = M.MST_ID
    AND P.SKU_CODE = D.SKU_CODE
    AND M.MARKET_ID = I.MARKET_ID
    AND M.COMPANY_ID = :param1
    AND M.MARKET_ID = NVL ( :param2, M.MARKET_ID)
    AND M.MONTH_CODE = NVL ( :param3, M.MONTH_CODE)
    AND M.YEAR = NVL ( :param4, M.YEAR)";
            if (reportParameters.MST_ID != "undefined" && !String.IsNullOrWhiteSpace(reportParameters.MST_ID))
            {
                Query = Query + " and M.MST_ID IN(" + reportParameters.MST_ID + ")";
            }

            return commonServices.GetDataTable(ConfigurationManager.ConnectionStrings[reportParameters.DB].ConnectionString, Query, commonServices.AddParameter(new string[] { reportParameters.COMPANY_ID.ToString(), reportParameters.MARKET_ID, reportParameters.MONTH_CODE, reportParameters.YEAR }));

        }

        //public DataTable TargetSummary(ReportParams reportParameters)
        //{
        //    //Update_Customer_Stock(reportParameters.DB); 

        //    //string Query = @" begin  :param1 := FN_TARGET_SUMMARY_VIEW_RPT( :param2, :param3, :param4); end;";


        //     string Query = @" begin  :param1 := FN_TARGET_SUMMARY_VIEW_RPT( :param2, :param3, :param4,:param5, :param6, :param7,:param8, :param9); end;";

        //    reportParameters.DIVISION_ID = reportParameters.DIVISION_ID == "undefined" ? "0" : reportParameters.DIVISION_ID;
        //    reportParameters.REGION_ID = reportParameters.REGION_ID == "undefined" ? "0" : reportParameters.REGION_ID;
        //    reportParameters.AREA_ID = reportParameters.AREA_ID == "undefined" ? "0" : reportParameters.AREA_ID;
        //    reportParameters.MARKET_ID = reportParameters.MARKET_ID == "undefined" ? "0" : reportParameters.MARKET_ID;
        //    reportParameters.CUSTOMER_ID = reportParameters.CUSTOMER_ID == "undefined" ? "0" : reportParameters.CUSTOMER_ID;


        //    return commonServices.GetDataTable(ConfigurationManager.ConnectionStrings[reportParameters.DB].ConnectionString, Query, commonServices.AddParameter(new string[] { OracleDbType.RefCursor.ToString(), reportParameters.COMPANY_ID.ToString(), reportParameters.YEAR, reportParameters.MONTH_CODE,reportParameters.DIVISION_ID,reportParameters.REGION_ID,reportParameters.AREA_ID,reportParameters.MARKET_ID,reportParameters.CUSTOMER_ID }));

        //}

        //** Target Vs Achievement (Market Summary)	70
        public DataTable TargetSummary(ReportParams reportParameters)
        {
            reportParameters.MARKET_CODE =
                !string.IsNullOrEmpty(reportParameters.MARKET_CODE) && reportParameters.MARKET_CODE != "ALL" && reportParameters.MARKET_CODE != "undefined" && reportParameters.MARKET_CODE != "null"
                ? reportParameters.MARKET_CODE
                : "";
            reportParameters.SKU_CODE =
                !string.IsNullOrEmpty(reportParameters.SKU_CODE) && reportParameters.SKU_CODE != "ALL" && reportParameters.SKU_CODE != "undefined" && reportParameters.SKU_CODE != "null"
                ? reportParameters.SKU_CODE
                : "";
            string query = @" begin  :param1 := FN_RPT_MKT_TARGET_SOURCE_SMRY( :param2, :param3,  TO_DATE(:param4, 'DD/MM/YYYY'),TO_DATE(:param5, 'DD/MM/YYYY'),:param6,:param7,:param8,:param9); end;";
            var parameters = new List<string> {
                OracleDbType.RefCursor.ToString(),
                reportParameters.COMPANY_ID.ToString(),
                "1",
                reportParameters.DATE_FROM,
                reportParameters.DATE_TO,
                reportParameters.MARKET_CODE,
                reportParameters.SKU_CODE,
                reportParameters.PRODUCT_SEASON_ID,
                reportParameters.Type == "true"? "1000000":"1"
             };
            return commonServices.GetDataTable(ConfigurationManager.ConnectionStrings[reportParameters.DB].ConnectionString, query, commonServices.AddParameter(parameters.ToArray()));
        }
        public string ProductSourceName(ReportParams reportParameters)
        {
            string query = @"SELECT LISTAGG(PRODUCT_SEASON_NAME, ', ') WITHIN GROUP (ORDER BY PRODUCT_SEASON_NAME) AS PRODUCT_SEASON_NAMES
FROM PRODUCT_SEASON_INFO 
WHERE PRODUCT_SEASON_ID  IN (
                                SELECT REGEXP_SUBSTR(:param1, '[^,;]+', 1, LEVEL) AS value
                                FROM DUAL
                                CONNECT BY REGEXP_SUBSTR(:param1, '[^,;]+', 1, LEVEL) IS NOT NULL
                             )";
            var parameters = new List<string> {
                reportParameters.PRODUCT_SEASON_ID,
            };
            DataTable dataTable = commonServices.GetDataTable(ConfigurationManager.ConnectionStrings[reportParameters.DB].ConnectionString, query, commonServices.AddParameter(parameters.ToArray()));
            return dataTable.Rows.Count > 0 ? dataTable.Rows[0]["PRODUCT_SEASON_NAMES"].ToString() : string.Empty;
        }
        public string Update_Customer_Stock(string db)
        {

            List<QueryPattern> listOfQuery = new List<QueryPattern>();
            try
            {
                string truncate = @"TRUNCATE TABLE TEMP_CUSTOMER_STOCK";

                string Update_query = @"INSERT INTO TEMP_CUSTOMER_STOCK( CUSTOMER_CODE,PRODUCT_CODE,STOCK) 
                select customer_code,PRODUCT_CODE, SUM(NVL(passed_qty,0)) CUSTOMER_STOCK
                from   batch_wise_stock@dblink_spa_stl.squaregroup.com
                GROUP BY customer_code, PRODUCT_CODE";



                listOfQuery.Add(commonServices.AddQuery(truncate, commonServices.AddParameter(new string[] { })));
                listOfQuery.Add(commonServices.AddQuery(Update_query, commonServices.AddParameter(new string[] { })));
                commonServices.SaveChanges(ConfigurationManager.ConnectionStrings[db].ConnectionString, listOfQuery);

                return "1";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        public DataTable CustomerMarketSaleTrends(ReportParams reportParameters)
        {
            string query = @" begin  :param1 := FN_RPT_MAR_PROD_SALES_TREND(:param2, :param3, :param4, :param5,:param6,:param7); end;";

            string[] GetparamByYear(string year)
            {
                var parameters = new List<string> {
                    OracleDbType.RefCursor.ToString(),
                    reportParameters.COMPANY_ID.ToString(),
                    reportParameters.UNIT_ID.ToString(),
                    year.ToString(),
                    reportParameters.MARKET_CODE?.ToString()??"ALL",
                    reportParameters.SKU_CODE?.ToString()??"ALL",
                    reportParameters.PRODUCT_SEASON_ID?.ToString()??"ALL",
                };
                return parameters.ToArray();
            }

            var t1 = commonServices.GetDataTable(ConfigurationManager.ConnectionStrings[reportParameters.DB].ConnectionString, query,
                commonServices.AddParameter(GetparamByYear(reportParameters.YEAR))).ToList<TargetAchievementModel>();

            var t2 = commonServices.GetDataTable(ConfigurationManager.ConnectionStrings[reportParameters.DB].ConnectionString, query,
                commonServices.AddParameter(GetparamByYear((Convert.ToInt16(reportParameters.YEAR) - 1).ToString()))).ToList<TargetAchievementModel>();

            foreach (var item in t1)
            {
                var lastYearSales = t2.Where(e => e.TARGET_MONTH == item.TARGET_MONTH
                    && e.TERRITORY_CODE == item.TERRITORY_CODE
                    && e.MARKET_CODE == item.MARKET_CODE
                ).FirstOrDefault();

                if (lastYearSales != null)
                {
                    item.GROWTH = item.VALUE_ACHIV_PERCENT - lastYearSales.VALUE_ACHIV_PERCENT;
                }
                else
                {
                    continue;
                }
            }
            return t1.ToDataTable();
        }

        public DataTable ProductCustomerSaleTrends(ReportParams reportParameters)
        {
            string query = @" begin  :param1 := FN_RPT_CUST_PROD_SALES_TREND(:param2, :param3, :param4, :param5,:param6,:param7, :param8, :param9, :param10, :param11, :param12); end;";

            string[] GetparamByYear(string year)
            {
                var parameters = new List<string> {
                    OracleDbType.RefCursor.ToString(),
                    reportParameters.COMPANY_ID.ToString(),
                    reportParameters.UNIT_ID.ToString(),
                    year.ToString(),
                    reportParameters.MARKET_CODE?.ToString()??"ALL",
                    reportParameters.SKU_CODE?.ToString()??"ALL",
                    reportParameters.PRODUCT_SEASON_ID?.ToString()??"ALL",
                    reportParameters.CUSTOMER_CODE??"ALL",
                    reportParameters.SBU_CODE,
                    reportParameters.MONTH_CODE,
                    reportParameters.SALES_TYPE??"All",
                    reportParameters.PRODUCT_TYPE_ID??"All"
                };
                return parameters.ToArray();
            }

            var t1 = commonServices.GetDataTable(ConfigurationManager.ConnectionStrings[reportParameters.DB].ConnectionString, query,
                commonServices.AddParameter(GetparamByYear(reportParameters.YEAR))).ToList<ProductCustomerSalesTrend>();

            var t2 = commonServices.GetDataTable(ConfigurationManager.ConnectionStrings[reportParameters.DB].ConnectionString, query,
                commonServices.AddParameter(GetparamByYear((Convert.ToInt16(reportParameters.YEAR) - 1).ToString()))).ToList<ProductCustomerSalesTrend>();

            var month = Convert.ToInt16(reportParameters.MONTH_CODE);

            //t1 = t1.Where(e => e.TRAN_MONTH <= month).ToList();
            //t2 = t2.Where(e => e.TRAN_MONTH <= month).ToList();

            var uniqueProducts = t1.Select(e => new { e.SKU_CODE, e.CUSTOMER_CODE }).Distinct();

            var list = new List<SalesSummary>();

            foreach (var item in uniqueProducts)
            {
                var p = new SalesSummary();
                var product = t1.Where(e => e.SKU_CODE == item.SKU_CODE
                    && e.CUSTOMER_CODE == item.CUSTOMER_CODE
                    && e.TRAN_MONTH == month).FirstOrDefault();

                var lastYearSameMonth = t2.Where(e => e.SKU_CODE == item.SKU_CODE
                    && e.CUSTOMER_CODE == item.CUSTOMER_CODE
                    && e.TRAN_MONTH == month).FirstOrDefault();

                if (product != null)
                {
                    p.Year = product.TRAN_YEAR;
                    p.Month = product.MONTH_NAME.Trim();
                    p.CUSTOMER_CODE = product.CUSTOMER_CODE;
                    p.CUSTOMER_NAME = product.CUSTOMER_NAME;
                    p.TERRITORY_CODE = product.TERRITORY_CODE;
                    p.TERRITORY_NAME = product.TERRITORY_NAME;
                    p.MARKET_CODE = product.MARKET_CODE;
                    p.MARKET_NAME = product.MARKET_NAME;
                    p.PRODUCT_CODE = product.SKU_CODE;
                    p.PRODUCT_NAME = product.SKU_NAME;
                    p.SBU = product.SBU_NAME;
                    p.NET_SALE_QTY = product.NET_SALES_QTY;
                    p.NET_SALE_AMT = product.NET_SALES_VALUE;
                    //p.VALUE_GROWTH = product.
                    if (lastYearSameMonth != null && lastYearSameMonth.NET_SALES_VALUE != 0)
                    {
                        p.VALUE_GROWTH = (((product.NET_SALES_VALUE - lastYearSameMonth.NET_SALES_VALUE) / lastYearSameMonth.NET_SALES_VALUE) * 100);
                    }

                    list.Add(p);
                }
                //highest
                var orderedList = t1
                 .Where(e => e.SKU_CODE == item.SKU_CODE && e.CUSTOMER_CODE == item.CUSTOMER_CODE)
                 .OrderByDescending(e => e.NET_SALES_QTY);
                var highRecord = orderedList.FirstOrDefault();

                if (highRecord != null)
                {
                    p.HIGH_SALES_QTY = highRecord.NET_SALES_QTY;
                    p.HIGH_SALE_VALUE = highRecord.NET_SALES_VALUE;
                    p.HIGH_MONTH = highRecord.MONTH_NAME;
                }

                //lowest
                var lowRecord = orderedList.LastOrDefault();

                if (lowRecord != null)
                {
                    p.LOW_SALES_QTY = lowRecord.NET_SALES_QTY;
                    p.LOW_SALE_VALUE = lowRecord.NET_SALES_VALUE;
                    p.LOW_MONTH = lowRecord.MONTH_NAME;
                }

                //total
                p.CUM_SALES_QTY = t1.Where(e => e.SKU_CODE == item.SKU_CODE && e.CUSTOMER_CODE == item.CUSTOMER_CODE)
                    .Sum(e => e.NET_SALES_QTY);
                p.CUM_SALE_VALUE = t1.Where(e => e.SKU_CODE == item.SKU_CODE && e.CUSTOMER_CODE == item.CUSTOMER_CODE)
                    .Sum(e => e.NET_SALES_VALUE);

                //average
                p.AVG_SALES_QTY = (p.CUM_SALES_QTY / month);
                p.AVG_SALE_VALUE = (p.CUM_SALE_VALUE / month);

                //last year total upto current month
                p.LAST_YEAR_SALES_QTY = t2.Where(e => e.SKU_CODE == item.SKU_CODE
                    && e.CUSTOMER_CODE == item.CUSTOMER_CODE
                    && e.TRAN_MONTH <= month)
                    .Sum(e => e.NET_SALES_QTY);

                p.LAST_YEAR_SALE_VALUE = t2.Where(e => e.SKU_CODE == item.SKU_CODE
                    && e.CUSTOMER_CODE == item.CUSTOMER_CODE
                    && e.TRAN_MONTH <= month)
                    .Sum(e => e.NET_SALES_VALUE);

                if (p.LAST_YEAR_SALES_QTY != 0)
                    p.GROWTH_SALES_QTY = (((p.CUM_SALES_QTY - p.LAST_YEAR_SALES_QTY) / p.LAST_YEAR_SALES_QTY) * 100);
                if (p.LAST_YEAR_SALE_VALUE != 0)
                    p.GROWTH_SALE_VALUE = (((p.CUM_SALE_VALUE - p.LAST_YEAR_SALE_VALUE) / p.LAST_YEAR_SALE_VALUE) * 100);
            }

            return list.ToDataTable();
        }

        public DataTable ProductSaleTrends(ReportParams reportParameters)
        {
            string query = @" begin  :param1 := FN_RPT_MONTH_PROD_SALES_TREND(:param2, :param3, :param4, :param5,:param6,:param7, :param8, :param9, :param10, :param11); end;";

            string[] GetparamByYear(string year)
            {
                var parameters = new List<string> {
                    OracleDbType.RefCursor.ToString(),
                    reportParameters.COMPANY_ID.ToString(),
                    reportParameters.UNIT_ID.ToString(),
                    year.ToString(),
                    reportParameters.MARKET_CODE?.ToString()??"ALL",
                    reportParameters.TERRITORY_CODE?.ToString()??"ALL",
                    reportParameters.SKU_CODE?.ToString()??"ALL",
                    reportParameters.SBU_CODE?.ToString()??"",
                    reportParameters.FIGURE_TYPE?.ToString()??"",
                    reportParameters.SALES_TYPE??"All",
                    reportParameters.PRODUCT_TYPE_ID,
                };
                return parameters.ToArray();
            }

            var t1 = commonServices.GetDataTable(ConfigurationManager.ConnectionStrings[reportParameters.DB].ConnectionString, query,
                    commonServices.AddParameter(GetparamByYear(reportParameters.YEAR))).ToList<SalesTargetModel>();

            var t2 = commonServices.GetDataTable(ConfigurationManager.ConnectionStrings[reportParameters.DB].ConnectionString, query,
                    commonServices.AddParameter(GetparamByYear((Convert.ToInt32(reportParameters.YEAR) - 1).ToString()))).ToList<SalesTargetModel>();

            var month = Convert.ToInt32(reportParameters.MONTH_CODE);

            t1 = t1.Where(e => e.TARGET_MONTH <= month).ToList();
            t2 = t2.Where(e => e.TARGET_MONTH <= month).ToList();

            string[] months = new[]
            {
                "January", "February", "March", "April", "May", "June",
                "July", "August", "September", "October", "November", "December"
            };

            var uniqueProducts = t1.Select(e => e.SKU_CODE).Distinct();

            var properties = typeof(ProductSalesTrandModel).GetProperties();

            var list = new List<ProductSalesTrandModel>();
            foreach (var item in uniqueProducts)
            {
                var p = new ProductSalesTrandModel();
                var product = t1.Where(e => e.SKU_CODE == item).FirstOrDefault();

                p.SKU_CODE = product.SKU_CODE;
                p.SKU_NAME = product.SKU_NAME;
                p.PACK_SIZE = product.PACK_SIZE;

                for (int i = 0; i < 12; i++)
                {
                    var data = t1.Where(x => x.SKU_CODE == p.SKU_CODE && x.TARGET_MONTH == (i + 1)).FirstOrDefault();
                    properties.Where(e => e.Name == months[i]).First().SetValue(p, data?.SALES ?? 0);

                    var data2 = t2.Where(x => x.SKU_CODE == p.SKU_CODE && x.TARGET_MONTH == (i + 1)).FirstOrDefault();
                    properties.Where(e => e.Name == months[i]+"L").First().SetValue(p, data2?.SALES ?? 0);
                }

                p.Total = t1.Where(x => x.SKU_CODE == p.SKU_CODE).Sum(e => e.SALES);
                p.LastYearTotal = t2.Where(x => x.SKU_CODE == p.SKU_CODE
                    && x.TARGET_MONTH <= DateTime.Now.Month).Sum(e => e.SALES);

                if (p.LastYearTotal > 0)
                {
                    p.Growth = (((p.Total - p.LastYearTotal) / p.LastYearTotal) * 100).ToString("#.00");
                }

                list.Add(p);
            }

            return list.ToDataTable();
        }
    }
}