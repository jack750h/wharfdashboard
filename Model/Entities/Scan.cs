using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Scan
    {
        [Display(Name = "Pay Week Number")]
        public int PayWeekNo { get; set; }

        [Display(Name = "Employee Number")]
        public int EmplNo { get; set; }

        [Display(Name = "Card Number")]
        public int CardNo { get; set; }

        public string Status { get; set; }

        [Display(Name = "Scan Time")]
        public int ScaniTime { get; set; }

        public string DisplayScanTime { get; set; }

        [Display(Name = "Scan Date")]
        public int ScanDate { get; set; }

        public string DisplayScanDate { get; set; }

        [Display(Name = "Work Day")]
        public int WorkDay { get; set; }

        [Display(Name = "Function Number")]
        public int FunctionNo { get; set; }

        [Display(Name = "Clock Number")]
        public int ClockNo { get; set; }

        [Display(Name = "Date / Time")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy-MM-dd HH:mm:ss}")]
        public string InsDateTime { get; set; }

        public int Source { get; set; }

        public int State { get; set; }

        [Display(Name = "Is Active?")]
        public string IsActive { get; set; }
    }
}
