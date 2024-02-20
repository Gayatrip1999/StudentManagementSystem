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

        public async Task<List<DDLAriaType>> DDL_M_AreaType(int M_UserID, string Flag)
        {
            var sp = "DDL_M_AreaType";
            using (var connection = context.CreateConnection)
            {
                var result = await connection.QueryAsync<DDLAriaType>(sp,
                    new
                    {
                        M_UserID = M_UserID,
                        Flag = Flag,

                    }, commandType: CommandType.StoredProcedure);


                return result.ToList();
            }
        }
        public async Task<List<DDLAria>> DDL_M_Area(int M_AreaTypeID, int M_UserID, string Flag)
        {
            var sp = "DDL_M_Area";
            using (var connection = context.CreateConnection)
            {
                var result = await connection.QueryAsync<DDLAria>(sp,
                    new
                    {
                        M_AreaTypeID = M_AreaTypeID,
                        M_UserID = M_UserID,
                        Flag = Flag,

                    }, commandType: CommandType.StoredProcedure);


                return result.ToList();
            }
        }
        public async Task<List<DDL_M_Role>> DDL_M_Role(int M_UserID, string Flag)
        {
            var sp = "DDL_M_Role";
            using (var connection = context.CreateConnection)
            {
                var result = await connection.QueryAsync<DDL_M_Role>(sp,
                    new
                    {
                        M_UserID = M_UserID,
                        Flag = Flag
                    }, commandType: CommandType.StoredProcedure);

                return result.ToList();
            }
        }
        public async Task<List<DDL_M_Designation>> DDL_M_Designation(int M_RoleID, int M_UserID, string Flag)
        {
            var sp = "DDL_M_Designation";
            using (var connection = context.CreateConnection)
            {
                var result = await connection.QueryAsync<DDL_M_Designation>(sp,
                    new
                    {
                        M_RoleID= M_RoleID,
                        M_UserID = M_UserID,
                        Flag = Flag
                    }, commandType: CommandType.StoredProcedure);

                return result.ToList();
            }
        }
       
    }
}
