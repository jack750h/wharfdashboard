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
    public class BonusController : Controller
    {
        private readonly BonusService service = new BonusService();
        private readonly LookupsService lookupsService = new LookupsService();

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

        public ActionResult BonusA()
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Permission", "Login");
            }
            else
            {
                ViewBag.PayPeriods = lookupsService.GetPayPeriods();
                return View();
            }
        }

        [HttpPost]
        public ActionResult BonusA(int payWeekNo)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Permission", "Login");
            }
            else
            {
                ViewBag.PayPeriods = lookupsService.GetPayPeriods();
                string startDate = lookupsService.GetStartDate(payWeekNo);
                string endDate = lookupsService.GetEndDate(payWeekNo);
                service.FillBonusTable(startDate);
                return RedirectToAction("BonusAReport", new { startDate, endDate });
            }
        }

        public ActionResult BonusAReport(string startDate, string endDate)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Permission", "Login");
            }
            else
            {
                (ViewBag.ReportViewer, ViewBag.Count) = GenerateBonusAReport(startDate, endDate);
                return View();
            }
        }

        public ActionResult BonusC()
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Permission", "Login");
            }
            else
            {
                ViewBag.PayPeriods = lookupsService.GetPayPeriods();
                return View();
            }
        }

        [HttpPost]
        public ActionResult BonusC(int payWeekNo)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Permission", "Login");
            }
            else
            {
                ViewBag.PayPeriods = lookupsService.GetPayPeriods();
                string startDate = lookupsService.GetStartDate(payWeekNo);
                string endDate = lookupsService.GetEndDate(payWeekNo);
                return RedirectToAction("BonusCReport", new { startDate, endDate });
            }
        }

        public ActionResult BonusCReport(string startDate, string endDate)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Permission", "Login");
            }
            else
            {
                (ViewBag.ReportViewer, ViewBag.Count) = GenerateBonusCReport(startDate, endDate);
                return View();
            }
        }

        #region Private Methods
        private (ReportViewer, int) GenerateBonusAReport(string startDate, string endDate)
        {
            ReportViewer reportViewer = new ReportViewer();
            reportViewer.ProcessingMode = ProcessingMode.Local;
            reportViewer.AsyncRendering = false;
            reportViewer.SizeToReportContent = true;
            reportViewer.LocalReport.ReportPath = Request.MapPath(Request.ApplicationPath) + @"\Reports\BonusAReport.rdlc";
            DataTable dt = service.GetBonusAReportDetails(startDate, endDate);
            reportViewer.LocalReport.DataSources.Add(new ReportDataSource("BonusAInfo", dt));
            ReportParameter start = new ReportParameter("startDate", startDate);
            reportViewer.LocalReport.SetParameters(start);
            ReportParameter end = new ReportParameter("endDate", endDate);
            reportViewer.LocalReport.SetParameters(end);
            return (reportViewer, dt.Rows.Count);
        }

        private (ReportViewer, int) GenerateBonusCReport(string startDate, string endDate)
        {
            ReportViewer reportViewer = new ReportViewer();
            reportViewer.ProcessingMode = ProcessingMode.Local;
            reportViewer.AsyncRendering = false;
            reportViewer.SizeToReportContent = true;
            reportViewer.LocalReport.ReportPath = Request.MapPath(Request.ApplicationPath) + @"\Reports\BonusCReport.rdlc";
            DataTable dt = service.GetBonusCReport(startDate);
            reportViewer.LocalReport.DataSources.Add(new ReportDataSource("DataSet1", dt));
            ReportParameter start = new ReportParameter("startDate", startDate);
            reportViewer.LocalReport.SetParameters(start);
            ReportParameter end = new ReportParameter("endDate", endDate);
            reportViewer.LocalReport.SetParameters(end);
            return (reportViewer, dt.Rows.Count);
        }
        #endregion
    }
}