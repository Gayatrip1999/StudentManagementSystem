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
        Task<List<CommanAllDDL>> DDL_M_Designation_Select(int M_UserID);
        Task<List<CommanAllDDL>> DDL_M_District_Select(int M_IndicatorGrievanceAreaID, string Language,int M_UserID);
        Task<List<CommanAllDDL>> DDL_M_Employee_Select(int M_DesignationID, int M_UserID);
        Task<List<CommanAllDDL>> DDL_M_Role_Select(int M_UserID);
        Task<List<CommanAllDDL>> DDL_M_Status_Select(string Language, int M_UserID);
        Task<List<CommanAllDDL>> DDL_M_Taluka_Select(int M_StateID, int M_DistrictID, string Language, int M_UserID);
        Task<List<CommanAllDDL>> DDL_M_Village_Select(int M_StateID, int M_DistrictID, int M_TalukaID, string Language, int M_UserID);
        Task<List<CommanAllDDL>> DDL_M_Indicator_Select(int GroupID, string Language, int M_UserID);
        Task<List<CommanAllDDL>> DDL_M_FinancialYear_Select(int M_UserID);
        Task<List<CommanAllDDL>> DDL_M_Month_Select(int M_UserID);
        Task<List<M_User_ForwardDDL>> DDL_M_User_Forward_Select(int M_UserID);

    }
}
