using DAL;
using FastMember;
using Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Types;

namespace Repository
{
    public class BonusRepo
    {
        private DataAccess db;

        public BonusRepo()
        {
            db = new DataAccess();
        }

        public void FillBonusTable(string date)
        {
            List<int> employeeNumbers = new List<int>();
            DataTable dt = db.GetData($"SELECT EmplNo FROM Empl WHERE Enabled = 'Y' AND Category <> 'SUPER' ORDER BY Last_Name", null, CommandType.Text);
            foreach (DataRow row in dt.Rows)
            {
                employeeNumbers.Add(Convert.ToInt32(row["EmplNo"]));
            }

            foreach(int emp in employeeNumbers)
            {
                DateTime startDate = Convert.ToDateTime(date);
                for(int i=0; i<=6; i++)
                {
                    int intDate = Convert.ToInt32(startDate.ToString("yyyyMMdd"));

                    List<ParmStruct> parms = new List<ParmStruct>
                    {
                        new ParmStruct("@InputStartDate", SqlDbType.VarChar, 100, startDate.ToString("yyyy-MM-dd"), ParameterDirection.Input),
                        new ParmStruct("@InputIntStartDate", SqlDbType.Int, 0, intDate, ParameterDirection.Input),
                        new ParmStruct("@InputEmplNo", SqlDbType.Int, 0, emp, ParameterDirection.Input)
                    };

                    db.SendData("spGetBonusADetails", parms);

                    startDate = startDate.AddDays(1);
                }
            }
        }

        public DataTable GetBonusCReport(string startDate)
        {
            List<int> employeeNumbers = new List<int>();
            DataTable dtEmployees = db.GetData($"SELECT EmplNo FROM Empl WHERE Enabled = 'Y' AND Category <> 'SUPER' ORDER BY Last_Name", null, CommandType.Text);
            foreach (DataRow row in dtEmployees.Rows)
            {
                employeeNumbers.Add(Convert.ToInt32(row["EmplNo"]));
            }

            List<BonusC> bonusC = new List<BonusC>();

            foreach(int emp in employeeNumbers)
            {
                DateTime date = Convert.ToDateTime(startDate);
                for (int i = 0; i <= 6; i++)
                {
                    List<ParmStruct> parms = new List<ParmStruct>
                    {
                        new ParmStruct("@EmplNo", SqlDbType.Int, 0, emp, ParameterDirection.Input),
                        new ParmStruct("@Workdate", SqlDbType.VarChar, 10, date.ToString("yyyy-MM-dd"), ParameterDirection.Input),
                        new ParmStruct("@BonusType", SqlDbType.Int, 0, 3, ParameterDirection.Input),
                        new ParmStruct("@FuncNo", SqlDbType.Int, 0, 111, ParameterDirection.Input),
                        new ParmStruct("@TotalDailyPan", SqlDbType.Int, 0, 0, ParameterDirection.Input)
                    };

                    DataTable dt = db.GetData("sp_CalcBonusForEmplAtFunc", parms);

                    foreach(DataRow row in dt.Rows)
                    {
                        BonusC bon = new BonusC
                        {
                            Product = Convert.ToInt32(row["Product"]),
                            ProdName = row["ProdName"].ToString(),
                            Depart = $"{row["Depart"]} - Raw Tail Cleaning",
                            Hrs_Worked = Convert.ToDecimal(row["Hrs_Worked"]),
                            Empl_Units = Convert.ToDecimal(row["Empl_Units"]),
                            TargetPay = Convert.ToDecimal(row["TargetPay"]),
                            BonusPay = Convert.ToDecimal(row["BonusPay"])
                        };

                        bon.Date = date.ToString("yyyy-MM-dd");

                        bon.EmplNo = emp;

                        //DIVIDE BY 0 ERROR
                        bon.Average = bon.Empl_Units / bon.Hrs_Worked;

                        bonusC.Add(bon);
                    }

                    date = date.AddDays(1);
                }
            }

            DataTable table = new DataTable();

            using (var reader = ObjectReader.Create(bonusC))
            {
                table.Load(reader);
            }

            return table;
        }

        public DataTable GetBonusAReportDetails(string startDate, string endDate)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@StartDate", SqlDbType.VarChar, 100, startDate, ParameterDirection.Input),
                new ParmStruct("@EndDate", SqlDbType.VarChar, 100, endDate, ParameterDirection.Input)
            };

            return db.GetData("spGetBonusAReport", parms);
        }
    }
}
