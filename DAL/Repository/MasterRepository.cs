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

        #region M_Student

        public async Task<List<ResponsesCode_Validation>> M_Student_Insert(M_Student_Insert_Model m_Student_Insert_Model)
        {
            var sp = "M_Student_Insert";
            using (var connection = context.CreateConnection)
            {
                var result = await connection.QueryAsync<ResponsesCode_Validation>(sp, m_Student_Insert_Model
                   , commandType: CommandType.StoredProcedure);

                return result.ToList();
            }
        }

        public async Task<List<ResponsesCode_Validation>> M_Student_Update(M_Student_Update_Model m_Student_Update_Model)
        {
            var sp = "M_Student_Update";
            using (var connection = context.CreateConnection)
            {
                var result = await connection.QueryAsync<ResponsesCode_Validation>(sp, m_Student_Update_Model
                   , commandType: CommandType.StoredProcedure);

                return result.ToList();
            }
        }

        public async Task<List<ResponsesCode_Validation>> M_Student_Delete(M_Student_Delete_Model m_Student_Delete_Model)
        {
            var sp = "M_Student_Delete";
            using (var connection = context.CreateConnection)
            {
                var result = await connection.QueryAsync<ResponsesCode_Validation>(sp, m_Student_Delete_Model
                   , commandType: CommandType.StoredProcedure);

                return result.ToList();
            }
        }

        public async Task<List<M_Student_Select_Model>> M_Student_Select(int M_StudentID, string? Student_Name, int M_UserID, int FromTop, int ToTop)
        {
            var SP = "M_Student_Select";
            using (var connection = context.CreateConnection)
            {
                var result = await connection.QueryAsync<M_Student_Select_Model>(SP,
                    new
                    {
                        M_StudentID = M_StudentID,
                        Student_Name = Student_Name,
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
