using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BOL.Model
{
    public class Dashboard_Model
    {
        public string? ParamName { get; set; }
        public int TotalCount { get; set; }
    }
    public class Track_View_Grid_Model
    {
        public int RowNum { get; set; }
        public int M_ApplicantRegisterID { get; set; }
        public int M_FinancialYearID { get; set; }
        public int M_MonthID { get; set; }
        public DateTime AppliedDate { get; set; }
        public int ApplicationType_M_IndicatorID { get; set; }
        public string? ApplicationType_M_Indicator { get; set; }
        public string? ApplicantCode { get; set; }
        public string? ApplicantName { get; set; }
        public int M_AreaTypeID { get; set; }
        public string? AreaTypeName { get; set; }
        public int M_Area_Wise_DistrictID { get; set; }
        public string? AreaName { get; set; }
        public int To_M_StatusID { get; set; }
        public string? M_StatusName { get; set; }
        public int Payment_M_StatusID { get; set; }
        public string? Payment_M_StatusName { get; set; }
        public decimal? PaymentAmount { get; set; }
        public int M_UserID { get; set; }
    }

}
