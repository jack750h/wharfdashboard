using Repository;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service
{
    public class CostingService
    {
        private CostingRepo repo;

        public CostingService()
        {
            repo = new CostingRepo();
        }

        public DataTable GetCostingDetails(int payWeekNo)
        {
            return repo.GetCostingDetails(payWeekNo);
        }
    }
}
