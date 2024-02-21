using BOL.Model;
using DAL.Context;
using DAL.Repository.Interface;
using Dapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repository
{
    public class CommanDDLRepository : ICommanDDLRepository
    {
        private readonly DapperContext context;
        public CommanDDLRepository(DapperContext context)
        {
            this.context = context;
        }

        public async Task<List<CommanAllDDL>> DDL_M_Designation_Select(int M_UserID)
        {
            var sp = "DDL_M_Designation_Select";
            using (var connection = context.CreateConnection)
            {
                var result = await connection.QueryAsync<CommanAllDDL>(sp,
                    new
                    {
                        M_UserID = M_UserID,

                    }, commandType: CommandType.StoredProcedure);


                return result.ToList();
            }
        }

        public async Task<List<CommanAllDDL>> DDL_M_District_Select(int M_StateID, string Language, int M_UserID)
        {
            var sp = "DDL_M_District_Select";
            using (var connection = context.CreateConnection)
            {
                var result = await connection.QueryAsync<CommanAllDDL>(sp,
                    new
                    {
                        M_StateID = M_StateID,
                        Language = Language,
                        M_UserID= M_UserID,

                    }, commandType: CommandType.StoredProcedure);


                return result.ToList();
            }
        }

        public async Task<List<CommanAllDDL>> DDL_M_Employee_Select(int M_DesignationID, string Language, int M_UserID)
        {
            var sp = "DDL_M_Employee_Select";
            using (var connection = context.CreateConnection)
            {
                var result = await connection.QueryAsync<CommanAllDDL>(sp,
                    new
                    {
                        M_DesignationID = M_DesignationID,
                        Language = Language,
                        M_UserID = M_UserID,
                    }, commandType: CommandType.StoredProcedure);

                return result.ToList();
            }
        }

        public async Task<List<CommanAllDDL>> DDL_M_Role_Select(int M_UserID)
        {
            var sp = "DDL_M_Role_Select";
            using (var connection = context.CreateConnection)
            {
                var result = await connection.QueryAsync<CommanAllDDL>(sp,
                    new
                    {
                        M_UserID = M_UserID,

                    }, commandType: CommandType.StoredProcedure);


                return result.ToList();
            }
        }

        public async Task<List<CommanAllDDL>> DDL_M_Status_Select(string Language, int M_UserID)
        {
            var sp = "DDL_M_Status_Select";
            using (var connection = context.CreateConnection)
            {
                var result = await connection.QueryAsync<CommanAllDDL>(sp,
                    new
                    {
                        Language = Language,
                        M_UserID = M_UserID,

                    }, commandType: CommandType.StoredProcedure);


                return result.ToList();
            }
        }
    }
}
