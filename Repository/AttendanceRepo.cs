using DAL;
using Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Types;

namespace Repository
{
    public class AttendanceRepo
    {
        private DataAccess db;

        public AttendanceRepo()
        {
            db = new DataAccess();
        }

        public bool EditGroupAttendance(DateTime date, int statusID)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@Date", SqlDbType.VarChar, 10, date.ToString("yyyyMMdd"), ParameterDirection.Input),
                new ParmStruct("@StatusID", SqlDbType.Int, 0, statusID, ParameterDirection.Input)
            };

            return db.SendData("spEditGroupAttendance", parms) > 0;
        }

        public bool EditGroupAttendanceByFunction(DateTime date, int functionID, int statusID)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@Date", SqlDbType.VarChar, 10, date.ToString("yyyyMMdd"), ParameterDirection.Input),
                new ParmStruct("@FunctionID", SqlDbType.Int, 0, functionID, ParameterDirection.Input),
                new ParmStruct("@StatusID", SqlDbType.Int, 0, statusID, ParameterDirection.Input)
            };

            return db.SendData("spEditGroupAttendanceByFunction", parms) > 0;
        }

        public List<DateTime> GetAbsentDays(int empID, DateTime date1, DateTime date2)
        {
            List<DateTime> od = new List<DateTime>();

            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@EmplNo", SqlDbType.Int, 0, empID, ParameterDirection.Input),
                new ParmStruct("@Date1", SqlDbType.VarChar, 10, date1.ToString("yyyyMMdd"), ParameterDirection.Input),
                new ParmStruct("@Date2", SqlDbType.VarChar, 10, date2.ToString("yyyyMMdd"), ParameterDirection.Input),
            };

            DataTable dt = db.GetData("spGetAbsentDays", parms);

            foreach(DataRow row in dt.Rows)
            {
                string dateString = row["date"].ToString();

                string year = dateString.Substring(0, 4);
                string month = dateString.Substring(4, 2);
                string day = dateString.Substring(6, 2);

                od.Add(Convert.ToDateTime($"{year}-{month}-{day}"));
            }

            return od;
        }

        public bool EnableDisableStatus(int statusID, bool enableDisable)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@StatusID", SqlDbType.Int, 0, statusID, ParameterDirection.Input),
                new ParmStruct("@EnableDisable", SqlDbType.Bit, 0, enableDisable, ParameterDirection.Input)
            };

            return db.SendData("spEnableDisableStatus", parms) > 0;
        }

        public DataTable GetInEmployees()
        {
            int dateToday = Convert.ToInt32(DateTime.Now.ToString("yyyyMMdd"));
            int dateYesterday = Convert.ToInt32(DateTime.Now.AddDays(-1).ToString("yyyyMMdd"));
            int time = Convert.ToInt32(DateTime.Now.ToString("HHmmss"));
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@DateToday", SqlDbType.Int, 0, dateToday, ParameterDirection.Input),
                new ParmStruct("@DateYesterday", SqlDbType.Int, 0, dateYesterday, ParameterDirection.Input),
                new ParmStruct("@Time", SqlDbType.Int, 0, time, ParameterDirection.Input)
            };

            return db.GetData("spGetInEmployees", parms);
        }
        public DataTable GetAbsentEmployees()
        {
            int dateYesterday = Convert.ToInt32(DateTime.Now.AddDays(-1).ToString("yyyyMMdd"));
            int time = Convert.ToInt32(DateTime.Now.ToString("HHmmss"));
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@DateYesterday", SqlDbType.Int, 0, dateYesterday, ParameterDirection.Input),
                new ParmStruct("@Time", SqlDbType.Int, 0, time, ParameterDirection.Input)
            };

            return db.GetData("spGetAbsentEmployees", parms);
        }

        public DataTable GetInEmployeesByDate(DateTime date)
        {
            int dateToday = Convert.ToInt32(date.ToString("yyyyMMdd"));
            int dateYesterday = Convert.ToInt32(date.AddDays(-1).ToString("yyyyMMdd"));
            int time = Convert.ToInt32(DateTime.Now.ToString("HHmmss"));
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@Date", SqlDbType.Int, 0, dateToday, ParameterDirection.Input),
                new ParmStruct("@DateBefore", SqlDbType.Int, 0, dateYesterday, ParameterDirection.Input),
                new ParmStruct("@Time", SqlDbType.Int, 0, time, ParameterDirection.Input)
            };

            return db.GetData("spGetInEmployeesByDate", parms);
        }

        public DataTable GetAbsentEmployeesByDate(DateTime date)
        {
            int dateYesterday = Convert.ToInt32(date.ToString("yyyyMMdd"));
            int time = Convert.ToInt32(DateTime.Now.ToString("HHmmss"));
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@DateBefore", SqlDbType.Int, 0, dateYesterday, ParameterDirection.Input),
                new ParmStruct("@Time", SqlDbType.Int, 0, time, ParameterDirection.Input)
            };

            return db.GetData("spGetAbsentEmployeesByDate", parms);
        }

        public DataTable GetInEmployeesByFunction(int functionID)
        {
            int dateToday = Convert.ToInt32(DateTime.Now.ToString("yyyyMMdd"));
            int dateYesterday = Convert.ToInt32(DateTime.Now.AddDays(-1).ToString("yyyyMMdd"));
            int time = Convert.ToInt32(DateTime.Now.ToString("HHmmss"));
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@DateToday", SqlDbType.Int, 0, dateToday, ParameterDirection.Input),
                new ParmStruct("@DateYesterday", SqlDbType.Int, 0, dateYesterday, ParameterDirection.Input),
                new ParmStruct("@Time", SqlDbType.Int, 0, time, ParameterDirection.Input),
                new ParmStruct("@Function", SqlDbType.Int, 0, functionID, ParameterDirection.Input)
            };

            return db.GetData("spGetInEmployeesByFunction", parms);
        }

        public DataTable GetAbsentEmployeesByFunction(int functionID)
        {
            int dateYesterday = Convert.ToInt32(DateTime.Now.AddDays(-1).ToString("yyyyMMdd"));
            int time = Convert.ToInt32(DateTime.Now.ToString("HHmmss"));
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@DateYesterday", SqlDbType.Int, 0, dateYesterday, ParameterDirection.Input),
                new ParmStruct("@Time", SqlDbType.Int, 0, time, ParameterDirection.Input),
                new ParmStruct("@Function", SqlDbType.Int, 0, functionID, ParameterDirection.Input)
            };

            return db.GetData("spGetAbsentEmployeesByFunction", parms);
        }

        public DataTable GetInEmployeesByFunctionAndDate(int functionID, DateTime date)
        {
            int dateToday = Convert.ToInt32(date.ToString("yyyyMMdd"));
            int dateYesterday = Convert.ToInt32(date.AddDays(-1).ToString("yyyyMMdd"));
            int time = Convert.ToInt32(DateTime.Now.ToString("HHmmss"));
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@Date", SqlDbType.Int, 0, dateToday, ParameterDirection.Input),
                new ParmStruct("@DateBefore", SqlDbType.Int, 0, dateYesterday, ParameterDirection.Input),
                new ParmStruct("@Time", SqlDbType.Int, 0, time, ParameterDirection.Input),
                new ParmStruct("@Function", SqlDbType.Int, 0, functionID, ParameterDirection.Input)
            };

            return db.GetData("spGetInEmployeesByFunctionAndDate", parms);
        }

        public DataTable GetAbsentEmployeesByFunctionAndDate(int functionID, DateTime date)
        {
            int dateYesterday = Convert.ToInt32(date.ToString("yyyyMMdd"));
            int time = Convert.ToInt32(DateTime.Now.ToString("HHmmss"));
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@DateBefore", SqlDbType.Int, 0, dateYesterday, ParameterDirection.Input),
                new ParmStruct("@Time", SqlDbType.Int, 0, time, ParameterDirection.Input),
                new ParmStruct("@Function", SqlDbType.Int, 0, functionID, ParameterDirection.Input)
            };

            return db.GetData("spGetAbsentEmployeesByFunctionAndDate", parms);
        }

        public DataTable GetWeeklyReportInfo(DateTime startDate, DateTime endDate)
        {
            List<ParmStruct> parms = new List<ParmStruct>();
            int i = 1;
            while (startDate <= endDate)
            {
                int date = Convert.ToInt32(startDate.ToString("yyyyMMdd"));

                parms.Add(new ParmStruct($"@Date{i}", SqlDbType.Int, 0, date, ParameterDirection.Input));

                startDate = startDate.AddDays(1);
                i++;
            }

            return db.GetData("spGetWeekly", parms);
        }

        public DataTable GetWeeklyReportInfoByFunction(DateTime startDate, DateTime endDate, int functionID)
        {
            List<ParmStruct> parms = new List<ParmStruct>();
            int i = 1;
            while (startDate <= endDate)
            {
                int date = Convert.ToInt32(startDate.ToString("yyyyMMdd"));

                parms.Add(new ParmStruct($"@Date{i}", SqlDbType.Int, 0, date, ParameterDirection.Input));

                startDate = startDate.AddDays(1);
                i++;
            }

            parms.Add(new ParmStruct("@FunctionID", SqlDbType.Int, 0, functionID, ParameterDirection.Input));

            return db.GetData("spGetWeeklyByFunction", parms);
        }

        public List<Status> GetStatuses()
        {
            List<Status> statuses = new List<Status>();

            DataTable dt = db.GetData("spGetStatuses");

            foreach (DataRow row in dt.Rows)
            {
                statuses.Add(
                        new Status
                        {
                            StatusID = Convert.ToInt32(row["StatusID"]),
                            StatusName = row["Status"].ToString(),
                            Enabled = Convert.ToBoolean(row["Enabled"])
                        }
                    );
            }

            return statuses;
        }

        public List<Status> GetStatusesForList()
        {
            List<Status> statuses = new List<Status>();

            DataTable dt = db.GetData("SELECT * FROM Status ORDER BY Enabled DESC", null, CommandType.Text);

            foreach (DataRow row in dt.Rows)
            {
                statuses.Add(
                        new Status
                        {
                            StatusID = Convert.ToInt32(row["StatusID"]),
                            StatusName = row["Status"].ToString(),
                            Enabled = Convert.ToBoolean(row["Enabled"])
                        }
                    );
            }

            return statuses;
        }

        public List<Status> GetStatusesForToday()
        {
            List<Status> statuses = new List<Status>();

            DataTable dt = db.GetData("SELECT * FROM Status WHERE StatusID <> 1 AND StatusID <> 2 AND Enabled = 1", null, CommandType.Text);

            foreach (DataRow row in dt.Rows)
            {
                statuses.Add(
                        new Status
                        {
                            StatusID = Convert.ToInt32(row["StatusID"]),
                            StatusName = row["Status"].ToString(),
                            Enabled = Convert.ToBoolean(row["Enabled"])
                        }
                    );
            }

            return statuses;
        }

        public bool InsertAttendanceRecord(Attendance attendance)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@EmployeeID", SqlDbType.Int, 0, attendance.EmplNo, ParameterDirection.Input),
                new ParmStruct("@Date", SqlDbType.Int, 0, attendance.iDate, ParameterDirection.Input),
                new ParmStruct("@Status", SqlDbType.Int, 0, attendance.StatusID, ParameterDirection.Input)
            };

            return db.SendData("spInsertAttendanceRecordForAdjustment", parms) > 0;
        }

        public Status GetStatusByID(int id)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@StatusID", SqlDbType.Int, 0, id, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGetStatusByID", parms);

            return new Status
            {
                StatusID = Convert.ToInt32(dt.Rows[0]["StatusID"]),
                StatusName = dt.Rows[0]["Status"].ToString(),
                Enabled = Convert.ToBoolean(dt.Rows[0]["Enabled"])
            };
        }

        public bool AddNewStatus(Status status)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@Status", SqlDbType.VarChar, 100, status.StatusName, ParameterDirection.Input)
            };

            return db.SendData("spAddNewStatus", parms) > 0;
        }

        public bool EditStatus(Status status)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@StatusID", SqlDbType.Int, 0, status.StatusID, ParameterDirection.Input),
                new ParmStruct("@Status", SqlDbType.VarChar, 100, status.StatusName, ParameterDirection.Input),
                new ParmStruct("@Enabled", SqlDbType.Bit, 0, status.Enabled, ParameterDirection.Input)
            };

            return db.SendData("spEditStatus", parms) > 0;
        }

        public List<AccessLevel> GetAccessLevels()
        {
            List<AccessLevel> accessLevels = new List<AccessLevel>();

            DataTable dt = db.GetData("SELECT * FROM AccessLevels ORDER BY ID DESC", null, CommandType.Text);

            foreach (DataRow row in dt.Rows)
            {
                accessLevels.Add(
                        new AccessLevel
                        {
                            ID = Convert.ToInt32(row["ID"]),
                            Access = row["Access"].ToString()
                        }
                    );
            }

            return accessLevels;
        }
        public int CountUsername(string username)
        {
            return (int)db.GetValue($"SELECT COUNT(*) FROM Login WHERE Username = '{username}'", null, CommandType.Text);
        }

        public bool CreateUser(Login login)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@Username", SqlDbType.VarChar, 50, login.Username, ParameterDirection.Input),
                new ParmStruct("@Password", SqlDbType.VarChar, 255, HashPassword(login.Password), ParameterDirection.Input),
                new ParmStruct("@Access", SqlDbType.Int, 0, login.Access, ParameterDirection.Input),
                new ParmStruct("@LocationID", SqlDbType.Int, 0, login.LocationID, ParameterDirection.Input)
            };

            return db.SendData("spCreateNewAccount", parms) > 0;
        }

        public List<Attendance> GetAttendanceByDate(DateTime date)
        {
            List<Attendance> attendances = new List<Attendance>();

            int iDate = Convert.ToInt32(date.ToString("yyyyMMdd"));

            List<ParmStruct> parms = new List<ParmStruct>
                {
                    new ParmStruct("@Date", SqlDbType.Int, 0, iDate, ParameterDirection.Input)
                };

            DataTable dt = db.GetData("spGetAttendanceByDate", parms);

            foreach (DataRow row in dt.Rows)
            {
                Attendance attend = PopulateAttendanceObj(row);

                attendances.Add(attend);
            }

            return attendances;
        }

        public List<Attendance> GetAttendanceByDates(DateTime startDate, DateTime endDate)
        {
            List<Attendance> attendances = new List<Attendance>();

            while (startDate <= endDate)
            {
                int date = Convert.ToInt32(startDate.ToString("yyyyMMdd"));

                List<ParmStruct> parms = new List<ParmStruct>
                {
                    new ParmStruct("@Date", SqlDbType.Int, 0, date, ParameterDirection.Input)
                };

                DataTable dt = db.GetData("spGetAttendanceByDate", parms);

                foreach(DataRow row in dt.Rows)
                {
                    Attendance attend = PopulateAttendanceObj(row);

                    attendances.Add(attend);
                }

                startDate = startDate.AddDays(1);
            }

            return attendances;
        }

        public List<Attendance> GetAttendanceByEmployee(int emplNo, DateTime startDate, DateTime endDate)
        {
            List<Attendance> attendances = new List<Attendance>();

            int intStartDate = Convert.ToInt32(startDate.ToString("yyyyMMdd"));
            int intEndDate = Convert.ToInt32(endDate.ToString("yyyyMMdd"));

            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@EmplNo", SqlDbType.Int, 0, emplNo, ParameterDirection.Input),
                new ParmStruct("@StartDate", SqlDbType.Int, 0, intStartDate, ParameterDirection.Input),
                new ParmStruct("@EndDate", SqlDbType.Int, 0, intEndDate, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGetAttendanceByEmployee", parms);

            foreach (DataRow row in dt.Rows)
            {
                Attendance attend = PopulateAttendanceObj(row);

                attendances.Add(attend);
            }

            return attendances;
        }

        public List<Attendance> GetAttendanceByDateAndFunction(DateTime date, int functionID)
        {
            List<Attendance> attendances = new List<Attendance>();

            int iDate = Convert.ToInt32(date.ToString("yyyyMMdd"));

            List<ParmStruct> parms = new List<ParmStruct>
                {
                    new ParmStruct("@Date", SqlDbType.Int, 0, iDate, ParameterDirection.Input),
                    new ParmStruct("@Function", SqlDbType.Int, 0, functionID, ParameterDirection.Input)
                };

            DataTable dt = db.GetData("spGetAttendanceByDateAndFunction", parms);

            foreach (DataRow row in dt.Rows)
            {
                Attendance attend = PopulateAttendanceObj(row);

                attendances.Add(attend);
            }

            return attendances;
        }

        public List<Attendance> GetAttendanceByDatesAndFunction(DateTime startDate, DateTime endDate, int functionID)
        {
            List<Attendance> attendances = new List<Attendance>();

            while (startDate <= endDate)
            {
                int date = Convert.ToInt32(startDate.ToString("yyyyMMdd"));

                List<ParmStruct> parms = new List<ParmStruct>
                {
                    new ParmStruct("@Date", SqlDbType.Int, 0, date, ParameterDirection.Input),
                    new ParmStruct("@Function", SqlDbType.Int, 0, functionID, ParameterDirection.Input)
                };

                DataTable dt = db.GetData("spGetAttendanceByDateAndFunction", parms);

                foreach (DataRow row in dt.Rows)
                {
                    Attendance attend = PopulateAttendanceObj(row);

                    attendances.Add(attend);
                }

                startDate = startDate.AddDays(1);
            }

            return attendances;
        }

        public Attendance GetAttendanceByID(int attendanceID)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@AttendanceID", SqlDbType.Int, 0, attendanceID, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGetAttendanceByID", parms);

            return PopulateAttendanceObj(dt.Rows[0]);
        }

        public bool EditAttendanceRecord(Attendance attendance)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@AttendanceID", SqlDbType.Int, 0, attendance.AttendanceID, ParameterDirection.Input),
                new ParmStruct("@StatusID", SqlDbType.Int, 0, attendance.StatusID, ParameterDirection.Input)
            };

            return db.SendData("spEditAttendanceRecord", parms) > 0;
        }

        public List<YearLongAttendance> GetAttendanceByYear(int year, int function)
        {
            List<YearLongAttendance> yearLongAttendances = new List<YearLongAttendance>();
            List<int> employeeNumbers = new List<int>();
            DataTable dt = db.GetData($"SELECT EmplNo FROM Empl WHERE Enabled = 'Y' AND Reg_Dept = {function} ORDER BY EmplNo", null, CommandType.Text);
            foreach (DataRow row in dt.Rows)
            {
                employeeNumbers.Add(Convert.ToInt32(row["EmplNo"]));
            }

            foreach (int employee in employeeNumbers)
            {
                YearLongAttendance yearLong = new YearLongAttendance();
                yearLong.EmplNo = employee;
                yearLong.FullName = db.GetValue($"SELECT CONCAT(Empl.EmplNo, ' - ', TRIM(Empl.Last_Name), ', ', TRIM(Empl.First_Name)) FROM Empl WHERE EmplNo = {employee}", null, CommandType.Text).ToString();
                for (int month = 1; month <= 12; month++)
                {
                    string yearString = $"{year}{month.ToString().PadLeft(2, '0')}";

                    List<ParmStruct> parms = new List<ParmStruct>
                    {
                        new ParmStruct("@Str", SqlDbType.VarChar, 20, yearString, ParameterDirection.Input),
                        new ParmStruct("@EmplNo", SqlDbType.Int, 0, employee, ParameterDirection.Input)
                    };

                    DataTable dtDaysAbsent = db.GetData("spGetAttendanceForStr", parms);

                    switch (month)
                    {
                        case 1:
                            if (dtDaysAbsent.Rows[0].IsNull("DaysAbsent"))
                                yearLong.Jan = 0;
                            else
                                yearLong.Jan = Convert.ToInt32(dtDaysAbsent.Rows[0]["DaysAbsent"]);
                            break;
                        case 2:
                            if (dtDaysAbsent.Rows[0].IsNull("DaysAbsent"))
                                yearLong.Feb = 0;
                            else
                                yearLong.Feb = Convert.ToInt32(dtDaysAbsent.Rows[0]["DaysAbsent"]);
                            break;
                        case 3:
                            if (dtDaysAbsent.Rows[0].IsNull("DaysAbsent"))
                                yearLong.Mar = 0;
                            else
                                yearLong.Mar = Convert.ToInt32(dtDaysAbsent.Rows[0]["DaysAbsent"]);
                            break;
                        case 4:
                            if (dtDaysAbsent.Rows[0].IsNull("DaysAbsent"))
                                yearLong.Apr = 0;
                            else
                                yearLong.Apr = Convert.ToInt32(dtDaysAbsent.Rows[0]["DaysAbsent"]);
                            break;
                        case 5:
                            if (dtDaysAbsent.Rows[0].IsNull("DaysAbsent"))
                                yearLong.May = 0;
                            else
                                yearLong.May = Convert.ToInt32(dtDaysAbsent.Rows[0]["DaysAbsent"]);
                            break;
                        case 6:
                            if (dtDaysAbsent.Rows[0].IsNull("DaysAbsent"))
                                yearLong.Jun = 0;
                            else
                                yearLong.Jun = Convert.ToInt32(dtDaysAbsent.Rows[0]["DaysAbsent"]);
                            break;
                        case 7:
                            if (dtDaysAbsent.Rows[0].IsNull("DaysAbsent"))
                                yearLong.Jul = 0;
                            else
                                yearLong.Jul = Convert.ToInt32(dtDaysAbsent.Rows[0]["DaysAbsent"]);
                            break;
                        case 8:
                            if (dtDaysAbsent.Rows[0].IsNull("DaysAbsent"))
                                yearLong.Aug = 0;
                            else
                                yearLong.Aug = Convert.ToInt32(dtDaysAbsent.Rows[0]["DaysAbsent"]);
                            break;
                        case 9:
                            if (dtDaysAbsent.Rows[0].IsNull("DaysAbsent"))
                                yearLong.Sep = 0;
                            else
                                yearLong.Sep = Convert.ToInt32(dtDaysAbsent.Rows[0]["DaysAbsent"]);
                            break;
                        case 10:
                            if (dtDaysAbsent.Rows[0].IsNull("DaysAbsent"))
                                yearLong.Oct = 0;
                            else
                                yearLong.Oct = Convert.ToInt32(dtDaysAbsent.Rows[0]["DaysAbsent"]);
                            break;
                        case 11:
                            if (dtDaysAbsent.Rows[0].IsNull("DaysAbsent"))
                                yearLong.Nov = 0;
                            else
                                yearLong.Nov = Convert.ToInt32(dtDaysAbsent.Rows[0]["DaysAbsent"]);
                            break;
                        case 12:
                            if (dtDaysAbsent.Rows[0].IsNull("DaysAbsent"))
                                yearLong.Dec = 0;
                            else
                                yearLong.Dec = Convert.ToInt32(dtDaysAbsent.Rows[0]["DaysAbsent"]);
                            break;
                    }
                }
                yearLongAttendances.Add(yearLong);
            }

            return yearLongAttendances;
        }

        public (IndividualDetails, List<OtherDays>, List<OtherDaysCount>) GetIndividualDetails(DateTime startDate, DateTime endDate, int emplNo)
        {
            IndividualDetails deets = new IndividualDetails()
            {
                EmplNo = emplNo,
                StartDate = startDate,
                EndDate = endDate
            };

            int intStartDate = Convert.ToInt32(startDate.ToString("yyyyMMdd"));
            int intEndDate = Convert.ToInt32(endDate.ToString("yyyyMMdd"));

            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@StartDate", SqlDbType.Int, 0, intStartDate, ParameterDirection.Input),
                new ParmStruct("@EndDate", SqlDbType.Int, 0, intEndDate, ParameterDirection.Input),
                new ParmStruct("@EmplNo", SqlDbType.Int, 0, emplNo, ParameterDirection.Input),
                new ParmStruct("@Status", SqlDbType.Int, 0, 1, ParameterDirection.Input)
            };

            deets.In = (int)db.GetValue("spGetIndividualAttendanceBetweenDates", parms);

            parms = new List<ParmStruct>
            {
                new ParmStruct("@StartDate", SqlDbType.Int, 0, intStartDate, ParameterDirection.Input),
                new ParmStruct("@EndDate", SqlDbType.Int, 0, intEndDate, ParameterDirection.Input),
                new ParmStruct("@EmplNo", SqlDbType.Int, 0, emplNo, ParameterDirection.Input),
                new ParmStruct("@Status", SqlDbType.Int, 0, 2, ParameterDirection.Input)
            };

            deets.Out = (int)db.GetValue("spGetIndividualAttendanceBetweenDates", parms);

            parms = new List<ParmStruct>
            {
                new ParmStruct("@StartDate", SqlDbType.Int, 0, intStartDate, ParameterDirection.Input),
                new ParmStruct("@EndDate", SqlDbType.Int, 0, intEndDate, ParameterDirection.Input),
                new ParmStruct("@EmplNo", SqlDbType.Int, 0, emplNo, ParameterDirection.Input)
            };

            deets.Other = (int)db.GetValue("spGetOtherDays", parms);

            List<OtherDays> otherDays = new List<OtherDays>();

            if (deets.Other > 0)
            {
                DataTable dtStatuses = db.GetData("spGetOtherDaysStatuses", parms);

                foreach(DataRow row in dtStatuses.Rows)
                {
                    OtherDays od = new OtherDays
                    {
                        StatusID = Convert.ToInt32(row["StatusID"]),
                        Status = row["Status"].ToString()
                    };

                    string dateString = row["date"].ToString();

                    string year = dateString.Substring(0, 4);
                    string month = dateString.Substring(4, 2);
                    string day = dateString.Substring(6, 2);

                    od.Date = Convert.ToDateTime($"{year}-{month}-{day}");

                    otherDays.Add(od);
                }
            }

            List<OtherDaysCount> otherDaysCount = new List<OtherDaysCount>();

            DataTable count = db.GetData("spGetOtherDaysStatusCount", parms);

            foreach(DataRow row in count.Rows)
            {
                otherDaysCount.Add(
                        new OtherDaysCount
                        {
                            StatusCount = Convert.ToInt32(row["StatusCount"]),
                            Status = row["Status"].ToString()
                        }
                    );
            }

            return (deets, otherDays, otherDaysCount);
        }

        private static Attendance PopulateAttendanceObj(DataRow row)
        {
            Attendance attend = new Attendance();
            string dateString = row["date"].ToString();

            string year = dateString.Substring(0, 4);
            string month = dateString.Substring(4, 2);
            string day = dateString.Substring(6, 2);

            DateTime convertedDate = Convert.ToDateTime($"{year}-{month}-{day}");

            attend.Date = convertedDate;
            attend.AttendanceID = Convert.ToInt32(row["AttendanceID"]);
            attend.EmplNo = Convert.ToInt32(row["EmplNo"]);
            attend.FullName = row["FullName"].ToString();
            attend.StatusID = Convert.ToInt32(row["StatusID"]);
            attend.Status = row["Status"].ToString();
            return attend;
        }

        private string HashPassword(string password)
        {
            using (SHA256 sha256Hash = SHA256.Create())
            {
                byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(password));

                StringBuilder builder = new StringBuilder();
                for (int i = 0; i < bytes.Length; i++)
                {
                    builder.Append(bytes[i].ToString("x2"));
                }
                return builder.ToString();
            }
        }
    }
}
