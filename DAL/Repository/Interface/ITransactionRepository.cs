using BOL.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repository.Interface
{
    public interface ITransactionRepository
    {
        // Register //
        Task<List<ResponsesCode_Validation>> M_ApplicantRegister_Insert(ApplicantRegister_Insert_Model objRegister_Insert_Model);
        Task<List<ResponsesCode_Validation>> M_ApplicantRegister_Update(ApplicantRegister_Update_Model objRegister_Update_Model);
        Task<List<ApplicantRegister_Model>> M_ApplicantRegister_Select(int M_FinancialYearID, int M_MonthID, int M_ApplicantRegisterID, string RootPath, int M_UserID, string Flag);

        

    }
}
