using Microsoft.Reporting.WebForms;
using Model;
using Service;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.UI.WebControls;

namespace WebFrontEnd.Controllers
{
    public class AttendanceController : Controller
    {
        private AttendanceService service = new AttendanceService();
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

        #region Employee Methods
        public ActionResult AttendanceReport()
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Permission", "Login");
            }
            else
            {
                ViewBag.Functions = lookupsService.GetFunctions();
                ReportViewer reportViewer = DailyReportViewer();

                Session["Function"] = null;

                ViewBag.ReportViewer = reportViewer;
                return View();
            }
        }

        [HttpPost]
        public ActionResult AttendanceReport(int functionID)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Permission", "Login");
            }
            else
            {
                ViewBag.Functions = lookupsService.GetFunctions();
                if (functionID == 0)
                {
                    ViewBag.ReportViewer = DailyReportViewer();
                    return View();
                }

                Session["Function"] = functionID;

                ViewBag.ReportViewer = DailyReportViewerByFunc(functionID);
                return View();
            }
        }

        public ActionResult AttendanceReportByDay()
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
        public ActionResult AttendanceReportByDay(DateTime? date)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Permission", "Login");
            }
            else
            {
                if (date == null)
                {
                    ViewBag.Msg = "Date is requried.";
                    return View();
                }
                if (date >= DateTime.Today)
                {
                    ViewBag.Msg = "Date cannot be today's date or in the future.";
                    return View();
                }
                return RedirectToAction("AttendanceReportByDate", new { date });
            }
        }

        public ActionResult AttendanceReportByDate(DateTime date)
        {
            if (Session["Username"] == null )
            {
                return RedirectToAction("Permission", "Login");
            }
            else
            {
                ViewBag.Functions = lookupsService.GetFunctions();
                ViewBag.Date = date;
                ReportViewer reportViewer = DailyReportViewerByDate(date);

                ViewBag.ReportViewer = reportViewer;
                return View();
            }
        }

        [HttpPost]
        public ActionResult AttendanceReportByDate(DateTime date, int functionID)
        {
            if (Session["Username"] == null )
            {
                return RedirectToAction("Permission", "Login");
            }
            else
            {
                ViewBag.Functions = lookupsService.GetFunctions();
                ViewBag.Date = date;
                if (functionID == 0)
                {
                    ViewBag.ReportViewer = DailyReportViewerByDate(date);
                    return View();
                }

                ViewBag.ReportViewer = DailyReportViewerByFuncAndDate(functionID, date);
                return View();
            }
        }

        public ActionResult AttendanceReportByWeek()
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
        public ActionResult AttendanceReportByWeek(DateTime? date)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Permission", "Login");
            }
            else
            {
                if (date == null)
                {
                    ViewBag.Msg = "Date is required.";
                    return View();
                }
                DateTime beginningOfWeek = date.Value.AddDays(-(int)date.Value.DayOfWeek);
                DateTime endOfWeek = date.Value.AddDays(-(int)date.Value.DayOfWeek + 6);
                if (date > DateTime.Today)
                {
                    ViewBag.Msg = "Date cannot be in the future.";
                    return View();
                }
                return RedirectToAction("WeeklyAttendanceReportByWeek", new { beginningOfWeek, endOfWeek});
            }
        }

        public ActionResult WeeklyAttendanceReportByWeek(DateTime beginningOfWeek, DateTime endOfWeek)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Permission", "Login");
            }
            else
            {
                ViewBag.Functions = lookupsService.GetFunctions();
                ViewBag.Start = beginningOfWeek;
                ViewBag.End = endOfWeek;

                ReportViewer reportViewer = WeeklyReportViewerByWeek(beginningOfWeek, endOfWeek);

                ViewBag.ReportViewer = reportViewer;
                return View();
            }
        }

        [HttpPost]
        public ActionResult WeeklyAttendanceReportByWeek(DateTime beginningOfWeek, DateTime endOfWeek, int functionID)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Permission", "Login");
            }
            else
            {
                ViewBag.Functions = lookupsService.GetFunctions();
                ViewBag.Start = beginningOfWeek;
                ViewBag.End = endOfWeek;
                if (functionID == 0)
                {
                    ViewBag.ReportViewer = WeeklyReportViewerByWeek(beginningOfWeek, endOfWeek);
                    return View();
                }
                ReportViewer reportViewer = WeeklyReportViewerByFuncAndWeek(beginningOfWeek, endOfWeek, functionID);

                ViewBag.ReportViewer = reportViewer;
                return View();
            }
        }

        public ActionResult AttendanceReportByYear()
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
        public JsonResult GetFunctions1(string Prefix)
        {
            //Note : you can bind same list from database  
            List<Function> ObjList = lookupsService.GetFunctions();
            //Searching records from list using LINQ query  
            var Name = (from N in ObjList
                        where N.Description.ToLower().Contains(Prefix.ToLower())
                        select new { N.Description });
            return Json(Name, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult AttendanceReportByYear(string year, Function func)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Permission", "Login");
            }
            else
            {
                int funcID;

                if (string.IsNullOrEmpty(func.Description) || string.IsNullOrWhiteSpace(func.Description))
                {
                    ViewBag.Msg = "Function is required.";
                    return View();
                }

                if (func.Description.Length > 4)
                    funcID = Convert.ToInt32(func.Description.Substring(0, 3).Trim());
                else
                {
                    if(!int.TryParse(func.Description, out funcID))
                    {
                        ViewBag.Msg = "That is not a valid Function.";
                        return View();
                    }
                }
                
                if (!int.TryParse(year, out int iYear))
                {
                    ViewBag.Msg = "That is not a valid year.";
                    return View();
                }
                if(iYear > DateTime.Now.Year)
                {
                    ViewBag.Msg = "Year cannot be in the future.";
                    return View();
                }
                
                return RedirectToAction("AttendanceReportByYearDisplay", new { year = iYear, functionID = funcID });
            }
        }

        public ActionResult AttendanceReportByYearDisplay(int year, int functionID)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Permission", "Login");
            }
            else
            {
                ViewBag.Year = year.ToString();
                ViewBag.Function = lookupsService.GetFunctionName(functionID);
                return View(service.GetAttendanceByYear(year, functionID));
            }
        }

        public ActionResult IndividualAttendanceReport()
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Permission", "Login");
            }
            else
            {
                if (Session["ViewStartDate"] == null)
                    ViewBag.StartDate = DateTime.Today.AddDays(-1);
                else
                    ViewBag.StartDate = Session["ViewStartDate"];

                if (Session["ViewEndDate"] == null)
                    ViewBag.EndDate = DateTime.Today.AddDays(-1);
                else
                    ViewBag.EndDate = Session["ViewEndDate"];

                return View();
            }
        }

        [HttpPost]
        public JsonResult GetEmpNames(string Prefix)
        {
            //Note : you can bind same list from database  
            List<Employee> ObjList = lookupsService.GetEmployees();
            //Searching records from list using LINQ query  
            var Name = (from N in ObjList
                        where N.FullName.ToLower().Contains(Prefix.ToLower())
                        select new { N.FullName });
            return Json(Name, JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult IndividualAttendanceReport(Employee emp, DateTime? startDate, DateTime? endDate)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Permission", "Login");
            }
            else
            {
                int empID;
                ViewBag.StartDate = DateTime.Today.AddDays(-1);
                ViewBag.EndDate = DateTime.Today.AddDays(-1);

                if (string.IsNullOrEmpty(emp.FullName) || string.IsNullOrWhiteSpace(emp.FullName))
                {
                    ViewBag.Msg = "Employee Number is required.";
                    return View();
                }

                if (emp.FullName.Length > 5)
                    empID = Convert.ToInt32(emp.FullName.Substring(0, 5).Trim());
                else
                    int.TryParse(emp.FullName, out empID);

                if (startDate == null || endDate == null)
                {
                    ViewBag.Msg = "Both dates are requried.";
                    return View();
                }
                if (startDate > endDate)
                {
                    ViewBag.Msg = "End Date cannot be before Start Date.";
                    return View();
                }
                if (startDate > DateTime.Now || endDate > DateTime.Now)
                {
                    ViewBag.Msg = "Start Date or End Date cannot be in the future.";
                    return View();
                }
                if (endDate >= DateTime.Today)
                {
                    ViewBag.Msg = "End Date cannot be today's date.";
                    return View();
                }

                Session["ViewStartDate"] = startDate;

                Session["ViewEndDate"] = endDate;

                ViewBag.EndDate = Session["ViewEndDate"];

                ViewBag.StartDate = Session["ViewStartDate"];

                return RedirectToAction("IndividualAttendanceReportDisplay", new { empID, startDate, endDate });
            }
        }

        public ActionResult IndividualAttendanceReportDisplay(int empID, DateTime startDate, DateTime endDate)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Permission", "Login");
            }
            else
            {
                (IndividualDetails deets, List<OtherDays> otherDays, List<OtherDaysCount> otherDaysCount) = service.GetIndividualDetails(startDate, endDate, empID);
                List<DateTime> absentDays = service.GetAbsentDays(empID, startDate, endDate);
                ViewBag.AbsentDays = absentDays;
                ViewBag.AbsentDaysCount = absentDays.Count();
                ViewBag.OtherDays = otherDays;
                ViewBag.OTCount = otherDays.Count();
                ViewBag.OtherDaysCount = otherDaysCount;
                ViewBag.OTCountCount = otherDaysCount.Count();
                return View(deets);
            }
        }
        #endregion

        #region Admin / Supervisor Methods
        public ActionResult DisableStatus(int statusID)
        {
            if (Session["Username"] == null || (int)Session["Access"] > 2)
            {
                return RedirectToAction("Permission", "Login");
            }
            else
            {
                if (!service.EnableDisableStatus(statusID, false))
                    ViewBag.Msg = "There was a problem, please check your connection and try again.";

                return RedirectToAction("EditStatus", new { id = statusID });
            }
        }

        public ActionResult EnableStatus(int statusID)
        {
            if (Session["Username"] == null || (int)Session["Access"] > 2)
            {
                return RedirectToAction("Permission", "Login");
            }
            else
            {
                if (!service.EnableDisableStatus(statusID, true))
                    ViewBag.Msg = "There was a problem, please check your connection and try again.";

                return RedirectToAction("EditStatus", new { id = statusID });
            }
        }

        public ActionResult ScheduleAdjustment(int emplNo)
        {
            if (Session["Username"] == null || (int)Session["Access"] > 2)
            {
                return RedirectToAction("Permission", "Login");
            }
            else
            {
                ViewBag.EmplNo = emplNo;
                ViewBag.Statuses = service.GetStatusesForToday();
                return View();
            }
        }

        [HttpPost]
        public ActionResult ScheduleAdjustment(Attendance attendance)
        {
            if (Session["Username"] == null || (int)Session["Access"] > 2)
            {
                return RedirectToAction("Permission", "Login");
            }
            else
            {
                ViewBag.Employees = lookupsService.GetEmployees();
                ViewBag.Statuses = service.GetStatuses();

                attendance.iDate = Convert.ToInt32(DateTime.Now.ToString("yyyyMMdd"));

                if (attendance.EmplNo <= 0)
                {
                    ViewBag.Msg = "You must select an Employee.";
                    return View();
                }
                if (attendance.StatusID <= 0)
                {
                    ViewBag.Msg = "You must select a Status.";
                    return View();
                }
                if (!service.InsertAttendanceRecord(attendance))
                {
                    ViewBag.Msg = "That employee was already adjusted or there was a problem saving the adjustment.";
                    return View();
                }

                if(Session["Function"] != null)
                {
                    return RedirectToAction("Testt");
                }
                else
                    return RedirectToAction("AttendanceReport");
            }
        }

        /// <summary>
        /// work around to return user to the same place as before they edited someone's attendance
        /// </summary>
        /// <returns></returns>
        [AcceptVerbs(HttpVerbs.Get)]
        public ActionResult Testt()
        {
            return Testt((int)Session["Function"]);
        }

        /// <summary>
        /// work around to return user to the same place as before they edited someone's attendance
        /// </summary>
        /// <returns></returns>
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult Testt(int functionID)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Permission", "Login");
            }
            else
            {
                ViewBag.Functions = lookupsService.GetFunctions();
                if (functionID == 0)
                {
                    ViewBag.ReportViewer = DailyReportViewer();
                    return View();
                }

                Session["Function"] = functionID;

                ViewBag.ReportViewer = DailyReportViewerByFunc(functionID);
                return View();
            }
        }

        public ActionResult ReportScheduleAdjustment()
        {
            if (Session["Username"] == null || (int)Session["Access"] > 2)
            {
                return RedirectToAction("Permission", "Login");
            }
            else
            {
                ViewBag.Employees = lookupsService.GetEmployees();
                ViewBag.Statuses = service.GetStatuses();
                return View();
            }
        }

        [HttpPost]
        public ActionResult ReportScheduleAdjustment(Attendance attendance)
        {
            if (Session["Username"] == null || (int)Session["Access"] > 2)
            {
                return RedirectToAction("Permission", "Login");
            }
            else
            {
                ViewBag.Employees = lookupsService.GetEmployees();
                ViewBag.Statuses = service.GetStatuses();

                attendance.iDate = Convert.ToInt32(DateTime.Now.ToString("yyyyMMdd"));

                if (attendance.EmplNo <= 0)
                {
                    ViewBag.Msg = "You must select an Employee.";
                    return View();
                }
                if(attendance.StatusID <= 0)
                {
                    ViewBag.Msg = "You must select a Status.";
                    return View();
                }
                if (!service.InsertAttendanceRecord(attendance))
                {
                    ViewBag.Msg = "That employee was already adjusted or there was a problem saving the adjustment.";
                    return View();
                }

                return RedirectToAction("ScheduleAdjustmentAgain");
            }
        }

        public ActionResult ScheduleAdjustmentAgain()
        {
            if (Session["Username"] == null || (int)Session["Access"] > 2)
            {
                return RedirectToAction("Permission", "Login");
            }
            else
            {
                return View();
            }
        }

        public ActionResult AttendanceReportDateRange()
        {
            if (Session["Username"] == null || (int)Session["Access"] > 2)
            {
                return RedirectToAction("Permission", "Login");
            }
            else
            {
                ViewBag.Funcs = lookupsService.GetFunctions();
                ViewBag.Status = service.GetStatusesForToday();
                return View();
            }
        }

        [HttpPost]
        public ActionResult AttendanceReportDateRange(DateTime? startDate, int? functionID, int statusID)
        {
            if (Session["Username"] == null || (int)Session["Access"] > 2)
            {
                return RedirectToAction("Permission", "Login");
            }
            else
            {
                ViewBag.Funcs = lookupsService.GetFunctions();
                ViewBag.Status = service.GetStatusesForToday();
                if (startDate == null)
                {
                    ViewBag.Msg = "Start Date is requried.";
                    return View();
                }
                if(functionID == 0)
                {
                    ViewBag.Msg = "Function is required. Select a function or uncheck the Function checkbox";
                    return View();
                }
                if (startDate > DateTime.Now)
                {
                    ViewBag.Msg = "Start Date cannot be in the future.";
                    return View();
                }

                if(functionID == null)
                {
                    service.EditGroupAttendance(startDate.Value, statusID);
                }
                else
                {
                    service.EditGroupAttendanceByFunction(startDate.Value, functionID.Value, statusID);
                }

                return RedirectToAction("Index", "Attendance");
            }
        }

        public ActionResult EditAttendanceRecord(int id, DateTime? start, DateTime? end, int state)
        {
            if (Session["Username"] == null || (int)Session["Access"] > 2)
            {
                return RedirectToAction("Permission", "Login");
            }
            else
            {
                ViewBag.Start = start;
                ViewBag.End = end;
                ViewBag.State = state;
                ViewBag.Status = service.GetStatuses();
                return View(service.GetAttendanceByID(id));
            }
        }

        [HttpPost]
        public ActionResult EditAttendanceRecord(Attendance attendance, DateTime? startDate, DateTime? endDate, int state)
        {
            if (Session["Username"] == null || (int)Session["Access"] > 2)
            {
                return RedirectToAction("Permission", "Login");
            }
            else
            {
                if (service.EditAttendanceRecord(attendance))
                {
                    if(state == 1)
                        return RedirectToAction("AttendanceReportByDateRange", new { startDate, endDate });
                    else
                        return RedirectToAction("IndividualAttendanceList", new { employeeID = attendance.EmplNo, startDate, endDate });
                }
                ViewBag.Msg = "There was a problem saving that record, please try again.";
                return View();
            }
        }

        public ActionResult StatusList()
        {
            if (Session["Username"] == null || (int)Session["Access"] > 2)
            {
                return RedirectToAction("Permission", "Login");
            }
            else
            {
                return View(service.GetStatusesForList());
            }
        }

        public ActionResult AddNewStatus()
        {
            if (Session["Username"] == null || (int)Session["Access"] > 2)
            {
                return RedirectToAction("Permission", "Login");
            }
            else
            {
                return View(new Status());
            }
        }

        public ActionResult EditStatus(int id)
        {
            if (Session["Username"] == null || (int)Session["Access"] > 2)
            {
                return RedirectToAction("Permission", "Login");
            }
            else
            {
                return View(service.GetStatusByID(id));
            }
        }

        [HttpPost]
        public ActionResult EditStatus(Status status)
        {
            if (Session["Username"] == null || (int)Session["Access"] > 2)
            {
                return RedirectToAction("Permission", "Login");
            }
            else
            {
                if (string.IsNullOrEmpty(status.StatusName) || string.IsNullOrWhiteSpace(status.StatusName))
                {
                    ViewBag.Msg = "Status name is required.";
                    return View();
                }
                if (status.StatusName.Length > 100)
                {
                    ViewBag.Msg = "Status name cannot be longer than 100 characters.";
                    return View();
                }
                if (service.EditStatus(status))
                {
                    return RedirectToAction("StatusList");
                }
                ViewBag.Msg = "There was a problem saving that status, please try again.";
                return View();
            }
        }

        [HttpPost]
        public ActionResult AddNewStatus(Status status)
        {
            if (Session["Username"] == null || (int)Session["Access"] > 2)
            {
                return RedirectToAction("Permission", "Login");
            }
            else
            {
                if(string.IsNullOrEmpty(status.StatusName) || string.IsNullOrWhiteSpace(status.StatusName))
                {
                    ViewBag.Msg = "Status name is required.";
                    return View();
                }
                if(status.StatusName.Length > 100)
                {
                    ViewBag.Msg = "Status name cannot be longer than 100 characters.";
                    return View();
                }
                if (service.AddNewStatus(status))
                {
                    return RedirectToAction("StatusList");
                }
                ViewBag.Msg = "There was a problem saving that status, please try again.";
                return View();
            }
        }

        public ActionResult EditEmployeeAttendance()
        {
            if (Session["Username"] == null || (int)Session["Access"] > 2)
            {
                return RedirectToAction("Permission", "Login");
            }
            else
            {
                if (Session["EditStartDate"] == null)
                    ViewBag.StartDate = DateTime.Today.AddDays(-1);
                else
                    ViewBag.StartDate = Session["EditStartDate"];

                if (Session["EditEndDate"] == null)
                    ViewBag.EndDate = DateTime.Today.AddDays(-1);
                else
                    ViewBag.EndDate = Session["EditEndDate"];

                return View();
            }
        }
        [HttpPost]
        public JsonResult GetEmployees1(string Prefix)
        {
            //Note : you can bind same list from database  
            List<Employee> ObjList = lookupsService.GetEmployees();
            //Searching records from list using LINQ query  
            var Name = (from N in ObjList
                        where N.FullName.ToLower().Contains(Prefix.ToLower())
                        select new { N.FullName });
            return Json(Name, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult EditEmployeeAttendance(Employee emp, DateTime? startDate, DateTime? endDate)
        {
            if (Session["Username"] == null || (int)Session["Access"] > 2)
            {
                return RedirectToAction("Permission", "Login");
            }
            else
            {
                int empID;

                if (string.IsNullOrEmpty(emp.FullName) || string.IsNullOrWhiteSpace(emp.FullName))
                {
                    ViewBag.Msg = "Employee Number is required.";
                    return View();
                }

                if (emp.FullName.Length > 5)
                    empID = Convert.ToInt32(emp.FullName.Substring(0, 5).Trim());
                else
                    int.TryParse(emp.FullName, out empID);

                if (startDate == null || endDate == null)
                {
                    ViewBag.Msg = "Both dates are requried.";
                    return View();
                }
                if (startDate > endDate)
                {
                    ViewBag.Msg = "End Date cannot be before Start Date.";
                    return View();
                }
                if (startDate > DateTime.Now || endDate > DateTime.Now)
                {
                    ViewBag.Msg = "Start Date or End Date cannot be in the future.";
                    return View();
                }
                if (endDate >= DateTime.Today)
                {
                    ViewBag.Msg = "End Date cannot be today's date.";
                    return View();
                }

                Session["EditStartDate"] = startDate;

                Session["EditEndDate"] = endDate;

                return RedirectToAction("IndividualAttendanceList", new { employeeID = empID, startDate, endDate });
            }
        }

        public ActionResult IndividualAttendanceList(int employeeID, DateTime startDate, DateTime endDate)
        {
            if (Session["Username"] == null || (int)Session["Access"] > 2)
            {
                return RedirectToAction("Permission", "Login");
            }
            else
            {
                ViewBag.Start = startDate;
                ViewBag.End = endDate;
                ViewBag.State = 2;
                List<Attendance> attendances = service.GetAttendanceByEmployee(employeeID, startDate, endDate);
                return View(attendances);
            }
        }

        public ActionResult CreateAccount()
        {
            if (Session["Username"] == null || (int)Session["Access"] > 1)
            {
                return RedirectToAction("Permission", "Login");
            }
            else
            {
                ViewBag.Access = service.GetAccessLevels();
                ViewBag.Locations = lookupsService.GetLocations();
                return View(new Model.Login());
            }
        }

        [HttpPost]
        public ActionResult CreateAccount(Model.Login login, string confirmPassword)
        {
            if (Session["Username"] == null || (int)Session["Access"] > 1)
            {
                return RedirectToAction("Permission", "Login");
            }
            else
            {
                ViewBag.Access = service.GetAccessLevels();
                ViewBag.Locations = lookupsService.GetLocations();
                if (string.IsNullOrEmpty(login.Username) || login.Username.Length > 50 || string.IsNullOrWhiteSpace(login.Username))
                {
                    ViewBag.Msg = "Username is required and must be less than 50 characters.";
                    return View(login);
                }
                if (service.CountUsername(login.Username) > 0)
                {
                    ViewBag.Msg = "Username is already taken, please try another.";
                    return View(login);
                }
                if (string.IsNullOrEmpty(login.Password) || login.Password.Length > 50 || string.IsNullOrWhiteSpace(login.Password))
                {
                    ViewBag.Msg = "Password is required and must be less than 50 characters.";
                    return View(login);
                }
                if (login.Password != confirmPassword)
                {
                    ViewBag.Msg = "Passwords must match.";
                    return View(login);
                }
                if (login.Access < 1 || login.Access > 3)
                {
                    ViewBag.Msg = "You must select a valid Access Level.";
                    return View(login);
                }
                if (login.LocationID < 1 || login.LocationID > 3)
                {
                    ViewBag.Msg = "You must select a valid Location.";
                    return View(login);
                }
                if (!service.CreateUser(login))
                {
                    ViewBag.Msg = "There was a problem saving that account, please check you connection and try again.";
                    return View(login);
                }
                return RedirectToAction("Index", "Home");
            }
        }
        #endregion

        #region Private Methods
        private ReportViewer DailyReportViewer()
        {
            ReportViewer reportViewer = new ReportViewer();
            reportViewer.ProcessingMode = ProcessingMode.Local;
            reportViewer.AsyncRendering = false;
            reportViewer.LocalReport.EnableHyperlinks = true;
            reportViewer.SizeToReportContent = true;
            reportViewer.LocalReport.ReportPath = Request.MapPath(Request.ApplicationPath) + @"\Reports\AttendanceReport.rdlc";
            DataTable dtInEmployees = service.GetInEmployees();
            //DataTable dtOutEmployees = service.GetOutEmployees();
            DataTable dtAbsentEmployees = service.GetAbsentEmployees();
            reportViewer.LocalReport.DataSources.Add(new ReportDataSource("InEmployees", dtInEmployees));
            //reportViewer.LocalReport.DataSources.Add(new ReportDataSource("OutEmployees", dtOutEmployees));
            reportViewer.LocalReport.DataSources.Add(new ReportDataSource("AbsentEmployees", dtAbsentEmployees));
            ReportParameter parm = new ReportParameter("dateTime", DateTime.Now.ToString("dddd, MMMM dd, yyyy"));
            reportViewer.LocalReport.SetParameters(parm);
            return reportViewer;
        }

        private ReportViewer DailyReportViewerByFunc(int functionID)
        {
            ReportViewer reportViewer = new ReportViewer();
            reportViewer.ProcessingMode = ProcessingMode.Local;
            reportViewer.AsyncRendering = false;
            reportViewer.SizeToReportContent = true;
            reportViewer.LocalReport.EnableHyperlinks = true;
            reportViewer.LocalReport.ReportPath = Request.MapPath(Request.ApplicationPath) + @"\Reports\AttendanceReport.rdlc";
            DataTable dtInEmployees = service.GetInEmployeesByFunction(functionID);
            //DataTable dtOutEmployees = service.GetOutEmployeesByFunction(functionID);
            DataTable dtAbsentEmployees = service.GetAbsentEmployeesByFunction(functionID);
            reportViewer.LocalReport.DataSources.Add(new ReportDataSource("InEmployees", dtInEmployees));
            //reportViewer.LocalReport.DataSources.Add(new ReportDataSource("OutEmployees", dtOutEmployees));
            reportViewer.LocalReport.DataSources.Add(new ReportDataSource("AbsentEmployees", dtAbsentEmployees));
            ReportParameter parm = new ReportParameter("dateTime", DateTime.Now.ToString("dddd, MMMM dd, yyyy"));
            reportViewer.LocalReport.SetParameters(parm);
            return reportViewer;
        }

        private ReportViewer DailyReportViewerByDate(DateTime date)
        {
            ReportViewer reportViewer = new ReportViewer();
            reportViewer.ProcessingMode = ProcessingMode.Local;
            reportViewer.AsyncRendering = false;
            reportViewer.SizeToReportContent = true;
            reportViewer.LocalReport.EnableHyperlinks = true;
            reportViewer.LocalReport.ReportPath = Request.MapPath(Request.ApplicationPath) + @"\Reports\AttendanceReport.rdlc";
            DataTable dtInEmployees = service.GetInEmployeesByDate(date);
            //DataTable dtOutEmployees = service.GetOutEmployees();
            DataTable dtAbsentEmployees = service.GetAbsentEmployeesByDate(date);
            reportViewer.LocalReport.DataSources.Add(new ReportDataSource("InEmployees", dtInEmployees));
            //reportViewer.LocalReport.DataSources.Add(new ReportDataSource("OutEmployees", dtOutEmployees));
            reportViewer.LocalReport.DataSources.Add(new ReportDataSource("AbsentEmployees", dtAbsentEmployees));
            ReportParameter parm = new ReportParameter("dateTime", DateTime.Now.ToString("dddd, MMMM dd, yyyy"));
            reportViewer.LocalReport.SetParameters(parm);
            return reportViewer;
        }

        private ReportViewer DailyReportViewerByFuncAndDate(int functionID, DateTime date)
        {
            ReportViewer reportViewer = new ReportViewer();
            reportViewer.ProcessingMode = ProcessingMode.Local;
            reportViewer.AsyncRendering = false;
            reportViewer.SizeToReportContent = true;
            reportViewer.LocalReport.EnableHyperlinks = true;
            reportViewer.LocalReport.ReportPath = Request.MapPath(Request.ApplicationPath) + @"\Reports\AttendanceReport.rdlc";
            DataTable dtInEmployees = service.GetInEmployeesByFunctionAndDate(functionID, date);
            //DataTable dtOutEmployees = service.GetOutEmployeesByFunction(functionID);
            DataTable dtAbsentEmployees = service.GetAbsentEmployeesByFunctionAndDate(functionID, date);
            reportViewer.LocalReport.DataSources.Add(new ReportDataSource("InEmployees", dtInEmployees));
            //reportViewer.LocalReport.DataSources.Add(new ReportDataSource("OutEmployees", dtOutEmployees));
            reportViewer.LocalReport.DataSources.Add(new ReportDataSource("AbsentEmployees", dtAbsentEmployees));
            ReportParameter parm = new ReportParameter("dateTime", DateTime.Now.ToString("dddd, MMMM dd, yyyy"));
            reportViewer.LocalReport.SetParameters(parm);
            return reportViewer;
        }

        private ReportViewer WeeklyReportViewerByWeek(DateTime startDate, DateTime endDate)
        {
            ReportViewer reportViewer = new ReportViewer();
            reportViewer.ProcessingMode = ProcessingMode.Local;
            reportViewer.AsyncRendering = true;
            reportViewer.SizeToReportContent = true;
            reportViewer.LocalReport.ReportPath = Request.MapPath(Request.ApplicationPath) + @"\Reports\WeeklyReport.rdlc";
            DataTable dt = service.GetWeeklyReportInfo(startDate, endDate);
            reportViewer.LocalReport.DataSources.Add(new ReportDataSource("WeeklyInfo", dt));
            ReportParameter start = new ReportParameter("startDate", startDate.ToString("dddd, MMMM dd, yyyy"));
            reportViewer.LocalReport.SetParameters(start);
            ReportParameter end = new ReportParameter("endDate", endDate.ToString("dddd, MMMM dd, yyyy"));
            reportViewer.LocalReport.SetParameters(end);
            int i = 1;
            while (startDate <= endDate)
            {
                ReportParameter parm = new ReportParameter($"date{i}", startDate.ToString("MMM dd"));
                reportViewer.LocalReport.SetParameters(parm);

                startDate = startDate.AddDays(1);
                i++;
            }

            return reportViewer;
        }

        private ReportViewer WeeklyReportViewerByFuncAndWeek(DateTime startDate, DateTime endDate, int functionID)
        {
            ReportViewer reportViewer = new ReportViewer();
            reportViewer.ProcessingMode = ProcessingMode.Local;
            reportViewer.AsyncRendering = true;
            reportViewer.SizeToReportContent = true;
            reportViewer.LocalReport.ReportPath = Request.MapPath(Request.ApplicationPath) + @"\Reports\WeeklyReport.rdlc";
            DataTable dt = service.GetWeeklyReportInfoByFunction(startDate, endDate, functionID);
            reportViewer.LocalReport.DataSources.Add(new ReportDataSource("WeeklyInfo", dt));
            ReportParameter start = new ReportParameter("startDate", startDate.ToString("dddd, MMMM dd, yyyy"));
            reportViewer.LocalReport.SetParameters(start);
            ReportParameter end = new ReportParameter("endDate", endDate.ToString("dddd, MMMM dd, yyyy"));
            reportViewer.LocalReport.SetParameters(end);
            int i = 1;
            while (startDate <= endDate)
            {
                ReportParameter parm = new ReportParameter($"date{i}", startDate.ToString("MMM dd"));
                reportViewer.LocalReport.SetParameters(parm);

                startDate = startDate.AddDays(1);
                i++;
            }

            return reportViewer;
        }
        #endregion
    }
}