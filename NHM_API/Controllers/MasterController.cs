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
        

    }
}
