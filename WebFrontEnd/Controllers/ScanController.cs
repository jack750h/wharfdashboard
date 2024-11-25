using Model;
using Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace WebFrontEnd.Controllers
{
    public class ScanController : Controller
    {
        private readonly ScanService service = new ScanService();
        private readonly LookupsService lookups = new LookupsService();
        private readonly List<string> statuses = new List<string>
        {
            "IN",
            "OUT"
        };

        public ActionResult Index()
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                Session["Scan_EmplNo"] = "";
                Session["Scan_PayWeek"] = 0;
                return View();
            }
        }

        public ActionResult DateEmplSelect()
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Permission", "Login");
            }
            else
            {
                ViewBag.PayPeriods = lookups.GetPayPeriods();
                return View();
            }
        }

        [HttpPost]
        public ActionResult DateEmplSelect(string emplNo, int date)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Permission", "Login");
            }
            else
            {
                ViewBag.PayPeriods = lookups.GetPayPeriods();
                ViewBag.EmplNo = emplNo;
                int empID;

                if (string.IsNullOrEmpty(emplNo) || string.IsNullOrWhiteSpace(emplNo))
                {
                    ViewBag.Msg = "Employee Number is required.";
                    return View();
                }

                if (emplNo.Length > 5)
                    empID = Convert.ToInt32(emplNo.Substring(0, 5).Trim());
                else
                    int.TryParse(emplNo, out empID);

                
                if (date <= 0)
                {
                    ViewBag.Msg = "Date is required";
                    return View();
                }

                Session["Scan_EmplNo"] = emplNo;
                Session["Scan_EmplNoInt"] = empID;
                Session["Scan_PayWeek"] = date;

                return RedirectToAction("ViewRawScans", new { emplNo = empID, date });
            }
        }

        public ActionResult ViewRawScans(int emplNo, int date)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Permission", "Login");
            }
            else
            {
                List<Scan> scans = service.GetRawScans(emplNo, date);
                ViewBag.EmplNo = emplNo;
                ViewBag.Date = date;
                ViewBag.Count = scans.Count();
                ViewBag.Start = lookups.GetStartDate(date);
                ViewBag.End = lookups.GetEndDate(date);
                return View(scans);
            }
        }

        public ActionResult Rollback(int emplNo, int payWeekNo)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Permission", "Login");
            }
            else
            {
                int startDate = lookups.GetStartiDate(payWeekNo);
                int scanTime = service.GetIScanTime(startDate, emplNo);
                service.RollBackEmpl(emplNo, payWeekNo, startDate, scanTime);
                return RedirectToAction("ViewRawScans", new { emplNo, date = payWeekNo });
            }
        }

        public ActionResult EditRawScan(int emplNo, int workDay, int clockNo, int funcNo, int cardNo, int payWeekNo, int scaniTime, string status)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Permission", "Login");
            }
            else
            {
                Scan scan = service.GetRawScan(emplNo, workDay, clockNo, funcNo, cardNo, payWeekNo, scaniTime, status);
                ViewBag.Statuses = statuses;
                ViewBag.PayPeriods = lookups.GetPayPeriods();
                ViewBag.Time = scan.DisplayScanTime;
                ViewBag.Date = scan.DisplayScanDate;
                ViewBag.OEmplNo = emplNo;
                ViewBag.OWorkDay = workDay;
                ViewBag.OClockNo = clockNo;
                ViewBag.OFuncNo = funcNo;
                ViewBag.OCardNo = cardNo;
                ViewBag.OPayWeekNo = payWeekNo;
                ViewBag.OScaniTime = scaniTime;
                ViewBag.OStatus = status;
                return View(scan);
            }
        }

        [HttpPost]
        public ActionResult EditRawScan(Scan scan, string time, DateTime? date, int oEmplNo, int oWorkDay, int oClockNo,
            int oFuncNo, int oCardNo, int oPayWeekNo, int oScaniTime, string oStatus)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Permission", "Login");
            }
            else
            {
                ViewBag.Statuses = statuses;
                ViewBag.PayPeriods = lookups.GetPayPeriods();
                ViewBag.Time = scan.DisplayScanTime;
                ViewBag.Date = scan.DisplayScanDate;
                ViewBag.OEmplNo = oEmplNo;
                ViewBag.OWorkDay = oWorkDay;
                ViewBag.OClockNo = oClockNo;
                ViewBag.OFuncNo = oFuncNo;
                ViewBag.OCardNo = oCardNo;
                ViewBag.OPayWeekNo = oPayWeekNo;
                ViewBag.OScaniTime = oScaniTime;
                ViewBag.OStatus = oStatus;

                if (!date.HasValue)
                {
                    ViewBag.Msg = "Date is required!";
                    return View();
                }

                int start = lookups.GetStartiDate(scan.PayWeekNo);
                int end = lookups.GetEndiDate(scan.PayWeekNo);
                int iDate = Convert.ToInt32(date.Value.ToString("yyyyMMdd"));
                if (iDate < start || iDate > end)
                {
                    ViewBag.Msg = $"Date does not belong to the selected pay week!";
                    return View();
                }
                if (scan.EmplNo <= 0)
                {
                    ViewBag.Msg = $"Employee Number cannot be negative or 0!";
                    return View();
                }
                if (!service.ValidateEmplNo(scan.EmplNo))
                {
                    ViewBag.Msg = "You must enter a valid Employee Number.";
                    return View();
                }
                if (string.IsNullOrEmpty(scan.Status) || string.IsNullOrWhiteSpace(scan.Status))
                {
                    ViewBag.Msg = $"Status is required!";
                    return View();
                }
                if (string.IsNullOrWhiteSpace(time) || string.IsNullOrEmpty(time))
                {
                    ViewBag.Msg = $"Time is required!";
                    return View();
                }
                if (scan.FunctionNo <= 0)
                {
                    ViewBag.Msg = $"Function Number is required!";
                    return View();
                }
                if (!service.ValidateFuncNo(scan.FunctionNo))
                {
                    ViewBag.Msg = "You must enter a valid Function Number.";
                    return View();
                }
                if (date > DateTime.Today)
                {
                    ViewBag.Msg = $"Date cannot be in the future";
                    return View();
                }

                scan.CardNo = scan.EmplNo;
                time = time.Replace(":", "");
                scan.ScaniTime = Convert.ToInt32(time);
                scan.ScanDate = iDate;
                Scan oldScan = service.GetRawScan(oEmplNo, oWorkDay, oClockNo, oFuncNo, oCardNo, oPayWeekNo, oScaniTime, oStatus);

                if (!service.EditRawScan(oldScan, scan))
                {
                    ViewBag.Msg = $"There was a problem saving those changes!";
                    return View();
                }

                Session["Scan_EmplNoInt"] = scan.EmplNo;
                Session["Scan_PayWeek"] = scan.PayWeekNo;

                return RedirectToAction("ViewRawScans", new { emplNo = scan.EmplNo, date = scan.PayWeekNo });
            }
        }

        public ActionResult AddRawScan()
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Permission", "Login");
            }
            else
            {
                ViewBag.Statuses = statuses;
                ViewBag.PayPeriods = lookups.GetPayPeriods();
                return View();
            }
        }

        [HttpPost]
        public ActionResult AddRawScan(Scan scan, string time, DateTime? date)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Permission", "Login");
            }
            else
            {
                ViewBag.Statuses = statuses;
                ViewBag.PayPeriods = lookups.GetPayPeriods();

                if (!date.HasValue)
                {
                    ViewBag.Msg = $"Date is required!";
                    return View();
                }
                int start = lookups.GetStartiDate(scan.PayWeekNo);
                int end = lookups.GetEndiDate(scan.PayWeekNo);
                int iDate = Convert.ToInt32(date.Value.ToString("yyyyMMdd"));
                if (iDate < start || iDate > end)
                {
                    ViewBag.Msg = $"Date does not belong to the selected pay week!";
                    return View();
                }
                if (scan.EmplNo <= 0)
                {
                    ViewBag.Msg = $"Employee Number cannot be negative or 0!";
                    return View();
                }
                if (!service.ValidateEmplNo(scan.EmplNo))
                {
                    ViewBag.Msg = "You must enter a valid Employee Number.";
                    return View();
                }
                if (string.IsNullOrEmpty(scan.Status) || string.IsNullOrWhiteSpace(scan.Status))
                {
                    ViewBag.Msg = $"Status is required!";
                    return View();
                }
                if (string.IsNullOrWhiteSpace(time) || string.IsNullOrEmpty(time))
                {
                    ViewBag.Msg = $"Time is required!";
                    return View();
                }
                if (scan.FunctionNo <= 0)
                {
                    ViewBag.Msg = $"Function Number is required!";
                    return View();
                }
                if (!service.ValidateFuncNo(scan.FunctionNo))
                {
                    ViewBag.Msg = "You must enter a valid Function Number.";
                    return View();
                }
                if (date > DateTime.Today)
                {
                    ViewBag.Msg = $"Date cannot be in the future";
                    return View();
                }

                time = time.Replace(":", "").PadRight(6, '0');
                scan.ScaniTime = Convert.ToInt32(time);
                scan.ScanDate = iDate;
                scan.IsActive = "Y";
                scan.State = 0;
                scan.CardNo = 0;
                scan.ClockNo = 0;
                scan.Source = 28;
                scan.WorkDay = service.GetWorkDay(iDate, scan.EmplNo);

                if (!service.AddRawScan(scan))
                {
                    ViewBag.Msg = $"There was a problem saving that new scan!";
                    return View();
                }

                Session["Scan_EmplNoInt"] = scan.EmplNo;
                Session["Scan_PayWeek"] = scan.PayWeekNo;

                return RedirectToAction("ViewRawScans", new { emplNo = scan.EmplNo, date = scan.PayWeekNo });
            }
        }

        public ActionResult DeleteRawScan(int emplNo, int workDay, int clockNo, int funcNo, int cardNo, int payWeekNo, int scaniTime, string status, int scanDate)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Permission", "Login");
            }
            else
            {
                service.DeleteRawScan(emplNo, workDay, clockNo, funcNo, cardNo, payWeekNo, scaniTime, status, scanDate);

                return RedirectToAction("ViewRawScans", new { emplNo, date = payWeekNo });
            }
        }

        public ActionResult FlipRawScanStatus(int emplNo, int workDay, int clockNo, int funcNo, int cardNo, int payWeekNo, int scaniTime, string oldStatus, int scanDate)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Permission", "Login");
            }
            else
            {
                string newStatus = (oldStatus.Trim().ToUpper() == "IN") ? "OUT" : "IN";

                if (!string.IsNullOrEmpty(newStatus) && !string.IsNullOrWhiteSpace(newStatus))
                    service.FlipRawScanStatus(emplNo, workDay, clockNo, funcNo, cardNo, payWeekNo, scaniTime, oldStatus, newStatus, scanDate);

                return RedirectToAction("ViewRawScans", new { emplNo, date = payWeekNo });
            }
        }

        public ActionResult GroupDateSelect()
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Permission", "Login");
            }
            else
            {
                ViewBag.PayPeriods = lookups.GetPayPeriods();
                ViewBag.Employees = lookups.GetEmployees();
                return View();
            }
        }

        [HttpPost]
        public ActionResult GroupDateSelect(int payWeekNo, List<int> emps)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Permission", "Login");
            }
            else
            {
                ViewBag.PayPeriods = lookups.GetPayPeriods();
                ViewBag.Employees = lookups.GetEmployees();

                if (emps == null)
                {
                    ViewBag.Msg = "You must select at least 1 employee!";
                    return View();
                }
                if (payWeekNo <= 0)
                {
                    ViewBag.Msg = "You must select a pay week!";
                    return View();
                }

                List<Scan> scans = service.GetGroupRawScans(payWeekNo, emps);

                ReSaveTempData(emps, payWeekNo, scans);

                return RedirectToAction("GroupViewRawScans");
            }
        }

        public ActionResult GroupViewRawScans()
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Permission", "Login");
            }
            else
            {
                List<int> emps = (List<int>)TempData["Emps"];
                int groupPayWeekNo = (int)TempData["PayWeekNo"];
                List<Scan> scans = (List<Scan>)TempData["Scans"];
                ReSaveTempData(emps, groupPayWeekNo, scans);

                ViewBag.StartDate = lookups.GetStartDate(groupPayWeekNo);

                ViewBag.Count = scans.Count();
                return View(scans);
            }
        }

        public ActionResult GroupFlipRawScanStatus(int emplNo, int workDay, int clockNo, int funcNo, int cardNo, int payWeekNo, int scaniTime, string oldStatus, int scanDate)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Permission", "Login");
            }
            else
            {
                List<int> emps = (List<int>)TempData["Emps"];
                int oPayWeekNo = (int)TempData["PayWeekNo"];
                List<Scan> scans = (List<Scan>)TempData["Scans"];
                ReSaveTempData(emps, oPayWeekNo, scans);

                string newStatus = (oldStatus.Trim().ToUpper() == "IN") ? "OUT" : "IN";

                if (!string.IsNullOrEmpty(newStatus) && !string.IsNullOrWhiteSpace(newStatus))
                    service.FlipRawScanStatus(emplNo, workDay, clockNo, funcNo, cardNo, payWeekNo, scaniTime, oldStatus, newStatus, scanDate);

                TempData["Scans"] = service.GetGroupRawScans(oPayWeekNo, emps);

                return RedirectToAction("GroupViewRawScans");
            }
        }

        public ActionResult GroupAddRawScan()
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Permission", "Login");
            }
            else
            {
                List<int> emps = (List<int>)TempData["Emps"];
                int oPayWeekNo = (int)TempData["PayWeekNo"];
                List<Scan> scans = (List<Scan>)TempData["Scans"];
                ReSaveTempData(emps, oPayWeekNo, scans);

                ViewBag.Statuses = statuses;
                ViewBag.PayWeek = oPayWeekNo;
                ViewBag.PayPeriods = lookups.GetPayPeriods();

                return View();
            }
        }

        [HttpPost]
        public ActionResult GroupAddRawScan(Scan scan, string time, DateTime? date)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Permission", "Login");
            }
            else
            {
                List<int> emps = (List<int>)TempData["Emps"];
                int oPayWeekNo = (int)TempData["PayWeekNo"];
                List<Scan> scans = (List<Scan>)TempData["Scans"];
                ReSaveTempData(emps, oPayWeekNo, scans);

                ViewBag.Statuses = statuses;
                ViewBag.PayWeek = oPayWeekNo;
                ViewBag.PayPeriods = lookups.GetPayPeriods();

                scan.PayWeekNo = oPayWeekNo;

                if (!date.HasValue)
                {
                    ViewBag.Msg = $"Date is required!";
                    return View();
                }
                int start = lookups.GetStartiDate(scan.PayWeekNo);
                int end = lookups.GetEndiDate(scan.PayWeekNo);
                int iDate = Convert.ToInt32(date.Value.ToString("yyyyMMdd"));
                if (iDate < start || iDate > end)
                {
                    ViewBag.Msg = $"You must pick a date that is within the chosen pay week!";
                    return View();
                }
                if (string.IsNullOrEmpty(scan.Status) || string.IsNullOrWhiteSpace(scan.Status))
                {
                    ViewBag.Msg = $"Status is required!";
                    return View();
                }
                if (string.IsNullOrWhiteSpace(time) || string.IsNullOrEmpty(time))
                {
                    ViewBag.Msg = $"Time is required!";
                    return View();
                }
                if (scan.FunctionNo <= 0)
                {
                    ViewBag.Msg = $"Function Number is required!";
                    return View();
                }
                if (!service.ValidateFuncNo(scan.FunctionNo))
                {
                    ViewBag.Msg = "You must enter a valid Function Number.";
                    return View();
                }
                if (date > DateTime.Today)
                {
                    ViewBag.Msg = $"Date cannot be in the future";
                    return View();
                }

                time = time.Replace(":", "").PadRight(6, '0');
                scan.ScaniTime = Convert.ToInt32(time);
                scan.ScanDate = iDate;
                scan.IsActive = "Y";
                scan.State = 0;
                scan.CardNo = 0;
                scan.ClockNo = 0;
                scan.Source = 28;
                scan.WorkDay = 0;

                service.GroupAddRawScans(emps, scan);

                TempData["Scans"] = service.GetGroupRawScans(oPayWeekNo, emps);

                return RedirectToAction("GroupViewRawScans");
            }
        }

        public ActionResult GroupEditRawScans()
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Permission", "Login");
            }
            else
            {
                List<int> emps = (List<int>)TempData["Emps"];
                int groupPayWeekNo = (int)TempData["PayWeekNo"];
                List<Scan> scans = (List<Scan>)TempData["Scans"];
                ReSaveTempData(emps, groupPayWeekNo, scans);

                ViewBag.PayWeek = groupPayWeekNo;
                ViewBag.PayPeriods = lookups.GetPayPeriods();

                return View();
            }
        }

        [HttpPost]
        public ActionResult GroupEditRawScans(ScanFilters filter)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Permission", "Login");
            }
            else
            {
                List<int> emps = (List<int>)TempData["Emps"];
                int groupPayWeekNo = (int)TempData["PayWeekNo"];
                List<Scan> scans = (List<Scan>)TempData["Scans"];
                ReSaveTempData(emps, groupPayWeekNo, scans);

                ViewBag.PayWeek = groupPayWeekNo;
                ViewBag.PayPeriods = lookups.GetPayPeriods();

                int iStart = lookups.GetStartiDate(groupPayWeekNo);
                int iEnd = lookups.GetEndiDate(groupPayWeekNo);
                int iDate = Convert.ToInt32(filter.Date.ToString("yyyyMMdd"));
                if (iDate < iStart || iDate > iEnd)
                {
                    ViewBag.Msg = $"You must pick a date that is within the chosen pay week!";
                    return View();
                }

                Console.Write(filter);

                filter.PayWeekNo = groupPayWeekNo;

                //validation
                if (filter.Date == null || filter.Date > DateTime.Now)
                {
                    ViewBag.Msg = "Date is required and cannot be in the future!";
                    return View();
                }
                if (filter.EndTime == null || filter.EndTime < filter.StartTime)
                {
                    ViewBag.Msg = "End time cannot be before Start time!";
                    return View();
                }
                //if (filter.FirstOrAll <= 0)
                //{
                //    ViewBag.Msg = "First or All must be selected!";
                //    return View();
                //}
                if (filter.StartTime == null || filter.StartTime > filter.EndTime)
                {
                    ViewBag.Msg = "Start time cannot be after End time!";
                    return View();
                }
                if (filter.Status <= 0)
                {
                    ViewBag.Msg = "Status must be selected!";
                    return View();
                }

                TempData["ScanFilters"] = filter;

                return RedirectToAction("GroupEditRawScan");
            }
        }

        public ActionResult GroupEditRawScan()
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Permission", "Login");
            }
            else
            {
                List<int> emps = (List<int>)TempData["Emps"];
                int groupPayWeekNo = (int)TempData["PayWeekNo"];
                List<Scan> scans = (List<Scan>)TempData["Scans"];
                ReSaveTempData(emps, groupPayWeekNo, scans);
                ScanFilters filter = (ScanFilters)TempData["ScanFilters"];
                TempData["ScanFilters"] = filter;

                Console.WriteLine(filter);

                ViewBag.Statuses = statuses;
                ViewBag.PayWeek = groupPayWeekNo;
                ViewBag.PayPeriods = lookups.GetPayPeriods();

                return View();
            }
        }

        [HttpPost]
        public ActionResult GroupEditRawScan(Scan scan, string time, DateTime? date)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Permission", "Login");
            }
            else
            {
                List<int> emps = (List<int>)TempData["Emps"];
                int groupPayWeekNo = (int)TempData["PayWeekNo"];
                List<Scan> scans = (List<Scan>)TempData["Scans"];
                ReSaveTempData(emps, groupPayWeekNo, scans);
                ScanFilters filter = (ScanFilters)TempData["ScanFilters"];
                TempData["ScanFilters"] = filter;

                Console.WriteLine(filter);

                ViewBag.Statuses = statuses;
                ViewBag.PayWeek = scan.PayWeekNo;//groupPayWeekNo;
                ViewBag.PayPeriods = lookups.GetPayPeriods();

                //scan.PayWeekNo = groupPayWeekNo;

                if (!date.HasValue)
                {
                    ViewBag.Msg = $"Date is required!";
                    return View();
                }
                int start = lookups.GetStartiDate(scan.PayWeekNo);
                int end = lookups.GetEndiDate(scan.PayWeekNo);
                int iDate = Convert.ToInt32(date.Value.ToString("yyyyMMdd"));
                if (iDate < start || iDate > end)
                {
                    ViewBag.Msg = $"You must pick a date that is within the chosen pay week!";
                    return View();
                }
                if (string.IsNullOrEmpty(scan.Status) || string.IsNullOrWhiteSpace(scan.Status))
                {
                    ViewBag.Msg = $"Status is required!";
                    return View();
                }
                if (string.IsNullOrWhiteSpace(time) || string.IsNullOrEmpty(time))
                {
                    ViewBag.Msg = $"Time is required!";
                    return View();
                }
                if (scan.FunctionNo <= 0)
                {
                    ViewBag.Msg = $"Function Number is required!";
                    return View();
                }
                if (!service.ValidateFuncNo(scan.FunctionNo))
                {
                    ViewBag.Msg = "You must enter a valid Function Number.";
                    return View();
                }
                if (date > DateTime.Today)
                {
                    ViewBag.Msg = $"Date cannot be in the future";
                    return View();
                }

                time = time.Replace(":", "").PadRight(6, '0');
                scan.ScaniTime = Convert.ToInt32(time);
                scan.ScanDate = iDate;
                scan.IsActive = "Y";
                scan.State = 0;
                scan.CardNo = 0;
                scan.ClockNo = 0;
                scan.Source = 28;
                scan.WorkDay = 0;

                Console.WriteLine(filter);

                if (filter.FunctionNo.HasValue)
                {
                    //there is a specific function no
                    service.GroupEditRawScansByFunction(emps, filter, scan);
                }
                else
                {
                    //there is no specific function no
                    service.GroupEditRawScans(emps, filter, scan);
                }

                TempData["Scans"] = service.GetGroupRawScans(groupPayWeekNo, emps);

                return RedirectToAction("GroupViewRawScans");
            }
        }

        public ActionResult GroupDeleteRawScans()
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Permission", "Login");
            }
            else
            {
                List<int> emps = (List<int>)TempData["Emps"];
                int groupPayWeekNo = (int)TempData["PayWeekNo"];
                List<Scan> scans = (List<Scan>)TempData["Scans"];
                ReSaveTempData(emps, groupPayWeekNo, scans);

                ViewBag.PayWeek = groupPayWeekNo;
                ViewBag.PayPeriods = lookups.GetPayPeriods();

                return View();
            }
        }

        [HttpPost]
        public ActionResult GroupDeleteRawScans(ScanFilters filter)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Permission", "Login");
            }
            else
            {
                List<int> emps = (List<int>)TempData["Emps"];
                int groupPayWeekNo = (int)TempData["PayWeekNo"];
                filter.PayWeekNo = groupPayWeekNo;
                List<Scan> scans = (List<Scan>)TempData["Scans"];
                ReSaveTempData(emps, filter.PayWeekNo, scans);

                ViewBag.PayWeek = filter.PayWeekNo;
                ViewBag.PayPeriods = lookups.GetPayPeriods();

                int iStart = lookups.GetStartiDate(filter.PayWeekNo);
                int iEnd = lookups.GetEndiDate(filter.PayWeekNo);
                int iDate = Convert.ToInt32(filter.Date.ToString("yyyyMMdd"));
                if (iDate < iStart || iDate > iEnd)
                {
                    ViewBag.Msg = $"You must pick a date that is within the chosen pay week!";
                    return View();
                }

                Console.Write(filter);

                filter.PayWeekNo = filter.PayWeekNo;

                if (filter.Date == null || filter.Date > DateTime.Now)
                {
                    ViewBag.Msg = "Date is required and cannot be in the future!";
                    return View();
                }
                if (filter.EndTime == null || filter.EndTime < filter.StartTime)
                {
                    ViewBag.Msg = "End time cannot be before Start time!";
                    return View();
                }
                //if (filter.FirstOrAll <= 0)
                //{
                //    ViewBag.Msg = "First or All must be selected!";
                //    return View();
                //}
                if (filter.StartTime == null || filter.StartTime > filter.EndTime)
                {
                    ViewBag.Msg = "Start time cannot be after End time!";
                    return View();
                }
                if (filter.Status <= 0)
                {
                    ViewBag.Msg = "Status must be selected!";
                    return View();
                }

                TempData["ScanFilters"] = filter;

                if (filter.FunctionNo.HasValue)
                {
                    //there is a specific function no
                    service.GroupDeleteRawScansByFunction(emps, filter);
                }
                else
                {
                    //there is no specific function no
                    service.GroupDeleteRawScans(emps, filter);
                }

                TempData["Scans"] = service.GetGroupRawScans(filter.PayWeekNo, emps);

                return RedirectToAction("GroupViewRawScans");
            }
        }

        public ActionResult RollBackWeek()
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Permission", "Login");
            }
            else
            {
                List<int> emps = (List<int>)TempData["Emps"];
                int oPayWeekNo = (int)TempData["PayWeekNo"];
                List<Scan> scans = (List<Scan>)TempData["Scans"];
                int scanDate = lookups.GetStartiDate(oPayWeekNo);
                ReSaveTempData(emps, oPayWeekNo, scans);

                int iScanTime = scans[0].ScaniTime;

                iScanTime /= 10000;

                iScanTime *= 10000;

                service.RollBackWeek(emps, oPayWeekNo, scanDate, iScanTime);

                TempData["Scans"] = service.GetGroupRawScans(oPayWeekNo, emps);

                return RedirectToAction("GroupViewRawScans");
            }
        }

        private void ReSaveTempData(List<int> emps, int payWeekNo, List<Scan> scans)
        {
            TempData["Emps"] = emps;
            TempData["PayWeekNo"] = payWeekNo;
            TempData["Scans"] = scans;
        }
    }
}