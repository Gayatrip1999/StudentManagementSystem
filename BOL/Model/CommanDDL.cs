using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BOL.Model
{
    public class CommanDDL
    {
        public int M_UserID { get; set; }
        public string? Flag { get; set; }
    }
    public class DDLAriaType
    {
        public int AreaTypeNameID { get; set; }
        public string? AreaTypeName { get; set; }
    }
    public class DDLAria
    {
        public int M_AreaID { get; set; }
        public string? AreaName { get; set; }
    }
    public class DDL_M_Role
    {
        public int M_RoleNameID { get; set; }
        public string? RoleName { get; set; }
    }

    public class DDL_M_Designation
    {
        public int M_DesignationID { get; set; }
        public string? Designation { get; set; }
    }

   
}
