using Microsoft.Reporting.WebForms;
using Oracle.ManagedDataAccess.Client;
using SalesAndDistributionSystem.Domain.Models.ReportModels.Common.ProductReports;
using SalesAndDistributionSystem.Services.Common;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;

namespace SalesAndDistributionSystem.Reporting.Areas.SalesAndDistribution.Data
{
    public class MasterReport
    {
        private readonly CommonServices commonServices = new CommonServices();

        //---------------Query Part--------------------------------
        private string GetPageHeaderReport_Query() => @"SELECT C.COMPANY_NAME, C.COMPANY_ADDRESS1 COMPANY_ADDRESS, R.REPORT_TITLE
FROM COMPANY_INFO C,REPORT_CONFIGURATION R
WHERE C.COMPANY_ID = :param1 AND R.REPORT_ID= :param2
GROUP BY C.COMPANY_NAME, C.COMPANY_ADDRESS1, R.REPORT_TITLE";
        private string GetProductReport_Query() => @"SELECT ROW_NUMBER () OVER (ORDER BY P.SKU_ID ASC) AS Serial,
       SKU_ID,
       SKU_CODE,
       SKU_NAME,
       SKU_NAME_BANGLA,
       PACK_SIZE,
       PRODUCT_TYPE_ID,
       PRIMARY_PRODUCT_ID,
       BRAND_ID,
       CATEGORY_ID,
       BASE_PRODUCT_ID,
       GROUP_ID,
       PRODUCT_SEASON_ID,
       QTY_PER_PACK,
       WEIGHT_PER_PACK,
       WEIGHT_UNIT,
       SHIPPER_QTY,
       SHIPPER_WEIGHT,
       SHIPPER_WEIGHT_UNIT,
       SHIPPER_VOLUME,
       SHIPPER_VOLUME_UNIT,
       PACK_UNIT,
       PACK_VALUE,
       STORAGE_ID,
       FONT_COLOR,
       COMPANY_ID,
       UNIT_ID,
       PRODUCT_STATUS,
       REMARKS
  FROM PRODUCT_INFO P";
        //private string GetProductBounusReport_Query() => @"begin  :param1 := fn_product_bonus_report(:param2); end;";
        private string GetProductBounusReport_Query() => @"begin  :param1 := FN_DATE_WISE_BONUS_REPORT(TO_DATE(:param2, 'DD/MM/YYYY'), TO_DATE(:param3, 'DD/MM/YYYY'),:param4); end;";
        private string GetProductBounusReportLine_Query() => @"begin  :param1 := FN_DATE_WISE_BONUS_LINE_REPORT(TO_DATE(:param2, 'DD/MM/YYYY'), TO_DATE(:param3, 'DD/MM/YYYY'),:param4); end;";
        private string GetComboBounusReport_Query() => @"begin  :param1 := fn_combo_bonus_report(:param2); end;";
        private string GetProductPriceInformationReport_Query() => @"SELECT *FROM VW_PRODUCT_PRICE P";
        //private string GetCustomerInfoReport_Query() => @"select *from VW_LOCATION_FOR_ORDER O ORDER BY O.DIVISION_ID, O.REGION_ID, O.AREA_ID, O.TERRITORY_ID, O.MARKET_ID, O.CUSTOMER_ID";        
        private string GetCustomerRelationReport_Query() => @"SELECT C.MARKET_ID,
       C.MARKET_CODE,
       C.MARKET_NAME,
       C.CUSTOMER_ID,
       C.CUSTOMER_CODE,
       C.CUSTOMER_NAME,
       C.CUSTOMER_ADDRESS,
       C.CUSTOMER_STATUS,
       C.DISCOUNT_PER,
       C.CUSTOMER_TYPE_CODE,
       C.CUSTOMER_TYPE_NAME,
       L.DIVISION_ID,
       L.DIVISION_CODE,
       L.DIVISION_NAME,
       L.REGION_ID,
       L.REGION_CODE,
       L.REGION_NAME,
       L.AREA_ID,
       L.AREA_CODE,
       L.AREA_NAME,
       L.TERRITORY_ID,
       L.TERRITORY_CODE,
       L.TERRITORY_NAME
  FROM VW_MARKET_CUSTOMER_RELATION C
  LEFT OUTER JOIN VW_LOCATION_RELATION L ON C.MARKET_ID = L.MARKET_ID
  WHERE L.DIVISION_ID=NVL(:param1,L.DIVISION_ID) AND L.REGION_ID=NVL(:param2,L.REGION_ID) AND L.AREA_ID=NVL(:param3,L.AREA_ID)
  AND L.TERRITORY_ID=NVL(:param4,L.TERRITORY_ID) AND C.MARKET_ID=NVL(:param5,C.MARKET_ID) AND C.CUSTOMER_ID=NVL(:param6,C.CUSTOMER_ID)
  ORDER BY L.DIVISION_ID, L.REGION_ID, L.AREA_ID, L.TERRITORY_ID,C.MARKET_ID,C.CUSTOMER_ID";
        private string GetCustomerPriceReport_Query() => @"SELECT M.CUSTOMER_CODE,
         M.CUSTOMER_ID,
         M.CUSTOMER_PRICE_MSTID,
         D.CUSTOMER_PRICE_DTLID,
         TO_CHAR(M.EFFECT_END_DATE, 'DD/MM/YYYY') EFFECT_END_DATE,
         TO_CHAR(M.EFFECT_START_DATE, 'DD/MM/YYYY') EFFECT_START_DATE,
         TO_CHAR(M.ENTERED_DATE, 'DD/MM/YYYY HH:MI:SS AM') ENTERED_DATE,
         TO_CHAR(M.UPDATED_DATE, 'DD/MM/YYYY HH:MI:SS AM') UPDATED_DATE,
         M.REMARKS,
         D.ADD_COMMISSION1,
         D.ADD_COMMISSION2,
         D.COMMISSION_FLAG,
         D.COMMISSION_TYPE,
         D.COMMISSION_VALUE,
         D.CUSTOMER_PRICE_DTLID,
         D.PRICE_FLAG,
         D.SKU_CODE,
         P.SKU_NAME,
         P.PACK_SIZE,
         D.SKU_PRICE,
         D.SKU_VAT,
         D.STATUS,
         U.COMPANY_NAME,
         U.UNIT_NAME,
         R.CUSTOMER_NAME,
         I.CUSTOMER_TYPE_NAME,
         P.BASE_UNIT_VAL,
         P.BASE_UOM,
         D.UNIT_TP,
         D.UNIT_VAT
    FROM CUSTOMER_SKU_PRICE_MST M
         INNER JOIN CUSTOMER_SKU_PRICE_DTL D ON D.CUSTOMER_PRICE_MSTID = M.CUSTOMER_PRICE_MSTID
         INNER JOIN CUSTOMER_INFO R ON R.CUSTOMER_ID = M.CUSTOMER_ID
         INNER JOIN PRODUCT_INFO P ON P.SKU_ID = D.SKU_ID
         INNER JOIN COMPANY_INFO U  ON U.UNIT_ID = M.UNIT_ID AND U.COMPANY_ID = M.COMPANY_ID
         LEFT OUTER JOIN CUSTOMER_TYPE_INFO I ON I.CUSTOMER_TYPE_ID = R.CUSTOMER_TYPE_ID
   WHERE M.COMPANY_ID = :param1
         AND M.UNIT_ID = NVL ( :param2, M.UNIT_ID)
         AND M.CUSTOMER_ID = NVL ( :param3, M.CUSTOMER_ID)
   ORDER BY  R.CUSTOMER_NAME, M.CUSTOMER_PRICE_MSTID, D.CUSTOMER_PRICE_DTLID";
        private string GetCreditPolicyReport_Query() => @"SELECT A.COMPANY_ID,
       B.COMPANY_NAME,
       A.UNIT_ID,
       B.UNIT_NAME,
       A.CUSTOMER_ID,
       A.CUSTOMER_CODE,
       C.CUSTOMER_NAME,
       C.CUSTOMER_ADDRESS,
       A.EFFECT_START_DATE,
       A.EFFECT_END_DATE,
       A.CREDIT_LIMIT,
       A.CREDIT_DAYS,
       A.STATUS
 FROM CREDIT_INFO A
 LEFT OUTER JOIN COMPANY_INFO B ON A.COMPANY_ID= B.COMPANY_ID AND A.UNIT_ID = B.UNIT_ID
 LEFT OUTER JOIN CUSTOMER_INFO C ON A.CUSTOMER_CODE= C.CUSTOMER_CODE
 WHERE A.COMPANY_ID = :param1 AND A.UNIT_ID = NVL(:param2,A.UNIT_ID) AND A.CUSTOMER_ID = NVL ( :param3, A.CUSTOMER_ID) ORDER BY C.CUSTOMER_NAME";
        private string GetCustomerInfoReport_Query() => @"SELECT C.CUSTOMER_CODE,
         C.CUSTOMER_NAME,
         C.PROPRIETOR_NAME,
         C.CUSTOMER_ADDRESS,
         C.SHIPPING_ADDRESS,
         C.CUSTOMER_CONTACT,
         C.BIN_NO,
         C.TIN_NO,
         C.CUSTOMER_EMAIL,
         T.CUSTOMER_TYPE_NAME,
         C.CUSTOMER_STATUS
    FROM CUSTOMER_INFO C
    LEFT OUTER JOIN CUSTOMER_TYPE_INFO T ON C.CUSTOMER_TYPE_ID=T.CUSTOMER_TYPE_ID
   WHERE     C.COMPANY_ID = NVL ( :param1, C.COMPANY_ID)
         AND C.CUSTOMER_ID = NVL ( :param2, C.CUSTOMER_ID)
ORDER BY C.COMPANY_ID, C.UNIT_ID, C.CUSTOMER_NAME";
        private string GetLocationReport_Query() => @"SELECT DISTINCT  O.DIVISION_ID, O.DIVISION_CODE, 
   O.DIVISION_NAME, O.REGION_ID, O.REGION_CODE, 
   O.REGION_NAME, O.AREA_ID, O.AREA_CODE, 
   O.AREA_NAME, O.TERRITORY_ID, O.TERRITORY_CODE, 
   O.TERRITORY_NAME, O.MARKET_ID, O.MARKET_CODE, 
   O.MARKET_NAME
   from VW_LOCATION_RELATION O 
WHERE O.DIVISION_ID=NVL(:param1,O.DIVISION_ID) AND O.REGION_ID=NVL(:param2,O.REGION_ID) AND O.AREA_ID=NVL(:param3,O.AREA_ID)
 AND O.TERRITORY_ID=NVL(:param4,O.TERRITORY_ID) AND O.MARKET_ID=NVL(:param5,O.MARKET_ID) ORDER BY O.DIVISION_NAME,O.REGION_NAME,O.REGION_NAME,O.AREA_NAME,O.MARKET_NAME";
        //private string GetProductBounusReport_Query() => @"select A.PRODUCT_BONUS_MST_ID,
        //                   A.BONUS_NAME,
        //                   A.EFFECT_START_DATE,
        //                   A.EFFECT_END_DATE,
        //                   A.LOCATION_TYPE,       
        //                   A.SKU_CODE DEC_SKU_CODE,
        //                   FN_SKU_NAME(A.COMPANY_ID,A.SKU_ID) DEC_SKU_NAME,
        //                   FN_PACK_SIZE(A.COMPANY_ID,A.SKU_ID)DEC_PACK_SIZE,
        //                   A.STATUS,
        //                   A.REMARKS,

        //                   B.LOCATION_CODE,
        //                   FN_LOCATION_NAME(A.COMPANY_ID,A.LOCATION_TYPE,B.LOCATION_ID) LOCATION_NAME, 
        //                   B.STATUS LOCATION_STATUS,      
        //                   C.PRODUCT_BONUS_DTL_ID,
        //                   C.PRODUCT_BONUS_SLAB_TYPE,
        //                   C.SLAB_QTY,
        //                   C.PRODUCT_BONUS_TYPE,       
        //                   C.PRODUCT_BONUS_SKU_CODE BONUS_SKU_CODE,
        //                   FN_SKU_NAME(A.COMPANY_ID,C.PRODUCT_BONUS_SKU_ID)BONUS_SKU_NAME,
        //                   FN_PACK_SIZE(A.COMPANY_ID,C.PRODUCT_BONUS_SKU_ID)BONUS_PACK_SIZE,       
        //                   C.CALCULATION_TYPE,
        //                   C.PRODUCT_BONUS_QTY,
        //                   C.DISCOUNT_PCT,
        //                   C.DISCOUNT_VAL,
        //                   GIFT_ITEM_NAME(A.COMPANY_ID,C.GIFT_ITEM_ID)GIFT_ITEM_NAME,
        //                   C.GIFT_QTY
        //            from PRODUCT_BONUS_MST A, PRODUCT_BONUS_LOCATION  B, PRODUCT_BONUS_DTL C
        //            WHERE A.PRODUCT_BONUS_MST_ID=B.PRODUCT_BONUS_MST_ID
        //            AND   A.PRODUCT_BONUS_MST_ID=C.PRODUCT_BONUS_MST_ID
        //            ";


        //private string GetComboBounusReport_Query() => @"select A.BONUS_MST_ID,
        //                   A.BONUS_NAME,
        //                   A.EFFECT_START_DATE,
        //                   A.EFFECT_END_DATE,
        //                   A.LOCATION_TYPE,       
        //                   A.STATUS,
        //                   A.REMARKS,
        //                   A.ENTRY_DATE,
        //                   B.BONUS_LOCATION_ID,
        //                   B.LOCATION_CODE,
        //                   FN_LOCATION_NAME(A.COMPANY_ID,A.LOCATION_TYPE,B.LOCATION_ID) LOCATION_NAME, 
        //                   B.STATUS LOCATION_STATUS,      
        //                   C.BONUS_DTL_ID,
        //                   C.BONUS_SLAB_TYPE,
        //                   C.SLAB_QTY,
        //                   C.BONUS_TYPE,       
        //                   C.BONUS_SKU_CODE,
        //                   FN_SKU_NAME(A.COMPANY_ID,C.BONUS_SKU_ID) BONUS_SKU_NAME,
        //                   FN_PACK_SIZE(A.COMPANY_ID,C.BONUS_SKU_ID) BONUS_PACK_SIZE,       
        //                   C.CALCULATION_TYPE,
        //                   C.BONUS_QTY,
        //                   C.DISCOUNT_PCT,
        //                   C.DISCOUNT_VAL,
        //                   GIFT_ITEM_NAME(A.COMPANY_ID,C.GIFT_ITEM_ID) GIFT_ITEM_NAME,
        //                   C.GIFT_QTY,
        //                   D.BONUS_DECLARE_ID,
        //                   D.SKU_CODE DEC_SKU_CODE,
        //                   FN_SKU_NAME(A.COMPANY_ID,D.SKU_ID) DEC_SKU_NAME,
        //                   FN_PACK_SIZE(A.COMPANY_ID,D.SKU_ID) DEC_PACK_SIZE,
        //                   D.GROUP_ID,
        //                   D.BRAND_ID,
        //                   D.BASE_PRODUCT_ID,
        //                   D.STATUS DEC_STATUS
        //            from BONUS_MST A, BONUS_LOCATION  B, BONUS_DTL C, BONUS_DECLARE_PRODUCT D
        //            WHERE A.BONUS_MST_ID=B.BONUS_MST_ID
        //            AND   A.BONUS_MST_ID=C.BONUS_MST_ID AND D.BONUS_MST_ID=A.BONUS_MST_ID";
        //------Execution Part------------------------
        public DataTable GetProductReport()
        {
            return commonServices.GetDataTable(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, GetProductReport_Query(), commonServices.AddParameter(new string[] { }));
        }
        public DataTable GetComboBonusReport(ReportParams reportParameters)
        {
            return commonServices.GetDataTable(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString, GetComboBounusReport_Query(), commonServices.AddParameter(new string[] { OracleDbType.RefCursor.ToString(), reportParameters.PRODUCT_BONUS_MST_ID }));
        }
        public DataTable GetProductBonusReport(ReportParams reportParameters)
        {
            return commonServices.GetDataTable(ConfigurationManager.ConnectionStrings[reportParameters.DB].ConnectionString, "begin  :param1 := FN_BONUS_REPORT(:param2, :param3); end;", commonServices.AddParameter(new string[] { OracleDbType.RefCursor.ToString(),  reportParameters.PRODUCT_BONUS_MST_ID == "ALL" || reportParameters.PRODUCT_BONUS_MST_ID == "undefined" ? "" : reportParameters.PRODUCT_BONUS_MST_ID, reportParameters.SKU_ID == "ALL" || reportParameters.SKU_ID == "undefined" ? "" : reportParameters.SKU_ID }));
        }
        public DataTable GetProductBonusDateRangeReport(ReportParams reportParameters)
        {
            return commonServices.GetDataTable(ConfigurationManager.ConnectionStrings[reportParameters.DB].ConnectionString, GetProductBounusReport_Query(), commonServices.AddParameter(new string[] { OracleDbType.RefCursor.ToString(), reportParameters.DATE_FROM, reportParameters.DATE_TO, reportParameters.SKU_ID == "ALL" || reportParameters.SKU_ID == "undefined" ? "" : reportParameters.SKU_ID }));
        }
        public DataTable GetProductBonusLineReport(ReportParams reportParameters)
        {
            return commonServices.GetDataTable(ConfigurationManager.ConnectionStrings[reportParameters.DB].ConnectionString, "begin  :param1 := FN_BONUS_LINE_REPORT(:param2, :param3); end;", commonServices.AddParameter(new string[] { OracleDbType.RefCursor.ToString(), reportParameters.PRODUCT_BONUS_MST_ID == "ALL" || reportParameters.PRODUCT_BONUS_MST_ID == "undefined" ? "" : reportParameters.PRODUCT_BONUS_MST_ID, reportParameters.SKU_ID == "ALL" || reportParameters.SKU_ID == "undefined" ? "" : reportParameters.SKU_ID }));

        }
        public DataTable GetProductBonusLineDateRangeReport(ReportParams reportParameters)
        {
            return commonServices.GetDataTable(ConfigurationManager.ConnectionStrings[reportParameters.DB].ConnectionString, GetProductBounusReportLine_Query(), commonServices.AddParameter(new string[] { OracleDbType.RefCursor.ToString(), reportParameters.DATE_FROM, reportParameters.DATE_TO, reportParameters.SKU_ID == "ALL" || reportParameters.SKU_ID == "undefined" ? "" : reportParameters.SKU_ID }));
        }

        public DataTable GetProductPriceInformationReport(ReportParams reportParameters)
        {
            string Query = GetProductPriceInformationReport_Query() + " WHERE P.COMPANY_ID=" + reportParameters.COMPANY_ID;

            if (reportParameters.BRAND_ID != null && reportParameters.BRAND_ID != "" && reportParameters.BRAND_ID != "undefined")
            {
                Query = Query + " AND p.BRAND_ID in (" + reportParameters.BRAND_ID + ")";
            }
            if (reportParameters.CATEGORY_ID != null && reportParameters.CATEGORY_ID != "" && reportParameters.CATEGORY_ID != "undefined")
            {
                Query = Query + " AND p.CATEGORY_ID in (" + reportParameters.CATEGORY_ID + ")";
            }
            if (reportParameters.BASE_PRODUCT_ID != null && reportParameters.BASE_PRODUCT_ID != "" && reportParameters.BASE_PRODUCT_ID != "undefined")
            {
                Query = Query + " AND p.BASE_PRODUCT_ID in (" + reportParameters.BASE_PRODUCT_ID + ")";
            }
            if (reportParameters.GROUP_ID != null && reportParameters.GROUP_ID != "" && reportParameters.GROUP_ID != "undefined")
            {
                Query = Query + " AND p.GROUP_ID in (" + reportParameters.GROUP_ID + ")";
            }
            if (reportParameters.PRODUCT_SEASON_ID != null && reportParameters.PRODUCT_SEASON_ID != "" && reportParameters.PRODUCT_SEASON_ID != "undefined")
            {
                Query = Query + " AND p.PRODUCT_SEASON_ID in (" + reportParameters.PRODUCT_SEASON_ID + ")";
            }
            if (reportParameters.PRIMARY_PRODUCT_ID != null && reportParameters.PRIMARY_PRODUCT_ID != "" && reportParameters.PRIMARY_PRODUCT_ID != "undefined")
            {
                Query = Query + " AND p.PRIMARY_PRODUCT_ID in (" + reportParameters.PRIMARY_PRODUCT_ID + ")";
            }
            if (reportParameters.PRODUCT_TYPE_ID != null && reportParameters.PRIMARY_PRODUCT_ID != "" && reportParameters.PRIMARY_PRODUCT_ID != "undefined")
            {

                Query = Query + " AND p.PRODUCT_TYPE_ID in (" + reportParameters.PRODUCT_TYPE_ID + ")";
            }
            if (reportParameters.SKU_ID != "ALL" && reportParameters.SKU_ID != null && reportParameters.SKU_ID != "" && reportParameters.SKU_ID != "undefined")
            {
                Query = Query + " AND p.SKU_ID in (" + reportParameters.SKU_ID + ")";
            }
            Query = Query + " Order By p.SKU_NAME,p.SKU_CODE";
            return commonServices.GetDataTable(ConfigurationManager.ConnectionStrings[reportParameters.DB].ConnectionString, Query, commonServices.AddParameter(new string[] { }));
        }


        public DataTable GetProductInformationReport(ReportParams reportParameters)
        {
            string Query = @"SELECT C.SKU_CODE,
       C.SAP_SKU_CODE,
       C.SKU_NAME,
       C.PACK_SIZE,
       C.THERAPEUTIC_CODE,
       T.THERAPEUTIC_NAME,
       C.GENERIC_CODE,
       M.GENERIC_NAME,
       C.GROUP_CODE,
       G.GROUP_NAME,
       C.PRODUCT_TYPE_CODE,
       C.STORAGE_ID,
       C.HS_CODE,
       C.BASE_UNIT_VAL,
       C.BASE_UOM,
       C.QTY_PER_PACK,
       C.PACK_UOM,
       C.PRODUCT_STATUS,
       P.SBU_CODE,
       P.UNIT_TP,
       P.UNIT_VAT,
       P.SUPP_TAX,
       P.MRP,
       P.EMPLOYEE_PRICE,
       P.VAT_TYPE_CODE,
       (SELECT LISTAGG(MTYPE_CODE ||'-' || PRODUCT_MARKET_GROUP, ', ') WITHIN GROUP (ORDER BY MTYPE_CODE) AS MARKET_MAPPING FROM PRODUCT_MARKET_GROUP_MAPPING WHERE SKU_CODE=C.SKU_CODE GROUP BY SKU_CODE) MARKET_MAPPING
       FROM  PRODUCT_INFO C
       LEFT OUTER JOIN  VW_PRODUCT_PRICE P ON C.SKU_ID=P.SKU_ID
       LEFT OUTER JOIN  GROUP_INFO G ON G.GROUP_CODE= C.GROUP_CODE
       LEFT OUTER JOIN  THERAPEUTIC_INFO T  ON T.THERAPEUTIC_CODE= C.THERAPEUTIC_CODE
       LEFT OUTER JOIN  GENERIC_INFO M ON M.GENERIC_CODE= C.GENERIC_CODE
       LEFT OUTER JOIN  BRAND_INFO B ON C.BRAND_CODE= B.BRAND_CODE
       LEFT OUTER JOIN  CATEGORY_INFO G ON C.CATEGORY_CODE= G.CATEGORY_CODE
       LEFT OUTER JOIN  PRODUCT_TYPE_INFO T ON C.PRODUCT_TYPE_CODE  = T.PRODUCT_TYPE_CODE
       WHERE C.COMPANY_ID=:param1 
        ";

            if (reportParameters.BRAND_ID != null && reportParameters.BRAND_ID != "" && reportParameters.BRAND_ID != "undefined")
            {
                Query = Query + " AND B.BRAND_ID in (" + reportParameters.BRAND_ID + ")";
            }
            if (reportParameters.CATEGORY_ID != null && reportParameters.CATEGORY_ID != "" && reportParameters.CATEGORY_ID != "undefined")
            {
                Query = Query + " AND G.CATEGORY_ID in (" + reportParameters.CATEGORY_ID + ")";
            }
            //if (reportParameters.BASE_PRODUCT_ID != null && reportParameters.BASE_PRODUCT_ID != "" && reportParameters.BASE_PRODUCT_ID != "undefined")
            //{
            //    Query = Query + " AND p.BASE_PRODUCT_ID in (" + reportParameters.BASE_PRODUCT_ID + ")";
            //}
            if (reportParameters.GROUP_ID != null && reportParameters.GROUP_ID != "" && reportParameters.GROUP_ID != "undefined")
            {
                Query = Query + " AND G.GROUP_ID in (" + reportParameters.GROUP_ID + ")";
            }
            if (reportParameters.PRODUCT_SEASON_ID != null && reportParameters.PRODUCT_SEASON_ID != "" && reportParameters.PRODUCT_SEASON_ID != "undefined")
            {
                Query = Query + " AND C.PRODUCT_SEASON_ID in (" + reportParameters.PRODUCT_SEASON_ID + ")";
            }
            //if (reportParameters.PRIMARY_PRODUCT_ID != null && reportParameters.PRIMARY_PRODUCT_ID != "" && reportParameters.PRIMARY_PRODUCT_ID != "undefined")
            //{
            //    Query = Query + " AND p.PRIMARY_PRODUCT_ID in (" + reportParameters.PRIMARY_PRODUCT_ID + ")";
            //}
            if (reportParameters.PRODUCT_TYPE_ID != null && reportParameters.PRIMARY_PRODUCT_ID != "" && reportParameters.PRIMARY_PRODUCT_ID != "undefined")
            {

                Query = Query + " AND T.PRODUCT_TYPE_ID in (" + reportParameters.PRODUCT_TYPE_ID + ")";
            }
            if (reportParameters.SKU_ID != "ALL" && reportParameters.SKU_ID != null && reportParameters.SKU_ID != "" && reportParameters.SKU_ID != "undefined")
            {
                Query = Query + " AND C.SKU_ID in (" + reportParameters.SKU_ID + ")";
            }
            Query = Query + " ORDER BY C.SKU_NAME ";
            return commonServices.GetDataTable(ConfigurationManager.ConnectionStrings[reportParameters.DB].ConnectionString, Query, commonServices.AddParameter(new string[] { reportParameters.COMPANY_ID.ToString() }));
        }
        public DataTable GetCustomerRelationReport(ReportParams reportParameters)
        {
            return commonServices.GetDataTable(ConfigurationManager.ConnectionStrings[reportParameters.DB].ConnectionString, GetCustomerRelationReport_Query(), commonServices.AddParameter(new string[] { reportParameters.DIVISION_ID, reportParameters.REGION_ID, reportParameters.AREA_ID, reportParameters.TERRITORY_ID, reportParameters.MARKET_ID, reportParameters.CUSTOMER_ID }));
        }
        public DataTable GetCustomerInfoReport(ReportParams reportParameters)
        {
            return commonServices.GetDataTable(ConfigurationManager.ConnectionStrings[reportParameters.DB].ConnectionString, GetCustomerInfoReport_Query(), commonServices.AddParameter(new string[] { reportParameters.COMPANY_ID.ToString(), reportParameters.CUSTOMER_ID }));
        }
        //im//
        public DataTable GetCreditPolicyReport(ReportParams reportParameters)
        {
            return commonServices.GetDataTable(ConfigurationManager.ConnectionStrings[reportParameters.DB].ConnectionString, GetCreditPolicyReport_Query(), commonServices.AddParameter(new string[] { reportParameters.COMPANY_ID.ToString(), reportParameters.UNIT_ID, reportParameters.CUSTOMER_ID }));
        }
        //im//
        //public DataTable GetCustomerPriceReport(ReportParams reportParameters)
        //{
        //    return commonServices.GetDataTable(ConfigurationManager.ConnectionStrings[reportParameters.DB].ConnectionString, GetCustomerPriceReport_Query(), commonServices.AddParameter(new string[] { reportParameters.COMPANY_ID.ToString(), reportParameters.UNIT_ID, reportParameters.CUSTOMER_ID }));
        //}
        public DataTable GetCustomerPriceReport(ReportParams reportParameters)
        {
            string Query = @"SELECT M.CUSTOMER_CODE,
         M.CUSTOMER_ID,
         M.CUSTOMER_PRICE_MSTID,
         D.CUSTOMER_PRICE_DTLID,
         TO_CHAR(M.EFFECT_END_DATE, 'DD/MM/YYYY') EFFECT_END_DATE,
         TO_CHAR(M.EFFECT_START_DATE, 'DD/MM/YYYY') EFFECT_START_DATE,
         TO_CHAR(M.ENTERED_DATE, 'DD/MM/YYYY HH:MI:SS AM') ENTERED_DATE,
         TO_CHAR(M.UPDATED_DATE, 'DD/MM/YYYY HH:MI:SS AM') UPDATED_DATE,
         M.REMARKS,
         D.ADD_COMMISSION1,
         D.ADD_COMMISSION2,
         D.COMMISSION_FLAG,
         D.COMMISSION_TYPE,
         D.COMMISSION_VALUE,
         D.CUSTOMER_PRICE_DTLID,
         D.PRICE_FLAG,
         D.SKU_CODE,
         P.SKU_NAME,
         P.PACK_SIZE,
         D.SKU_PRICE,
         D.SKU_VAT,
         D.STATUS,
         U.COMPANY_NAME,
         U.UNIT_NAME,
         R.CUSTOMER_NAME,
         I.CUSTOMER_TYPE_NAME,
         P.BASE_UNIT_VAL,
         P.BASE_UOM,
         D.UNIT_TP,
         D.UNIT_VAT
    FROM CUSTOMER_SKU_PRICE_MST M
         INNER JOIN CUSTOMER_SKU_PRICE_DTL D ON D.CUSTOMER_PRICE_MSTID = M.CUSTOMER_PRICE_MSTID
         INNER JOIN CUSTOMER_INFO R ON R.CUSTOMER_ID = M.CUSTOMER_ID
         INNER JOIN PRODUCT_INFO P ON P.SKU_ID = D.SKU_ID
         INNER JOIN COMPANY_INFO U  ON U.UNIT_ID = M.UNIT_ID AND U.COMPANY_ID = M.COMPANY_ID
         LEFT OUTER JOIN CUSTOMER_TYPE_INFO I ON I.CUSTOMER_TYPE_ID = R.CUSTOMER_TYPE_ID
   WHERE M.COMPANY_ID = :param1
         AND M.UNIT_ID = NVL ( :param2, M.UNIT_ID)
         AND M.CUSTOMER_ID = NVL ( :param3, M.CUSTOMER_ID) 
          ";
            if (reportParameters.SKU_ID != "ALL" && reportParameters.SKU_ID != null && reportParameters.SKU_ID != "" && reportParameters.SKU_ID != "undefined")
            {
                Query = Query + " AND D.SKU_ID in (" + reportParameters.SKU_ID + ")";
            }
            Query = Query + " ORDER BY  R.CUSTOMER_NAME, M.CUSTOMER_PRICE_MSTID, D.CUSTOMER_PRICE_DTLID";
            return commonServices.GetDataTable(ConfigurationManager.ConnectionStrings[reportParameters.DB].ConnectionString, Query, commonServices.AddParameter(new string[] { reportParameters.COMPANY_ID.ToString(), reportParameters.UNIT_ID, reportParameters.CUSTOMER_ID }));
        }

        public DataTable GetCustomerPriceDateReport(ReportParams reportParameters)
        {
            string Query = @"SELECT M.CUSTOMER_CODE,
         M.CUSTOMER_ID,
         M.CUSTOMER_PRICE_MSTID,
         D.CUSTOMER_PRICE_DTLID,
         TO_CHAR(M.EFFECT_END_DATE, 'DD/MM/YYYY') EFFECT_END_DATE,
         TO_CHAR(M.EFFECT_START_DATE, 'DD/MM/YYYY') EFFECT_START_DATE,
         TO_CHAR(M.ENTERED_DATE, 'DD/MM/YYYY HH:MI:SS AM') ENTERED_DATE,
         TO_CHAR(M.UPDATED_DATE, 'DD/MM/YYYY HH:MI:SS AM') UPDATED_DATE,
         M.REMARKS,
         D.ADD_COMMISSION1,
         D.ADD_COMMISSION2,
         D.COMMISSION_FLAG,
         D.COMMISSION_TYPE,
         D.COMMISSION_VALUE,
         D.CUSTOMER_PRICE_DTLID,
         D.PRICE_FLAG,
         D.SKU_CODE,
         P.SKU_NAME,
         P.PACK_SIZE,
         D.SKU_PRICE,
         D.SKU_VAT,
         D.STATUS,
         U.COMPANY_NAME,
         U.UNIT_NAME,
         R.CUSTOMER_NAME,
         I.CUSTOMER_TYPE_NAME,
         P.BASE_UNIT_VAL,
         P.BASE_UOM,
         D.UNIT_TP,
         D.UNIT_VAT
    FROM CUSTOMER_SKU_PRICE_MST M
         INNER JOIN CUSTOMER_SKU_PRICE_DTL D ON D.CUSTOMER_PRICE_MSTID = M.CUSTOMER_PRICE_MSTID
         INNER JOIN CUSTOMER_INFO R ON R.CUSTOMER_ID = M.CUSTOMER_ID
         INNER JOIN PRODUCT_INFO P ON P.SKU_ID = D.SKU_ID
         INNER JOIN COMPANY_INFO U  ON U.UNIT_ID = M.UNIT_ID AND U.COMPANY_ID = M.COMPANY_ID
         LEFT OUTER JOIN CUSTOMER_TYPE_INFO I ON I.CUSTOMER_TYPE_ID = R.CUSTOMER_TYPE_ID
   WHERE M.COMPANY_ID = :param1
         AND M.UNIT_ID = NVL ( :param2, M.UNIT_ID)
         AND M.CUSTOMER_ID = NVL ( :param3, M.CUSTOMER_ID) 
         AND TO_DATE(:param4, 'DD/MM/YYYY') BETWEEN M.EFFECT_START_DATE AND M.EFFECT_END_DATE ";
            if (reportParameters.SKU_ID != "ALL" && reportParameters.SKU_ID != null && reportParameters.SKU_ID != "" && reportParameters.SKU_ID != "undefined")
            {
                Query = Query + " AND D.SKU_ID in (" + reportParameters.SKU_ID + ")";
            }
            Query = Query + " ORDER BY  R.CUSTOMER_NAME, M.CUSTOMER_PRICE_MSTID, D.CUSTOMER_PRICE_DTLID";
            return commonServices.GetDataTable(ConfigurationManager.ConnectionStrings[reportParameters.DB].ConnectionString, Query, commonServices.AddParameter(new string[] { reportParameters.COMPANY_ID.ToString(), reportParameters.UNIT_ID, reportParameters.CUSTOMER_ID, reportParameters.DATE_TO }));
        }
        public DataTable GetLocationReport(ReportParams reportParameters)
        {
            try
            {
                return commonServices.GetDataTable(ConfigurationManager.ConnectionStrings[reportParameters.DB].ConnectionString, GetLocationReport_Query(), commonServices.AddParameter(new string[] { reportParameters.DIVISION_ID, reportParameters.REGION_ID, reportParameters.AREA_ID, reportParameters.TERRITORY_ID, reportParameters.MARKET_ID }));
            }
            catch (Exception)
            {

                throw;
            }

        }
        public DataTable GetPageHeaderReport(ReportParams reportParameters)
        {
            return commonServices.GetDataTable(ConfigurationManager.ConnectionStrings[reportParameters.DB_SECURITY].ConnectionString, GetPageHeaderReport_Query(), commonServices.AddParameter(new string[] { reportParameters.COMPANY_ID.ToString(), reportParameters.REPORT_ID.ToString() }));

        }
    }
}