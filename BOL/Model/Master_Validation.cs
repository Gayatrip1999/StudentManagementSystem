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

    #region M_Student
    public class M_Student_Insert_Model
    {
        [Required(ErrorMessage = "The StudentName field is required")]
        public string? Student_Name { get; set; }
        [Required(ErrorMessage = "The EmailID field is required")]
        public string? Email_ID { get; set; }
        public int Age { get; set; }
        [Required(ErrorMessage = "The CourseName field is required")]
        public string? Course_Name { get; set; }
        public int? M_UserID { get; set; }
    }

    public class M_Student_Update_Model
    {
        [Required(ErrorMessage = "The M_StudentID field is required")]
        public int M_StudentID { get; set; }
        [Required(ErrorMessage = "The StudentName field is required")]
        public string? Student_Name { get; set; }
        [Required(ErrorMessage = "The EmailID field is required")]
        public string? Email_ID { get; set; }
        public int Age { get; set; }
        [Required(ErrorMessage = "The CourseName field is required")]
        public string? Course_Name { get; set; }
        public int? M_UserID { get; set; }
    }

    public class M_Student_Delete_Model
    {
        [Required(ErrorMessage = "The M_StudentID field is required")]
        public int? M_StudentID { get; set; }
        public int? M_UserID { get; set; }
    }

    public class M_Student_Select_Model
    {
        public int RowNum { get; set; }
        public int TotalCount { get; set; }
        public int M_StudentID { get; set; }
        public string? Student_Name { get; set; }
        public string? Email_ID { get; set; }
        public int Age { get; set; }
        public string? Course_Name { get; set; }
        public int M_UserID { get; set; }
        public DateTime CreatedDate { get; set; }
    }
    #endregion


}
