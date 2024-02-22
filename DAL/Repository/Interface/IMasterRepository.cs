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


    }
}
