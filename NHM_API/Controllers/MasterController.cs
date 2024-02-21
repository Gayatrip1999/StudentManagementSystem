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

        
        //#region User
        //[Authorize]
        //[HttpPost("Post_M_User_Insert")]
        //public async Task<IActionResult> Post_M_User_Insert([FromForm] User_Insert_Model userInsert)
        //{
        //    try
        //    {
        //        var result = await masterRepository.M_User_Insert(userInsert);
        //        if (result.Count > 0)
        //        {
        //            foreach (var item in result)
        //            {
        //                if (item.Responsecode == 1)
        //                {
        //                    res.Code = Convert.ToInt32(HttpStatusCode.OK);
        //                    res.Message = "User Created Successfully";
        //                    res.Data = result;
        //                    res.Status = true;
        //                    return Ok(res);
        //                }
        //                else if (item.Responsecode == 2)
        //                {
        //                    res.Code = Convert.ToInt32(HttpStatusCode.OK);
        //                    res.Message = "User Name Already in Used";
        //                    res.Data = result;
        //                    res.Status = true;
        //                    return Ok(res);
        //                }
        //                else if (item.Responsecode == 3)
        //                {
        //                    res.Code = Convert.ToInt32(HttpStatusCode.OK);
        //                    res.Message = "Please Provided Proper Data";
        //                    res.Data = result;
        //                    res.Status = true;
        //                    return Ok(res);
        //                }
        //            }
        //            res.Code = Convert.ToInt32(HttpStatusCode.NotModified);
        //            res.Message = "Something went to wrong";
        //            res.Data = null;
        //            res.Status = true;
        //            return Ok(res);
        //        }
        //        else
        //        {
        //            res.Code = Convert.ToInt32(HttpStatusCode.NotModified);
        //            res.Message = "Something went to wrong";
        //            res.Data = null;
        //            res.Status = true;
        //            return Ok(res);
        //        }

        //    }
        //    catch (Exception ex)
        //    {
        //        res.Code = Convert.ToInt32(HttpStatusCode.NotFound);
        //        res.Message = "System Error";
        //        res.Data = ex;
        //        res.Status = true;
        //        return Ok(res);
        //    }

        //}
        
        //[Authorize]
        //[HttpPatch("Patch_M_User_Update")]
        //public async Task<IActionResult> Patch_M_User_Update([FromForm] User_Update_Model userUpdate)
        //{
        //    try
        //    {
        //        var result = await masterRepository.M_User_Update(userUpdate);
        //        if (result.Count > 0)
        //        {
        //            foreach (var item in result)
        //            {
        //                if (item.Responsecode == 1)
        //                {
        //                    res.Code = Convert.ToInt32(HttpStatusCode.OK);
        //                    res.Message = "User Updated Successfully";
        //                    res.Data = result;
        //                    res.Status = true;
        //                    return Ok(res);
        //                }
        //                else if (item.Responsecode == 2)
        //                {
        //                    res.Code = Convert.ToInt32(HttpStatusCode.OK);
        //                    res.Message = "User Name Already in Used";
        //                    res.Data = result;
        //                    res.Status = true;
        //                    return Ok(res);
        //                }
        //                else if (item.Responsecode == 3)
        //                {
        //                    res.Code = Convert.ToInt32(HttpStatusCode.OK);
        //                    res.Message = "Please Provided Proper Data";
        //                    res.Data = result;
        //                    res.Status = true;
        //                    return Ok(res);
        //                }
        //            }
        //            res.Code = Convert.ToInt32(HttpStatusCode.NotModified);
        //            res.Message = "Something went to wrong";
        //            res.Data = null;
        //            res.Status = true;
        //            return Ok(res);
        //        }
        //        else
        //        {
        //            res.Code = Convert.ToInt32(HttpStatusCode.NotModified);
        //            res.Message = "Something went to wrong";
        //            res.Data = null;
        //            res.Status = true;
        //            return Ok(res);
        //        }

        //    }
        //    catch (Exception ex)
        //    {
        //        res.Code = Convert.ToInt32(HttpStatusCode.NotFound);
        //        res.Message = "System Error";
        //        res.Data = ex;
        //        res.Status = true;
        //        return Ok(ex);
        //    }

        //}

        //[Authorize]
        //[HttpDelete("M_User_Delete")]
        //public async Task<IActionResult> M_User_Delete([FromForm] User_Delete_Model userDelete)
        //{
        //    try
        //    {
        //        var result = await masterRepository.M_User_Delete(userDelete);
        //        if (result.Count > 0)
        //        {
        //            foreach (var item in result)
        //            {
        //                if (item.Responsecode == 1)
        //                {
        //                    res.Code = Convert.ToInt32(HttpStatusCode.OK);
        //                    res.Message = "User Deleted successfully";
        //                    res.Data = result;
        //                    res.Status = true;
        //                    return Ok(res);
        //                }
        //                else if (item.Responsecode == 2)
        //                {
        //                    res.Code = Convert.ToInt32(HttpStatusCode.OK);
        //                    res.Message = "Record Not Exists For Delete";
        //                    res.Data = result;
        //                    res.Status = true;
        //                    return Ok(res);
        //                }
        //                else if (item.Responsecode == 3)
        //                {
        //                    res.Code = Convert.ToInt32(HttpStatusCode.OK);
        //                    res.Message = "Record Already in Used";
        //                    res.Data = result;
        //                    res.Status = true;
        //                    return Ok(res);
        //                }
        //            }
        //            res.Code = Convert.ToInt32(HttpStatusCode.NotModified);
        //            res.Message = "Something went to wrong";
        //            res.Data = null;
        //            res.Status = true;
        //            return Ok(res);
        //        }
        //        else
        //        {
        //            res.Code = Convert.ToInt32(HttpStatusCode.NotModified);
        //            res.Message = "Something went to wrong";
        //            res.Data = null;
        //            res.Status = true;
        //            return Ok(res);
        //        }

        //    }
        //    catch (Exception ex)
        //    {
        //        res.Code = Convert.ToInt32(HttpStatusCode.NotFound);
        //        res.Message = "System Error";
        //        res.Data = ex;
        //        res.Status = true;
        //        return Ok(ex);
        //    }

        //}
       
        //[Authorize]
        //[HttpGet("Get_M_User_Select")]
        //public async Task<IActionResult> Get_M_User_Select(int M_AreaID, int M_RoleID, string? UserName, int M_UserID, int FromTop, int ToTop, string Flag)
        //{
        //    try
        //    {
        //        var result = await masterRepository.M_User_Select(M_AreaID, M_RoleID, UserName, M_UserID, FromTop, ToTop, Flag);
        //        if (result.Count() > 0)
        //        {
        //            res.Code = Convert.ToInt32(HttpStatusCode.OK);
        //            res.Message = "Successful";
        //            res.Data = result;
        //            res.Status = true;
        //            return Ok(res);
        //        }
        //        else
        //        {

        //            res.Code = Convert.ToInt32(HttpStatusCode.NotFound);
        //            res.Message = "Record Not Found";
        //            res.Data = result;
        //            res.Status = true;
        //            return Ok(res);
        //        }

        //    }

        //    catch (Exception ex)
        //    {
        //        res.Code = Convert.ToInt32(HttpStatusCode.NotFound);
        //        res.Message = "System Error";
        //        res.Data = ex;
        //        res.Status = true;
        //        return Ok(ex);
        //    }
        //}
        //#endregion

        //#region Area
        //[Authorize]
        //[HttpPost("Post_M_Area_Insert")]
        //public async Task<IActionResult> Post_M_Area_Insert([FromForm] M_Area_Insert_Model area_Insert_Model)
        //{
        //    try
        //    {
        //        var result = await masterRepository.M_Area_Insert(area_Insert_Model);
        //        if (result.Count > 0)
        //        {
        //            foreach (var item in result)
        //            {
        //                if (item.Responsecode == 1)
        //                {
        //                    res.Code = Convert.ToInt32(HttpStatusCode.OK);
        //                    res.Message = "Area Added Successfully";
        //                    res.Data = result;
        //                    res.Status = true;
        //                    return Ok(res);
        //                }
        //                else if (item.Responsecode == 2)
        //                {
        //                    res.Code = Convert.ToInt32(HttpStatusCode.OK);
        //                    res.Message = "Area Already in Used";
        //                    res.Data = result;
        //                    res.Status = true;
        //                    return Ok(res);
        //                }
        //                else if (item.Responsecode == 3)
        //                {
        //                    res.Code = Convert.ToInt32(HttpStatusCode.OK);
        //                    res.Message = "Please Provided Proper Data";
        //                    res.Data = result;
        //                    res.Status = true;
        //                    return Ok(res);
        //                }
        //            }
        //            res.Code = Convert.ToInt32(HttpStatusCode.NotModified);
        //            res.Message = "Something went to wrong";
        //            res.Data = null;
        //            res.Status = true;
        //            return Ok(res);
        //        }
        //        else
        //        {
        //            res.Code = Convert.ToInt32(HttpStatusCode.NotModified);
        //            res.Message = "Something went to wrong";
        //            res.Data = null;
        //            res.Status = true;
        //            return Ok(res);
        //        }

        //    }
        //    catch (Exception ex)
        //    {
        //        res.Code = Convert.ToInt32(HttpStatusCode.NotFound);
        //        res.Message = "System Error";
        //        res.Data = ex;
        //        res.Status = true;
        //        return Ok(res);
        //    }

        //}

        //[Authorize]
        //[HttpPatch("Patch_M_Area_Update")]
        //public async Task<IActionResult> Patch_M_Area_Update([FromForm] M_Area_Update_Model area_Update_Model)
        //{
        //    try
        //    {
        //        var result = await masterRepository.M_Area_Update(area_Update_Model);
        //        if (result.Count > 0)
        //        {
        //            foreach (var item in result)
        //            {
        //                if (item.Responsecode == 1)
        //                {
        //                    res.Code = Convert.ToInt32(HttpStatusCode.OK);
        //                    res.Message = "Area Update Successfully";
        //                    res.Data = result;
        //                    res.Status = true;
        //                    return Ok(res);
        //                }
        //                else if (item.Responsecode == 2)
        //                {
        //                    res.Code = Convert.ToInt32(HttpStatusCode.OK);
        //                    res.Message = "Area Not Exists";
        //                    res.Data = result;
        //                    res.Status = true;
        //                    return Ok(res);
        //                }
        //                else if (item.Responsecode == 3)
        //                {
        //                    res.Code = Convert.ToInt32(HttpStatusCode.OK);
        //                    res.Message = "Please Provided Proper Data";
        //                    res.Data = result;
        //                    res.Status = true;
        //                    return Ok(res);
        //                }
        //            }
        //            res.Code = Convert.ToInt32(HttpStatusCode.NotModified);
        //            res.Message = "Something went to wrong";
        //            res.Data = null;
        //            res.Status = true;
        //            return Ok(res);
        //        }
        //        else
        //        {
        //            res.Code = Convert.ToInt32(HttpStatusCode.NotModified);
        //            res.Message = "Something went to wrong";
        //            res.Data = null;
        //            res.Status = true;
        //            return Ok(res);
        //        }

        //    }
        //    catch (Exception ex)
        //    {
        //        res.Code = Convert.ToInt32(HttpStatusCode.NotFound);
        //        res.Message = "System Error";
        //        res.Data = ex;
        //        res.Status = true;
        //        return Ok(res);
        //    }

        //}

        //[Authorize]
        //[HttpDelete("M_Area_Delete")]
        //public async Task<IActionResult> M_Area_Delete([FromForm] M_Area_Delete_Model area_Delete_Model)
        //{
        //    try
        //    {
        //        var result = await masterRepository.M_Area_Delete(area_Delete_Model);
        //        if (result.Count > 0)
        //        {
        //            foreach (var item in result)
        //            {
        //                if (item.Responsecode == 1)
        //                {
        //                    res.Code = Convert.ToInt32(HttpStatusCode.OK);
        //                    res.Message = "Area Deleted Successfully";
        //                    res.Data = result;
        //                    res.Status = true;
        //                    return Ok(res);
        //                }
        //                else if (item.Responsecode == 2)
        //                {
        //                    res.Code = Convert.ToInt32(HttpStatusCode.OK);
        //                    res.Message = "Area Not Exists";
        //                    res.Data = result;
        //                    res.Status = true;
        //                    return Ok(res);
        //                }
        //                else if (item.Responsecode == 3)
        //                {
        //                    res.Code = Convert.ToInt32(HttpStatusCode.OK);
        //                    res.Message = "Please Provided Proper Data";
        //                    res.Data = result;
        //                    res.Status = true;
        //                    return Ok(res);
        //                }
        //            }
        //            res.Code = Convert.ToInt32(HttpStatusCode.NotModified);
        //            res.Message = "Something went to wrong";
        //            res.Data = null;
        //            res.Status = true;
        //            return Ok(res);
        //        }
        //        else
        //        {
        //            res.Code = Convert.ToInt32(HttpStatusCode.NotModified);
        //            res.Message = "Something went to wrong";
        //            res.Data = null;
        //            res.Status = true;
        //            return Ok(res);
        //        }

        //    }
        //    catch (Exception ex)
        //    {
        //        res.Code = Convert.ToInt32(HttpStatusCode.NotFound);
        //        res.Message = "System Error";
        //        res.Data = ex;
        //        res.Status = true;
        //        return Ok(res);
        //    }

        //}

        //[Authorize]
        //[HttpGet("Get_M_Area_Select")]
        //public async Task<IActionResult> Get_M_Area_Select(int M_AreaID, int M_AreaTypeID, string? AreaName, int M_UserID, int FromTop, int ToTop, string Flag)
        //{
        //    try
        //    {
        //        var result = await masterRepository.M_Area_Select(M_AreaID, M_AreaTypeID, AreaName, M_UserID, FromTop, ToTop, Flag);
        //        if (result.Count() > 0)
        //        {
        //            res.Code = Convert.ToInt32(HttpStatusCode.OK);
        //            res.Message = "Successful";
        //            res.Data = result;
        //            res.Status = true;
        //            return Ok(res);
        //        }
        //        else
        //        {
        //            res.Code = Convert.ToInt32(HttpStatusCode.NotFound);
        //            res.Message = "Record Not Found";
        //            res.Data = result;
        //            res.Status = true;
        //            return Ok(res);
        //        }

        //    }
        //    catch (Exception ex)
        //    {
        //        res.Code = Convert.ToInt32(HttpStatusCode.NotFound);
        //        res.Message = "System Error";
        //        res.Data = ex;
        //        res.Status = true;
        //        return Ok(res);
        //    }

        //}
        //#endregion

    }
}
