using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace BOL.Model
{
    public class Master_Validation
    {

    }

    public class M_CitizenRegistration_Insert_Model
    {
        [Required(ErrorMessage = "The CitizenName field is required")]
        public string? CitizenName { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string? EmailAddress { get; set; }
        [Required(ErrorMessage = "The MobileNo field is required")]
        public string? MobileNo { get; set; }
        [Required(ErrorMessage = "The M_IndicatorGenderID field is required")]
        public int M_IndicatorGenderID { get; set; }
        public string? Address { get; set; }
        [Required(ErrorMessage = "The UserName field is required")]
        public string? UserName { get; set; }
        [Required(ErrorMessage = "The Password field is required")]
        public string? Password { get; set; }
        [Required(ErrorMessage = "The M_UserID field is required")]
        public int M_UserID { get; set; }
    }

   // public class M_Equipments_Result_Model
   // {
    //    public int RowNum { get; set; }
     //   public int TotalCount { get; set; }
     //   public int EquipmentNameID { get; set; }
    //    public string? EquipmentName { get; set; }
    //    public int M_UserID { get; set; }
    //    public DateTime LastModifiedDate { get; set; }
  //  }

  
}
