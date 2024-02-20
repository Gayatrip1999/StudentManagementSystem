using BOL.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repository.Interface
{
    public interface ICommanDDLRepository
    {
        Task<List<DDLAriaType>> DDL_M_AreaType(int M_UserID, string Flag);
        Task<List<DDLAria>> DDL_M_Area(int M_AreaTypeID,int M_UserID, string Flag);
        Task<List<DDL_M_Role>> DDL_M_Role(int M_UserID, string Flag);
        Task<List<DDL_M_Designation>> DDL_M_Designation(int M_RoleID, int M_UserID, string Flag);
       
    }
}
