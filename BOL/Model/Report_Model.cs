using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BOL.Model
{
    public class Report_Model
    {
        public int M_ApplicantRegisterID { get; set; }
        public string FirstName { get; set; }
        public string MiddelName { get; set; }
        public string LastName { get; set; }

        public int M_FinancialYearID { get; set; }
        public int M_MonthID { get; set; }
        public int ApplicationType_M_IndicatorID { get; set; }
        public int ApplicantType_M_IndicatorID { get; set; }
        public string OrganizationName { get; set; }
        public string ApplicantCode { get; set; }
        public string ApplicantName { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string Mobile { get; set; }
        public string Email { get; set; }
        public string ApplicantQualification { get; set; }
        public int M_AreaTypeID { get; set; }
        public int M_SpecializationID { get; set; }
        public int Nationality_M_IndicatorID { get; set; }
        public string NationalityProof { get; set; }
        public string LandlineNumber { get; set; }
        public int M_CountryID { get; set; }
        public string HouseNo { get; set; }
        public string ColonyArea { get; set; }
        public string City { get; set; }
        public string ApplicantAddress { get; set; }
        public int M_Area_Wise_DistrictID { get; set; }
        public int M_Area_Wise_TalukaID { get; set; }
        public string Pincode { get; set; }
        public string SigningName { get; set; }
        public string SigningAuthorityLetter { get; set; }
        public int M_Signing_Authority_DesignationID { get; set; }
        public string AadhaarCardNo { get; set; }
        public string NursingHomeWithSpeciality { get; set; }
        public int GovernmentSchema_M_IndicatorID { get; set; }
        public string GovernmentSchema { get; set; }
        public int M_InstitutionsTypeID { get; set; }
        public int CollectionCenterAvailable_M_IndicatorID { get; set; }
        public string FirmCompany { get; set; }
        public string Website { get; set; }
        public DateTime DateofEstablishment { get; set; }
        public int Specialty_M_IndicatorID { get; set; }
        public string NursingHomeAddress { get; set; }
        public int TotalBeds_ICU_Beds_Paed { get; set; }
        public int TotalBeds_ICUBeds_Adult { get; set; }
        public int TotalBeds_NoMaternityBeds { get; set; }
        public int TotalBeds_Other_Beds { get; set; }
    }
}
