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
        
        Task<List<ResponsesCode_Validation>> T_GrievanceRegistration_Insert(T_GrievanceRegistration_Insert_Model grievanceRegistration_Insert_Model);

        //Task<List<ApplicantRegister_Model>> M_ApplicantRegister_Select(int M_FinancialYearID, int M_MonthID, int M_ApplicantRegisterID, string RootPath, int M_UserID, string Flag);

        

    }
}
