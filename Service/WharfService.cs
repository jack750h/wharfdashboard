using Model;
using Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service
{
    public class WharfService
    {
        private readonly WharfRepo repo;

        public WharfService()
        {
            repo = new WharfRepo();
        }

        #region Wharf Info
        public List<WharfInfo> GetWharfInfo()
        {
            return repo.GetWharfInfo();
        }

        public List<WharfInfo> GetDataForExport(DateTime date)
        {
            return repo.GetDataForExport(date);
        }

        public List<WharfInfo> GetDataForExportByWharf(DateTime date, int wharfID)
        {
            return repo.GetDataForExportByWharf(date, wharfID);
        }

        public List<DailyWharfBoatInfo> GetDailyWharfBoatInfo(DateTime date, string vendor)
        {
            return repo.GetDailyWharfBoatInfo(date, vendor);
        }

        public List<DailyWharfBoatInfo> GetDailyWharfBoatInfo(DateTime start, DateTime end, int wharfID, string seqNo)
        {
            return repo.GetDailyWharfBoatInfo(start, end, wharfID, seqNo);
        }

        public List<DailyWharfInfo> GetDailyWharfInfo(DateTime start, DateTime end, int wharfID, string seqNo)
        {
            return repo.GetDailyWharfInfo(start, end, wharfID, seqNo);
        }

        public List<DailyWharfInfo> GetDailyWharfInfo2(DateTime date, string vendor)
        {
            return repo.GetDailyWharfInfo2(date, vendor);
        }

        public List<WharfInfo> GetWharfInfoByDates(DateTime start, DateTime end)
        {
            return repo.GetWharfInfoByDates(start, end);
        }
        
        public List<WharfInfo> GetWharfInfoByDatesVendor(DateTime start, DateTime end, string vendor)
        {
            return repo.GetWharfInfoByDatesVendor(start, end, vendor);
        }

        public List<WharfInfo> GetWharfInfoBySeqNum(string seqNum)
        {
            return repo.GetWharfInfoBySeqNum(seqNum);
        }

        public List<WharfInfo> GetWharfInfoByWharf(int wharfID)
        {
            return repo.GetWharfInfoByWharf(wharfID);
        }
        #endregion

        #region Locations
        public List<WharfLocation> GetLocations()
        {
            return repo.GetLocations();
        }

        public List<WharfLocation> GetLocationsNoAll()
        {
            return repo.GetLocationsNoAll();
        }

        public WharfLocation GetLocation(int locationID)
        {
            return repo.GetLocation(locationID);
        }

        public bool AddLocation(WharfLocation info)
        {
            return repo.AddLocation(info);
        }

        public bool EditLocation(WharfLocation info)
        {
            return repo.EditLocation(info);
        }
        #endregion

        #region Boats
        public List<Boat> GetBoats()
        {
            return repo.GetBoats();
        }

        public Boat GetBoat(int boatID)
        {
            return repo.GetBoat(boatID);
        }

        public bool AddBoat(Boat info)
        {
            return repo.AddBoat(info);
        }

        public bool EditBoat(Boat info)
        {
            return repo.EditBoat(info);
        }

        public void LoadBoats(int deviceID)
        {
            repo.LoadBoats(deviceID);
        }

        public void LoadBoatsAll()
        {
            repo.LoadBoatsAll();
        }
        #endregion
    }
}
