using BOL.Model;
using DAL.Context;
using DAL.Repository.Interface;
using Dapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace DAL.Repository
{
    public class ReportRepositories : IReportRepositories
    {
        private readonly DapperContext _dapperContext;
        public ReportRepositories(DapperContext dapperContext)
        {
            _dapperContext = dapperContext;
        }

        public async Task<List<Report_Model>> RM_M_ApplicantRegister_Select(int M_ApplicantRegisterID)
        {
            var sp = "RM_M_ApplicantRegister_Select";
            using(var connection = _dapperContext.CreateConnection)
            {
                var result = await connection.QueryAsync<Report_Model>(sp,
                    new
                    {
                        M_ApplicantRegisterID = M_ApplicantRegisterID
                    },commandType:CommandType.StoredProcedure);

                return result.ToList();
            }
        }
    }
}
