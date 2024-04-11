using BOL.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repository.Interface
{
    public interface IDashboardRepository
    {
        Task<List<ResponsesCode_Validation>> DB_T_GrievanceTransfer_Action(DB_T_GrievanceTransfer_Action_Model obj_dB_T_GrievanceTransfer_Action);
        Task<List<DB_T_GrievanceRegistration_Select_Model>> DB_T_GrievanceRegistration_Select(int M_FinancialYearID, int M_MonthID, DateTime? GrievanceDate, int M_IndicatorGrievanceAreaID, int M_DistrictID, int M_TalukaID, int M_IndicatorGrievanceTypeID, int M_StatusID, string PhotoPath, string ShowBy, string Flag, string Language, int M_UserID, int FromTop, int ToTop);
        Task<List<DB_UserWiseGrievanceStatus_Select_Model>> DB_UserWiseGrievanceStatus_Select(DateTime? GrievanceDate, int M_IndicatorGrievanceTypeID, int M_StatusID, string PhotoPath, string Flag, string Language, int M_UserID, int FromTop, int ToTop);
        Task<List<ResponsesCode_Validation>> DB_T_GrievanceRegistrationWiseSiteVisit_Action(DB_T_GrievanceRegistrationWiseSiteVisit_Action_Model obj_dB_T_GrievanceRegistrationWiseSiteVisit_Action);
        Task<List<ResponsesCode_Validation>> DB_T_GrievanceRegistrationWiseReport_Action(DB_T_GrievanceRegistrationWiseReport_Action_Model obj_dB_T_GrievanceRegistrationWiseReport_Action);
        Task<List<ResponsesCode_Validation>> DB_UserWiseGrievanceStatusFeedback_Action(DB_UserWiseGrievanceStatusFeedback_Action_Model obj_dB_UserWiseGrievanceStatusFeedback_Action);
        Task<List<ResponsesCode_Validation>> DB_T_GrievanceRegistrationEscalated_Action(DB_T_GrievanceRegistrationEscalated_Action_Model obj_dB_T_GrievanceRegistrationEscalated_Action);
        Task<List<DB_UserWiseGrievanceTrack_Select_Model>> DB_UserWiseGrievanceTrack_Select( int T_GrievanceRegistrationID, int M_UserID);
        Task<List<DB_GrievanceTypeWiseMainCount_Select_Model>> DB_GrievanceTypeWiseMainCount_Select(int M_FinancialYearID, int M_MonthID, string Flag, int M_UserID);

        #region StateNodal
        Task<List<DB_WEB_StateNodalMainCount_Select_Model>> DB_WEB_StateNodalMainCount_Select(int M_FinancialYearID, int M_MonthID, int M_UserID, string Flag);
        Task<List<ResponsesCode_Validation>> DB_T_GrievanceRegistrationWiseActionRemarkStateNodal_Action(DB_T_GrievanceRegistrationWiseActionRemarkStateNodal_Action_Model obj_dB_T_GrievanceRegistrationWiseActionRemarkStateNodal_Action);
        Task<List<DB_T_GrievanceRegistrationStateNodal_Select_Model>> DB_T_GrievanceRegistrationStateNodal_Select(int M_FinancialYearID, int M_MonthID, DateTime? GrievanceDate, int M_IndicatorGrievanceAreaID, int M_DistrictID, int M_TalukaID, int M_IndicatorGrievanceTypeID, int M_StatusID, string PhotoPath, string ShowBy, string Flag, string Language, int M_UserID, int FromTop, int ToTop);
        #endregion

        #region DB_WEB_MainCount
        Task<List<DB_WEB_MainCount_Select_Model>> DB_WEB_MainCount_Select(int M_FinancialYearID, int M_MonthID, int M_UserID, string Flag);
        #endregion

        #region T_GrievanceRegistration_Forward
        Task<List<ResponsesCode_Validation>> T_GrievanceRegistration_Forward(T_GrievanceRegistration_Forward_Model obj_t_GrievanceRegistration_Forward);
        #endregion

    }
}
