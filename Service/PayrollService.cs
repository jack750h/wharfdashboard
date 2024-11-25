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
    public class PayrollService
    {
        private PayrollRepo repo;

        public PayrollService()
        {
            repo = new PayrollRepo();
        }

        public DataTable GetPayrollDetails(int funcID, int payWeekNo, DateTime startDate)
        {
            return repo.GetPayrollDetails(funcID, payWeekNo, startDate);
        }
    }
}
