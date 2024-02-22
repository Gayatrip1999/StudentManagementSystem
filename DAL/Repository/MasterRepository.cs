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


    }
}
