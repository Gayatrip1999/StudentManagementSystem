using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BOL.Model
{
    public class CommanAllDDL
    {
        public int ValueID { get; set; }
        public string? ValueParam { get; set; }
    }

    public class M_User_ForwardDDL
    {
        public int ValueID { get; set; }
        public string? ValueParam { get; set; }
        public int M_DistrictID { get; set; }
        public int M_RoleID { get; set; }
    }

}
