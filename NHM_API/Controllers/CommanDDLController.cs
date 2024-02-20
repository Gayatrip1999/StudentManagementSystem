using DAL.Repository;
using DAL.Repository.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NHM_API.Responses;
using System.Net;

namespace NHM_API.Controllers
{
    
    [Route("CommonDLLData")]
    [ApiController]
    public class CommanDDLController : Controller
    {
        private IConfiguration config;
        private readonly ICommanDDLRepository commanDDLRepository;

        RequestResponse res;
        public CommanDDLController(IConfiguration _config, ICommanDDLRepository _commanDDLRepository)
        {
            res = new RequestResponse();
            this.commanDDLRepository = _commanDDLRepository;
            this.config = _config;
            config = _config;
        }
       
      
        [HttpGet("Get_DDL_M_AreaType")]
        public async Task<IActionResult> Get_DDL_M_AreaType(int M_UserID, string Flag)
        {
            try
            {
                var result = await commanDDLRepository.DDL_M_AreaType(M_UserID, Flag);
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
                return Ok(ex);
            }
        }
        
        [Authorize]
        [HttpGet("Get_DDL_M_Area")]
        public async Task<IActionResult> Get_DDL_M_Area(int M_AreaTypeID, int M_UserID, string Flag)
        {
            try
            {
                var result = await commanDDLRepository.DDL_M_Area(M_AreaTypeID,M_UserID, Flag);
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
                return Ok(ex);
            }
        }

        [Authorize]
        [HttpGet("Get_DDL_M_Role")]
        public async Task<IActionResult> Get_DDL_M_Role(int M_UserID, string Flag)
        {
            try
            {
                var result = await commanDDLRepository.DDL_M_Role(M_UserID, Flag);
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
                return Ok(ex);
            }
        }

        [Authorize]
        [HttpGet("Get_DDL_M_Designation")]
        public async Task<IActionResult> Get_DDL_M_Designation(int M_RoleID, int M_UserID, string Flag)
        {
            try
            {
                var result = await commanDDLRepository.DDL_M_Designation(M_RoleID, M_UserID, Flag);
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
                return Ok(ex);
            }
        }

        
    }
}