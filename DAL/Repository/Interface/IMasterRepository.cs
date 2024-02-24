using BOL.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repository.Interface
{
    public interface IMasterRepository
    {

        // M_CitizenRegistration (Insert, Select) //
        #region
        Task<List<ResponsesCode_Validation>> M_CitizenRegistration_Insert(M_CitizenRegistration_Insert_Model citizenRegistration_Insert_Model);

        //Task<List<M_Area_Result_Model>> M_Area_Select(int M_AreaID, int M_AreaTypeID, string? AreaName, int M_UserID, int FromTop, int ToTop, string Flag);
        #endregion

        #region M_Designation
        Task<List<ResponsesCode_Validation>> M_Designation_Insert(M_Designation_Insert_Model designation_Insert_Model);
        Task<List<ResponsesCode_Validation>> M_Designation_Update(M_Designation_Update_Model designation_Update_Model);
        Task<List<ResponsesCode_Validation>> M_Designation_Delete(M_Designation_Delete_Model designation_Delete_Model);
        Task<List<M_Designation_Select_Model>> M_Designation_Select(string? DesignationName, int M_UserID, int FromTop, int ToTop);
        #endregion

        #region M_Employee
        Task<List<ResponsesCode_Validation>> M_Employee_Insert(M_Employee_Insert_Model employee_Insert_Model);
        Task<List<ResponsesCode_Validation>> M_Employee_Update(M_Employee_Update_Model employee_Update_Model);
        Task<List<ResponsesCode_Validation>> M_Employee_Delete(M_Employee_Delete_Model employee_Delete_Model);
        Task<List<M_Employee_Select_Model>> M_Employee_Select(int? M_DesignationID, string? EmployeeName, int M_UserID, int FromTop, int ToTop);

        #endregion

        #region M_User
        Task<List<ResponsesCode_Validation>> M_User_Insert(M_User_Insert_Model user_Insert_Model);
        Task<List<ResponsesCode_Validation>> M_User_Update(M_User_Update_Model user_Update_Model);
        Task<List<ResponsesCode_Validation>> M_User_Delete(M_User_Delete_Model user_Delete_Model);
        Task<List<M_User_Select_Model>> M_User_Select(int? M_RoleID, int? M_IndicatorGrievanceAreaID, int? M_DistrictID, int M_UserID, int FromTop, int ToTop);

        #endregion

    }
}
