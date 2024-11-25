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
    public class BonusService
    {
        private BonusRepo repo;

        public BonusService()
        {
            repo = new BonusRepo();
        }

        public void FillBonusTable(string date)
        {
            repo.FillBonusTable(date);
        }

        public DataTable GetBonusAReportDetails(string startDate, string endDate)
        {
            return repo.GetBonusAReportDetails(startDate, endDate);
        }

        public DataTable GetBonusCReport(string startDate)
        {
            return repo.GetBonusCReport(startDate);
        }
    }
}
