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
        #region User
        public async Task<List<ResponsesCode_Validation>> M_User_Insert(User_Insert_Model userInsert)
        {
            var SP = "M_User_Insert";
            using (var connection = context.CreateConnection)
            {
                var result = await connection.QueryAsync<ResponsesCode_Validation>(SP, userInsert
                   , commandType: CommandType.StoredProcedure);

                return result.ToList();
            }
        }
        public async Task<List<ResponsesCode_Validation>> M_User_Update(User_Update_Model userUpdate)
        {
            var SP = "M_User_Update";
            using (var connection = context.CreateConnection)
            {
                var result = await connection.QueryAsync<ResponsesCode_Validation>(SP, userUpdate
                   , commandType: CommandType.StoredProcedure);

                return result.ToList();
            }
        }
        public async Task<List<ResponsesCode_Validation>> M_User_Delete(User_Delete_Model userDelete)
        {
            var SP = "M_User_Delete";
            using (var connection = context.CreateConnection)
            {
                var result = await connection.QueryAsync<ResponsesCode_Validation>(SP, userDelete
                   , commandType: CommandType.StoredProcedure);

                return result.ToList();
            }
        }
        public async Task<List<User_Result_Model>> M_User_Select(int M_AreaID, int M_RoleID, string? UserName, int M_UserID, int FromTop, int ToTop, string Flag)
        {
            var SP = "M_User_Select";
            using (var connection = context.CreateConnection)
            {
                var result = await connection.QueryAsync<User_Result_Model>(SP,
                    new
                    {
                        M_AreaID = M_AreaID,
                        M_RoleID = M_RoleID,
                        UserName = UserName,
                        M_UserID = M_UserID,
                        FromTop = FromTop,
                        ToTop = ToTop,
                        Flag = Flag,

                    }, commandType: CommandType.StoredProcedure);


                return result.ToList();
            }
        }
        #endregion
      
        #region Area
        public async Task<List<ResponsesCode_Validation>> M_Area_Insert(M_Area_Insert_Model area_Insert_Model)
        {
            var sp = "M_Area_Wise_District_Insert";
            using (var connection = context.CreateConnection)
            {
                var result = await connection.QueryAsync<ResponsesCode_Validation>(sp, area_Insert_Model
                   , commandType: CommandType.StoredProcedure);

                return result.ToList();
            }
        }
        public async Task<List<ResponsesCode_Validation>> M_Area_Update(M_Area_Update_Model area_Update_Model)
        {
            var sp = "M_Area_Wise_District_Update";
            using(var connection = context.CreateConnection)
            {
                var result = await connection.QueryAsync<ResponsesCode_Validation>(sp, area_Update_Model
                    , commandType: CommandType.StoredProcedure);
                return result.ToList();
            }
        }
        public async Task<List<ResponsesCode_Validation>> M_Area_Delete(M_Area_Delete_Model area_Delete_Model)
        {
            var sp = "M_Area_Wise_District_Delete";
            using(var connections = context.CreateConnection)
            {
                var result = await connections.QueryAsync<ResponsesCode_Validation>(sp,area_Delete_Model,
                    commandType:CommandType.StoredProcedure);
                return result.ToList();
            }

        }
        public async Task<List<M_Area_Result_Model>> M_Area_Select(int M_AreaID, int M_AreaTypeID, string? AreaName, int M_UserID, int FromTop, int ToTop, string Flag)
        {
            var sp = "M_Area_Wise_District_Select";
            using (var connections = context.CreateConnection)
            {
                var result = await connections.QueryAsync<M_Area_Result_Model>(sp,
                    new
                    {
                        M_AreaID = M_AreaID,
                        M_AreaTypeID = M_AreaTypeID,
                        AreaName = AreaName,
                        M_UserID = M_UserID,
                        FromTop = FromTop,
                        ToTop = ToTop,
                        Flag = Flag
                    }
                    , commandType: CommandType.StoredProcedure);
                return result.ToList();
            }
               
        }
        #endregion

       
    }
}
