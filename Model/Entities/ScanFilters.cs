using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class ScanFilters
    {
        [Display(Name = "From")]
        public TimeSpan StartTime { get; set; }

        [Display(Name = "To")]
        public TimeSpan EndTime { get; set; }

        public int Status { get; set; }

        public DateTime Date { get; set; }

        [Display(Name = "Function Number")]
        public int? FunctionNo { get; set; }

        [Display(Name = "First or All?")]
        public int FirstOrAll { get; set; }

        [Display(Name = "Pay Week")]
        public int PayWeekNo { get; set; }
    }
}
