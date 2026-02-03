using Microsoft.Reporting.WebForms;
using Newtonsoft.Json;
using SalesAndDistributionSystem.Domain.Models.ReportModels.Common.ProductReports;
using SalesAndDistributionSystem.Reporting.Areas.Inventory.Data;
using SalesAndDistributionSystem.Reporting.Areas.Target.Data;
using SalesAndDistributionSystem.Reporting.ReportConst;
using SalesAndDistributionSystem.Services.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Services.Description;
using System.Xml.Linq;

namespace SalesAndDistributionSystem.Reporting.Areas.Target.Controllers
{
    public class MarketTargetReportController : Controller
    {
        private readonly TargetReport _service = new TargetReport();
        private readonly CommonServices _commonservice = new CommonServices();
        private string GetMonthName(string monthCode)
        {
            switch (monthCode)
            {
                case "01":
                    return "January";
                case "02":
                    return "February";
                case "03":
                    return "March";
                case "04":
                    return "April";
                case "05":
                    return "May";
                case "06":
                    return "June";
                case "07":
                    return "July";
                case "08":
                    return "August";
                case "09":
                    return "September";
                case "10":
                    return "October";
                case "11":
                    return "November";
                case "12":
                    return "December";
                default:
                    return "Invalid month code";
            }
        }

        //** Month Wise Target Report	47
        public ActionResult MonthWiseTargetReport(string q)
        {
            try
            {
                if (q != null)
                {
                    q = _commonservice.Decrypt(q);
                    ReportParams reportParameters = JsonConvert.DeserializeObject<ReportParams>(q);

                    if (reportParameters.SECRET_KEY == ProjectConstants.Secret_Key)
                    {
                        LocalReport localReport = new LocalReport();
                        if (reportParameters.REPORT_EXTENSION == "Excel")
                        {
                            localReport.ReportPath = Server.MapPath("~/Areas/Target/Report/CustomerTargetReportX.rdlc");
                        }
                        else
                        {
                            localReport.ReportPath = Server.MapPath("~/Areas/Target/Report/CustomerTargetReport.rdlc");
                        }

                        ReportDataSource reportDataSource = new ReportDataSource();
                        reportDataSource.Name = "TargetReportDataSet";
                        reportDataSource.Value = _service.TargetData(reportParameters);
                        ReportDataSource reportDataSource1 = new ReportDataSource();
                        reportDataSource1.Name = "DataSet00002";
                        var headerData = _service.GetPageHeaderReport(reportParameters);
                        reportDataSource1.Value = headerData;

                        DataTable dt = new DataTable();
                        dt.Clear();
                        dt.Columns.Add("DATE_FROM");
                        dt.Columns.Add("DATE_TO");
                        dt.Columns.Add("UNIT_NAME");
                        dt.Columns.Add("INVOICE_TO");

                        DataRow _ravi = dt.NewRow();
                        _ravi["DATE_FROM"] = reportParameters.DATE_FROM.Substring(3);  // Gets MM/yyyy
                        _ravi["DATE_TO"] = reportParameters.DATE_TO.Substring(3);      // Gets MM/yyyy
                        _ravi["UNIT_NAME"] = reportParameters.Type;
                        _ravi["INVOICE_TO"] = _service.ProductSourceName(reportParameters);

                        dt.Rows.Add(_ravi);
                        ReportDataSource reportDataSource2 = new ReportDataSource();
                        reportDataSource2.Name = "DateRangeDataSet";
                        reportDataSource2.Value = dt;

                        string reportType = reportParameters.REPORT_EXTENSION;
                        Warning[] warnings;
                        string mimeType;
                        string[] streamids;
                        string encoding;
                        string fileNameExtension = reportType == "Excel" ? "xlsx" : "pdf";
                        byte[] renderedBytes;
                        localReport.DataSources.Add(reportDataSource);
                        localReport.DataSources.Add(reportDataSource1);
                        localReport.DataSources.Add(reportDataSource2);
                        renderedBytes = localReport.Render(reportType, "", out mimeType, out encoding, out fileNameExtension, out streamids, out warnings);
                        
                        var result = new FileContentResult(renderedBytes, mimeType);
                        if (reportType.ToLower() == "pdf")
                        {
                            Response.Headers["Content-Disposition"] = $"inline; filename=" + headerData.Rows[0]["REPORT_TITLE"] + ".pdf";
                        }
                        else
                        {
                            result.FileDownloadName = headerData.Rows[0]["REPORT_TITLE"] + "." + fileNameExtension;
                        }
                        return result;
                    }
                    else
                    {
                        return Redirect("/Home/Index");
                    }
                }
                return Redirect("/Home/Index");
            }
            catch (Exception exp)
            {
                throw exp;
            }
        }

        //** Target Vs Achievement (Market Summary)	70
        public ActionResult TargetSummary(string q)
        {
            try
            {
                if (q != null)
                {
                    q = _commonservice.Decrypt(q);
                    ReportParams reportParameters = JsonConvert.DeserializeObject<ReportParams>(q);

                    if (reportParameters.SECRET_KEY == ProjectConstants.Secret_Key)
                    {
                        LocalReport localReport = new LocalReport();
                        if (reportParameters.REPORT_EXTENSION == "Excel")
                        {
                            localReport.ReportPath = Server.MapPath("~/Areas/Target/Report/TargetVsAchiveSummaryReportX.rdlc");
                        }
                        else
                        {
                            localReport.ReportPath = Server.MapPath("~/Areas/Target/Report/TargetVsAchiveSummaryReport.rdlc");
                        }

                        ReportDataSource reportDataSource = new ReportDataSource();
                        reportDataSource.Name = "DataSet00002";
                        var headerData = _service.GetPageHeaderReport(reportParameters);
                        reportDataSource.Value = headerData;

                        ReportDataSource reportDataSource1 = new ReportDataSource();
                        reportDataSource1.Name = "TargetVsAchiveDataSet";
                        reportDataSource1.Value = _service.TargetSummary(reportParameters);


                        DataTable dt = new DataTable();
                        dt.Clear();
                        dt.Columns.Add("DATE_FROM");
                        dt.Columns.Add("DATE_TO");
                        dt.Columns.Add("UNIT_NAME");
                        dt.Columns.Add("INVOICE_TO");

                        DataRow _ravi = dt.NewRow();
                        _ravi["DATE_FROM"] = reportParameters.DATE_FROM;
                        _ravi["DATE_TO"] = reportParameters.DATE_TO;
                        _ravi["UNIT_NAME"] = reportParameters.Type;
                        _ravi["INVOICE_TO"] = _service.ProductSourceName(reportParameters);


                        dt.Rows.Add(_ravi);
                        ReportDataSource reportDataSource2 = new ReportDataSource();
                        reportDataSource2.Name = "DateRangeDataSet";
                        reportDataSource2.Value = dt;

                        string reportType = reportParameters.REPORT_EXTENSION;
                        Warning[] warnings;
                        string mimeType;
                        string[] streamids;
                        string encoding;
                        string fileNameExtension = reportType == "Excel" ? "xlsx" : "pdf";
                        byte[] renderedBytes;
                        localReport.DataSources.Add(reportDataSource);
                        localReport.DataSources.Add(reportDataSource1);
                        localReport.DataSources.Add(reportDataSource2);
                        renderedBytes = localReport.Render(reportType, "", out mimeType, out encoding, out fileNameExtension, out streamids, out warnings);
                        var result = new FileContentResult(renderedBytes, mimeType);
                        if (reportType.ToLower() == "pdf")
                        {
                            Response.Headers["Content-Disposition"] = $"inline; filename=" + headerData.Rows[0]["REPORT_TITLE"] + ".pdf";
                        }
                        else
                        {
                            result.FileDownloadName = headerData.Rows[0]["REPORT_TITLE"] + "." + fileNameExtension;
                        }
                        return result;
                    }
                    else
                    {
                        return Redirect("/Home/Index");
                    }
                }
                return Redirect("/Home/Index");
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        //** Target Vs Achievement (Details)	90
        public ActionResult TargetVsAchieveDetails(string q)
        {
            try
            {
                if (q != null)
                {
                    q = _commonservice.Decrypt(q);
                    ReportParams reportParameters = JsonConvert.DeserializeObject<ReportParams>(q);

                    if (reportParameters.SECRET_KEY == ProjectConstants.Secret_Key)
                    {
                        LocalReport localReport = new LocalReport();
                        if (reportParameters.REPORT_EXTENSION == "Excel")
                        {
                            localReport.ReportPath = Server.MapPath("~/Areas/Target/Report/TargetVsAchiveDetailsReportX.rdlc");
                        }
                        else
                        {
                            localReport.ReportPath = Server.MapPath("~/Areas/Target/Report/TargetVsAchiveDetailsReport.rdlc");
                        }

                        ReportDataSource reportDataSource = new ReportDataSource();
                        reportDataSource.Name = "TargetVsAchiveDataSet";
                        reportDataSource.Value = _service.TargetVsAchiveDetailsReport(reportParameters);
                        ReportDataSource reportDataSource1 = new ReportDataSource();
                        reportDataSource1.Name = "DataSet00002";
                        var headerData = _service.GetPageHeaderReport(reportParameters);
                        reportDataSource1.Value = headerData;

                        DataTable dt = new DataTable();
                        dt.Clear();
                        dt.Columns.Add("DATE_FROM");
                        dt.Columns.Add("DATE_TO");
                        dt.Columns.Add("UNIT_NAME");
                        dt.Columns.Add("INVOICE_TO");

                        DataRow _ravi = dt.NewRow();
                        _ravi["DATE_FROM"] = reportParameters.DATE_FROM;
                        _ravi["DATE_TO"] = reportParameters.DATE_TO;
                        _ravi["UNIT_NAME"] = reportParameters.Type;
                        _ravi["INVOICE_TO"] = _service.ProductSourceName(reportParameters);

                        dt.Rows.Add(_ravi);
                        ReportDataSource reportDataSource2 = new ReportDataSource();
                        reportDataSource2.Name = "DateRangeDataSet";
                        reportDataSource2.Value = dt;

                        string reportType = reportParameters.REPORT_EXTENSION;
                        Warning[] warnings;
                        string mimeType;
                        string[] streamids;
                        string encoding;
                        string fileNameExtension = reportType == "Excel" ? "xlsx" : "pdf";
                        byte[] renderedBytes;
                        localReport.DataSources.Add(reportDataSource);
                        localReport.DataSources.Add(reportDataSource1);
                        localReport.DataSources.Add(reportDataSource2);

                        renderedBytes = localReport.Render(reportType, "", out mimeType, out encoding, out fileNameExtension, out streamids, out warnings);
                        var result = new FileContentResult(renderedBytes, mimeType);
                        if (reportType.ToLower() == "pdf")
                        {
                            Response.Headers["Content-Disposition"] = $"inline; filename=" + headerData.Rows[0]["REPORT_TITLE"] + ".pdf";
                        }
                        else
                        {
                            result.FileDownloadName = headerData.Rows[0]["REPORT_TITLE"] + "." + fileNameExtension;
                        }
                        return result;
                    }
                    else
                    {
                        return Redirect("/Home/Index");
                    }
                }
                return Redirect("/Home/Index");
            }
            catch (Exception exp)
            {
                throw exp;
            }
        }

        //** Target Vs Achievement (M-SBU Summary)	91
        public ActionResult TargetVsAchieveSummary(string q)
        {
            try
            {
                if (q != null)
                {
                    q = _commonservice.Decrypt(q);
                    ReportParams reportParameters = JsonConvert.DeserializeObject<ReportParams>(q);

                    if (reportParameters.SECRET_KEY == ProjectConstants.Secret_Key)
                    {
                        LocalReport localReport = new LocalReport();

                        if (reportParameters.REPORT_EXTENSION == "Excel")
                        {
                            localReport.ReportPath = Server.MapPath("~/Areas/Target/Report/TargetVsAchiveSummarySBUReportX.rdlc");
                        }
                        else
                        {
                            localReport.ReportPath = Server.MapPath("~/Areas/Target/Report/TargetVsAchiveSummarySBUReport.rdlc");
                        }

                        ReportDataSource reportDataSource = new ReportDataSource();
                        reportDataSource.Name = "TargetVsAchiveDataSet";
                        reportDataSource.Value = _service.TargetVsAchieveSummaryReport(reportParameters);

                        ReportDataSource reportDataSource1 = new ReportDataSource();
                        reportDataSource1.Name = "DataSet00002";
                        var headerData = _service.GetPageHeaderReport(reportParameters);
                        reportDataSource1.Value = headerData;

                        DataTable dt = new DataTable();
                        dt.Clear();
                        dt.Columns.Add("DATE_FROM");
                        dt.Columns.Add("DATE_TO");
                        dt.Columns.Add("UNIT_NAME");
                        dt.Columns.Add("INVOICE_TO");

                        DataRow _ravi = dt.NewRow();
                        _ravi["DATE_FROM"] = reportParameters.DATE_FROM;
                        _ravi["DATE_TO"] = reportParameters.DATE_TO;
                        _ravi["UNIT_NAME"] = reportParameters.Type;
                        _ravi["INVOICE_TO"] = _service.ProductSourceName(reportParameters);

                        dt.Rows.Add(_ravi);
                        ReportDataSource reportDataSource2 = new ReportDataSource();
                        reportDataSource2.Name = "DateRangeDataSet";
                        reportDataSource2.Value = dt;

                        string reportType = reportParameters.REPORT_EXTENSION;
                        Warning[] warnings;
                        string mimeType;
                        string[] streamids;
                        string encoding;
                        string fileNameExtension = reportType == "Excel" ? "xlsx" : "pdf";
                        byte[] renderedBytes;
                        localReport.DataSources.Add(reportDataSource);
                        localReport.DataSources.Add(reportDataSource1);
                        localReport.DataSources.Add(reportDataSource2);

                        renderedBytes = localReport.Render(reportType, "", out mimeType, out encoding, out fileNameExtension, out streamids, out warnings);
                        var result = new FileContentResult(renderedBytes, mimeType);
                        if (reportType.ToLower() == "pdf")
                        {
                            Response.Headers["Content-Disposition"] = $"inline; filename=" + headerData.Rows[0]["REPORT_TITLE"] + ".pdf";
                        }
                        else
                        {
                            result.FileDownloadName = headerData.Rows[0]["REPORT_TITLE"] + "." + fileNameExtension;
                        }
                        return result;
                    }
                    else
                    {
                        return Redirect("/Home/Index");
                    }
                }
                return Redirect("/Home/Index");
            }
            catch (Exception exp)
            {
                throw exp;
            }
        }

        //** Target Vs Achievement (SUB Wise)	93
        public ActionResult TargetVsSbuAchieveDetails(string q)
        {
            //try
            {
                if (q != null)
                {
                    q = _commonservice.Decrypt(q);
                    ReportParams reportParameters = JsonConvert.DeserializeObject<ReportParams>(q);

                    if (reportParameters.SECRET_KEY == ProjectConstants.Secret_Key)
                    {
                        LocalReport localReport = new LocalReport();
                        if (reportParameters.REPORT_EXTENSION == "Excel")
                        {
                            localReport.ReportPath = Server.MapPath("~/Areas/Target/Report/TargetVsAchiveSBUReportX.rdlc");
                        }
                        else
                        {
                            localReport.ReportPath = Server.MapPath("~/Areas/Target/Report/TargetVsAchiveSBUReport.rdlc");
                        }


                        ReportDataSource reportDataSource = new ReportDataSource();
                        reportDataSource.Name = "TargetVsAchiveDataSet";
                        reportDataSource.Value = _service.TargetVsSbuAchieveDetailsReport(reportParameters);
                        ReportDataSource reportDataSource1 = new ReportDataSource();

                        reportDataSource1.Name = "DataSet00002";
                        var headerData = _service.GetPageHeaderReport(reportParameters);
                        reportDataSource1.Value = headerData;

                        DataTable dt = new DataTable();
                        dt.Clear();
                        dt.Columns.Add("DATE_FROM");
                        dt.Columns.Add("DATE_TO");
                        dt.Columns.Add("UNIT_NAME");
                        DataRow _ravi = dt.NewRow();
                        _ravi["DATE_TO"] = reportParameters.DATE_TO;
                        dt.Rows.Add(_ravi);
                        ReportDataSource reportDataSource2 = new ReportDataSource();
                        reportDataSource2.Name = "DateRangeDataSet";
                        reportDataSource2.Value = dt;
                        string reportType = reportParameters.REPORT_EXTENSION;
                        Warning[] warnings;
                        string mimeType;
                        string[] streamids;
                        string encoding;
                        string fileNameExtension = reportType == "Excel" ? "xlsx" : "pdf";
                        byte[] renderedBytes;
                        localReport.DataSources.Add(reportDataSource);
                        localReport.DataSources.Add(reportDataSource1);
                        localReport.DataSources.Add(reportDataSource2);

                        renderedBytes = localReport.Render(reportType, "", out mimeType, out encoding, out fileNameExtension, out streamids, out warnings);
                        var result = new FileContentResult(renderedBytes, mimeType);
                        if (reportType.ToLower() == "pdf")
                        {
                            Response.Headers["Content-Disposition"] = $"inline; filename=" + headerData.Rows[0]["REPORT_TITLE"] + ".pdf";
                        }
                        else
                        {
                            result.FileDownloadName = headerData.Rows[0]["REPORT_TITLE"] + "." + fileNameExtension;
                        }
                        return result;
                    }
                    else
                    {
                        return Redirect("/Home/Index");
                    }
                }
                return Redirect("/Home/Index");
            }
            //catch (Exception exp)
            //{
            //    throw exp;
            //}
        }

        //** Target Vs Achievement (SUB Wise)- v.2	98
        //Note: It was experimental, which is why four reports were needed. It can be replaced with two reports.
        public ActionResult TargetVsSbuAchieveDetailsV2(string q)
        {
            //try
            {
                if (q != null)
                {
                    q = _commonservice.Decrypt(q);
                    ReportParams reportParameters = JsonConvert.DeserializeObject<ReportParams>(q);

                    if (reportParameters.SECRET_KEY == ProjectConstants.Secret_Key)
                    {
                        LocalReport localReport = new LocalReport();
                        if (reportParameters.REPORT_EXTENSION == "Excel")
                        {
                            if (reportParameters.Type == "true")
                            {
                                localReport.ReportPath = Server.MapPath("~/Areas/Target/Report/TargetVsAchiveSBUReportV2MX.rdlc");
                            }
                            else
                            {
                                localReport.ReportPath = Server.MapPath("~/Areas/Target/Report/TargetVsAchiveSBUReportV2X.rdlc");
                            }
                        }
                        else
                        {
                            if (reportParameters.Type == "true")
                            {
                                localReport.ReportPath = Server.MapPath("~/Areas/Target/Report/TargetVsAchiveSBUReportV2M.rdlc");
                            }
                            else
                            {
                                localReport.ReportPath = Server.MapPath("~/Areas/Target/Report/TargetVsAchiveSBUReportV2.rdlc");
                            }
                        }

                        ReportDataSource reportDataSource = new ReportDataSource();
                        reportDataSource.Name = "TargetVsAchiveDataSet";
                        reportDataSource.Value = _service.TargetVsSbuAchieveDetailsReportV2(reportParameters);

                        ReportDataSource reportDataSource1 = new ReportDataSource();
                        reportDataSource1.Name = "DataSet00002";
                        var headerData = _service.GetPageHeaderReport(reportParameters);
                        reportDataSource1.Value = headerData;

                        ReportDataSource reportDataSource3 = new ReportDataSource();
                        reportDataSource3.Name = "SalesRegisterDataSet";
                        reportDataSource3.Value = _service.GetSalesRegisterReport(reportParameters);


                        DataTable dt = new DataTable();
                        dt.Clear();
                        dt.Columns.Add("DATE_FROM");
                        dt.Columns.Add("DATE_TO");
                        dt.Columns.Add("UNIT_NAME");
                        DataRow _ravi = dt.NewRow();
                        _ravi["DATE_TO"] = reportParameters.DATE_TO;
                        dt.Rows.Add(_ravi);
                        ReportDataSource reportDataSource2 = new ReportDataSource();
                        reportDataSource2.Name = "DateRangeDataSet";
                        reportDataSource2.Value = dt;
                        string reportType = reportParameters.REPORT_EXTENSION;
                        Warning[] warnings;
                        string mimeType;
                        string[] streamids;
                        string encoding;
                        string fileNameExtension = reportType == "Excel" ? "xlsx" : "pdf";
                        byte[] renderedBytes;
                        localReport.DataSources.Add(reportDataSource);
                        localReport.DataSources.Add(reportDataSource1);
                        localReport.DataSources.Add(reportDataSource2);
                        localReport.DataSources.Add(reportDataSource3);


                        renderedBytes = localReport.Render(reportType, "", out mimeType, out encoding, out fileNameExtension, out streamids, out warnings);
                        var result = new FileContentResult(renderedBytes, mimeType);
                        if (reportType.ToLower() == "pdf")
                        {
                            Response.Headers["Content-Disposition"] = $"inline; filename=" + headerData.Rows[0]["REPORT_TITLE"] + ".pdf";
                        }
                        else
                        {
                            result.FileDownloadName = headerData.Rows[0]["REPORT_TITLE"] + "." + fileNameExtension;
                        }
                        return result;
                    }
                    else
                    {
                        return Redirect("/Home/Index");
                    }
                }
                return Redirect("/Home/Index");
            }
            //catch (Exception exp)
            //{
            //    throw exp;
            //}
        }

        //** Target Vs Achievement (Employee)	99
        public ActionResult TargetVsAchieveEmployee(string q)
        {
            //try
            {
                if (q != null)
                {
                    q = _commonservice.Decrypt(q);
                    ReportParams reportParameters = JsonConvert.DeserializeObject<ReportParams>(q);

                    if (reportParameters.SECRET_KEY == ProjectConstants.Secret_Key)
                    {
                        LocalReport localReport = new LocalReport();

                        if (reportParameters.REPORT_EXTENSION == "Excel")
                        {
                            localReport.ReportPath = Server.MapPath("~/Areas/Target/Report/TargetVsAchiveEmployeeReportX.rdlc");
                        }
                        else
                        {
                            localReport.ReportPath = Server.MapPath("~/Areas/Target/Report/TargetVsAchiveEmployeeReport.rdlc");
                        }

                        ReportDataSource reportDataSource = new ReportDataSource();
                        reportDataSource.Name = "TargetVsAchiveDataSet";
                        reportDataSource.Value = _service.TargetVsAchieveEmployeeReport(reportParameters);
                        ReportDataSource reportDataSource1 = new ReportDataSource();
                        reportDataSource1.Name = "DataSet00002";
                        var headerData = _service.GetPageHeaderReport(reportParameters);
                        reportDataSource1.Value = headerData;

                        DataTable dt = new DataTable();
                        dt.Clear();
                        dt.Columns.Add("DATE_FROM");
                        dt.Columns.Add("DATE_TO");
                        dt.Columns.Add("UNIT_NAME");
                        dt.Columns.Add("INVOICE_TO");

                        DataRow _ravi = dt.NewRow();
                        _ravi["DATE_FROM"] = reportParameters.DATE_FROM;
                        _ravi["DATE_TO"] = reportParameters.DATE_TO;
                        _ravi["UNIT_NAME"] = reportParameters.Type;
                        _ravi["INVOICE_TO"] = _service.ProductSourceName(reportParameters);

                        dt.Rows.Add(_ravi);
                        ReportDataSource reportDataSource2 = new ReportDataSource();
                        reportDataSource2.Name = "DateRangeDataSet";
                        reportDataSource2.Value = dt;

                        string reportType = reportParameters.REPORT_EXTENSION;
                        Warning[] warnings;
                        string mimeType;
                        string[] streamids;
                        string encoding;
                        string fileNameExtension = reportType == "Excel" ? "xlsx" : "pdf";
                        byte[] renderedBytes;
                        localReport.DataSources.Add(reportDataSource);
                        localReport.DataSources.Add(reportDataSource1);
                        localReport.DataSources.Add(reportDataSource2);

                        renderedBytes = localReport.Render(reportType, "", out mimeType, out encoding, out fileNameExtension, out streamids, out warnings);
                        var result = new FileContentResult(renderedBytes, mimeType);
                        if (reportType.ToLower() == "pdf")
                        {
                            Response.Headers["Content-Disposition"] = $"inline; filename=" + headerData.Rows[0]["REPORT_TITLE"] + ".pdf";
                        }
                        else
                        {
                            result.FileDownloadName = headerData.Rows[0]["REPORT_TITLE"] + "." + fileNameExtension;
                        }
                        return result;
                    }
                    else
                    {
                        return Redirect("/Home/Index");
                    }
                }
                return Redirect("/Home/Index");
            }
            //catch (Exception exp)
            //{
            //    throw exp;
            //}
        }

        //** Product-wise Daily Sales/Ach.	49
        public ActionResult InMarketSales(string q)
        {
            //try
            {
                if (q != null)
                {
                    q = _commonservice.Decrypt(q);
                    ReportParams reportParameters = JsonConvert.DeserializeObject<ReportParams>(q);

                    if (reportParameters.SECRET_KEY == ProjectConstants.Secret_Key)
                    {
                        LocalReport localReport = new LocalReport();
                        if (reportParameters.REPORT_EXTENSION == "Excel")
                        {
                            localReport.ReportPath = Server.MapPath("~/Areas/Target/Report/ProductWiseDailySalesVsAchReportX.rdlc");
                        }
                        else
                        {
                            localReport.ReportPath = Server.MapPath("~/Areas/Target/Report/ProductWiseDailySalesVsAchReport.rdlc");
                        }

                        ReportDataSource reportDataSource = new ReportDataSource();
                        reportDataSource.Name = "TargetVsAchiveDataSet";
                        reportDataSource.Value = _service.ProductWiseDailySalesVsAch(reportParameters);
                        ReportDataSource reportDataSource1 = new ReportDataSource();
                        reportDataSource1.Name = "DataSet00002";
                        var headerData = _service.GetPageHeaderReport(reportParameters);
                        reportDataSource1.Value = headerData;


                        DataTable dt = new DataTable();
                        dt.Clear();
                        dt.Columns.Add("DATE_FROM");
                        dt.Columns.Add("DATE_TO");
                        dt.Columns.Add("UNIT_NAME");
                        dt.Columns.Add("INVOICE_TO");
                        dt.Columns.Add("SALES_TYPE");

                        DataRow _ravi = dt.NewRow();
                        _ravi["DATE_FROM"] = reportParameters.DATE_FROM;
                        _ravi["DATE_TO"] = reportParameters.DATE_TO;
                        _ravi["UNIT_NAME"] = reportParameters.Type;
                        _ravi["INVOICE_TO"] = _service.ProductSourceName(reportParameters);
                        _ravi["SALES_TYPE"] = reportParameters.SALES_TYPE??"All";

                        dt.Rows.Add(_ravi);
                        ReportDataSource reportDataSource2 = new ReportDataSource();
                        reportDataSource2.Name = "DateRangeDataSet";
                        reportDataSource2.Value = dt;

                        string reportType = reportParameters.REPORT_EXTENSION;
                        Warning[] warnings;
                        string mimeType;
                        string[] streamids;
                        string encoding;
                        string fileNameExtension = reportType == "Excel" ? "xlsx" : "pdf";
                        byte[] renderedBytes;
                        localReport.DataSources.Add(reportDataSource);
                        localReport.DataSources.Add(reportDataSource1);
                        localReport.DataSources.Add(reportDataSource2);

                        renderedBytes = localReport.Render(reportType, "", out mimeType, out encoding, out fileNameExtension, out streamids, out warnings);

                        var result = new FileContentResult(renderedBytes, mimeType);
                        if (reportType.ToLower() == "pdf")
                        {
                            Response.Headers["Content-Disposition"] = $"inline; filename=" + headerData.Rows[0]["REPORT_TITLE"] + ".pdf";
                        }
                        else
                        {
                            result.FileDownloadName = headerData.Rows[0]["REPORT_TITLE"] + "." + fileNameExtension;
                        }
                        return result;
                    }
                    else
                    {
                        return Redirect("/Home/Index");
                    }
                }
                return Redirect("/Home/Index");
            }
            //catch (Exception exp)
            //{
            //    throw exp;
            //}
        }
        //** Sbu-wise Daily Sales/Ach.	104
        public ActionResult SbuMarketWiseDailySale(string q, string SBU_CODE = null)
        {
            if (q != null)
            {
                q = _commonservice.Decrypt(q);

                System.Diagnostics.Debug.WriteLine("Decrypted JSON: " + q);

                ReportParams reportParameters = JsonConvert.DeserializeObject<ReportParams>(q);

                // ✅ Override SBU_CODE from query string parameter
                if (!string.IsNullOrEmpty(SBU_CODE))
                {
                    reportParameters.SBU_CODE = SBU_CODE;
                }

                System.Diagnostics.Debug.WriteLine("SBU_CODE from query string: " + reportParameters.SBU_CODE);

                if (reportParameters.SECRET_KEY == ProjectConstants.Secret_Key)
                {
                    LocalReport localReport = new LocalReport();
                    if (reportParameters.REPORT_EXTENSION == "Excel")
                    {
                        localReport.ReportPath = Server.MapPath("~/Areas/Target/Report/SbuMarketWiseDailySaleX.rdlc");
                    }
                    else
                    {
                        localReport.ReportPath = Server.MapPath("~/Areas/Target/Report/SbuMarketWiseDailySale.rdlc");
                    }

                    ReportDataSource reportDataSource = new ReportDataSource();
                    reportDataSource.Name = "SbuWiseSaleDataSet";
                    reportDataSource.Value = _service.SbuMarketWiseDailySale(reportParameters);

                    ReportDataSource reportDataSource1 = new ReportDataSource();
                    reportDataSource1.Name = "DataSet00002";
                    var headerData = _service.GetPageHeaderReport(reportParameters);
                    reportDataSource1.Value = headerData;

                    DataTable dt = new DataTable();
                    dt.Clear();
                    dt.Columns.Add("DATE_FROM");
                    dt.Columns.Add("DATE_TO");
                    dt.Columns.Add("UNIT_NAME");
                    dt.Columns.Add("INVOICE_TO");
                    dt.Columns.Add("SALES_TYPE");

                    DataRow _ravi = dt.NewRow();
                    _ravi["DATE_FROM"] = reportParameters.DATE_FROM;
                    _ravi["DATE_TO"] = reportParameters.DATE_TO;
                    _ravi["UNIT_NAME"] = reportParameters.Type;
                    _ravi["SALES_TYPE"] = reportParameters.SALES_TYPE;
                    _ravi["INVOICE_TO"] = _service.ProductSourceName(reportParameters);
                    dt.Rows.Add(_ravi);

                    ReportDataSource reportDataSource2 = new ReportDataSource();
                    reportDataSource2.Name = "DateRangeDataSet";
                    reportDataSource2.Value = dt;

                    string reportType = reportParameters.REPORT_EXTENSION;
                    Warning[] warnings;
                    string mimeType;
                    string[] streamids;
                    string encoding;
                    string fileNameExtension = reportType == "Excel" ? "xlsx" : "pdf";
                    byte[] renderedBytes;

                    localReport.DataSources.Add(reportDataSource);
                    localReport.DataSources.Add(reportDataSource1);
                    localReport.DataSources.Add(reportDataSource2);

                    renderedBytes = localReport.Render(reportType, "", out mimeType, out encoding, out fileNameExtension, out streamids, out warnings);

                    var result = new FileContentResult(renderedBytes, mimeType);
                    if (reportType.ToLower() == "pdf")
                    {
                        Response.Headers["Content-Disposition"] = $"inline; filename=" + headerData.Rows[0]["REPORT_TITLE"] + ".pdf";
                    }
                    else
                    {
                        result.FileDownloadName = headerData.Rows[0]["REPORT_TITLE"] + "." + fileNameExtension;
                    }
                    return result;
                }
                else
                {
                    return Redirect("/Home/Index");
                }
            }
            return Redirect("/Home/Index");
        }

        //** Monthly Product Wise Target vs Achiv.	76
        public ActionResult TargetDetail(string q)
        {
            //try
            {
                if (q != null)
                {
                    q = _commonservice.Decrypt(q);
                    ReportParams reportParameters = JsonConvert.DeserializeObject<ReportParams>(q);

                    if (reportParameters.SECRET_KEY == ProjectConstants.Secret_Key)
                    {
                        LocalReport localReport = new LocalReport();
                        if (reportParameters.REPORT_EXTENSION == "Excel")
                        {
                            localReport.ReportPath = Server.MapPath("~/Areas/Target/Report/MonthlyProductWiseTargetVsAchivX.rdlc");
                        }
                        else
                        {
                            localReport.ReportPath = Server.MapPath("~/Areas/Target/Report/MonthlyProductWiseTargetVsAchiv.rdlc");
                        }

                        ReportDataSource reportDataSource = new ReportDataSource();
                        reportDataSource.Name = "TargetVsAchiveDataSet";
                        reportDataSource.Value = _service.TargetDetail(reportParameters);
                        ReportDataSource reportDataSource1 = new ReportDataSource();
                        reportDataSource1.Name = "DataSet00002";
                        var headerData = _service.GetPageHeaderReport(reportParameters);
                        reportDataSource1.Value = headerData;

                        DataTable dt = new DataTable();
                        dt.Clear();
                        dt.Columns.Add("DATE_FROM");
                        dt.Columns.Add("DATE_TO");
                        dt.Columns.Add("UNIT_NAME");
                        dt.Columns.Add("INVOICE_TO");
                        dt.Columns.Add("SALES_TYPE");

                        DataRow _ravi = dt.NewRow();
                        _ravi["DATE_FROM"] = reportParameters.DATE_FROM;
                        _ravi["DATE_TO"] = reportParameters.DATE_TO;
                        _ravi["UNIT_NAME"] = reportParameters.Type;
                        _ravi["SALES_TYPE"] = reportParameters.SALES_TYPE;
                        _ravi["INVOICE_TO"] = _service.ProductSourceName(reportParameters);

                        dt.Rows.Add(_ravi);
                        ReportDataSource reportDataSource2 = new ReportDataSource();
                        reportDataSource2.Name = "DateRangeDataSet";
                        reportDataSource2.Value = dt;

                        string reportType = reportParameters.REPORT_EXTENSION;
                        Warning[] warnings;
                        string mimeType;
                        string[] streamids;
                        string encoding;
                        string fileNameExtension = reportType == "Excel" ? "xlsx" : "pdf";
                        byte[] renderedBytes;
                        localReport.DataSources.Add(reportDataSource);
                        localReport.DataSources.Add(reportDataSource1);
                        localReport.DataSources.Add(reportDataSource2);

                        renderedBytes = localReport.Render(reportType, "", out mimeType, out encoding, out fileNameExtension, out streamids, out warnings);

                        var result = new FileContentResult(renderedBytes, mimeType);
                        if (reportType.ToLower() == "pdf")
                        {
                            Response.Headers["Content-Disposition"] = $"inline; filename=" + headerData.Rows[0]["REPORT_TITLE"] + ".pdf";
                        }
                        else
                        {
                            result.FileDownloadName = headerData.Rows[0]["REPORT_TITLE"] + "." + fileNameExtension;
                        }
                        return result;
                    }
                    else
                    {
                        return Redirect("/Home/Index");
                    }
                }
                return Redirect("/Home/Index");
            }
            //catch (Exception exp)
            //{
            //    throw exp;
            //}
        }

        //** Sbu-wise Daily Sales/Ach.	49
        public ActionResult MonthlyProductWiseTvsA(string q)
        {
            if (q != null)
            {
                q = _commonservice.Decrypt(q);

                ReportParams reportParameters = JsonConvert.DeserializeObject<ReportParams>(q);


                if (reportParameters.SECRET_KEY == ProjectConstants.Secret_Key)
                {
                    LocalReport localReport = new LocalReport();
                    if (reportParameters.REPORT_EXTENSION == "Excel")
                    {
                        localReport.ReportPath = Server.MapPath("~/Areas/Target/Report/MonthlyProductWiseTvsAX.rdlc");
                    }
                    else
                    {
                        localReport.ReportPath = Server.MapPath("~/Areas/Target/Report/MonthlyProductWiseTvsA.rdlc");
                    }

                    ReportDataSource reportDataSource = new ReportDataSource();
                    reportDataSource.Name = "MonthlyTargetVsAchiDataSet";
                    reportDataSource.Value = _service.MonthlyProductWiseTvsA(reportParameters);

                    ReportDataSource reportDataSource1 = new ReportDataSource();
                    reportDataSource1.Name = "DataSet00002";
                    var headerData = _service.GetPageHeaderReport(reportParameters);
                    reportDataSource1.Value = headerData;

                    DataTable dt = new DataTable();
                    dt.Clear();
                    dt.Columns.Add("DATE_FROM");
                    dt.Columns.Add("DATE_TO");
                    dt.Columns.Add("UNIT_NAME");
                    dt.Columns.Add("INVOICE_TO");

                    DataRow _ravi = dt.NewRow();
                    _ravi["DATE_FROM"] = reportParameters.DATE_FROM;
                    _ravi["DATE_TO"] = reportParameters.DATE_TO;
                    _ravi["UNIT_NAME"] = reportParameters.Type;
                    _ravi["INVOICE_TO"] = _service.ProductSourceName(reportParameters);
                    dt.Rows.Add(_ravi);

                    ReportDataSource reportDataSource2 = new ReportDataSource();
                    reportDataSource2.Name = "DateRangeDataSet";
                    reportDataSource2.Value = dt;

                    string reportType = reportParameters.REPORT_EXTENSION;
                    Warning[] warnings;
                    string mimeType;
                    string[] streamids;
                    string encoding;
                    string fileNameExtension = reportType == "Excel" ? "xlsx" : "pdf";
                    byte[] renderedBytes;

                    localReport.DataSources.Add(reportDataSource);
                    localReport.DataSources.Add(reportDataSource1);
                    localReport.DataSources.Add(reportDataSource2);

                    renderedBytes = localReport.Render(reportType, "", out mimeType, out encoding, out fileNameExtension, out streamids, out warnings);

                    return new FileContentResult(renderedBytes, mimeType); var result = new FileContentResult(renderedBytes, mimeType);
                    if (reportType.ToLower() == "pdf")
                    {
                        Response.Headers["Content-Disposition"] = $"inline; filename=" + headerData.Rows[0]["REPORT_TITLE"] + ".pdf";
                    }
                    else
                    {
                        result.FileDownloadName = headerData.Rows[0]["REPORT_TITLE"] + "." + fileNameExtension;
                    }
                    return result;
                }
                else
                {
                    return Redirect("/Home/Index");
                }
            }
            return Redirect("/Home/Index");
        }

        public ActionResult CustomerMarketSaleTrends(string q)
        {
            try
            {
                if (q != null)
                {
                    q = _commonservice.Decrypt(q);
                    ReportParams reportParameters = JsonConvert.DeserializeObject<ReportParams>(q);
                    if (reportParameters.SECRET_KEY == ProjectConstants.Secret_Key)
                    {
                        LocalReport localReport = new LocalReport();
                        localReport.ReportPath = Server.MapPath("~/Areas/Target/Report/CustomerMarketSalesTrendReport.rdlc");

                        ReportDataSource reportDataSource = new ReportDataSource();
                        reportDataSource.Name = "ProductCustomerSaleTrends";
                        reportDataSource.Value = _service.CustomerMarketSaleTrends(reportParameters);
                        ReportDataSource reportDataSource1 = new ReportDataSource();

                        reportDataSource1.Name = "DataSet00002";
                        var headerData = _service.GetPageHeaderReport(reportParameters);
                        reportDataSource1.Value = headerData;

                        string reportType = reportParameters.REPORT_EXTENSION;
                        Warning[] warnings;
                        string mimeType;
                        string[] streamids;
                        string encoding;
                        string fileNameExtension = reportType == "Excel" ? "xlsx" : "pdf";
                        byte[] renderedBytes;
                        localReport.DataSources.Add(reportDataSource);
                        localReport.DataSources.Add(reportDataSource1);
                        renderedBytes = localReport.Render(reportType, "", out mimeType, out encoding, out fileNameExtension, out streamids, out warnings);
                        var result = new FileContentResult(renderedBytes, mimeType);
                        if (reportType.ToLower() == "pdf")
                        {
                            Response.Headers["Content-Disposition"] = $"inline; filename=" + headerData.Rows[0]["REPORT_TITLE"] + ".pdf";
                        }
                        else
                        {
                            result.FileDownloadName = headerData.Rows[0]["REPORT_TITLE"] + "." + fileNameExtension;
                        }
                        return result;
                    }
                    else
                    {
                        return Redirect("/Home/Index");
                    }
                }
                return Redirect("/Home/Index");
            }
            catch (Exception exp)
            {
                throw exp;
            }
        }

        //Product Customer Sale Trends	107
        public ActionResult ProductCustomerSaleTrends(string q)
        {
            try
            {
                if (q != null)
                {
                    q = _commonservice.Decrypt(q);
                    ReportParams reportParameters = JsonConvert.DeserializeObject<ReportParams>(q);
                    if (reportParameters.SECRET_KEY == ProjectConstants.Secret_Key)
                    {
                        LocalReport localReport = new LocalReport();

                        if (reportParameters.REPORT_EXTENSION == "Excel")
                            localReport.ReportPath = Server.MapPath("~/Areas/Target/Report/ProductCustomerSalesTrendReportX.rdlc");
                        else
                            localReport.ReportPath = Server.MapPath("~/Areas/Target/Report/ProductCustomerSalesTrendReport.rdlc");

                        ReportDataSource reportDataSource = new ReportDataSource();
                        reportDataSource.Name = "SalesTrend";
                        reportDataSource.Value = _service.ProductCustomerSaleTrends(reportParameters);

                        ReportDataSource reportDataSource1 = new ReportDataSource();
                        reportDataSource1.Name = "DataSet00002";
                        var headerData = _service.GetPageHeaderReport(reportParameters);
                        reportDataSource1.Value = headerData;


                        DataTable dt = new DataTable();
                        dt.Clear();
                        dt.Columns.Add("SALES_TYPE");

                        DataRow _ravi = dt.NewRow();
                        _ravi["SALES_TYPE"] = reportParameters.SALES_TYPE??"All";

                        dt.Rows.Add(_ravi);
                        ReportDataSource reportDataSource2 = new ReportDataSource();
                        reportDataSource2.Name = "DateRangeDataSet";
                        reportDataSource2.Value = dt;

                        string reportType = reportParameters.REPORT_EXTENSION;
                        Warning[] warnings;
                        string mimeType;
                        string[] streamids;
                        string encoding;
                        string fileNameExtension = reportType == "Excel" ? "xlsx" : "pdf";
                        byte[] renderedBytes;
                        localReport.DataSources.Add(reportDataSource);
                        localReport.DataSources.Add(reportDataSource1);
                        localReport.DataSources.Add(reportDataSource2);
                        renderedBytes = localReport.Render(reportType, "", out mimeType, out encoding, out fileNameExtension, out streamids, out warnings);

                        var result = new FileContentResult(renderedBytes, mimeType);
                        if (reportType.ToLower() == "pdf")
                        {
                            Response.Headers["Content-Disposition"] = $"inline; filename=" + headerData.Rows[0]["REPORT_TITLE"] + ".pdf";
                        }
                        else
                        {
                            result.FileDownloadName = headerData.Rows[0]["REPORT_TITLE"] + "." + fileNameExtension;
                        }
                        return result;
                    }
                    else
                    {
                        return Redirect("/Home/Index");
                    }
                }
                return Redirect("/Home/Index");
            }
            catch (Exception exp)
            {
                throw exp;
            }
        }

        //Monthly Product Sales Trend	108
        public ActionResult ProductSaleTrends(string q)
        {
            try
            {
                if (q != null)
                {
                    q = _commonservice.Decrypt(q);
                    ReportParams reportParameters = JsonConvert.DeserializeObject<ReportParams>(q);
                    if (reportParameters.SECRET_KEY == ProjectConstants.Secret_Key)
                    {
                        LocalReport localReport = new LocalReport();
                        if (reportParameters.REPORT_EXTENSION == "Excel")
                        {
                            localReport.ReportPath = Server.MapPath("~/Areas/Target/Report/ProductSalesTrendReportX.rdlc");
                        }
                        else
                        {
                            localReport.ReportPath = Server.MapPath("~/Areas/Target/Report/ProductSalesTrendReport.rdlc");
                        }

                        ReportDataSource reportDataSource = new ReportDataSource();
                        reportDataSource.Name = "ProductSaleTrends";
                        reportDataSource.Value = _service.ProductSaleTrends(reportParameters);
                        ReportDataSource reportDataSource1 = new ReportDataSource();

                        reportDataSource1.Name = "DataSet00002";
                        var headerData = _service.GetPageHeaderReport(reportParameters);
                        headerData.Columns.Add("YEAR");
                        headerData.Rows[0]["YEAR"] = reportParameters.YEAR;
                        reportDataSource1.Value = headerData;

                        string reportType = reportParameters.REPORT_EXTENSION;
                        Warning[] warnings;
                        string mimeType;
                        string[] streamids;
                        string encoding;
                        string fileNameExtension = reportType == "Excel" ? "xlsx" : "pdf";
                        byte[] renderedBytes;
                        localReport.DataSources.Add(reportDataSource);
                        localReport.DataSources.Add(reportDataSource1);
                        renderedBytes = localReport.Render(reportType, "", out mimeType, out encoding, out fileNameExtension, out streamids, out warnings);

                        var result = new FileContentResult(renderedBytes, mimeType);
                        if (reportType.ToLower() == "pdf")
                        {
                            Response.Headers["Content-Disposition"] = $"inline; filename=" + headerData.Rows[0]["REPORT_TITLE"] + ".pdf";
                        }
                        else
                        {
                            result.FileDownloadName = headerData.Rows[0]["REPORT_TITLE"] + "." + fileNameExtension;
                        }
                        return result;
                    }
                    else
                    {
                        return Redirect("/Home/Index");
                    }
                }
                return Redirect("/Home/Index");
            }
            catch (Exception exp)
            {
                throw exp;
            }
        }
    }
}
