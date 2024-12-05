using Microsoft.Reporting.WebForms;
using Model;
using OfficeOpenXml;
using Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace WebFrontEnd.Controllers
{
    public class WharfController : Controller
    {
        private readonly LookupsService lookups = new LookupsService();
        private readonly WharfService service = new WharfService();
        public ActionResult Index()
        {
            if(Session["Username"] == null)
            {
                return RedirectToAction("Permission", "Login");
            }
            else
            {
                return View();
            }
        }

        #region Wharf Info
        public ActionResult WharfTransacitons()
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Permission", "Login");
            }
            else
            {
                List<WharfInfo> info = service.GetWharfInfo();
                ViewBag.Count = info.Count;
                ViewBag.ReportViewer = GenerateWharfReport(info);

                return View("WharfReport");
            }
        }

        public ActionResult DailyDataPickDate()
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Permission", "Login");
            }
            else
            {
                ViewBag.Vendors = lookups.GetVendors();
                return View();
            }
        }

        [HttpPost]
        public ActionResult DailyDataPickDate(DateTime? date, string vendor)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Permission", "Login");
            }
            else
            {
                if (!date.HasValue)
                {
                    ViewBag.Msg = "Date is requried!";
                    return View();
                }
                if(date.Value > DateTime.Now)
                {
                    ViewBag.Msg = "Date cannot be in the future.";
                    return View();
                }

                ViewBag.ReportViewer = GenerateDailyWharfReport(service.GetDailyWharfBoatInfo(date.Value, vendor), service.GetDailyWharfInfo2(date.Value, vendor), date.Value.ToString("yyyy-MM-dd"));

                return View("DailyDataDisplay");
            }
        }

        public ActionResult DailyDataDisplay()
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Permission", "Login");
            }
            else
            {
                return View();
            }
        }

        public ActionResult DailyDataDateRange()
        {
            if(Session["Username"] == null)
            {
                return RedirectToAction("Permission", "Login");
            }
            else
            {
                ViewBag.Locations = service.GetLocationsNoAll();
                ViewBag.SequenceNumbers = lookups.GetSequenceNumbers();

                return View();
            }
        }


        [HttpPost]
        public ActionResult DailyDataDateRange(DateTime? start, DateTime? end, string sequence, int wharfID)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Permission", "Login");
            }
            else
            {
                ViewBag.Locations = service.GetLocationsNoAll();
                ViewBag.SequenceNumbers = lookups.GetSequenceNumbers();

                if (!start.HasValue || !end.HasValue)
                {
                    ViewBag.Msg = "Both Dates are required!";
                    return View();
                }
                end = end.Value.AddHours(23).AddMinutes(59).AddSeconds(59);
                if (start.Value > DateTime.Now || end.Value > DateTime.Now.AddDays(1))
                {
                    ViewBag.Msg = "Neither Date cannot be in the future!";
                    return View();
                }
                if (start >= end)
                {
                    ViewBag.Msg = "Start Date cannot be ahead of the End Date";
                    return View();
                }

                List<DailyWharfBoatInfo> boatInfo = service.GetDailyWharfBoatInfo(start.Value, end.Value, wharfID, sequence);
                List<DailyWharfInfo> wharfInfo = service.GetDailyWharfInfo(start.Value, end.Value, wharfID, sequence);

                ViewBag.ReportViewer = GenerateDailyWharfReport(boatInfo, wharfInfo, $"{start.Value.ToString("yyyy-MM-dd")} - {end.Value.ToString("yyyy-MM-dd")}");

                return View("DailyDataDisplay");
            }
        }

        public ActionResult FilterByDates()
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Permission", "Login");
            }
            else
            {
                return View();
            }
        }

        [HttpPost]
        public ActionResult FilterByDates(DateTime? start, DateTime? end)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Permission", "Login");
            }
            else
            {
                if (!start.HasValue || !end.HasValue)
                {
                    ViewBag.Msg = "Both Dates are required!";
                    return View();
                }
                end = end.Value.AddHours(23).AddMinutes(59).AddSeconds(59);
                if (start.Value > DateTime.Now || end.Value > DateTime.Now.AddDays(1))
                {
                    ViewBag.Msg = "Neither Date cannot be in the future!";
                    return View();
                }
                if (start >= end)
                {
                    ViewBag.Msg = "Start Date cannot be ahead of the End Date";
                    return View();
                }

                List<WharfInfo> info = service.GetWharfInfoByDates(start.Value, end.Value);
                ViewBag.Count = info.Count;
                ViewBag.ReportViewer = GenerateWharfReport(info);

                return View("WharfReport");
            }
        }

        public ActionResult FilterBySequence()
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Permission", "Login");
            }
            else
            {
                ViewBag.SequenceNumbers = lookups.GetSequenceNumbers();

                return View();
            }
        }

        [HttpPost]
        public ActionResult FilterBySequence(string sequence)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Permission", "Login");
            }
            else
            {
                ViewBag.SequenceNumbers = lookups.GetSequenceNumbers();

                List<WharfInfo> info = service.GetWharfInfoBySeqNum(sequence);
                ViewBag.Count = info.Count;
                ViewBag.ReportViewer = GenerateWharfReport(info);

                return View("WharfReport");
            }
        }

        public ActionResult FilterByDatesVendor()
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Permission", "Login");
            }
            else
            {
                ViewBag.Vendors = lookups.GetVendors();
                return View();
            }
        }

        [HttpPost]
        public ActionResult FilterByDatesVendor(DateTime? start, DateTime? end, string vendor)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Permission", "Login");
            }
            else
            {
                if (!start.HasValue || !end.HasValue)
                {
                    ViewBag.Msg = "Both Dates are required!";
                    return View();
                }
                end = end.Value.AddHours(23).AddMinutes(59).AddSeconds(59);
                if (start.Value > DateTime.Now || end.Value > DateTime.Now.AddDays(1))
                {
                    ViewBag.Msg = "Neither Date cannot be in the future!";
                    return View();
                }
                if (start >= end)
                {
                    ViewBag.Msg = "Start Date cannot be ahead of the End Date";
                    return View();
                }

                List<WharfInfo> info = service.GetWharfInfoByDatesVendor(start.Value, end.Value, vendor);
                ViewBag.Count = info.Count;
                ViewBag.ReportViewer = GenerateWharfReport(info);

                return View("WharfReport");
            }
        }

        public ActionResult FilterByWharf()
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Permission", "Login");
            }
            else
            {
                ViewBag.Locations = service.GetLocations();

                return View();
            }
        }

        [HttpPost]
        public ActionResult FilterByWharf(int wharfID)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Permission", "Login");
            }
            else
            {
                ViewBag.Locations = service.GetLocations();

                List<WharfInfo> info = new List<WharfInfo>();

                if (wharfID > 0)
                    info = service.GetWharfInfoByWharf(wharfID);
                else if (wharfID == 0)
                    info = service.GetWharfInfo();

                ViewBag.Count = info.Count;
                ViewBag.ReportViewer = GenerateWharfReport(info);

                return View("WharfReport");
            }
        }

        public ActionResult WharfReport()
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

        public ActionResult ExportWharfData()
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                ViewBag.Locations = service.GetLocations();

                return View();
            }
        }

        [HttpPost]
        public ActionResult ExportWharfData(DateTime? date, int wharfID)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                ViewBag.Locations = service.GetLocations();

                if (!date.HasValue)
                {
                    ViewBag.Msg = "Date is required.";
                    return View();
                }
                if (date.Value > DateTime.Now)
                {
                    ViewBag.Msg = "Date cannot be in the future.";
                    return View();
                }

                return RedirectToAction("ExportDataToCSV", new { date = date.Value, wharfID });
            }
        }

        public ActionResult ExportDataToCSV(DateTime date, int wharfID)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("CheckPermission", "Login");
            }
            else
            {
                List<WharfInfo> info = new List<WharfInfo>();

                if (wharfID == 0)
                    info = service.GetDataForExport(date);
                else
                    info = service.GetDataForExportByWharf(date, wharfID);

                string txtInfo = string.Empty;

                txtInfo += "TranID,SlipNumber,TransactionDate,LocationCode,VendorCode,ItemNumber,ItemDesc,GrossWeight,PalletWeight,CrateType,CrateCount,NetWeight\r\n";

                foreach(WharfInfo item in info)
                {
                    //string txtDate = item.DateTime.ToString("MM/dd/yyyy");
                    string txtDate = string.Format("{0:MM/dd/yyyy}", item.DateTime);
                    txtDate = txtDate.Replace('-', '/');
                    txtInfo += $"{item.TransNo},{item.SequenceNo},{txtDate},{item.WharfLocation},{item.BoatID},{item.ItemCode},{item.Product},{item.GrossWeight},{item.PalletWeight},{item.CrateType},{item.CrateCount},{item.NeyWeight},\r\n";
                }

                return Content(txtInfo, "text/csv");
            }
        }

        private ReportViewer GenerateWharfReport(List<WharfInfo> info)
        {
            ReportViewer reportViewer = new ReportViewer
            {
                ProcessingMode = ProcessingMode.Local,
                AsyncRendering = false,
                SizeToReportContent = true
            };

            reportViewer.LocalReport.ReportPath = Request.MapPath(Request.ApplicationPath) + @"\Reports\Wharf.rdlc";
            reportViewer.LocalReport.DataSources.Add(new ReportDataSource("WharfInfo", info));

            return reportViewer;
        }

        private ReportViewer GenerateDailyWharfReport(List<DailyWharfBoatInfo> boatInfo, List<DailyWharfInfo> wharfInfo, string date)
        {
            ReportViewer reportViewer = new ReportViewer
            {
                ProcessingMode = ProcessingMode.Local,
                AsyncRendering = false,
                SizeToReportContent = true
            };

            reportViewer.LocalReport.ReportPath = Request.MapPath(Request.ApplicationPath) + @"\Reports\WharfDaily.rdlc";
            reportViewer.LocalReport.DataSources.Add(new ReportDataSource("BoatInfo", boatInfo));
            reportViewer.LocalReport.DataSources.Add(new ReportDataSource("WharfInfo", wharfInfo));
            ReportParameter parm = new ReportParameter("date", date);
            reportViewer.LocalReport.SetParameters(parm);

            return reportViewer;
        }
        #endregion

        #region Locations
        public ActionResult ManageLocations()
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Permission", "Login");
            }
            else
            {
                return View(service.GetLocationsNoAll());
            }
        }

        public ActionResult AddLocation()
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Permission", "Login");
            }
            else
            {
                return View(new WharfLocation());
            }
        }

        [HttpPost]
        public ActionResult AddLocation(WharfLocation info)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Permission", "Login");
            }
            else
            {
                if(string.IsNullOrEmpty(info.LocationName) || string.IsNullOrWhiteSpace(info.LocationName) || info.LocationName.Length > 20)
                {
                    ViewBag.Msg = "Location Name is required and cannot be more than 20 characters.";
                    return View(info);
                }
                if (string.IsNullOrEmpty(info.Description) || string.IsNullOrWhiteSpace(info.Description) || info.Description.Length > 100)
                {
                    ViewBag.Msg = "Location Description is required and cannot be more than 100 characters.";
                    return View(info);
                }
                if (!service.AddLocation(info))
                {
                    ViewBag.Msg = "There was a problem, please try again or contact your system administrator.";
                    return View(info);
                }

                return RedirectToAction("ManageLocations");
            }
        }

        public ActionResult EditLocation(int id)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Permission", "Login");
            }
            else
            {
                return View(service.GetLocation(id));
            }
        }

        [HttpPost]
        public ActionResult EditLocation(WharfLocation info)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Permission", "Login");
            }
            else
            {
                if (string.IsNullOrEmpty(info.LocationName) || string.IsNullOrWhiteSpace(info.LocationName) || info.LocationName.Length > 20)
                {
                    ViewBag.Msg = "Location Name is required and cannot be more than 20 characters.";
                    return View(info);
                }
                if (string.IsNullOrEmpty(info.Description) || string.IsNullOrWhiteSpace(info.Description) || info.Description.Length > 100)
                {
                    ViewBag.Msg = "Location Description is required and cannot be more than 100 characters.";
                    return View(info);
                }
                if (!service.EditLocation(info))
                {
                    ViewBag.Msg = "There was a problem, please try again or contact your system administrator.";
                    return View(info);
                }

                return RedirectToAction("ManageLocations");
            }
        }
        #endregion

        #region Boats
        public ActionResult ManageBoats()
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Permission", "Login");
            }
            else
            {
                return View(service.GetBoats());
            }
        }

        public ActionResult AddBoat()
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Permission", "Login");
            }
            else
            {
                ViewBag.Locations = service.GetLocations();

                return View(new Boat());
            }
        }

        [HttpPost]
        public ActionResult AddBoat(Boat info)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Permission", "Login");
            }
            else
            {
                ViewBag.Locations = service.GetLocations();

                if (string.IsNullOrEmpty(info.BoatName) || string.IsNullOrWhiteSpace(info.BoatName) || info.BoatName.Length > 100)
                {
                    ViewBag.Msg = "Boat Name is required and cannot be more than 100 characters.";
                    return View(info);
                }
                if (string.IsNullOrEmpty(info.LicenceHolder) || string.IsNullOrWhiteSpace(info.LicenceHolder) || info.LicenceHolder.Length > 100)
                {
                    ViewBag.Msg = "Licence Holder is required and cannot be more than 100 characters.";
                    return View(info);
                }
                if (info.LicenceNo <= 0 || info.LicenceNo > 999999)
                {
                    ViewBag.Msg = "License Number is required and cannot be more than 6 digits";
                    return View(info);
                }
                if (info.VRN <= 0 || info.VRN > 999999)
                {
                    ViewBag.Msg = "VRN is required and cannot be more than 6 digits";
                    return View(info);
                }
                if (!service.AddBoat(info))
                {
                    ViewBag.Msg = "There was a problem, please try again or contact your system administrator.";
                    return View(info);
                }

                return RedirectToAction("ManageBoats");
            }
        }

        public ActionResult EditBoat(int id)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Permission", "Login");
            }
            else
            {
                ViewBag.Locations = service.GetLocations();

                return View(service.GetBoat(id));
            }
        }

        [HttpPost]
        public ActionResult EditBoat(Boat info)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Permission", "Login");
            }
            else
            {
                ViewBag.Locations = service.GetLocations();

                if (string.IsNullOrEmpty(info.BoatName) || string.IsNullOrWhiteSpace(info.BoatName) || info.BoatName.Length > 100)
                {
                    ViewBag.Msg = "Boat Name is required and cannot be more than 100 characters.";
                    return View(info);
                }
                if (string.IsNullOrEmpty(info.LicenceHolder) || string.IsNullOrWhiteSpace(info.LicenceHolder) || info.LicenceHolder.Length > 100)
                {
                    ViewBag.Msg = "Licence Holder is required and cannot be more than 100 characters.";
                    return View(info);
                }
                if (info.LicenceNo <= 0 || info.LicenceNo > 999999)
                {
                    ViewBag.Msg = "License Number is required and cannot be more than 6 digits";
                    return View(info);
                }
                if (info.VRN <= 0 || info.VRN > 999999)
                {
                    ViewBag.Msg = "VRN is required and cannot be more than 6 digits";
                    return View(info);
                }
                if (string.IsNullOrEmpty(info.Enabled) || string.IsNullOrWhiteSpace(info.Enabled))
                {
                    ViewBag.Msg = "Enabled / Disabled is required!";
                    return View(info);
                }
                if (!service.EditBoat(info))
                {
                    ViewBag.Msg = "There was a problem, please try again or contact your system administrator.";
                    return View(info);
                }

                return RedirectToAction("ManageBoats");
            }
        }

        public ActionResult LoadBoats()
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Permission", "Login");
            }
            else
            {
                ViewBag.Devices = lookups.GetDevicesForWharf();

                return View();
            }
        }

        [HttpPost]
        public ActionResult LoadBoats(int deviceID)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Permission", "Login");
            }
            else
            {
                service.LoadBoats(deviceID);

                return RedirectToAction("ManageBoats");
            }
        }

        public ActionResult LoadBoatsAll()
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Permission", "Login");
            }
            else
            {
                service.LoadBoatsAll();

                return RedirectToAction("ManageBoats");
            }
        }

        
        #endregion
    }
}