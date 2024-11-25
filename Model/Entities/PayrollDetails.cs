using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class PayrollDetails
    {
        public int EmplNo { get; set; }

        public string FullName { get; set; }

        public string WorkType { get; set; }

        public double Sun { get; set; }

        public double Mon { get; set; }

        public double Tue { get; set; }

        public double Wed { get; set; }

        public double Thu { get; set; }

        public double Fri { get; set; }

        public double Sat { get; set; }

        public double Totals { get; set; }

        public double TotalHours { get; set; }

        public double TotalBonusA { get; set; }

        public double TotalBonusB { get; set; }
    }
}
