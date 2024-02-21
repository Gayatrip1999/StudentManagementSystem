using BOL.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repository.Interface
{
    public interface ICommanDDLRepository
    {
        Task<List<CommanAllDDL>> DDL_M_District_Select(int M_StateID, string Language,int M_UserID);
     
       
    }
}
