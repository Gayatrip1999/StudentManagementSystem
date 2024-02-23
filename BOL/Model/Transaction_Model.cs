using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BOL.Model
{
    public class Transaction_Model
    {
        /*
            <summary>
            Comman Model for DocumentVerification & VisitScheduled
            </summary>
         */

        public int RowNum { get; set; }
        public int TotalCount { get; set; }
        public int M_ApplicantRegisterID { get; set; }
        public int M_Applicant_Visit_DocumentID { get; set; }
        public DateTime ReceivedDate { get; set; }
        public string? ApplicantCode { get; set; }
        public string? ApplicantName { get; set; }
        public string? Mobile { get; set; }
        public string? Email { get; set; }
        public string? NursingHomeName { get; set; }
        public string? NursingHomeAddress { get; set; }
        public DateTime? VisitScheduled_Date { get; set; }
        public string? VisitScheduled_Time { get; set; }
        public DateTime? DocVerificationDate { get; set; }
        public DateTime? SiteVerificationDate { get; set; }
        public string? SiteVerification_Path { get; set; }
        public string? SiteVerification_Latitude { get; set; }
        public string? SiteVerification_Longitude { get; set; }
        public string? ApplicantForm_Path { get; set; }
        public int M_StatusID { get; set; }
        public string? M_Status { get; set; }
        public int Applicant_M_StatusID { get; set; }
        public string? TalukaName { get; set; }
        public int M_UserID { get; set; }
    }
  

    public class T_GrievanceRegistration_Insert_Model
    {
            [Required(ErrorMessage = "The M_IndicatorGrievanceAreaID field is required")]
            public int M_IndicatorGrievanceAreaID { get; set; }
            [Required(ErrorMessage = "The CenterName field is required")]
            public string CenterName { get; set; }
            [Required(ErrorMessage = "The M_DistrictID field is required")]
            public int M_DistrictID { get; set; }
            public int? M_TalukaID { get; set; }
            public int? M_VillageID { get; set; }
            [Required(ErrorMessage = "The AreaName field is required")]
            public string AreaName { get; set; }
            [Required(ErrorMessage = "The AreaAdress field is required")]
            public string AreaAdress { get; set; }
            [Required(ErrorMessage = "The HospitalName field is required")]
            public string HospitalName { get; set; }
            [Required(ErrorMessage = "The HospitalAddress field is required")]
            public string HospitalAddress { get; set; }
            [Required(ErrorMessage = "The DoctorName field is required")]
            public string DoctorName { get; set; }
            [Required(ErrorMessage = "The DoctorAddress field is required")]
            public string DoctorAddress { get; set; }
            [Required(ErrorMessage = "The ReferredDoctorName field is required")]
            public string ReferredDoctorName { get; set; }
            [Required(ErrorMessage = "The PatientName field is required")]
            public string PatientName { get; set; }
            [Required(ErrorMessage = "The PatientAddress field is required")]
            public string PatientAddress { get; set; }
            [Required(ErrorMessage = "The M_IndicatorGrievanceTypeID field is required")]
            public int M_IndicatorGrievanceTypeID { get; set; }
            [Required(ErrorMessage = "The GrievanceDetails field is required")]
            public string GrievanceDetails { get; set; }
            [Required(ErrorMessage = "The M_UserID field is required")]
            public int M_UserID { get; set; }
            

    }


}
