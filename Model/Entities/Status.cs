using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Status
    {
        public int StatusID { get; set; }

        [Display(Name = "Status")]
        public string StatusName { get; set; }

        public bool Enabled { get; set; }
    }
}
