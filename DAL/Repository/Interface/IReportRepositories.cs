using BOL.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repository.Interface
{
    public interface IReportRepositories
    {
        Task<List<Report_Model>> RM_M_ApplicantRegister_Select(int M_ApplicantRegisterID);
    }
}
