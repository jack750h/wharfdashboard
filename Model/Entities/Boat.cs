using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Boat
    {
        [Display(Name = "Boat ID")]
        public int BoatID { get; set; }

        [Display(Name = "Boat Name")]
        public string BoatName { get; set; }

        [Display(Name = "License Holder")]
        public string LicenceHolder { get; set; }

        [Display(Name = "License Number")]
        public int LicenceNo { get; set; }

        [Display(Name = "VRN")]
        public int VRN { get; set; }

        [Display(Name = "Location")]
        public int LocationID { get; set; }

        [Display(Name = "Enabled")]
        public string Enabled { get; set; }
    }
}
