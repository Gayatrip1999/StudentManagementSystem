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

        public async Task<List<CommanAllDDL>> DDL_M_District_Select(int M_IndicatorGrievanceAreaID, string Language, int M_UserID)
        {
            var sp = "DDL_M_District_Select";
            using (var connection = context.CreateConnection)
            {
                var result = await connection.QueryAsync<CommanAllDDL>(sp,
                    new
                    {
                        M_IndicatorGrievanceAreaID = M_IndicatorGrievanceAreaID,
                        Language = Language,
                        M_UserID= M_UserID,

                    }, commandType: CommandType.StoredProcedure);


                return result.ToList();
            }
        }

        public async Task<List<CommanAllDDL>> DDL_M_Employee_Select(int M_DesignationID, int M_UserID)
        {
            var sp = "DDL_M_Employee_Select";
            using (var connection = context.CreateConnection)
            {
                var result = await connection.QueryAsync<CommanAllDDL>(sp,
                    new
                    {
                        M_DesignationID = M_DesignationID,
                        M_UserID = M_UserID,
                    }, commandType: CommandType.StoredProcedure);

                return result.ToList();
            }
        }

        public async Task<List<CommanAllDDL>> DDL_M_FinancialYear_Select(int M_UserID)
        {
            var sp = "DDL_M_FinancialYear_Select";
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

        public async Task<List<CommanAllDDL>> DDL_M_Indicator_Select(int GroupID, string Language, int M_UserID)
        {
            var sp = "DDL_M_Indicator_Select";
            using (var connection = context.CreateConnection)
            {
                var result = await connection.QueryAsync<CommanAllDDL>(sp,
                    new
                    {
                        GroupID = GroupID,
                        Language = Language,
                        M_UserID = M_UserID,

                    }, commandType: CommandType.StoredProcedure);


                return result.ToList();
            }
        }

        public async Task<List<CommanAllDDL>> DDL_M_Month_Select(int M_UserID)
        {
            var sp = "DDL_M_Month_Select";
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

        public async Task<List<CommanAllDDL>> DDL_M_Taluka_Select(int M_StateID, int M_DistrictID, string Language, int M_UserID)
        {
            var sp = "DDL_M_Taluka_Select";
            using (var connection = context.CreateConnection)
            {
                var result = await connection.QueryAsync<CommanAllDDL>(sp,
                    new
                    {
                        M_StateID = M_StateID,
                        M_DistrictID = M_DistrictID,
                        Language = Language,
                        M_UserID = M_UserID,

                    }, commandType: CommandType.StoredProcedure);


                return result.ToList();
            }
        }

        public async Task<List<CommanAllDDL>> DDL_M_Village_Select(int M_StateID, int M_DistrictID, int M_TalukaID, string Language, int M_UserID)
        {
            var sp = "DDL_M_Village_Select";
            using (var connection = context.CreateConnection)
            {
                var result = await connection.QueryAsync<CommanAllDDL>(sp,
                    new
                    {
                        M_StateID = M_StateID,
                        M_DistrictID = M_DistrictID,
                        M_TalukaID = M_TalukaID,
                        Language = Language,
                        M_UserID = M_UserID,

                    }, commandType: CommandType.StoredProcedure);


                return result.ToList();
            }
        }

        public async Task<List<M_User_ForwardDDL>> DDL_M_User_Forward_Select(int M_UserID)
        {
            var sp = "DDL_M_User_Forward_Select";
            using (var connection = context.CreateConnection)
            {
                var result = await connection.QueryAsync<M_User_ForwardDDL>(sp,
                    new
                    {
                        M_UserID = M_UserID,

                    }, commandType: CommandType.StoredProcedure);


                return result.ToList();
            }
        }
    }
}
