using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class YearLongAttendance
    {
        public int EmplNo { get; set; }

        [Display(Name = "Employee Number - Full Name")]
        public string FullName { get; set; }

        [Display(Name = "January")]
        public int Jan { get; set; }

        [Display(Name = "February")]
        public int Feb { get; set; }

        [Display(Name = "March")]
        public int Mar { get; set; }

        [Display(Name = "April")]
        public int Apr { get; set; }

        [Display(Name = "May")]
        public int May { get; set; }

        [Display(Name = "June")]
        public int Jun { get; set; }

        [Display(Name = "July")]
        public int Jul { get; set; }

        [Display(Name = "August")]
        public int Aug { get; set; }

        [Display(Name = "September")]
        public int Sep { get; set; }

        [Display(Name = "October")]
        public int Oct { get; set; }

        [Display(Name = "November")]
        public int Nov { get; set; }

        [Display(Name = "December")]
        public int Dec { get; set; }
    }
}
