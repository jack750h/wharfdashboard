using Model;
using Repository;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service
{
    public class AttendanceService
    {
        public AttendanceRepo repo;

        public AttendanceService()
        {
            repo = new AttendanceRepo();
        }

        public bool EditGroupAttendance(DateTime date, int statusID)
        {
            return repo.EditGroupAttendance(date, statusID);
        }

        public bool EditGroupAttendanceByFunction(DateTime date, int functionID, int statusID)
        {
            return repo.EditGroupAttendanceByFunction(date, functionID, statusID);
        }

        public bool EnableDisableStatus(int statusID, bool enableDisable)
        {
            return repo.EnableDisableStatus(statusID, enableDisable);
        }

        public List<DateTime> GetAbsentDays(int empID, DateTime date1, DateTime date2)
        {
            return repo.GetAbsentDays(empID, date1, date2);
        }

        public List<Status> GetStatusesForList()
        {
            return repo.GetStatusesForList();
        }

        public DataTable GetInEmployees()
        {
            return repo.GetInEmployees();
        }

        public DataTable GetAbsentEmployees()
        {
            return repo.GetAbsentEmployees();
        }

        public bool InsertAttendanceRecord(Attendance attendance)
        {
            return repo.InsertAttendanceRecord(attendance);
        }

        public List<Status> GetStatusesForToday()
        {
            return repo.GetStatusesForToday();
        }

        public DataTable GetInEmployeesByDate(DateTime date)
        {
            return repo.GetInEmployeesByDate(date);
        }

        public DataTable GetAbsentEmployeesByDate(DateTime date)
        {
            return repo.GetAbsentEmployeesByDate(date);
        }

        public DataTable GetInEmployeesByFunctionAndDate(int functionID, DateTime date)
        {
            return repo.GetInEmployeesByFunctionAndDate(functionID, date);
        }

        public DataTable GetAbsentEmployeesByFunctionAndDate(int functionID, DateTime date)
        {
            return repo.GetAbsentEmployeesByFunctionAndDate(functionID, date);
        }

        public DataTable GetInEmployeesByFunction(int functionID)
        {
            return repo.GetInEmployeesByFunction(functionID);
        }

        public DataTable GetAbsentEmployeesByFunction(int functionID)
        {
            return repo.GetAbsentEmployeesByFunction(functionID);
        }

        public DataTable GetWeeklyReportInfo(DateTime startDate, DateTime endDate)
        {
            return repo.GetWeeklyReportInfo(startDate, endDate);
        }

        public DataTable GetWeeklyReportInfoByFunction(DateTime startDate, DateTime endDate, int functionID)
        {
            return repo.GetWeeklyReportInfoByFunction(startDate, endDate, functionID);
        }

        public List<Status> GetStatuses()
        {
            return repo.GetStatuses();
        }

        public Status GetStatusByID(int id)
        {
            return repo.GetStatusByID(id);
        }

        public bool AddNewStatus(Status status)
        {
            return repo.AddNewStatus(status);
        }

        public bool EditStatus(Status status)
        {
            return repo.EditStatus(status);
        }

        public List<AccessLevel> GetAccessLevels()
        {
            return repo.GetAccessLevels();
        }

        public int CountUsername(string username)
        {
            return repo.CountUsername(username);
        }

        public bool CreateUser(Login login)
        {
            return repo.CreateUser(login);
        }

        public List<Attendance> GetAttendanceByDate(DateTime date)
        {
            return repo.GetAttendanceByDate(date);
        }

        public List<Attendance> GetAttendanceByDates(DateTime startDate, DateTime endDate)
        {
            return repo.GetAttendanceByDates(startDate, endDate);
        }

        public List<Attendance> GetAttendanceByEmployee(int emplNo, DateTime startDate, DateTime endDate)
        {
            return repo.GetAttendanceByEmployee(emplNo, startDate, endDate);
        }

        public List<Attendance> GetAttendanceByDateAndFunction(DateTime date, int functionID)
        {
            return repo.GetAttendanceByDateAndFunction(date, functionID);
        }

        public List<Attendance> GetAttendanceByDatesAndFunction(DateTime startDate, DateTime endDate, int functionID)
        {
            return repo.GetAttendanceByDatesAndFunction(startDate, endDate, functionID);
        }

        public Attendance GetAttendanceByID(int attendanceID)
        {
            return repo.GetAttendanceByID(attendanceID);
        }

        public bool EditAttendanceRecord(Attendance attendance)
        {
            return repo.EditAttendanceRecord(attendance);
        }

        public List<YearLongAttendance> GetAttendanceByYear(int year, int func)
        {
            return repo.GetAttendanceByYear(year, func);
        }

        public (IndividualDetails, List<OtherDays>, List<OtherDaysCount>) GetIndividualDetails(DateTime startDate, DateTime endDate, int emplNo)
        {
            return repo.GetIndividualDetails(startDate, endDate, emplNo);
        }
    }
}
