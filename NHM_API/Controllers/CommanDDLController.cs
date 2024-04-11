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

        [HttpGet("Get_DDL_M_FinancialYear_Select")]
        public async Task<IActionResult> Get_DDL_M_FinancialYear_Select(int M_UserID)
        {
            try
            {
                var result = await commanDDLRepository.DDL_M_FinancialYear_Select(M_UserID);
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
                    res.Code = Convert.ToInt32(HttpStatusCode.OK);
                    res.Message = "Record Not Found";
                    res.Data = result;
                    res.Status = true;
                    return Ok(res);
                }
            }
            catch (Exception ex)
            {
                res.Code = Convert.ToInt32(HttpStatusCode.Conflict);
                res.Message = "System Error";
                res.Data = ex;
                res.Status = false;
                return Ok(ex);
            }
        }

        [HttpGet("Get_DDL_M_Month_Select")]
        public async Task<IActionResult> Get_DDL_M_Month_Select(int M_UserID)
        {
            try
            {
                var result = await commanDDLRepository.DDL_M_Month_Select(M_UserID);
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
                    res.Code = Convert.ToInt32(HttpStatusCode.OK);
                    res.Message = "Record Not Found";
                    res.Data = result;
                    res.Status = true;
                    return Ok(res);
                }
            }
            catch (Exception ex)
            {
                res.Code = Convert.ToInt32(HttpStatusCode.Conflict);
                res.Message = "System Error";
                res.Data = ex;
                res.Status = false;
                return Ok(ex);
            }
        }

        [HttpGet("Get_DDL_M_Designation_Select")]
        public async Task<IActionResult> Get_DDL_M_Designation_Select(int M_UserID)
        {
            try
            {
                var result = await commanDDLRepository.DDL_M_Designation_Select(M_UserID);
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
                    res.Code = Convert.ToInt32(HttpStatusCode.OK);
                    res.Message = "Record Not Found";
                    res.Data = result;
                    res.Status = true;
                    return Ok(res);
                }
            }
            catch (Exception ex)
            {
                res.Code = Convert.ToInt32(HttpStatusCode.Conflict);
                res.Message = "System Error";
                res.Data = ex;
                res.Status = false;
                return Ok(ex);
            }
        }

        [HttpGet("Get_DDL_M_District_Select")]
        public async Task<IActionResult> Get_DDL_M_District_Select(int M_IndicatorGrievanceAreaID, string Language, int M_UserID)
        {
            try
            {
                var result = await commanDDLRepository.DDL_M_District_Select(M_IndicatorGrievanceAreaID, Language, M_UserID);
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
                    res.Code = Convert.ToInt32(HttpStatusCode.OK);
                    res.Message = "Record Not Found";
                    res.Data = result;
                    res.Status = true;
                    return Ok(res);
                }
            }
            catch (Exception ex)
            {
                res.Code = Convert.ToInt32(HttpStatusCode.Conflict);
                res.Message = "System Error";
                res.Data = ex;
                res.Status = false;
                return Ok(ex);
            }
        }

        [HttpGet("Get_DDL_M_Employee_Select")]
        public async Task<IActionResult> Get_DDL_M_Employee_Select(int M_DesignationID, int M_UserID)
        {
            try
            {
                var result = await commanDDLRepository.DDL_M_Employee_Select(M_DesignationID, M_UserID);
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
                    res.Code = Convert.ToInt32(HttpStatusCode.OK);
                    res.Message = "Record Not Found";
                    res.Data = result;
                    res.Status = true;
                    return Ok(res);
                }
            }
            catch (Exception ex)
            {
                res.Code = Convert.ToInt32(HttpStatusCode.Conflict);
                res.Message = "System Error";
                res.Data = ex;
                res.Status = false;
                return Ok(ex);
            }
        }

        [HttpGet("Get_DDL_M_Indicator_Select")]
        public async Task<IActionResult> Get_DDL_M_Indicator_Select(int GroupID, string Language, int M_UserID)
        {
            try
            {
                var result = await commanDDLRepository.DDL_M_Indicator_Select(GroupID, Language, M_UserID);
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
                    res.Code = Convert.ToInt32(HttpStatusCode.OK);
                    res.Message = "Record Not Found";
                    res.Data = result;
                    res.Status = true;
                    return Ok(res);
                }
            }
            catch (Exception ex)
            {
                res.Code = Convert.ToInt32(HttpStatusCode.Conflict);
                res.Message = "System Error";
                res.Data = ex;
                res.Status = false;
                return Ok(ex);
            }
        }

        [HttpGet("Get_DDL_M_Role_Select")]
        public async Task<IActionResult> Get_DDL_M_Role_Select(int M_UserID)
        {
            try
            {
                var result = await commanDDLRepository.DDL_M_Role_Select(M_UserID);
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
                    res.Code = Convert.ToInt32(HttpStatusCode.OK);
                    res.Message = "Record Not Found";
                    res.Data = result;
                    res.Status = true;
                    return Ok(res);
                }
            }
            catch (Exception ex)
            {
                res.Code = Convert.ToInt32(HttpStatusCode.Conflict);
                res.Message = "System Error";
                res.Data = ex;
                res.Status = false;
                return Ok(ex);
            }
        }

        [HttpGet("Get_DDL_M_Status_Select")]
        public async Task<IActionResult> Get_DDL_M_Status_Select(string Language, int M_UserID)
        {
            try
            {
                var result = await commanDDLRepository.DDL_M_Status_Select(Language, M_UserID);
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
                    res.Code = Convert.ToInt32(HttpStatusCode.OK);
                    res.Message = "Record Not Found";
                    res.Data = result;
                    res.Status = true;
                    return Ok(res);
                }
            }
            catch (Exception ex)
            {
                res.Code = Convert.ToInt32(HttpStatusCode.Conflict);
                res.Message = "System Error";
                res.Data = ex;
                res.Status = false;
                return Ok(ex);
            }
        }

        [HttpGet("Get_DDL_M_Taluka_Select")]
        public async Task<IActionResult> Get_DDL_M_Taluka_Select(int M_StateID, int M_DistrictID, string Language, int M_UserID)
        {
            try
            {
                var result = await commanDDLRepository.DDL_M_Taluka_Select(M_StateID, M_DistrictID, Language, M_UserID);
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
                    res.Code = Convert.ToInt32(HttpStatusCode.OK);
                    res.Message = "Record Not Found";
                    res.Data = result;
                    res.Status = true;
                    return Ok(res);
                }
            }
            catch (Exception ex)
            {
                res.Code = Convert.ToInt32(HttpStatusCode.Conflict);
                res.Message = "System Error";
                res.Data = ex;
                res.Status = false;
                return Ok(ex);
            }
        }

        [HttpGet("Get_DDL_M_Village_Select")]
        public async Task<IActionResult> Get_DDL_M_Village_Select(int M_StateID, int M_DistrictID, int M_TalukaID, string Language, int M_UserID)
        {
            try
            {
                var result = await commanDDLRepository.DDL_M_Village_Select(M_StateID, M_DistrictID, M_TalukaID, Language, M_UserID);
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
                    res.Code = Convert.ToInt32(HttpStatusCode.OK);
                    res.Message = "Record Not Found";
                    res.Data = result;
                    res.Status = true;
                    return Ok(res);
                }
            }
            catch (Exception ex)
            {
                res.Code = Convert.ToInt32(HttpStatusCode.Conflict);
                res.Message = "System Error";
                res.Data = ex;
                res.Status = false;
                return Ok(ex);
            }
        }

        [HttpGet("Get_DDL_M_User_Forward_Select")]
        public async Task<IActionResult> Get_DDL_M_User_Forward_Select(int M_UserID)
        {
            try
            {
                var result = await commanDDLRepository.DDL_M_User_Forward_Select(M_UserID);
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
                    res.Code = Convert.ToInt32(HttpStatusCode.OK);
                    res.Message = "Record Not Found";
                    res.Data = result;
                    res.Status = true;
                    return Ok(res);
                }
            }
            catch (Exception ex)
            {
                res.Code = Convert.ToInt32(HttpStatusCode.Conflict);
                res.Message = "System Error";
                res.Data = ex;
                res.Status = false;
                return Ok(ex);
            }
        }


    }
}