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
    public class PayrollRepo
    {
        private DataAccess db;

        public PayrollRepo()
        {
            db = new DataAccess();
        }

        public DataTable GetPayrollDetails(int funcID, int payWeekNo, DateTime startDate)
        {
            List<PayrollDetails> payrollDetails = new List<PayrollDetails>();
            List<int> employeeNumbers = new List<int>();
            DataTable dt = db.GetData($"SELECT DISTINCT EmplNo FROM TOTALTIME WHERE PayWeekNo = {payWeekNo}", null, CommandType.Text);
            foreach (DataRow row in dt.Rows)
            {
                employeeNumbers.Add(Convert.ToInt32(row["EmplNo"]));
            }

            foreach (int emp in employeeNumbers)
            {
                int intStartDate = Convert.ToInt32(startDate.ToString("yyyyMMdd"));
                int mon = Convert.ToInt32(startDate.AddDays(1).ToString("yyyyMMdd"));
                int tue = Convert.ToInt32(startDate.AddDays(2).ToString("yyyyMMdd"));
                int wed = Convert.ToInt32(startDate.AddDays(3).ToString("yyyyMMdd"));
                int thu = Convert.ToInt32(startDate.AddDays(4).ToString("yyyyMMdd"));
                int fri = Convert.ToInt32(startDate.AddDays(5).ToString("yyyyMMdd"));
                int end = Convert.ToInt32(startDate.AddDays(6).ToString("yyyyMMdd"));

                List<ParmStruct> parms = new List<ParmStruct>
                {
                    new ParmStruct("@EmplNo", SqlDbType.Int, 0, emp, ParameterDirection.Input),
                    new ParmStruct("@PayWeekNo", SqlDbType.Int, 0, payWeekNo, ParameterDirection.Input),
                    new ParmStruct("@StartDate", SqlDbType.Int, 0, intStartDate, ParameterDirection.Input),
                    new ParmStruct("@Mon", SqlDbType.Int, 0, mon, ParameterDirection.Input),
                    new ParmStruct("@Tue", SqlDbType.Int, 0, tue, ParameterDirection.Input),
                    new ParmStruct("@Wed", SqlDbType.Int, 0, wed, ParameterDirection.Input),
                    new ParmStruct("@Thu", SqlDbType.Int, 0, thu, ParameterDirection.Input),
                    new ParmStruct("@Fri", SqlDbType.Int, 0, fri, ParameterDirection.Input),
                    new ParmStruct("@EndDate", SqlDbType.Int, 0, end, ParameterDirection.Input),
                    new ParmStruct("@FuncNo", SqlDbType.Int, 0, funcID, ParameterDirection.Input)
                };

                DataTable dtDetails = db.GetData("spGetPayrollDetails", parms);

                foreach (DataRow row in dtDetails.Rows)
                {
                    double totals = Convert.ToDouble(row["Sun"]) + Convert.ToDouble(row["Mon"]) + Convert.ToDouble(row["Tue"]) + Convert.ToDouble(row["Wed"]) + Convert.ToDouble(row["Thu"]) + Convert.ToDouble(row["Fri"]) + Convert.ToDouble(row["Sat"]);
                    if (totals != 0)
                    {
                        payrollDetails.Add(
                            new PayrollDetails
                            {
                                EmplNo = emp,
                                FullName = row["FullName"].ToString(),
                                WorkType = row["WorkType"].ToString(),
                                Sun = Convert.ToDouble(row["Sun"]),
                                Mon = Convert.ToDouble(row["Mon"]),
                                Tue = Convert.ToDouble(row["Tue"]),
                                Wed = Convert.ToDouble(row["Wed"]),
                                Thu = Convert.ToDouble(row["Thu"]),
                                Fri = Convert.ToDouble(row["Fri"]),
                                Sat = Convert.ToDouble(row["Sat"]),
                                Totals = totals,
                                TotalHours = Convert.ToDouble(row["TotalHours"])
                            }
                        );
                    }
                }

                DateTime date = startDate;

                for (int x = 1; x <= 2; x++)
                {
                    PayrollDetails bonusDetails = new PayrollDetails
                    {
                        EmplNo = emp
                    };

                    if (x == 1)
                        bonusDetails.WorkType = "BONUS A";
                    else if (x == 2)
                        bonusDetails.WorkType = "BONUS B";

                    for (int i = 0; i <= 6; i++)
                    {
                        List<ParmStruct> parms2 = new List<ParmStruct>
                        {
                            new ParmStruct("@EmplNo", SqlDbType.Int, 0, emp, ParameterDirection.Input),
                            new ParmStruct("@Workdate", SqlDbType.Date, 0, date, ParameterDirection.Input),
                            new ParmStruct("@BonusType", SqlDbType.Int, 0, x, ParameterDirection.Input),
                            new ParmStruct("@TotalPanQty", SqlDbType.Int, 0, 0, ParameterDirection.Input)
                        };

                        DataTable dtBonus = db.GetData("sp_CalcBonusPayForEmplOnDate", parms2);

                        double rate = 0.00;

                        foreach (DataRow row in dtBonus.Rows)
                        {
                            rate += Convert.ToDouble(row["BonusPay"]);
                        }

                        switch (i)
                        {
                            case 0:
                                bonusDetails.Sun = rate;
                                break;
                            case 1:
                                bonusDetails.Mon = rate;
                                break;
                            case 2:
                                bonusDetails.Tue = rate;
                                break;
                            case 3:
                                bonusDetails.Wed = rate;
                                break;
                            case 4:
                                bonusDetails.Thu = rate;
                                break;
                            case 5:
                                bonusDetails.Fri = rate;
                                break;
                            case 6:
                                bonusDetails.Sat = rate;
                                break;
                        }
                        date = date.AddDays(1);
                    }

                    bonusDetails.Totals = bonusDetails.Sun + bonusDetails.Mon + bonusDetails.Tue + bonusDetails.Wed + bonusDetails.Thu + bonusDetails.Fri + bonusDetails.Sat;

                    if (x == 1)
                        bonusDetails.TotalBonusA = bonusDetails.Totals;
                    else if (x == 2)
                        bonusDetails.TotalBonusB = bonusDetails.Totals;

                    if(bonusDetails.Totals != 0)
                        payrollDetails.Add(bonusDetails);
                }
            }

            DataTable table = new DataTable();

            using (var reader = ObjectReader.Create(payrollDetails))
            {
                table.Load(reader);
            }

            return table;
        }
    }
}
