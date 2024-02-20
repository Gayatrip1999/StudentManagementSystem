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
    public class ApplicantVisitScheduledUpdate_Model
    {
        [Required(ErrorMessage = "The M_Applicant_Visit_DocumentID field is required")]
        public int M_Applicant_Visit_DocumentID { get; set; }
        [Required(ErrorMessage = "The VisitScheduled_Date field is required")]
        public DateTime? VisitScheduled_Date { get; set; }
        [Required(ErrorMessage = "The VisitScheduled_Time field is required")]
        public DateTime? VisitScheduled_Time { get; set; }
        public int M_UserID { get; set; }
    }
    public class Verification_Model
    {
        [Required(ErrorMessage = "The M_ApplicantRegisterID field is required")]
        public int M_ApplicantRegisterID { get; set; }
        [Required(ErrorMessage = "The M_ApplicantRegister_DocumentID field is required")]
        public int M_ApplicantRegister_DocumentID { get; set; }      
        public string? DocumentPath { get; set; }
        
        [Required(ErrorMessage = "The IsYesNo_M_IndicatorID field is required")]
        public int IsYesNo_M_IndicatorID { get; set; }
        [Required(ErrorMessage = "The Remark field is required")]
        public string? Remark { get; set; }
        [Required(ErrorMessage = "The M_UserID field is required")]
        public int M_UserID { get; set; }
    }
    public class DocumentList_Model
    {
        public int M_ApplicantRegisterID { get; set; }
        public int M_ApplicantRegister_DocumentID { get; set; }
        public int M_DocumentID { get; set; }
        public string? DocumentName { get; set; }
        public string? DocumentPath { get; set; }
        public int IsYesNoID { get; set; }
        public string? IsYesNo { get; set; }
        public int M_UserID { get; set; }
    }
    public class Document_Verifed_Model
    {
        [Required(ErrorMessage = "The M_Applicant_Visit_DocumentID field is required")]
        public int M_Applicant_Visit_DocumentID { get; set; }

        [Required(ErrorMessage = "The M_UserID field is required")]
        public int M_UserID { get; set; }
    }
    public class ApplicationVerified_Model
    {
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
        public DateTime? ApplicantDate { get; set; }
        public DateTime? DocVerificationDate { get; set; }
        public int M_StatusID { get; set; }
        public string? M_Status { get; set; }
        public string? TalukaName { get; set; }
        public int M_UserID { get; set; }
    }
    public class ApplicationVerified_Update_Model
    {
        [Required(ErrorMessage = "The M_Applicant_Visit_DocumentID field is required")]
        public int M_Applicant_Visit_DocumentID { get; set; }
        [Required(ErrorMessage = "The M_StatusID field is required")]
        public int M_StatusID { get; set; }
        [Required(ErrorMessage = "The Remark field is required")]
        public string? Remark { get; set; }
        [Required(ErrorMessage = "The M_UserID field is required")]        
        public int M_UserID { get; set; }
    }
    public class CertificationApproval_Model
    {        
        public int RowNum { get; set; }
        public int TotalCount { get; set; }
        public int M_ApplicantRegisterID { get; set; }
        public int M_Applicant_Certificate_GenerationID { get; set; }
        public DateTime ReceivedDate { get; set; }
        public string? ApplicantCode { get; set; }
        public string? ApplicantName { get; set; }
        public string? Mobile { get; set; }
        public string? Email { get; set; }
        public string? NursingHomeName { get; set; }
        public string? NursingHomeAddress { get; set; }
        public int Action_M_StatusID { get; set; }
        public string? Action_M_Status { get; set; }
        public DateTime? Action_M_StatusDate { get; set; }
        public int M_UserID { get; set; }
    }
    public class CertificationApproval_Update_Model
    {
        [Required(ErrorMessage = "The M_Applicant_Certificate_GenerationID field is required")]
        public int M_Applicant_Certificate_GenerationID { get; set; }
        [Required(ErrorMessage = "The M_StatusID field is required")]
        public int M_StatusID { get; set; }
        [Required(ErrorMessage = "The Remark field is required")]
        public string? Remark { get; set; }
        [Required(ErrorMessage = "The M_UserID field is required")]
        public int M_UserID { get; set; }
    }
    public class ApplicantRegisterGenerateDemand_Update_Model
    {
        public int M_ApplicantRegisterID { get; set; }
        public DateTime GenerateDemandDate { get; set; }
        public decimal TotalAmounttobePaidByApplicant { get; set; }

        public int M_UserID { get; set; }
    }
    public class ApplicantRegister_GenerateDemand_Model
    {
        public int M_Applicant_Certificate_GenerationID { get; set; }
        public int M_ApplicantRegisterID { get; set; }
        public string? GenerateDemandDate { get; set; }
        public string? ApplicantName { get; set; }
        public int TotalNoOfBedApprove { get; set; }
        public int M_AreaTypeID { get; set; }
        public string? AreaTypeName { get; set; }
        public decimal TotalAmounttobePaidByApplicant { get; set; }
    }

    public class Applicant_GenerateDemand_Model
    {
        public int RowNum { get; set; }
        public int TotalCount { get; set; }
        public int M_ApplicantRegisterID { get; set; }
        public int M_Applicant_Certificate_GenerationID { get; set; }
        public DateTime ReceivedDate { get; set; }
        public string? ApplicantCode { get; set; }
        public string? ApplicantName { get; set; }
        public string? Mobile { get; set; }
        public string? Email { get; set; }
        public string? NursingHomeName { get; set; }
        public string? NursingHomeAddress { get; set; }
        public int CertificateGen_M_StatusID { get; set; }
        public string? CertificateGen_M_Status { get; set; }
        public DateTime Action_M_StatusDate { get; set; }
        public int M_UserID { get; set; }
        public decimal TotalAmounttobePaidByApplicant { get; set; }
        public DateTime GenerateDemandDate { get; set; }
    }
    public class Download_Form_Model
    {
        [Required(ErrorMessage = "The M_ApplicantRegisterID field is required")]
        public int M_ApplicantRegisterID { get; set; }
        public string? DocumentPath { get; set; }
        [Required(ErrorMessage = "The M_UserID field is required")]
        public int M_UserID { get; set; }
    }
    public class SiteVerification_Update_Model
    {
        [Required(ErrorMessage = "The M_ApplicantRegisterID field is required")]
        public int M_ApplicantRegisterID { get; set; }
        [Required(ErrorMessage = "The M_Applicant_Visit_DocumentID field is required")]
        public int M_Applicant_Visit_DocumentID { get; set; }
        public string? SiteVerification_Path { get; set; }
      
        [Required(ErrorMessage = "The SiteVerification_Latitude field is required")]
        public string? SiteVerification_Latitude { get; set; }
        [Required(ErrorMessage = "The @SiteVerification_Longitude field is required")]
        public string? @SiteVerification_Longitude { get; set; }
        [Required(ErrorMessage = "The SiteVerification_Remark field is required")]
        public string? SiteVerification_Remark { get; set; }
        [Required(ErrorMessage = "The M_UserID field is required")]
        public int M_UserID { get; set; }
    }

    public class SiteVerification_Model
    {
        public int RowNum { get; set; }
        public int TotalCount { get; set; }
        public int M_ApplicantRegisterID { get; set; }
        public int M_Applicant_Visit_DocumentID { get; set; }
        public DateTime ReceivedDate { get; set; }
        public string? ApplicantCode { get; set; }
        public string? ApplicantName { get; set; }
        public string? NursingHomeName { get; set; }
        public string? NursingHomeAddress { get; set; }
        public int? M_StatusID { get; set; }
        public string? M_Status { get; set; }
        public DateTime? SiteVerificationDate { get; set; }       
        public string? SiteVerification_Path { get; set; }
        public string? SiteVerification_Remark { get; set; }
        public string? SiteVerification_Latitude { get; set; }
        public string? SiteVerification_Longitude { get; set; }
        public string? ApplicantForm_Path { get; set; }
        public string? TalukaName { get; set; }
        public int M_UserID { get; set; }
    }

    public class APK_ApplicationVerified_Model
    {
        public int RowNum { get; set; }
        public int TotalCount { get; set; }
        public int M_ApplicantRegisterID { get; set; }
        public int M_Applicant_Visit_DocumentID { get; set; }
        public DateTime ReceivedDate { get; set; }
        public string? ApplicantCode { get; set; }
        public string? ApplicantName { get; set; }
        public string? NursingHomeName { get; set; }
        public string? NursingHomeAddress { get; set; }
        public int M_StatusID { get; set; }
        public string? M_Status { get; set; }
        public DateTime ApplicantDate { get; set; }
        public string? ApplicantForm_Path { get; set; }

        public string? TalukaName { get; set; }
        public int M_UserID { get; set; }
    }

    public class APK_DocumentVerification_Model
    {
        public int RowNum { get; set; }
        public int TotalCount { get; set; }
        public int M_ApplicantRegisterID { get; set; }
        public int M_Applicant_Visit_DocumentID { get; set; }
        public DateTime ReceivedDate { get; set; }
        public string? ApplicantCode { get; set; }
        public string? ApplicantName { get; set; }
        public string? NursingHomeName { get; set; }
        public string? NursingHomeAddress { get; set; }
        public int M_StatusID { get; set; }
        public string? M_Status { get; set; }
        public DateTime DocVerificationDate { get; set; }
        public DateTime SiteVerificationDate { get; set; }
        public string? ApplicantForm_Path { get; set; }

        public string? TalukaName { get; set; }
        public int M_UserID { get; set; }
    }

    public class APK_VisitScheduled_Model
    {
        public int RowNum { get; set; }
        public int TotalCount { get; set; }
        public int M_ApplicantRegisterID { get; set; }
        public int M_Applicant_Visit_DocumentID { get; set; }
        public DateTime ReceivedDate { get; set; }
        public string? ApplicantCode { get; set; }
        public string? ApplicantName { get; set; }
        public string? NursingHomeName { get; set; }
        public string? NursingHomeAddress { get; set; }
        public int M_StatusID { get; set; }
        public string? M_Status { get; set; }
        public DateTime VisitScheduled_Date { get; set; }
        public string? VisitScheduled_Time { get; set; }
        public string? ApplicantForm_Path { get; set; }
        public string? TalukaName { get; set; }
        public int M_UserID { get; set; }
    }

    public class Payment_Model
    {
        public string ID { get; set; }
        public string entity { get; set;}
        public string amount { get; set;}
        public string amount_paid { get; set;}
        public string currency { get; set;}
        public string receipt { get; set;}
        public string status { get; set;}
        public string attempts { get; set;}
    }
}
