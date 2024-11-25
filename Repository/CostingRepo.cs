using DAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Types;

namespace Repository
{
    public class CostingRepo
    {
        private DataAccess db;

        public CostingRepo()
        {
            db = new DataAccess();
        }

        public DataTable GetCostingDetails(int payWeekNo)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@PayWeekNo", SqlDbType.Int, 0, payWeekNo, ParameterDirection.Input)
            };

            return db.GetData("spGetCostingReportDetails", parms);
        }
    }
}
