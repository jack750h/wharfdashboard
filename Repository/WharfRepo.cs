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
    public class WharfRepo
    {
        private readonly DataAccess db;

        public WharfRepo()
        {
            db = new DataAccess();
        }

        #region Wharf Info
        public List<WharfInfo> GetWharfInfo()
        {
            List<WharfInfo> info = new List<WharfInfo>();

            DataTable dt = db.GetData("spGetWharfInfo");

            foreach (DataRow row in dt.Rows)
            {
                info.Add(PopulateWharfInfo(row));
            }

            return info;
        }

        public List<WharfInfo> GetDataForExport(DateTime date)
        {
            List<WharfInfo> info = new List<WharfInfo>();

            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@Date", SqlDbType.Date, 0, date, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGetWharfInformationForExport", parms);

            foreach (DataRow row in dt.Rows)
            {
                info.Add(
                        new WharfInfo
                        {
                            TransNo = row["TransNo"].ToString(),
                            SequenceNo = row["SequenceNo"].ToString(),
                            DateTime = Convert.ToDateTime(row["recDateTime"]),
                            WharfLocation = Convert.ToInt32(row["LocationID"]),
                            BoatID = Convert.ToInt32(row["BoatID"]),
                            ItemCode = row["Code"].ToString(),
                            Product = row["Descript"].ToString(),
                            GrossWeight = Convert.ToDecimal(row["GrossWeight"]),
                            PalletWeight = Convert.ToDecimal(row["PalletWeight"]),
                            CrateType = row["CrateType"].ToString(),
                            CrateCount = Convert.ToInt32(row["CrateCount"]),
                            NeyWeight = Convert.ToDecimal(row["NetWeight"])
                        }
                    );
            }

            return info;
        }

        public List<WharfInfo> GetDataForExportByWharf(DateTime date, int wharfID)
        {
            List<WharfInfo> info = new List<WharfInfo>();

            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@Date", SqlDbType.Date, 0, date, ParameterDirection.Input),
                new ParmStruct("@Location", SqlDbType.Int, 0, wharfID, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGetWharfInformationForExportByWharf", parms);

            foreach (DataRow row in dt.Rows)
            {
                info.Add(
                        new WharfInfo
                        {
                            TransNo = row["TransNo"].ToString(),
                            SequenceNo = row["SequenceNo"].ToString(),
                            DateTime = Convert.ToDateTime(row["recDateTime"]),
                            WharfLocation = Convert.ToInt32(row["LocationID"]),
                            BoatID = Convert.ToInt32(row["BoatID"]),
                            ItemCode = row["Code"].ToString(),
                            Product = row["Descript"].ToString(),
                            GrossWeight = Convert.ToDecimal(row["GrossWeight"]),
                            PalletWeight = Convert.ToDecimal(row["PalletWeight"]),
                            CrateType = row["CrateType"].ToString(),
                            CrateCount = Convert.ToInt32(row["CrateCount"]),
                            NeyWeight = Convert.ToDecimal(row["NetWeight"])
                        }
                    );
            }

            return info;
        }

        public List<DailyWharfBoatInfo> GetDailyWharfBoatInfo(DateTime date, string vendor)
        {
            List<DailyWharfBoatInfo> info = new List<DailyWharfBoatInfo>();

            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@dDate", SqlDbType.Date, 0, date, ParameterDirection.Input),
                new ParmStruct("@Vendor", SqlDbType.VarChar, 200, vendor, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("sp_WharfBoatsReceiving_Daily", parms);

            foreach(DataRow row in dt.Rows)
            {
                info.Add(
                        new DailyWharfBoatInfo
                        {
                            BoatID = Convert.ToInt32(row["BoatID"]),
                            BoatName = row["BoatName"].ToString(),
                            SequenceNo = row["SequenceNo"].ToString(),
                            ProductID = Convert.ToInt32(row["ProductID"]),
                            ProductName = row["ProdName"].ToString(),
                            GrossWeight = Convert.ToDecimal(row["GrossWeight"]),
                            NetWeight = Convert.ToDecimal(row["NetWeight"])
                        }
                    );
            }

            return info;
        }
        
        public List<DailyWharfInfo> GetDailyWharfInfo2(DateTime date, string vendor)
        {
            List<DailyWharfInfo> info = new List<DailyWharfInfo>();

            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@dDate", SqlDbType.Date, 0, date, ParameterDirection.Input),
                new ParmStruct("@Vendor", SqlDbType.VarChar, 200, vendor, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("sp_WharfReceiving_Daily", parms);

            foreach(DataRow row in dt.Rows)
            {
                info.Add(
                        new DailyWharfInfo
                        {
                            ProductID = Convert.ToInt32(row["ProductID"]),
                            ProductName = row["ProdName"].ToString(),
                            GrossWeight = Convert.ToDecimal(row["GrossWeight"]),
                            NetWeight = Convert.ToDecimal(row["NetWeight"])
                        }
                    );
            }

            return info;
        }

        public List<DailyWharfBoatInfo> GetDailyWharfBoatInfo(DateTime start, DateTime end, int wharfID, string seqNo)
        {
            List<DailyWharfBoatInfo> info = new List<DailyWharfBoatInfo>();

            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@StartDate", SqlDbType.Date, 0, start, ParameterDirection.Input),
                new ParmStruct("@EndDate", SqlDbType.Date, 0, end, ParameterDirection.Input),
                new ParmStruct("@WharfID", SqlDbType.Int, 0, wharfID, ParameterDirection.Input),
                new ParmStruct("@SeqNo", SqlDbType.VarChar, 20, seqNo, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("sp_WharfBoatsReceiving_DateRange", parms);

            foreach (DataRow row in dt.Rows)
            {
                info.Add(
                        new DailyWharfBoatInfo
                        {
                            BoatID = Convert.ToInt32(row["BoatID"]),
                            BoatName = row["BoatName"].ToString(),
                            SequenceNo = row["SequenceNo"].ToString(),
                            ProductID = Convert.ToInt32(row["ProductID"]),
                            ProductName = row["ProdName"].ToString(),
                            GrossWeight = Convert.ToDecimal(row["GrossWeight"]),
                            NetWeight = Convert.ToDecimal(row["NetWeight"])
                        }
                    );
            }

            return info;
        }

        public List<DailyWharfInfo> GetDailyWharfInfo(DateTime start, DateTime end, int wharfID, string seqNo)
        {
            List<DailyWharfInfo> info = new List<DailyWharfInfo>();

            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@StartDate", SqlDbType.Date, 0, start, ParameterDirection.Input),
                new ParmStruct("@EndDate", SqlDbType.Date, 0, end, ParameterDirection.Input),
                new ParmStruct("@WharfID", SqlDbType.Int, 0, wharfID, ParameterDirection.Input),
                new ParmStruct("@SeqNo", SqlDbType.VarChar, 20, seqNo, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("sp_WharfReceiving_DateRange", parms);

            foreach (DataRow row in dt.Rows)
            {
                info.Add(
                        new DailyWharfInfo
                        {
                            ProductID = Convert.ToInt32(row["ProductID"]),
                            ProductName = row["ProdName"].ToString(),
                            GrossWeight = Convert.ToDecimal(row["GrossWeight"]),
                            NetWeight = Convert.ToDecimal(row["NetWeight"])
                        }
                    );
            }

            return info;
        }

        public List<WharfInfo> GetWharfInfoByDates(DateTime start, DateTime end)
        {
            List<WharfInfo> info = new List<WharfInfo>();

            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@Start", SqlDbType.DateTime, 0, start, ParameterDirection.Input),
                new ParmStruct("@End", SqlDbType.DateTime, 0, end, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGetWharfInfoByDates", parms);

            foreach (DataRow row in dt.Rows)
            {
                info.Add(PopulateWharfInfo(row));
            }

            return info;
        }
        
        public List<WharfInfo> GetWharfInfoByDatesVendor(DateTime start, DateTime end, string vendor)
        {
            List<WharfInfo> info = new List<WharfInfo>();

            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@Start", SqlDbType.DateTime, 0, start, ParameterDirection.Input),
                new ParmStruct("@End", SqlDbType.DateTime, 0, end, ParameterDirection.Input),
                new ParmStruct("@Vendor", SqlDbType.VarChar, 200, vendor, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGetWharfInfoByDatesVendor", parms);

            foreach (DataRow row in dt.Rows)
            {
                info.Add(PopulateWharfInfo(row));
            }

            return info;
        }

        public List<WharfInfo> GetWharfInfoBySeqNum(string seqNum)
        {
            List<WharfInfo> info = new List<WharfInfo>();

            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@SeqNum", SqlDbType.VarChar, 20, seqNum, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGetWharfInfoBySeqNum", parms);

            foreach (DataRow row in dt.Rows)
            {
                info.Add(PopulateWharfInfo(row));
            }

            return info;
        }

        public List<WharfInfo> GetWharfInfoByWharf(int wharfID)
        {
            List<WharfInfo> info = new List<WharfInfo>();

            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@WharfID", SqlDbType.Int, 0, wharfID, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGetWharfInfoByWharf", parms);

            foreach (DataRow row in dt.Rows)
            {
                info.Add(PopulateWharfInfo(row));
            }

            return info;
        }
        #endregion

        #region Locations
        public List<WharfLocation> GetLocations()
        {
            List<WharfLocation> info = new List<WharfLocation>();

            DataTable dt = db.GetData("spGetWharfLocations");

            info.Add(new WharfLocation
            {
                LocationID = 0,
                LocationName = "All",
                Description = "All Wharf Locations"
            });

            foreach (DataRow row in dt.Rows)
            {
                info.Add(
                        PopulateLocation(row)
                    );
            }

            return info;
        }

        public List<WharfLocation> GetLocationsNoAll()
        {
            List<WharfLocation> info = new List<WharfLocation>();

            DataTable dt = db.GetData("spGetWharfLocationsNoAll");

            foreach (DataRow row in dt.Rows)
            {
                info.Add(
                        PopulateLocation(row)
                    );
            }

            return info;
        }

        public WharfLocation GetLocation(int locationID)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@LocationID", SqlDbType.Int, 0, locationID, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGetWharfLocation", parms);

            return PopulateLocation(dt.Rows[0]);
        }

        public bool AddLocation(WharfLocation info)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@LocationName", SqlDbType.VarChar, 20, info.LocationName, ParameterDirection.Input),
                new ParmStruct("@Description", SqlDbType.VarChar, 100, info.Description, ParameterDirection.Input)
            };

            return db.SendData("spAddWharfLocation", parms) > 0;
        }

        public bool EditLocation(WharfLocation info)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@LocationID", SqlDbType.Int, 0, info.LocationID, ParameterDirection.Input),
                new ParmStruct("@LocationName", SqlDbType.VarChar, 20, info.LocationName, ParameterDirection.Input),
                new ParmStruct("@Description", SqlDbType.VarChar, 100, info.Description, ParameterDirection.Input)
            };

            return db.SendData("spEditWharfLocation", parms) > 0;
        }

        private static WharfLocation PopulateLocation(DataRow row)
        {
            return new WharfLocation
            {
                LocationID = Convert.ToInt32(row["LocationID"]),
                LocationName = row["LocationName"].ToString(),
                Description = row["Description"].ToString()
            };
        }
        #endregion

        #region Boats
        public List<Boat> GetBoats()
        {
            List<Boat> info = new List<Boat>();

            DataTable dt = db.GetData("spGetBoats");

            foreach(DataRow row in dt.Rows)
            {
                info.Add(
                        PopulateBoat(row)
                    );
            }

            return info;
        }

        public Boat GetBoat(int boatID)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@BoatID", SqlDbType.Int, 0, boatID, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGetBoat", parms);

            return PopulateBoat(dt.Rows[0]);
        }

        public bool AddBoat(Boat info)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@BoatName", SqlDbType.VarChar, 100, info.BoatName, ParameterDirection.Input),
                new ParmStruct("@LicenseHolder", SqlDbType.VarChar, 100, info.LicenceHolder, ParameterDirection.Input),
                new ParmStruct("@LicenseNo", SqlDbType.Int, 0, info.LicenceNo, ParameterDirection.Input),
                new ParmStruct("@VRN", SqlDbType.Int, 0, info.VRN, ParameterDirection.Input),
                new ParmStruct("@LocationID", SqlDbType.Int, 0, info.LocationID, ParameterDirection.Input)
            };

            return db.SendData("spAddBoat", parms) > 0;
        }

        public bool EditBoat(Boat info)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@BoatID", SqlDbType.Int, 0, info.BoatID, ParameterDirection.Input),
                new ParmStruct("@BoatName", SqlDbType.VarChar, 100, info.BoatName, ParameterDirection.Input),
                new ParmStruct("@LicenseHolder", SqlDbType.VarChar, 100, info.LicenceHolder, ParameterDirection.Input),
                new ParmStruct("@LicenseNo", SqlDbType.Int, 0, info.LicenceNo, ParameterDirection.Input),
                new ParmStruct("@VRN", SqlDbType.Int, 0, info.VRN, ParameterDirection.Input),
                new ParmStruct("@LocationID", SqlDbType.Int, 0, info.LocationID, ParameterDirection.Input),
                new ParmStruct("@Enabled", SqlDbType.VarChar, 1, info.Enabled, ParameterDirection.Input)
            };

            return db.SendData("spEditBoat", parms) > 0;
        }

        public void LoadBoats(int deviceID)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@p_DeviceID", SqlDbType.SmallInt, 0, deviceID, ParameterDirection.Input),
                new ParmStruct("@p_Priority", SqlDbType.SmallInt, 0, 0, ParameterDirection.Input)
            };

            db.SendData("sp_InsertTxMessage_Boats", parms);
        }

        public void LoadBoatsAll()
        {
            List<int> info = new List<int>();

            DataTable dt = db.GetData("SELECT stationID FROM BONUS_IPSTATION WHERE DeviceType = 6 AND Enabled = 'Y'", null, CommandType.Text);

            foreach(DataRow row in dt.Rows)
            {
                info.Add(Convert.ToInt32(row["stationID"]));
            }

            foreach(int deviceID in info)
            {
                List<ParmStruct> parms = new List<ParmStruct>
                {
                    new ParmStruct("@p_DeviceID", SqlDbType.SmallInt, 0, deviceID, ParameterDirection.Input),
                    new ParmStruct("@p_Priority", SqlDbType.SmallInt, 0, 0, ParameterDirection.Input)
                };

                db.SendData("sp_InsertTxMessage_Boats", parms);
            }
        }

        private static Boat PopulateBoat(DataRow row)
        {
            return new Boat
            {
                BoatID = Convert.ToInt32(row["BoatID"]),
                BoatName = row["BoatName"].ToString(),
                LicenceHolder = row["LicenceHolder"].ToString(),
                LicenceNo = Convert.ToInt32(row["LicenceNo"]),
                VRN = Convert.ToInt32(row["VRN"]),
                LocationID = Convert.ToInt32(row["LocationID"]),
                Enabled = row["Enabled"].ToString()
            };
        }
        #endregion

        private static WharfInfo PopulateWharfInfo(DataRow row)
        {
            WharfInfo wInfo = new WharfInfo
            {
                TransNo = row["TransNo"].ToString(),
                DeviceID = Convert.ToInt32(row["DeviceID"]),
                SequenceNo = row["SequenceNo"].ToString(),
                WharfLocation = Convert.ToInt32(row["WharfLocation"]),
                BoatID = Convert.ToInt32(row["BoatID"]),
                Boat = row["Boat"].ToString(),
                ProductID = Convert.ToInt32(row["ProductID"]),
                BuyerID = Convert.ToInt32(row["BuyerID"]),
                CrateType = row["CrateType"].ToString(),
                CrateCount = Convert.ToInt32(row["CrateCount"]),
                Buyer = "Cape Bald Packers",
                TareWeight = Convert.ToDecimal(row["TareWeight"]),
                GrossWeight = Convert.ToDecimal(row["GrossWeight"]),
                PalletWeight = Convert.ToDecimal(row["PalletWeight"]),
                NeyWeight = Convert.ToDecimal(row["NetWeight"]),
                DateTime = Convert.ToDateTime(row["recDateTime"])
            };
            if (wInfo.ProductID == 2)
            {
                wInfo.Product = "Lobster Canner";
            }
            else if (wInfo.ProductID == 1)
            {
                wInfo.Product = "Lobster Market";
            }

            return wInfo;
        }
    }
}
