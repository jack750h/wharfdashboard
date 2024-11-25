using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class IndividualDetails
    {
        public int EmplNo { get; set; }

        public int In { get; set; }

        public int Out { get; set; }

        public int Other { get; set; }

        [DisplayFormat(DataFormatString = "{0:MMMM dd, yyyy}")]
        public DateTime StartDate { get; set; }

        [DisplayFormat(DataFormatString = "{0:MMMM dd, yyyy}")]
        public DateTime EndDate { get; set; }
    }
}
