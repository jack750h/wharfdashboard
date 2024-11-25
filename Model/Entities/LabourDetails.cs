using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class LabourDetails
    {
        public int EmployeeID { get; set; }

        public string FullName { get; set; }

        public string FunctionName { get; set; }

        public double RegularHours { get; set; }

        public double OvertimeHours { get; set; }

        public double HolidayOvertimeHours { get; set; }

        public double HolidayHours { get; set; }

        public double BonusA { get; set; }

        public double BonusB { get; set; }

        public double Totals { get; set; }
    }
}
