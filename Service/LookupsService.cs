using Model;
using Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service
{
    public class LookupsService
    {
        private LookupsRepo repo;

        public LookupsService()
        {
            repo = new LookupsRepo();
        }

        public List<Device> GetDevicesForWharf()
        {
            return repo.GetDevicesForWharf();
        }

        public List<Function> GetFunctions()
        {
            return repo.GetFunctions();
        }

        public List<string> GetSequenceNumbers()
        {
            return repo.GetSequenceNumbers();
        }

        public List<string> GetVendors()
        {
            return repo.GetVendors();
        }

        public List<Employee> GetEmployees()
        {
            return repo.GetEmployees();
        }

        public List<Location> GetLocations()
        {
            return repo.GetLocations();
        }

        public string GetFunctionName(int funcID)
        {
            return repo.GetFunctionName(funcID);
        }

        public List<PayPeriod> GetPayPeriods()
        {
            return repo.GetPayPeriods();
        }

        public int GetStartiDate(int payWeekNo)
        {
            return repo.GetStartiDate(payWeekNo);
        }

        public int GetEndiDate(int payWeekNo)
        {
            return repo.GetEndiDate(payWeekNo);
        }

        public string GetStartDate(int payWeekNo)
        {
            return repo.GetStartDate(payWeekNo);
        }

        public string GetEndDate(int payWeekNo)
        {
            return repo.GetEndDate(payWeekNo);
        }
    }
}
