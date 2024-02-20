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
        // M_User (Insert, Update, Delete, Select) //
        #region User
        Task<List<ResponsesCode_Validation>> M_User_Insert(User_Insert_Model userInsert);
        Task<List<ResponsesCode_Validation>> M_User_Update(User_Update_Model userUpdate);
        Task<List<ResponsesCode_Validation>> M_User_Delete(User_Delete_Model userDelete);
        Task<List<User_Result_Model>> M_User_Select(int M_AreaID, int M_RoleID, string? UserName, int M_UserID, int FromTop, int ToTop, string Flag);
        #endregion

        // Area (Insert, Update, Delete, Select) //
        #region
        Task<List<ResponsesCode_Validation>> M_Area_Insert(M_Area_Insert_Model area_Insert_Model);
        Task<List<ResponsesCode_Validation>> M_Area_Update(M_Area_Update_Model area_Update_Model);
        Task<List<ResponsesCode_Validation>> M_Area_Delete(M_Area_Delete_Model area_Delete_Model);
        Task<List<M_Area_Result_Model>> M_Area_Select(int M_AreaID, int M_AreaTypeID, string? AreaName, int M_UserID, int FromTop, int ToTop, string Flag);
        #endregion


    }
}
