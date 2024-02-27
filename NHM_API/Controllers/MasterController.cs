using BOL.Model;
using DAL.Repository.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using NHM_API.Responses;
using System.Net;

namespace NHM_API.Controllers
{
    
    [Route("Master")]
    [ApiController]
    public class MasterController : ControllerBase
    {
        private IConfiguration config;
        private readonly IMasterRepository masterRepository;
     
        RequestResponse res;
        public MasterController(IConfiguration _config, IMasterRepository _masterRepository)
        {
            res = new RequestResponse();
            this.masterRepository = _masterRepository;
            this.config = _config;
        }


        #region M_CitizenRegistration
        //[Authorize]
        [HttpPost("Post_M_CitizenRegistration_Insert")]
        public async Task<IActionResult> Post_M_CitizenRegistration_Insert([FromForm] M_CitizenRegistration_Insert_Model citizenRegistration_Insert_Model)
        {
            try
            {
                var result = await masterRepository.M_CitizenRegistration_Insert(citizenRegistration_Insert_Model);
                if (result.Count > 0)
                {
                    foreach (var item in result)
                    {
                        if (item.Responsecode == 1)
                        {
                            res.Code = Convert.ToInt32(HttpStatusCode.OK);
                            res.Message = "Citizen Registration Insert Successfully";
                            res.Data = result;
                            res.Status = true;
                            return Ok(res);
                        }
                        else if (item.Responsecode == 2)
                        {
                            res.Code = Convert.ToInt32(HttpStatusCode.OK);
                            res.Message = "This UserName Already Exists";
                            res.Data = result;
                            res.Status = true;
                            return Ok(res);
                        }
                    }
                    res.Code = Convert.ToInt32(HttpStatusCode.NotModified);
                    res.Message = "Something went to wrong";
                    res.Data = null;
                    res.Status = true;
                    return Ok(res);
                }
                else
                {
                    res.Code = Convert.ToInt32(HttpStatusCode.NotModified);
                    res.Message = "Something went to wrong";
                    res.Data = null;
                    res.Status = true;
                    return Ok(res);
                }

            }
            catch (Exception ex)
            {
                res.Code = Convert.ToInt32(HttpStatusCode.NotFound);
                res.Message = "System Error";
                res.Data = ex;
                res.Status = true;
                return Ok(res);
            }

        }

        #endregion

        #region M_Designation
        [Authorize]
        [HttpPost("Post_M_Designation_Insert")]
        public async Task<IActionResult> Post_M_Designation_Insert([FromForm] M_Designation_Insert_Model designation_Insert_Model)
        {
            try
            {
                var result = await masterRepository.M_Designation_Insert(designation_Insert_Model);
                if (result.Count > 0)
                {
                    foreach (var item in result)
                    {
                        if (item.Responsecode == 1)
                        {
                            res.Code = Convert.ToInt32(HttpStatusCode.OK);
                            res.Message = "DesignationName Insert Successfully";
                            res.Data = result;
                            res.Status = true;
                            return Ok(res);
                        }
                        else if (item.Responsecode == 2)
                        {
                            res.Code = Convert.ToInt32(HttpStatusCode.OK);
                            res.Message = "DesignationName Already Present";
                            res.Data = result;
                            res.Status = true;
                            return Ok(res);
                        }
                    }
                    res.Code = Convert.ToInt32(HttpStatusCode.NotModified);
                    res.Message = "Something went to wrong";
                    res.Data = null;
                    res.Status = true;
                    return Ok(res);
                }
                else
                {
                    res.Code = Convert.ToInt32(HttpStatusCode.NotModified);
                    res.Message = "Something went to wrong";
                    res.Data = null;
                    res.Status = true;
                    return Ok(res);
                }

            }
            catch (Exception ex)
            {
                res.Code = Convert.ToInt32(HttpStatusCode.NotFound);
                res.Message = "System Error";
                res.Data = ex;
                res.Status = true;
                return Ok(res);
            }

        }

        [Authorize]
        [HttpPatch("Patch_M_Designation_Update")]
        public async Task<IActionResult> Patch_M_Designation_Update([FromForm] M_Designation_Update_Model designation_Update_Model)
        {
            try
            {
                var result = await masterRepository.M_Designation_Update(designation_Update_Model);
                if (result.Count > 0)
                {
                    foreach (var item in result)
                    {
                        if (item.Responsecode == 1)
                        {
                            res.Code = Convert.ToInt32(HttpStatusCode.OK);
                            res.Message = "DesignationName Update Successfully";
                            res.Data = result;
                            res.Status = true;
                            return Ok(res);
                        }
                        else if (item.Responsecode == 2)
                        {
                            res.Code = Convert.ToInt32(HttpStatusCode.OK);
                            res.Message = "DesignationName Not Exists for Update";
                            res.Data = result;
                            res.Status = true;
                            return Ok(res);
                        }
                    }
                    res.Code = Convert.ToInt32(HttpStatusCode.NotModified);
                    res.Message = "Something went to wrong";
                    res.Data = null;
                    res.Status = true;
                    return Ok(res);
                }
                else
                {
                    res.Code = Convert.ToInt32(HttpStatusCode.NotModified);
                    res.Message = "Something went to wrong";
                    res.Data = null;
                    res.Status = true;
                    return Ok(res);
                }

            }
            catch (Exception ex)
            {
                res.Code = Convert.ToInt32(HttpStatusCode.NotFound);
                res.Message = "System Error";
                res.Data = ex;
                res.Status = true;
                return Ok(res);
            }

        }

        [Authorize]
        [HttpDelete("M_Designation_Delete")]
        public async Task<IActionResult> M_Designation_Delete([FromForm] M_Designation_Delete_Model designation_Delete_Model)
        {
            try
            {
                var result = await masterRepository.M_Designation_Delete(designation_Delete_Model);
                if (result.Count > 0)
                {
                    foreach (var item in result)
                    {
                        if (item.Responsecode == 1)
                        {
                            res.Code = Convert.ToInt32(HttpStatusCode.OK);
                            res.Message = "Record Deleted Successfully";
                            res.Data = result;
                            res.Status = true;
                            return Ok(res);
                        }
                        else if (item.Responsecode == 2)
                        {
                            res.Code = Convert.ToInt32(HttpStatusCode.OK);
                            res.Message = "Record Not Exists for Delete";
                            res.Data = result;
                            res.Status = true;
                            return Ok(res);
                        }
                        else if (item.Responsecode == 3)
                        {
                            res.Code = Convert.ToInt32(HttpStatusCode.OK);
                            res.Message = "You Can Not Delete this Record";
                            res.Data = result;
                            res.Status = true;
                            return Ok(res);
                        }
                    }
                    res.Code = Convert.ToInt32(HttpStatusCode.NotModified);
                    res.Message = "Something went to wrong";
                    res.Data = null;
                    res.Status = true;
                    return Ok(res);
                }
                else
                {
                    res.Code = Convert.ToInt32(HttpStatusCode.NotModified);
                    res.Message = "Something went to wrong";
                    res.Data = null;
                    res.Status = true;
                    return Ok(res);
                }

            }
            catch (Exception ex)
            {
                res.Code = Convert.ToInt32(HttpStatusCode.NotFound);
                res.Message = "System Error";
                res.Data = ex;
                res.Status = true;
                return Ok(res);
            }

        }

        [Authorize]
        [HttpGet("Get_M_Designation_Select")]
        public async Task<IActionResult> Get_M_Designation_Select(string? DesignationName, int M_UserID, int FromTop, int ToTop)
        {
            try
            {
                var result = await masterRepository.M_Designation_Select(DesignationName, M_UserID, FromTop, ToTop);
                if (result.Count() > 0)
                {
                    res.Code = Convert.ToInt32(HttpStatusCode.OK);
                    res.Message = "Successful";
                    res.Data = result;
                    res.Status = true;
                    return Ok(res);
                }
                else
                {
                    res.Code = Convert.ToInt32(HttpStatusCode.NotFound);
                    res.Message = "Record Not Found";
                    res.Data = result;
                    res.Status = true;
                    return Ok(res);
                }

            }
            catch (Exception ex)
            {
                res.Code = Convert.ToInt32(HttpStatusCode.NotFound);
                res.Message = "System Error";
                res.Data = ex;
                res.Status = true;
                return Ok(res);
            }

        }
        #endregion

        #region M_Employee
        [Authorize]
        [HttpPost("Post_M_Employee_Insert")]
        public async Task<IActionResult> Post_M_Employee_Insert([FromForm] M_Employee_Insert_Model employee_Insert_Model)
        {
            try
            {
                var result = await masterRepository.M_Employee_Insert(employee_Insert_Model);
                if (result.Count > 0)
                {
                    foreach (var item in result)
                    {
                        if (item.Responsecode == 1)
                        {
                            res.Code = Convert.ToInt32(HttpStatusCode.OK);
                            res.Message = "EmployeeName Insert Successfully";
                            res.Data = result;
                            res.Status = true;
                            return Ok(res);
                        }
                        else if (item.Responsecode == 2)
                        {
                            res.Code = Convert.ToInt32(HttpStatusCode.OK);
                            res.Message = "EmployeeName Already Present";
                            res.Data = result;
                            res.Status = true;
                            return Ok(res);
                        }
                    }
                    res.Code = Convert.ToInt32(HttpStatusCode.NotModified);
                    res.Message = "Something went to wrong";
                    res.Data = null;
                    res.Status = true;
                    return Ok(res);
                }
                else
                {
                    res.Code = Convert.ToInt32(HttpStatusCode.NotModified);
                    res.Message = "Something went to wrong";
                    res.Data = null;
                    res.Status = true;
                    return Ok(res);
                }

            }
            catch (Exception ex)
            {
                res.Code = Convert.ToInt32(HttpStatusCode.NotFound);
                res.Message = "System Error";
                res.Data = ex;
                res.Status = true;
                return Ok(res);
            }

        }

        [Authorize]
        [HttpPatch("Patch_M_Employee_Update")]
        public async Task<IActionResult> Patch_M_Employee_Update([FromForm] M_Employee_Update_Model employee_Update_Model)
        {
            try
            {
                var result = await masterRepository.M_Employee_Update(employee_Update_Model);
                if (result.Count > 0)
                {
                    foreach (var item in result)
                    {
                        if (item.Responsecode == 1)
                        {
                            res.Code = Convert.ToInt32(HttpStatusCode.OK);
                            res.Message = "EmployeeName Update Successfully";
                            res.Data = result;
                            res.Status = true;
                            return Ok(res);
                        }
                        else if (item.Responsecode == 2)
                        {
                            res.Code = Convert.ToInt32(HttpStatusCode.OK);
                            res.Message = "Record Not Exists";
                            res.Data = result;
                            res.Status = true;
                            return Ok(res);
                        }
                    }
                    res.Code = Convert.ToInt32(HttpStatusCode.NotModified);
                    res.Message = "Something went to wrong";
                    res.Data = null;
                    res.Status = true;
                    return Ok(res);
                }
                else
                {
                    res.Code = Convert.ToInt32(HttpStatusCode.NotModified);
                    res.Message = "Something went to wrong";
                    res.Data = null;
                    res.Status = true;
                    return Ok(res);
                }

            }
            catch (Exception ex)
            {
                res.Code = Convert.ToInt32(HttpStatusCode.NotFound);
                res.Message = "System Error";
                res.Data = ex;
                res.Status = true;
                return Ok(res);
            }

        }

        [Authorize]
        [HttpDelete("M_Employee_Delete")]
        public async Task<IActionResult> M_Employee_Delete([FromForm] M_Employee_Delete_Model employee_Delete_Model)
        {
            try
            {
                var result = await masterRepository.M_Employee_Delete(employee_Delete_Model);
                if (result.Count > 0)
                {
                    foreach (var item in result)
                    {
                        if (item.Responsecode == 1)
                        {
                            res.Code = Convert.ToInt32(HttpStatusCode.OK);
                            res.Message = "Record Deleted Successfully";
                            res.Data = result;
                            res.Status = true;
                            return Ok(res);
                        }
                        else if (item.Responsecode == 2)
                        {
                            res.Code = Convert.ToInt32(HttpStatusCode.OK);
                            res.Message = "Record Not Exists for Delete";
                            res.Data = result;
                            res.Status = true;
                            return Ok(res);
                        }
                    }
                    res.Code = Convert.ToInt32(HttpStatusCode.NotModified);
                    res.Message = "Something went to wrong";
                    res.Data = null;
                    res.Status = true;
                    return Ok(res);
                }
                else
                {
                    res.Code = Convert.ToInt32(HttpStatusCode.NotModified);
                    res.Message = "Something went to wrong";
                    res.Data = null;
                    res.Status = true;
                    return Ok(res);
                }

            }
            catch (Exception ex)
            {
                res.Code = Convert.ToInt32(HttpStatusCode.NotFound);
                res.Message = "System Error";
                res.Data = ex;
                res.Status = true;
                return Ok(res);
            }

        }

        [Authorize]
        [HttpGet("Get_M_Employee_Select")]
        public async Task<IActionResult> Get_M_Employee_Select(int? M_DesignationID, string? EmployeeName, int M_UserID, int FromTop, int ToTop)
        {
            try
            {
                var result = await masterRepository.M_Employee_Select(M_DesignationID, EmployeeName, M_UserID, FromTop, ToTop);
                if (result.Count() > 0)
                {
                    res.Code = Convert.ToInt32(HttpStatusCode.OK);
                    res.Message = "Successful";
                    res.Data = result;
                    res.Status = true;
                    return Ok(res);
                }
                else
                {
                    res.Code = Convert.ToInt32(HttpStatusCode.NotFound);
                    res.Message = "Record Not Found";
                    res.Data = result;
                    res.Status = true;
                    return Ok(res);
                }

            }
            catch (Exception ex)
            {
                res.Code = Convert.ToInt32(HttpStatusCode.NotFound);
                res.Message = "System Error";
                res.Data = ex;
                res.Status = true;
                return Ok(res);
            }

        }
        #endregion

        #region M_User
        [Authorize]
        [HttpPost("Post_M_User_Insert")]
        public async Task<IActionResult> Post_M_User_Insert([FromForm] M_User_Insert_Model user_Insert_Model)
        {
            try
            {
                var result = await masterRepository.M_User_Insert(user_Insert_Model);
                if (result.Count > 0)
                {
                    foreach (var item in result)
                    {
                        if (item.Responsecode == 1)
                        {
                            res.Code = Convert.ToInt32(HttpStatusCode.OK);
                            res.Message = "M_User Insert Successfully";
                            res.Data = result;
                            res.Status = true;
                            return Ok(res);
                        }
                        else if (item.Responsecode == 2)
                        {
                            res.Code = Convert.ToInt32(HttpStatusCode.OK);
                            res.Message = "M_User Already Present";
                            res.Data = result;
                            res.Status = true;
                            return Ok(res);
                        }
                    }
                    res.Code = Convert.ToInt32(HttpStatusCode.NotModified);
                    res.Message = "Something went to wrong";
                    res.Data = null;
                    res.Status = true;
                    return Ok(res);
                }
                else
                {
                    res.Code = Convert.ToInt32(HttpStatusCode.NotModified);
                    res.Message = "Something went to wrong";
                    res.Data = null;
                    res.Status = true;
                    return Ok(res);
                }

            }
            catch (Exception ex)
            {
                res.Code = Convert.ToInt32(HttpStatusCode.NotFound);
                res.Message = "System Error";
                res.Data = ex;
                res.Status = true;
                return Ok(res);
            }

        }

        [Authorize]
        [HttpPatch("Patch_M_User_Update")]
        public async Task<IActionResult> Patch_M_User_Update([FromForm] M_User_Update_Model user_Update_Model)
        {
            try
            {
                var result = await masterRepository.M_User_Update(user_Update_Model);
                if (result.Count > 0)
                {
                    foreach (var item in result)
                    {
                        if (item.Responsecode == 1)
                        {
                            res.Code = Convert.ToInt32(HttpStatusCode.OK);
                            res.Message = "Record Update Successfully";
                            res.Data = result;
                            res.Status = true;
                            return Ok(res);
                        }
                        else if (item.Responsecode == 2)
                        {
                            res.Code = Convert.ToInt32(HttpStatusCode.OK);
                            res.Message = "Record Already Exists";
                            res.Data = result;
                            res.Status = true;
                            return Ok(res);
                        }
                    }
                    res.Code = Convert.ToInt32(HttpStatusCode.NotModified);
                    res.Message = "Something went to wrong";
                    res.Data = null;
                    res.Status = true;
                    return Ok(res);
                }
                else
                {
                    res.Code = Convert.ToInt32(HttpStatusCode.NotModified);
                    res.Message = "Something went to wrong";
                    res.Data = null;
                    res.Status = true;
                    return Ok(res);
                }

            }
            catch (Exception ex)
            {
                res.Code = Convert.ToInt32(HttpStatusCode.NotFound);
                res.Message = "System Error";
                res.Data = ex;
                res.Status = true;
                return Ok(res);
            }

        }

        [Authorize]
        [HttpDelete("M_User_Delete")]
        public async Task<IActionResult> M_User_Delete([FromForm] M_User_Delete_Model user_Delete_Model)
        {
            try
            {
                var result = await masterRepository.M_User_Delete(user_Delete_Model);
                if (result.Count > 0)
                {
                    foreach (var item in result)
                    {
                        if (item.Responsecode == 1)
                        {
                            res.Code = Convert.ToInt32(HttpStatusCode.OK);
                            res.Message = "Record Deleted Successfully";
                            res.Data = result;
                            res.Status = true;
                            return Ok(res);
                        }
                        else if (item.Responsecode == 2)
                        {
                            res.Code = Convert.ToInt32(HttpStatusCode.OK);
                            res.Message = "Record Not Exists for Delete";
                            res.Data = result;
                            res.Status = true;
                            return Ok(res);
                        }
                    }
                    res.Code = Convert.ToInt32(HttpStatusCode.NotModified);
                    res.Message = "Something went to wrong";
                    res.Data = null;
                    res.Status = true;
                    return Ok(res);
                }
                else
                {
                    res.Code = Convert.ToInt32(HttpStatusCode.NotModified);
                    res.Message = "Something went to wrong";
                    res.Data = null;
                    res.Status = true;
                    return Ok(res);
                }

            }
            catch (Exception ex)
            {
                res.Code = Convert.ToInt32(HttpStatusCode.NotFound);
                res.Message = "System Error";
                res.Data = ex;
                res.Status = true;
                return Ok(res);
            }

        }

        [Authorize]
        [HttpGet("Get_M_User_Select")]
        public async Task<IActionResult> Get_M_User_Select(int? M_RoleID, int? M_IndicatorGrievanceAreaID, int? M_DistrictID, int M_UserID, int FromTop, int ToTop)
        {
            try
            {
                var result = await masterRepository.M_User_Select(M_RoleID, M_IndicatorGrievanceAreaID, M_DistrictID, M_UserID, FromTop, ToTop);
                if (result.Count() > 0)
                {
                    res.Code = Convert.ToInt32(HttpStatusCode.OK);
                    res.Message = "Successful";
                    res.Data = result;
                    res.Status = true;
                    return Ok(res);
                }
                else
                {
                    res.Code = Convert.ToInt32(HttpStatusCode.NotFound);
                    res.Message = "Record Not Found";
                    res.Data = result;
                    res.Status = true;
                    return Ok(res);
                }

            }
            catch (Exception ex)
            {
                res.Code = Convert.ToInt32(HttpStatusCode.NotFound);
                res.Message = "System Error";
                res.Data = ex;
                res.Status = true;
                return Ok(res);
            }

        }
        #endregion

    }
}
