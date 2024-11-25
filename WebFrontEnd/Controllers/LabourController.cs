using Microsoft.Reporting.WebForms;
using Model;
using Service;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace WebFrontEnd.Controllers
{
    public class LabourController : Controller
    {
        private LabourService labourService = new LabourService();
        private LookupsService lookupsService = new LookupsService();

        public ActionResult Index()
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                return View();
            }
        }

        #region Public Methods
        public ActionResult LabourReport()
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Permission", "Login");
            }
            else
            {
                List<PayPeriod> payPeriods = lookupsService.GetPayPeriods();
                ViewBag.PayPeriods = payPeriods;

                (ReportViewer reportViewer, int count) = GenerateLabourReport(payPeriods[0].PayWeekNo, payPeriods[0].StartDate.Trim(), payPeriods[0].EndDate.Trim());
                ViewBag.Count = count;
                ViewBag.ReportViewer = reportViewer;

                return View();
            }
        }

        [HttpPost]
        public ActionResult LabourReport(int payWeekNo)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Permission", "Login");
            }
            else
            {
                List<PayPeriod> payPeriods = lookupsService.GetPayPeriods();
                ViewBag.PayPeriods = payPeriods;

                PayPeriod payPeriod = payPeriods.Find(x => x.PayWeekNo == payWeekNo);

                (ReportViewer reportViewer, int count) = GenerateLabourReport(payWeekNo, payPeriod.StartDate.Trim(), payPeriod.EndDate.Trim());
                ViewBag.Count = count;
                ViewBag.ReportViewer = reportViewer;

                return View();
            }
        }
        #endregion

        #region Private Methods
        private (ReportViewer, int) GenerateLabourReport(int payWeekNo, string startDate, string endDate)
        {
            ReportViewer reportViewer = new ReportViewer();
            reportViewer.ProcessingMode = ProcessingMode.Local;
            reportViewer.AsyncRendering = false;
            reportViewer.SizeToReportContent = true;
            reportViewer.LocalReport.ReportPath = Request.MapPath(Request.ApplicationPath) + @"\Reports\LabourReport.rdlc";
            DataTable dt = labourService.GetLabourReportDetails(payWeekNo, Convert.ToDateTime(startDate), Convert.ToDateTime(endDate));
            reportViewer.LocalReport.DataSources.Add(new ReportDataSource("LabourReportInfo", dt));
            ReportParameter parm1 = new ReportParameter("startDate", startDate);
            reportViewer.LocalReport.SetParameters(parm1);
            ReportParameter parm2 = new ReportParameter("endDate", endDate);
            reportViewer.LocalReport.SetParameters(parm2);
            int count = dt.Rows.Count;
            return (reportViewer, count);
        }
        #endregion
    }
}