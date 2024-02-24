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

    #region M_Designation
    public class M_Designation_Insert_Model
    {
        [Required(ErrorMessage = "The DesignationName field is required")]
        public string? DesignationName { get; set; }
        public int? M_UserID { get; set; }
    }

    public class M_Designation_Update_Model
    {
        [Required(ErrorMessage = "The M_DesignationID field is required")]
        public int? M_DesignationID { get; set; }
        [Required(ErrorMessage = "The DesignationName field is required")]
        public string? DesignationName { get; set; }
        public int? M_UserID { get; set; }
    }

    public class M_Designation_Delete_Model
    {
        [Required(ErrorMessage = "The M_DesignationID field is required")]
        public int? M_DesignationID { get; set; }
        public int? M_UserID { get; set; }
    }

    public class M_Designation_Select_Model
    {
        public int RowNum { get; set; }
        public int TotalCount { get; set; }
        public int M_DesignationID { get; set; }
        public string? DesignationName { get; set; }
    }
    #endregion

    #region M_Employee
    public class M_Employee_Insert_Model
    {
        public int? M_DesignationID { get; set; }
        [Required(ErrorMessage = "The EmployeeName field is required")]
        public string? EmployeeName { get; set; }
        public int? M_UserID { get; set; }
    }

    public class M_Employee_Update_Model
    {
        [Required(ErrorMessage = "The M_EmployeeID field is required")]
        public int? M_EmployeeID { get; set; }
        [Required(ErrorMessage = "The M_DesignationID field is required")]
        public int? M_DesignationID { get; set; }
        [Required(ErrorMessage = "The EmployeeName field is required")]
        public string? EmployeeName { get; set; }
        public int? M_UserID { get; set; }
    }

    public class M_Employee_Delete_Model
    {
        [Required(ErrorMessage = "The M_EmployeeID field is required")]
        public int? M_EmployeeID { get; set; }
        public int? M_UserID { get; set; }
    }

    public class M_Employee_Select_Model
    {
        public int? RowNum { get; set; }
        public int? TotalCount { get; set; }
        public int? M_EmployeeID { get; set; }
        public int? M_DesignationID { get; set; }
        public string? DesignationName { get; set; }
        public string? EmployeeName { get; set;}
    }
    #endregion

    #region M_User
    public class M_User_Insert_Model
    {
        [Required(ErrorMessage = "The M_RoleID field is required")]
        public int M_RoleID { get; set; }

        [Required(ErrorMessage = "The M_IndicatorGrievanceAreaID field is required")]
        public int M_IndicatorGrievanceAreaID { get; set;}

        [Required(ErrorMessage = "The M_DistrictID field is required")]
        public int M_DistrictID { get; set; }

        [Required(ErrorMessage = "The M_DesignationID field is required")]
        public int M_DesignationID { get; set; }

        [Required(ErrorMessage = "The M_EmployeeID field is required")]
        public int M_EmployeeID { get; set; }

        [Required(ErrorMessage = "The UserName field is required")]
        public string UserName { get; set; }

        [Required(ErrorMessage = "The Password field is required")]
        public string Password { get; set; }

        public int? M_UserID { get; set; }
    }

    public class M_User_Update_Model
    {
        [Required(ErrorMessage = "The M_TableUserID field is required")]
        public int M_TableUserID { get; set; }
        [Required(ErrorMessage = "The M_RoleID field is required")]
        public int M_RoleID { get; set; }
        [Required(ErrorMessage = "The M_IndicatorGrievanceAreaID field is required")]
        public int M_IndicatorGrievanceAreaID { get; set; }
        [Required(ErrorMessage = "The M_DistrictID field is required")]
        public int M_DistrictID { get; set; }
        [Required(ErrorMessage = "The M_DesignationID field is required")]
        public int M_DesignationID { get; set; }
        [Required(ErrorMessage = "The M_EmployeeID field is required")]
        public int M_EmployeeID { get; set; }
        [Required(ErrorMessage = "The UserName field is required")]
        public string UserName { get; set; }
        [Required(ErrorMessage = "The Password field is required")]
        public string Password { get; set; }
        public int? M_UserID { get; set; }
    }

    public class M_User_Delete_Model
    {
        [Required(ErrorMessage = "The M_UserID field is required")]
        public int M_UserID { get; set; }
    }

    public class M_User_Select_Model
    {
        public int? RowNum { get; set; }
        public int? TotalCount { get; set; }
        public int? M_UserID { get; set; }
        public int? M_RoleID { get; set; }
        public string? RoleName { get; set; }
        public int? M_IndicatorGrievanceAreaID { get; set; }
        public string? IndicatorName { get; set; }
        public int? M_DistrictID { get; set; }
        public string? DistrcitName { get; set; }
        public int? M_DesignationID { get; set; }
        public string? DesignationName { get; set; }
        public int? M_EmployeeID { get; set; }
        public string? EmployeeName { get; set; }
        public string? UserName { get; set; }
        public string? Password { get; set; }
    }
    #endregion





}
