using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Attendance
    {
        public int AttendanceID { get; set; }

        [Display(Name = "Employee Number")]
        public int EmplNo { get; set; }

        [Display(Name = "Full Name")]
        public string FullName { get; set; }

        [DisplayFormat(DataFormatString = "{0:MMMM dd, yyyy}")]
        public DateTime Date { get; set; }

        public int iDate { get; set; }

        public int StatusID { get; set; }

        public string Status { get; set; }
    }
}
