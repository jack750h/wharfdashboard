using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class WharfInfo
    {
        [Display(Name = "Transaction Number")]
        public string TransNo { get; set; }

        [Display(Name = "Device ID")]
        public int DeviceID { get; set; }

        [Display(Name = "Sequence Number")]
        public string SequenceNo { get; set; }

        [Display(Name = "Boat ID")]
        public int BoatID { get; set; }

        [Display(Name = "Boat")]
        public string Boat { get; set; }

        public int WharfLocation { get; set; }

        public string ItemCode { get; set; }

        [Display(Name = "Product ID")]
        public int ProductID { get; set; }

        [Display(Name = "Product")]
        public string Product { get; set; }

        [Display(Name = "Buyer ID")]
        public int BuyerID { get; set; }

        [Display(Name = "Buyer")]
        public string Buyer { get; set; }

        [Display(Name = "Tare Weight")]
        public decimal TareWeight { get; set; }

        [Display(Name = "Gross Weight")]
        public decimal GrossWeight { get; set; }

        [Display(Name = "Net Weight")]
        public decimal NeyWeight { get; set; }

        [Display(Name = "Date / Time")]
        [DisplayFormat(DataFormatString = "{0:MMMM dd, yyyy hh:mm:ss tt}")]
        public DateTime DateTime { get; set; }

        [Display(Name = "Crate Type")]
        public string CrateType { get; set; }

        [Display(Name = "Crate Count")]
        public int CrateCount { get; set; }

        [Display(Name = "Pallet Weight")]
        public decimal PalletWeight { get; set; }
    }
}
