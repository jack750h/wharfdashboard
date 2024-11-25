using DAL;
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
    public class LabourRepo
    {
        private DataAccess db;

        public LabourRepo()
        {
            db = new DataAccess();
        }

        public DataTable GetLabourReportDetails(int payWeekNo, DateTime startDate, DateTime endDate)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@PayWeekNo", SqlDbType.Int, 0, payWeekNo, ParameterDirection.Input),
                new ParmStruct("@StartDate", SqlDbType.Date, 0, startDate, ParameterDirection.Input),
                new ParmStruct("@EndDate", SqlDbType.Date, 0, endDate, ParameterDirection.Input)
            };

            return db.GetData("spGetLabourReportDetail", parms);
        }

        //public DataTable GetLabourReportDetails(int payWeekNo, string date)
        //{
        //    List<ParmStruct> parms = new List<ParmStruct>
        //        {
        //            new ParmStruct("@PayWeekNo", SqlDbType.Int, 0, payWeekNo, ParameterDirection.Input)
        //        };

        //    DataTable dt = db.GetData("spGetLabourReportDetails", parms);

        //    foreach (DataRow row in dt.Rows)
        //    {
        //        string funcName = row["FunctionName"].ToString();
        //        int funcID = Convert.ToInt32(funcName.Substring(0, funcName.IndexOf('-')).Trim());
        //        DateTime startDate = Convert.ToDateTime(date.Trim());
        //        for (int i = 0; i < 7; i++)
        //        {
        //            List<ParmStruct> parms2 = new List<ParmStruct>
        //            {
        //                new ParmStruct("@EmplNo", SqlDbType.Int, 0, row["EmplNo"], ParameterDirection.Input),
        //                new ParmStruct("@Workdate", SqlDbType.Date, 0, startDate, ParameterDirection.Input),
        //                new ParmStruct("@BonusType", SqlDbType.Int, 0, 1, ParameterDirection.Input),
        //                new ParmStruct("@FuncNo", SqlDbType.Int, 0, funcID, ParameterDirection.Input),
        //                new ParmStruct("@TotalDailyPan", SqlDbType.Int, 0, 0, ParameterDirection.Input)
        //            };
        //            DataTable dtBonusA = db.GetData("sp_CalcBonusForEmplAtFunc", parms2);

        //            if (dtBonusA.Rows.Count > 0)
        //                row["BonusA"] = Convert.ToDouble(row["BonusA"]) + Convert.ToDouble(dtBonusA.Rows[0]["Empl_units"]);

        //            List<ParmStruct> parms3 = new List<ParmStruct>
        //            {
        //                new ParmStruct("@EmplNo", SqlDbType.Int, 0, row["EmplNo"], ParameterDirection.Input),
        //                new ParmStruct("@Workdate", SqlDbType.Date, 0, startDate, ParameterDirection.Input),
        //                new ParmStruct("@BonusType", SqlDbType.Int, 0, 2, ParameterDirection.Input),
        //                new ParmStruct("@FuncNo", SqlDbType.Int, 0, funcID, ParameterDirection.Input),
        //                new ParmStruct("@TotalDailyPan", SqlDbType.Int, 0, 0, ParameterDirection.Input)
        //            };
        //            DataTable dtBonusB = db.GetData("sp_CalcBonusForEmplAtFunc", parms3);

        //            if (dtBonusB.Rows.Count > 0)
        //                row["BonusB"] = Convert.ToDouble(row["BonusB"]) + Convert.ToDouble(dtBonusB.Rows[0]["Empl_units"]);

        //            startDate = startDate.AddDays(1);
        //        }
        //    }

        //    return dt;
        //}
    }
}
