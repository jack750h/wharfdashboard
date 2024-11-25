using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class DailyWharfBoatInfo
    {
        public int BoatID { get; set; }

        public string BoatName { get; set; }

        public string SequenceNo { get; set; }

        public int ProductID { get; set; }

        public string ProductName { get; set; }

        public decimal GrossWeight { get; set; }

        public decimal NetWeight { get; set; }
    }
}
