using Model;
using Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service
{
    public class ScanService
    {
        private readonly ScanRepo repo;

        public ScanService()
        {
            repo = new ScanRepo();
        }

        #region Scan Methods
        public List<Scan> GetRawScans(int emplNo, int date)
        {
            return repo.GetRawScans(emplNo, date);
        }

        public Scan GetRawScan(int emplNo, int workDay, int clockNo, int funcNo, int cardNo, int payWeekNo, int scaniTime, string status)
        {
            return repo.GetRawScan(emplNo, workDay, clockNo, funcNo, cardNo, payWeekNo, scaniTime, status);
        }

        public bool AddRawScan(Scan scan)
        {
            return repo.AddRawScan(scan);
        }

        public bool EditRawScan(Scan oldScan, Scan newScan)
        {
            return repo.EditRawScan(oldScan, newScan);
        }

        public int GetWorkDay(int startDate, int emplNo)
        {
            return repo.GetWorkDay(startDate, emplNo);
        }

        public bool ValidateEmplNo(int emplNo)
        {
            return repo.ValidateEmplNo(emplNo);
        }

        public bool ValidateFuncNo(int funcNo)
        {
            return repo.ValidateFuncNo(funcNo);
        }

        public bool DeleteRawScan(int emplNo, int workDay, int clockNo, int funcNo, int cardNo, int payWeekNo, int scaniTime, string status, int scanDate)
        {
            return repo.DeleteRawScan(emplNo, workDay, clockNo, funcNo, cardNo, payWeekNo, scaniTime, status, scanDate);
        }

        public bool FlipRawScanStatus(int emplNo, int workDay, int clockNo, int funcNo, int cardNo, int payWeekNo, int scaniTime, string oldStatus, string newStatus, int scanDate)
        {
            return repo.FlipRawScanStatus(emplNo, workDay, clockNo, funcNo, cardNo, payWeekNo, scaniTime, oldStatus, newStatus, scanDate);
        }

        public int GetIScanTime(int scanDate, int emplNo)
        {
            return repo.GetIScanTime(scanDate, emplNo);
        }

        public void RollBackEmpl(int emplNo, int payWeekNo, int scanDate, int scanTime)
        {
            repo.RollBackEmpl(emplNo, payWeekNo, scanDate, scanTime);
        }
        #endregion

        #region Group Scan Method
        public List<Scan> GetGroupRawScans(int payWeekNo, List<int> emps)
        {
            return repo.GetGroupRawScans(payWeekNo, emps);
        }

        public void GroupAddRawScans(List<int> emps, Scan scan)
        {
            repo.GroupAddRawScans(emps, scan);
        }

        public void RollBackWeek(List<int> emps, int payWeekNo, int scanDate, int scanTime)
        {
            repo.RollBackWeek(emps, payWeekNo, scanDate, scanTime);
        }

        public void GroupEditRawScans(List<int> emps, ScanFilters filter, Scan scan)
        {
            repo.GroupEditRawScans(emps, filter, scan);
        }

        public void GroupEditRawScansByFunction(List<int> emps, ScanFilters filter, Scan scan)
        {
            repo.GroupEditRawScansByFunction(emps, filter, scan);
        }

        public void GroupDeleteRawScans(List<int> emps, ScanFilters filter)
        {
            repo.GroupDeleteRawScans(emps, filter);
        }

        public void GroupDeleteRawScansByFunction(List<int> emps, ScanFilters filter)
        {
            repo.GroupDeleteRawScansByFunction(emps, filter);
        }
        #endregion
    }
}
