using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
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

    public class DB_T_GrievanceTransfer_Action_Model
    {
        public int? T_GrievanceRegistrationID { get; set; }
        public string? Remark { get; set; }
        public string? Flag { get; set; }
        public int? M_UserID { get; set; }
    }

    public class DB_T_GrievanceRegistration_Select_Model
    {
            public int? RowNum { get; set; }
            public int? TotalCount { get; set; }
            public int? T_GrievanceRegistrationID { get; set; }
            public int M_FinancialYearID { get; set; }
            public int? M_MonthID { get; set; }
            public int? M_IndicatorGrievanceAreaID { get; set; }
            public string? M_IndicatorGrievanceArea { get; set; }
            public string? CenterName { get; set; }
            public int? M_DistrictID { get; set; }
            public string? DistrictName { get; set; }
            public int? M_TalukaID { get; set; }
            public string? TalukaName { get; set; }
            public int? M_VillageID { get; set; }
            public string? VillageName { get; set; }
            public string? AreaName { get; set; }
            public string? AreaAddress { get; set; }
            public string? HospitalName { get; set; }
            public string? HospitalAddress { get; set; }
            public string? DoctorName { get; set; }
            public string? DoctorAddress { get; set; }
            public string? ReferredDoctorName { get; set; }
            public string? PatientName { get; set; }
            public string? PatientAddress { get; set; }
            public int? M_IndicatorGrievanceTypeID { get; set; }
            public string? M_IndicatorGrievanceType { get; set; }
            public string? GrievanceDetails { get; set; }
            public int? M_StatusID { get; set; }
            public string? StatusName { get; set; }
            public string? TransactionDate { get; set; }
            public string? AcknowledgeDate { get; set; }
            public string? VisitCompletedDate { get; set; }
            public string? ActionReportDate { get; set; }
            public string? VisitPhoto { get; set; }
            public string? VisitRemark { get; set; }
            public string? ActionReport { get; set; }
            public string? ActionRemark { get; set; }
            public string? Feedback { get; set; }
            public string? FeedbackDate { get; set; }
            public string ActionReportStateNodal { get; set; }
            public string ActionRemarkStateNodal { get; set; }
            public string? ActionReportDateStateNodal { get; set; }
            public string? EscalatedDate { get; set; }
            public string VanNumber { get; set; }
            public int? M_UserID { get; set; }

    }

    public class DB_UserWiseGrievanceStatus_Select_Model
    {
        public int? RowNum { get; set; }
        public int? TotalCount { get; set; }
        public int? T_GrievanceRegistrationID { get; set; }
        public int M_FinancialYearID { get; set; }
        public int? M_MonthID { get; set; }
        public int? M_IndicatorGrievanceAreaID { get; set; }
        public string? M_IndicatorGrievanceArea { get; set; }
        public string? CenterName { get; set; }
        public int? M_DistrictID { get; set; }
        public string? DistrictName { get; set; }
        public int? M_TalukaID { get; set; }
        public string? TalukaName { get; set; }
        public int? M_VillageID { get; set; }
        public string? VillageName { get; set; }
        public string? AreaName { get; set; }
        public string? AreaAddress { get; set; }
        public string? HospitalName { get; set; }
        public string? HospitalAddress { get; set; }
        public string? DoctorName { get; set; }
        public string? DoctorAddress { get; set; }
        public string? ReferredDoctorName { get; set; }
        public string? PatientName { get; set; }
        public string? PatientAddress { get; set; }
        public int? M_IndicatorGrievanceTypeID { get; set; }
        public string? M_IndicatorGrievanceType { get; set; }
        public string? GrievanceDetails { get; set; }
        public int? M_StatusID { get; set; }
        public string? StatusName { get; set; }
        public string? TransactionDate { get; set; }
        public string Feedback { get; set; }
        public string? FeedbackDate { get; set; }
        public int? M_UserID { get; set; }

    }

    public class DB_T_GrievanceRegistrationWiseSiteVisit_Action_Model
    {
        [Required(ErrorMessage = "The T_GrievanceRegistrationID field is required")]
        public int? T_GrievanceRegistrationID { get; set; }
        public string? VisitPhoto { get; set; }
        public string? VisitRemark { get; set; }
        public int? M_UserID { get; set; }
    }

    public class DB_T_GrievanceRegistrationWiseReport_Action_Model
    {
        [Required(ErrorMessage = "The T_GrievanceRegistrationID field is required")]
        public int? T_GrievanceRegistrationID { get; set; }
        [Required(ErrorMessage = "The ActionReport field is required")]
        public string? ActionReport { get; set; }
        public string? ActionRemark { get; set; }
        public int? M_UserID { get; set; }
    }

    public class DB_UserWiseGrievanceStatusFeedback_Action_Model
    {
        [Required(ErrorMessage = "The T_GrievanceRegistrationID field is required")]
        public int? T_GrievanceRegistrationID { get; set; }
        [Required(ErrorMessage = "The Feedback field is required")]
        public string? Feedback { get; set; }
        [Required(ErrorMessage = "The M_UserID field is required")]
        public int? M_UserID { get; set; }
    }

    public class DB_T_GrievanceRegistrationEscalated_Action_Model
    {
        [Required(ErrorMessage = "The T_GrievanceRegistrationID field is required")]
        public int? T_GrievanceRegistrationID { get; set; }
        [Required(ErrorMessage = "The EscalatedRemark field is required")]
        public string? EscalatedRemark { get; set; }
        [Required(ErrorMessage = "The Flag field is required")]
        public string? Flag { get; set; }
        [Required(ErrorMessage = "The M_UserID field is required")]
        public int? M_UserID { get; set; }
    }

    #region StateNodal
    //---StateNodal DashBoardCount---//
    public class DB_WEB_StateNodalMainCount_Select_Model 
    {
        public string? ParamName { get; set; }
        public int? TotalCount { get; set; }
        public string? LableName { get; set; }
    }

    public class DB_T_GrievanceRegistrationWiseActionRemarkStateNodal_Action_Model
    {
        [Required(ErrorMessage = "The T_GrievanceRegistrationID field is required")]
        public int? T_GrievanceRegistrationID { get; set; }
        [Required(ErrorMessage = "The ActionReportStateNodal field is required")]
        public string? ActionReportStateNodal { get; set; }
        public string? ActionRemark { get; set; }
        public int? M_UserID { get; set; }
    }

    public class DB_T_GrievanceRegistrationStateNodal_Select_Model
    {
        public int RowNum { get; set; }
        public int TotalCount { get; set; }
        public int T_GrievanceRegistrationID { get; set; }
        public int M_FinancialYearID { get; set; }
        public int M_MonthID { get; set; }
        public int M_IndicatorGrievanceAreaID { get; set; }
        public string M_IndicatorGrievanceArea { get; set; }
        public string CenterName { get; set; }
        public int M_DistrictID { get; set; }
        public string DistrictName { get; set; }
        public int M_TalukaID { get; set; }
        public string TalukaName { get; set; }
        public int M_VillageID { get; set; }
        public string VillageName { get; set; }
        public string AreaName { get; set; }
        public string AreaAdress { get; set; }
        public string HospitalName { get; set; }
        public string HospitalAddress { get; set; }
        public string DoctorName { get; set; }
        public string DoctorAddress { get; set; }
        public string ReferredDoctorName { get; set; }
        public string PatientName { get; set; }
        public string PatientAddress { get; set; }
        public int M_IndicatorGrievanceTypeID { get; set; }
        public string M_IndicatorGrievanceType { get; set; }
        public string GrievanceDetails { get; set; }
        public int M_StatusID { get; set; }
        public string StatusName { get; set; }
        public string TransactionDate { get; set; }
        public string ActionReportDate { get; set; }
        public string AcknowledgeDate { get; set; }
        public string VisitPhoto { get; set; }
        public string ActionReport { get; set; }
        public string ActionRemark { get; set; }
        public int M_StatusStateNodalID { get; set; }
        public string ActionReportStateNodal { get; set; }
        public string ActionRemarkStateNodal { get; set; }
        public string Feedback { get; set; }
        public string EscalatedRemark { get; set; }
        public string EscalatedDate { get; set; }
        public string ACK_Date { get; set; }
        public string VanNumber { get; set; }
        public string ActionReportDateStateNodal { get; set; }
        public int OfficerID { get; set; }
        public string OfficerName { get; set; }
        public string OfficerArea { get; set; }
    }
    #endregion

    //--------------------------DashBoardCount-------------------------//
    public class DB_WEB_MainCount_Select_Model
    {
        public string? ParamName { get; set; }
        public int? TotalCount { get; set;}
    }

    //--------------------------Grievance Status (Track)-------------------------//
    public class DB_UserWiseGrievanceTrack_Select_Model
    {
        public string? LableName { get; set; }
        public DateTime? Date { get;}
        public string? DesignationName { get; set;}
    }

    public class DB_GrievanceTypeWiseMainCount_Select_Model
    {
        public int? M_IndicatorGrievanceTypeID { get; set; }
        public string IndicatorName { get; set; }
        public int TotalCount { get; set; }
    }

    //--------------------------T_GrievanceRegistration_Forward-------------------------//
    public class T_GrievanceRegistration_Forward_Model
    {
        [Required(ErrorMessage = "The T_GrievanceRegistrationID field is required")]
        public int? T_GrievanceRegistrationID { get; set; }
        [Required(ErrorMessage = "The M_DistrictID field is required")]
        public int? M_DistrictID { get; set; }
        [Required(ErrorMessage = "The To_M_UserID field is required")]
        public int? To_M_UserID { get; set; }
        [Required(ErrorMessage = "The From_M_UserID field is required")]
        public int? From_M_UserID { get; set; }
        public string Remark { get; set; }
        [Required(ErrorMessage = "The M_UserID field is required")]
        public int? M_UserID { get; set; }
    }

}
