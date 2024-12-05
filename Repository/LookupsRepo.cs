using DAL;
using Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository
{
    public class LookupsRepo
    {
        private DataAccess db;

        public LookupsRepo()
        {
            db = new DataAccess();
        }

        public string GetFunctionName(int funcID)
        {
            return db.GetValue($"SELECT UPPER(Description) FROM Functions WHERE FunctionNo = {funcID}", null, CommandType.Text).ToString();
        }

        public List<Device> GetDevicesForWharf()
        {
            List<Device> info = new List<Device>();

            DataTable dt = db.GetData("SELECT * FROM BONUS_IPSTATION WHERE DeviceType = 6 AND Enabled = 'Y'", null, CommandType.Text);

            foreach(DataRow row in dt.Rows)
            {
                info.Add(
                        new Device
                        {
                            IP = row["ip"].ToString(),
                            StationID = Convert.ToInt32(row["stationID"]),
                            Derscription = row["Description"].ToString()
                        });
            }

            return info;
        }

        public List<string> GetSequenceNumbers()
        {
            List<string> info = new List<string>();

            DataTable dt = db.GetData("SELECT DISTINCT SequenceNo FROM WHARF_TRANS", null, CommandType.Text);

            foreach(DataRow row in dt.Rows)
            {
                info.Add(
                    row["SequenceNo"].ToString()
                    );
            }

            return info;
        }

        public List<string> GetVendors()
        {
            List<string> info = new List<string>();

            DataTable dt = db.GetData("SELECT CONCAT(BoatID, ' - ', BoatName) AS Vendor FROM Boat", null, CommandType.Text);
            info.Add(
                    "0 - All Vendors"
                    );
            foreach (DataRow row in dt.Rows)
            {
                info.Add(
                    row["Vendor"].ToString()
                    );
            }

            return info;
        }

        public List<Function> GetFunctions()
        {
            List<Function> functions = new List<Function>();

            functions.Add(new Function { FunctionNo = 0, Description = "" });

            DataTable dt = db.GetData("spGetFunctionsWithNames");

            foreach (DataRow row in dt.Rows)
            {
                functions.Add(
                        new Function
                        {
                            FunctionNo = Convert.ToInt32(row["FunctionNo"]),
                            Description = row["Description"].ToString().ToLower()
                        }
                    );
            }

            return functions;
        }

        public List<Employee> GetEmployees()
        {
            List<Employee> employees = new List<Employee>();

            DataTable dt = db.GetData("spGetEmployeeList");

            foreach (DataRow row in dt.Rows)
            {
                employees.Add(
                        new Employee
                        {
                            EmplNo = Convert.ToInt32(row["EmplNo"]),
                            FullName = row["FullName"].ToString()
                        }
                    );
            }

            return employees;
        }

        public List<Location> GetLocations()
        {
            List<Location> locations = new List<Location>();

            DataTable dt = db.GetData("SELECT * FROM Locations ORDER BY LocationId", null, CommandType.Text);

            foreach (DataRow row in dt.Rows)
            {
                locations.Add(
                        new Location
                        {
                            LocationId = Convert.ToInt32(row["LocationId"]),
                            LocationName = row["Description"].ToString()
                        }
                    );
            }

            return locations;
        }

        public List<PayPeriod> GetPayPeriods()
        {
            List<PayPeriod> payPeriods = new List<PayPeriod>();

            DataTable dt = db.GetData("spGetPayWeeks");

            foreach (DataRow row in dt.Rows)
            {
                payPeriods.Add(
                        new PayPeriod
                        {
                            PayWeekNo = Convert.ToInt32(row["PayWeekNo"]),
                            PayWeek = row["PayWeek"].ToString(),
                            StartiDate = Convert.ToInt32(row["StartiDate"]),
                            EndiDate = Convert.ToInt32(row["EndiDate"]),
                            State = Convert.ToInt32(row["State"]),
                            StartDate = row["StartDate"].ToString(),
                            EndDate = row["EndDate"].ToString()
                        }
                    );
            }

            return payPeriods;
        }

        public int GetStartiDate(int payWeekNo)
        {
            return (int)db.GetValue($"SELECT COALESCE(StartiDate, 0) FROM PayPeriod WHERE PayWeekNo = {payWeekNo}", null, CommandType.Text);
        }

        public int GetEndiDate(int payWeekNo)
        {
            return (int)db.GetValue($"SELECT COALESCE(EndiDate, 0) FROM PayPeriod WHERE PayWeekNo = {payWeekNo}", null, CommandType.Text);
        }

        public string GetStartDate(int payWeekNo)
        {
            return Convert.ToDateTime(db.GetValue($"SELECT StartDate FROM PayPeriod WHERE PayWeekNo = {payWeekNo}", null, CommandType.Text)).ToString("yyyy-MM-dd");
        }

        public string GetEndDate(int payWeekNo)
        {
            return Convert.ToDateTime(db.GetValue($"SELECT EndDate FROM PayPeriod WHERE PayWeekNo = {payWeekNo}", null, CommandType.Text)).ToString("yyyy-MM-dd");
        }
    }
}
