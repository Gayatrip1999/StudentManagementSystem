using BOL.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repository.Interface
{
    public interface IMasterRepository
    {

        #region M_Student
        Task<List<ResponsesCode_Validation>> M_Student_Insert(M_Student_Insert_Model m_Student_Insert_Model);

        Task<List<ResponsesCode_Validation>> M_Student_Update(M_Student_Update_Model m_Student_Update_Model);

        Task<List<ResponsesCode_Validation>> M_Student_Delete(M_Student_Delete_Model m_Student_Delete_Model);

        Task<List<M_Student_Select_Model>> M_Student_Select(int M_StudentID, string? Student_Name, int M_UserID, int FromTop, int ToTop);
        #endregion

    }
}
