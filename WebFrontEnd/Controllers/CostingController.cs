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
    public class CostingController : Controller
    {
        private CostingService costingService = new CostingService();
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
        public ActionResult CostingReport()
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Permission", "Login");
            }
            else
            {
                List<PayPeriod> payPeriods = lookupsService.GetPayPeriods();
                ViewBag.PayPeriods = payPeriods;
                
                (ReportViewer reportViewer, int count) = GenerateCostingReport(payPeriods[0].PayWeekNo, payPeriods[0].StartDate.Trim(), payPeriods[0].EndDate.Trim());
                ViewBag.Count = count;
                ViewBag.ReportViewer = reportViewer;

                return View();
            }
        }

        [HttpPost]
        public ActionResult CostingReport(int payWeekNo)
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

                (ReportViewer reportViewer, int count) = GenerateCostingReport(payWeekNo, payPeriod.StartDate.Trim(), payPeriod.EndDate.Trim());
                ViewBag.Count = count;
                ViewBag.ReportViewer = reportViewer;

                return View();
            }
        }
        #endregion

        #region Private Methods
        private (ReportViewer, int) GenerateCostingReport(int payWeekNo, string startDate, string endDate)
        {
            ReportViewer reportViewer = new ReportViewer();
            reportViewer.ProcessingMode = ProcessingMode.Local;
            reportViewer.AsyncRendering = false;
            reportViewer.SizeToReportContent = true;
            reportViewer.LocalReport.ReportPath = Request.MapPath(Request.ApplicationPath) + @"\Reports\CostingReport.rdlc";
            DataTable dt = costingService.GetCostingDetails(payWeekNo);
            ReportParameter start = new ReportParameter("startDate", startDate);
            reportViewer.LocalReport.SetParameters(start);
            ReportParameter end = new ReportParameter("endDate", endDate);
            reportViewer.LocalReport.SetParameters(end);
            reportViewer.LocalReport.DataSources.Add(new ReportDataSource("CostingReportInfo", dt));
            int count = dt.Rows.Count;
            return (reportViewer,count);
        }
        #endregion
    }
}