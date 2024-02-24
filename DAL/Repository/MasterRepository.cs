using BOL.Model;
using DAL.Context;
using DAL.Repository.Interface;
using Dapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repository
{
    public class MasterRepository : IMasterRepository
    {
        private readonly DapperContext context;
        public MasterRepository(DapperContext _context)
        {
            this.context = _context;
        }


        #region M_CitizenRegistration


        //public async Task<List<M_Area_Result_Model>> M_Area_Select(int M_AreaID, int M_AreaTypeID, string? AreaName, int M_UserID, int FromTop, int ToTop, string Flag)
        //{
        //    var sp = "M_Area_Wise_District_Select";
        //    using (var connections = context.CreateConnection)
        //    {
        //        var result = await connections.QueryAsync<M_Area_Result_Model>(sp,
        //            new
        //            {
        //                M_AreaID = M_AreaID,
        //                M_AreaTypeID = M_AreaTypeID,
        //                AreaName = AreaName,
        //                M_UserID = M_UserID,
        //                FromTop = FromTop,
        //                ToTop = ToTop,
        //                Flag = Flag
        //            }
        //            , commandType: CommandType.StoredProcedure);
        //        return result.ToList();
        //    }

        //}

        public async Task<List<ResponsesCode_Validation>> M_CitizenRegistration_Insert(M_CitizenRegistration_Insert_Model citizenRegistration_Insert_Model)
        {
            var sp = "M_CitizenRegistration_Insert";
            using (var connection = context.CreateConnection)
            {
                var result = await connection.QueryAsync<ResponsesCode_Validation>(sp, citizenRegistration_Insert_Model
                   , commandType: CommandType.StoredProcedure);

                return result.ToList();
            }
        }
        #endregion

        #region M_Designation
        public async Task<List<ResponsesCode_Validation>> M_Designation_Insert(M_Designation_Insert_Model designation_Insert_Model)
        {
            var sp = "M_Designation_Insert";
            using (var connection = context.CreateConnection)
            {
                var result = await connection.QueryAsync<ResponsesCode_Validation>(sp, designation_Insert_Model
                   , commandType: CommandType.StoredProcedure);

                return result.ToList();
            }
        }

        public async Task<List<ResponsesCode_Validation>> M_Designation_Update(M_Designation_Update_Model designation_Update_Model)
        {
            var sp = "M_Designation_Update";
            using (var connection = context.CreateConnection)
            {
                var result = await connection.QueryAsync<ResponsesCode_Validation>(sp, designation_Update_Model
                   , commandType: CommandType.StoredProcedure);

                return result.ToList();
            }
        }

        public async Task<List<ResponsesCode_Validation>> M_Designation_Delete(M_Designation_Delete_Model designation_Delete_Model)
        {
            var sp = "M_Designation_Delete";
            using (var connection = context.CreateConnection)
            {
                var result = await connection.QueryAsync<ResponsesCode_Validation>(sp, designation_Delete_Model
                   , commandType: CommandType.StoredProcedure);

                return result.ToList();
            }
        }

        public async Task<List<M_Designation_Select_Model>> M_Designation_Select(string? DesignationName, int M_UserID, int FromTop, int ToTop)
        {
            var SP = "M_Designation_Select";
            using (var connection = context.CreateConnection)
            {
                var result = await connection.QueryAsync<M_Designation_Select_Model>(SP,
                    new
                    {
                        DesignationName = DesignationName,
                        M_UserID = M_UserID,
                        FromTop = FromTop,
                        ToTop = ToTop

                    }, commandType: CommandType.StoredProcedure);


                return result.ToList();
            }
        }
        #endregion

        #region M_Employee
        public async Task<List<ResponsesCode_Validation>> M_Employee_Insert(M_Employee_Insert_Model employee_Insert_Model)
        {
            var sp = "M_Employee_Insert";
            using (var connection = context.CreateConnection)
            {
                var result = await connection.QueryAsync<ResponsesCode_Validation>(sp, employee_Insert_Model
                   , commandType: CommandType.StoredProcedure);

                return result.ToList();
            }
        }

        public async Task<List<ResponsesCode_Validation>> M_Employee_Update(M_Employee_Update_Model employee_Update_Model)
        {
            var sp = "M_Employee_Update";
            using (var connection = context.CreateConnection)
            {
                var result = await connection.QueryAsync<ResponsesCode_Validation>(sp, employee_Update_Model
                   , commandType: CommandType.StoredProcedure);

                return result.ToList();
            }
        }

        public async Task<List<ResponsesCode_Validation>> M_Employee_Delete(M_Employee_Delete_Model employee_Delete_Model)
        {
            var sp = "M_Employee_Delete";
            using (var connection = context.CreateConnection)
            {
                var result = await connection.QueryAsync<ResponsesCode_Validation>(sp, employee_Delete_Model
                   , commandType: CommandType.StoredProcedure);

                return result.ToList();
            }
        }

        public async Task<List<M_Employee_Select_Model>> M_Employee_Select(int? M_DesignationID, string? EmployeeName, int M_UserID, int FromTop, int ToTop)
        {
            var SP = "M_Employee_Select";
            using (var connection = context.CreateConnection)
            {
                var result = await connection.QueryAsync<M_Employee_Select_Model>(SP,
                    new
                    {
                        M_DesignationID = M_DesignationID,
                        EmployeeName = EmployeeName,
                        M_UserID = M_UserID,
                        FromTop = FromTop,
                        ToTop = ToTop

                    }, commandType: CommandType.StoredProcedure);


                return result.ToList();
            }
        }
        #endregion

        #region M_User
        public async Task<List<ResponsesCode_Validation>> M_User_Insert(M_User_Insert_Model user_Insert_Model)
        {
            var sp = "M_User_Insert";
            using (var connection = context.CreateConnection)
            {
                var result = await connection.QueryAsync<ResponsesCode_Validation>(sp, user_Insert_Model
                   , commandType: CommandType.StoredProcedure);

                return result.ToList();
            }
        }

        public async Task<List<ResponsesCode_Validation>> M_User_Update(M_User_Update_Model user_Update_Model)
        {
            var sp = "M_User_Update";
            using (var connection = context.CreateConnection)
            {
                var result = await connection.QueryAsync<ResponsesCode_Validation>(sp, user_Update_Model
                   , commandType: CommandType.StoredProcedure);

                return result.ToList();
            }
        }

        public async Task<List<ResponsesCode_Validation>> M_User_Delete(M_User_Delete_Model user_Delete_Model)
        {
            var sp = "M_User_Delete";
            using (var connection = context.CreateConnection)
            {
                var result = await connection.QueryAsync<ResponsesCode_Validation>(sp, user_Delete_Model
                   , commandType: CommandType.StoredProcedure);

                return result.ToList();
            }
        }

        public async Task<List<M_User_Select_Model>> M_User_Select(int? M_RoleID, int? M_IndicatorGrievanceAreaID, int? M_DistrictID, int M_UserID, int FromTop, int ToTop)
        {
            var SP = "M_User_Select";
            using (var connection = context.CreateConnection)
            {
                var result = await connection.QueryAsync<M_User_Select_Model>(SP,
                    new
                    {
                        M_RoleID = M_RoleID,
                        M_IndicatorGrievanceAreaID = M_IndicatorGrievanceAreaID,
                        M_DistrictID = M_DistrictID,
                        M_UserID = M_UserID,
                        FromTop = FromTop,
                        ToTop = ToTop

                    }, commandType: CommandType.StoredProcedure);


                return result.ToList();
            }
        }


        #endregion

    }
}
