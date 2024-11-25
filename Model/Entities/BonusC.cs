using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class BonusC
    {
        public int EmplNo { get; set; }

        public int Product { get; set; }

        public string Date { get; set; }

        public string ProdName { get; set; }

        public string Depart { get; set; }

        public decimal Hrs_Worked { get; set; }

        public decimal Average { get; set; }

        public decimal Empl_Units { get; set; }

        public decimal TargetPay { get; set; }

        public decimal BonusPay { get; set; }
    }
}
