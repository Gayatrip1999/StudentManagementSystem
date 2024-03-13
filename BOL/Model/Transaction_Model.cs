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
            public string? DoctorName { get; set; }
            public string? DoctorAddress { get; set; }
            public string? ReferredDoctorName { get; set; }
            public string? PatientName { get; set; }
            public string? PatientAddress { get; set; }
            [Required(ErrorMessage = "The M_IndicatorGrievanceTypeID field is required")]
            public int M_IndicatorGrievanceTypeID { get; set; }
            [Required(ErrorMessage = "The GrievanceDetails field is required")]
            public string GrievanceDetails { get; set; }
            public string? VanNumber { get; set; }
            [Required(ErrorMessage = "The M_UserID field is required")]
            public int M_UserID { get; set; }
            

    }


}
