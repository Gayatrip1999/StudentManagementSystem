using BOL.Model;
using DAL.Context;
using DAL.Repository.Interface;
using Dapper;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repository
{
    public class TransactionRepository : ITransactionRepository
    {
        private readonly DapperContext context;
        public TransactionRepository(DapperContext _context)
        {
            this.context = _context;
        }

        // Applicant Register //
        public async Task<List<ResponsesCode_Validation>> M_ApplicantRegister_Insert(ApplicantRegister_Insert_Model objRegister_Insert_Model)
        {
            var SP = "M_ApplicantRegister_Insert";
            using (var connection = context.CreateConnection)
            {
                var result = await connection.QueryAsync<ResponsesCode_Validation>(SP, objRegister_Insert_Model
                   , commandType: CommandType.StoredProcedure);

                return result.ToList();
            }
        }
        public async Task<List<ResponsesCode_Validation>> M_ApplicantRegister_Update(ApplicantRegister_Update_Model objRegister_Update_Model)
        {
            var sp = "M_ApplicantRegister_Update";
            using (var connection = context.CreateConnection)
            {
                var result = await connection.QueryAsync<ResponsesCode_Validation>(sp, objRegister_Update_Model
                    , commandType: CommandType.StoredProcedure);
                return result.ToList();
            }
        }
        public async Task<List<ApplicantRegister_Model>> M_ApplicantRegister_Select(int M_FinancialYearID, int M_MonthID, int M_ApplicantRegisterID, string RootPath, int M_UserID, string Flag)
        {
            var SP = "M_ApplicantRegister_Select";
            using (var connection = context.CreateConnection)
            {
                var result = await connection.QueryAsync<ApplicantRegister_Model>(SP,
                new
                {
                    M_FinancialYearID = M_FinancialYearID,
                    M_MonthID = M_MonthID,
                    M_ApplicantRegisterID = M_ApplicantRegisterID,
                    RootPath = RootPath,
                    M_UserID = M_UserID,
                    Flag = Flag,

                }, commandType: CommandType.StoredProcedure);
                return result.ToList();
            }
        }

       
    }
}
