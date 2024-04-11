using BOL.Model;
using DAL.Repository;
using DAL.Repository.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NHM_API.Responses;
using System.Data;
using System.Data.SqlClient;
using System.Net;
using IHostingEnvironment = Microsoft.AspNetCore.Hosting.IHostingEnvironment;

namespace NHM_API.Controllers
{
    [Route("Dashboard")]
    [ApiController]
    public class DashboardController : ControllerBase
    {
        private readonly string RootDir = "wwwroot\\Upload\\";
        private readonly string Report = "wwwroot\\Upload\\AamchiMulgi\\ActionReport" + "\\";
        private readonly string Photo = "wwwroot\\Upload\\AamchiMulgi\\VisitPhoto" + "\\";
        private readonly string StateNodalReport = "wwwroot\\Upload\\AamchiMulgi\\ActionReportStateNodal" + "\\";
        private readonly string WebRootPath;
        private IConfiguration config;
        private readonly IDashboardRepository dashboardRepository;
        private readonly IHostingEnvironment hostingEnvironment;
        private readonly RequestResponse res;
        public DashboardController(IConfiguration _config, IDashboardRepository _dashboardRepository, IHostingEnvironment _hostingEnvironment)
        {
            this.res = new RequestResponse();
            this.dashboardRepository = _dashboardRepository;
            this.hostingEnvironment = _hostingEnvironment;
            WebRootPath = _hostingEnvironment.WebRootPath;
            config = _config;
        }

        #region DB_WEB_MainCount
        [Authorize]
        [HttpGet("Get_DB_WEB_MainCount_Select")]
        public async Task<IActionResult> Get_DB_WEB_MainCount_Select(int M_FinancialYearID, int M_MonthID, int M_UserID, string Flag)
        {
            try
            {
                var result = await dashboardRepository.DB_WEB_MainCount_Select(M_FinancialYearID, M_MonthID, M_UserID, Flag);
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
                    res.Status = false;
                    return Ok(res);
                }
            }
            catch (Exception ex)
            {
                res.Code = Convert.ToInt32(HttpStatusCode.Conflict);
                res.Message = "System Error";
                res.Data = ex;
                res.Status = false;
                return Ok(res);
            }
        }
        #endregion


        [Authorize]
        [HttpGet("Get_DB_T_GrievanceRegistration_Select")]
        public async Task<IActionResult> Get_DB_T_GrievanceRegistration_Select(int M_FinancialYearID, int M_MonthID, DateTime? GrievanceDate, int M_IndicatorGrievanceAreaID, int M_DistrictID, int M_TalukaID, int M_IndicatorGrievanceTypeID, int M_StatusID, string ShowBy, string Flag, string Language, int M_UserID, int FromTop, int ToTop)
        {
            try
            {
                var result = await dashboardRepository.DB_T_GrievanceRegistration_Select(M_FinancialYearID, M_MonthID, GrievanceDate, M_IndicatorGrievanceAreaID, M_DistrictID, M_TalukaID, M_IndicatorGrievanceTypeID, M_StatusID, WebRootPath + "Upload/", ShowBy, Flag, Language, M_UserID, FromTop, ToTop);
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
                    res.Status = false;
                    return Ok(res);
                }
            }
            catch (Exception ex)
            {
                res.Code = Convert.ToInt32(HttpStatusCode.Conflict);
                res.Message = "System Error";
                res.Data = ex;
                res.Status = false;
                return Ok(res);
            }
        }

        [Authorize]
        [HttpPost("Post_DB_T_GrievanceTransfer_Action")]
        public async Task<IActionResult> Post_DB_T_GrievanceTransfer_Action([FromForm] DB_T_GrievanceTransfer_Action_Model obj_dB_T_GrievanceTransfer_Action)
        {
            try
            {
                var result = await dashboardRepository.DB_T_GrievanceTransfer_Action(obj_dB_T_GrievanceTransfer_Action);
                if (result.Count > 0)
                {
                    foreach (var item in result)
                    {
                        if (item.Responsecode == 1)
                        {
                            res.Code = Convert.ToInt32(HttpStatusCode.OK);
                            res.Message = "Grievance Acknowledge Successfully";
                            res.Data = result;
                            res.Status = true;
                            return Ok(res);
                        }
                        else if (item.Responsecode == 2)
                        {
                            res.Code = Convert.ToInt32(HttpStatusCode.OK);
                            res.Message = "Grievance Escalated Successfully";
                            res.Data = result;
                            res.Status = true;
                            return Ok(res);
                        }
                        else if (item.Responsecode == 3)
                        {
                            res.Code = Convert.ToInt32(HttpStatusCode.OK);
                            res.Message = "Grievance Not Exists";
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
                res.Code = Convert.ToInt32(HttpStatusCode.Conflict);
                res.Message = "System Error";
                res.Data = ex;
                res.Status = true;
                return Ok(res);
            }

        }

        [Authorize]
        [HttpGet("Get_DB_UserWiseGrievanceStatus_Select")]
        public async Task<IActionResult> Get_DB_UserWiseGrievanceStatus_Select(DateTime? GrievanceDate, int M_IndicatorGrievanceTypeID, int M_StatusID, string Flag, string Language, int M_UserID, int FromTop, int ToTop)
        {
            try
            {
                var result = await dashboardRepository.DB_UserWiseGrievanceStatus_Select(GrievanceDate, M_IndicatorGrievanceTypeID, M_StatusID, "PhotoPath", Flag, Language, M_UserID, FromTop, ToTop);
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
                    res.Status = false;
                    return Ok(res);
                }
            }
            catch (Exception ex)
            {
                res.Code = Convert.ToInt32(HttpStatusCode.Conflict);
                res.Message = "System Error";
                res.Data = ex;
                res.Status = false;
                return Ok(res);
            }
        }

        [Authorize]
        [HttpPatch("Patch_DB_T_GrievanceRegistrationWiseSiteVisit_Action")]
        public async Task<IActionResult> Patch_DB_T_GrievanceRegistrationWiseSiteVisit_Action([FromForm] DB_T_GrievanceRegistrationWiseSiteVisit_Action_Model obj_dB_T_GrievanceRegistrationWiseSiteVisit_Action)
        {
            try
            {
                var result = await dashboardRepository.DB_T_GrievanceRegistrationWiseSiteVisit_Action(obj_dB_T_GrievanceRegistrationWiseSiteVisit_Action);
                if (result.Count > 0)
                {
                    foreach (var item in result)
                    {
                        if (item.Responsecode == 1)
                        {
                            if (obj_dB_T_GrievanceRegistrationWiseSiteVisit_Action.VisitPhoto != null)
                            {
                                if (!Directory.Exists(RootDir))
                                {
                                    Directory.CreateDirectory(RootDir);
                                }
                                if (!Directory.Exists(Photo))
                                {
                                    Directory.CreateDirectory(Photo);
                                }
                                // Convert base64 string to byte array
                                byte[] DocBytes = Convert.FromBase64String(obj_dB_T_GrievanceRegistrationWiseSiteVisit_Action.VisitPhoto);
                                var fileName = $"{obj_dB_T_GrievanceRegistrationWiseSiteVisit_Action.T_GrievanceRegistrationID}.jpg";
                                var filePath = Path.Combine(Directory.GetCurrentDirectory(), Photo, fileName);
                                System.IO.File.WriteAllBytes(filePath, DocBytes);
                            }
                            res.Code = Convert.ToInt32(HttpStatusCode.OK);
                            res.Message = "VisitPhoto Save Successfully";
                            res.Data = result;
                            res.Status = true;
                            return Ok(res);
                        }
                        else if (item.Responsecode == 2)
                        {
                            res.Code = Convert.ToInt32(HttpStatusCode.OK);
                            res.Message = "Record Not Exists For Update";
                            res.Data = result;
                            res.Status = false;
                            return Ok(res);
                        }
                    }
                    res.Code = Convert.ToInt32(HttpStatusCode.NotModified);
                    res.Message = "Something went to wrong";
                    res.Data = null;
                    res.Status = false;
                    return Ok(res);
                }
                else
                {
                    res.Code = Convert.ToInt32(HttpStatusCode.NotModified);
                    res.Message = "Something went to wrong";
                    res.Data = null;
                    res.Status = false;
                    return Ok(res);
                }

            }
            catch (Exception ex)
            {
                res.Code = Convert.ToInt32(HttpStatusCode.Conflict);
                res.Message = "System Error";
                res.Data = ex;
                res.Status = false;
                return Ok(res);
            }
        }

        #region Report_Action
        [Authorize]
        [HttpPatch("Patch_DB_T_GrievanceRegistrationWiseReport_Action")]
        public async Task<IActionResult> Patch_DB_T_GrievanceRegistrationWiseReport_Action([FromForm] DB_T_GrievanceRegistrationWiseReport_Action_Model obj_dB_T_GrievanceRegistrationWiseReport_Action)
        {
            try
            {
                var result = await dashboardRepository.DB_T_GrievanceRegistrationWiseReport_Action(obj_dB_T_GrievanceRegistrationWiseReport_Action);
                if (result.Count > 0)
                {
                    foreach (var item in result)
                    {
                        if (item.Responsecode == 1)
                        {
                            if (obj_dB_T_GrievanceRegistrationWiseReport_Action.ActionReport != null)
                            {
                                if (!Directory.Exists(RootDir))
                                {
                                    Directory.CreateDirectory(RootDir);
                                }
                                if (!Directory.Exists(Report))
                                {
                                    Directory.CreateDirectory(Report);
                                }
                                // Convert base64 string to byte array
                                byte[] DocBytes = Convert.FromBase64String(obj_dB_T_GrievanceRegistrationWiseReport_Action.ActionReport);
                                var fileName = $"{obj_dB_T_GrievanceRegistrationWiseReport_Action.T_GrievanceRegistrationID}.pdf";
                                var filePath = Path.Combine(Directory.GetCurrentDirectory(), Report, fileName);
                                System.IO.File.WriteAllBytes(filePath, DocBytes);
                            }
                            res.Code = Convert.ToInt32(HttpStatusCode.OK);
                            res.Message = "ActionReport Save Successfully";
                            res.Data = result;
                            res.Status = true;
                            return Ok(res);
                        }
                        else if (item.Responsecode == 2)
                        {
                            res.Code = Convert.ToInt32(HttpStatusCode.OK);
                            res.Message = "Record Not Exists For Update";
                            res.Data = result;
                            res.Status = false;
                            return Ok(res);
                        }
                    }
                    res.Code = Convert.ToInt32(HttpStatusCode.NotModified);
                    res.Message = "Something went to wrong";
                    res.Data = null;
                    res.Status = false;
                    return Ok(res);
                }
                else
                {
                    res.Code = Convert.ToInt32(HttpStatusCode.NotModified);
                    res.Message = "Something went to wrong";
                    res.Data = null;
                    res.Status = false;
                    return Ok(res);
                }

            }
            catch (Exception ex)
            {
                res.Code = Convert.ToInt32(HttpStatusCode.Conflict);
                res.Message = "System Error";
                res.Data = ex;
                res.Status = false;
                return Ok(res);
            }
        }
        #endregion

        [Authorize]
        [HttpPatch("Patch_DB_UserWiseGrievanceStatusFeedback_Action")]
        public async Task<IActionResult> Patch_DB_UserWiseGrievanceStatusFeedback_Action([FromForm] DB_UserWiseGrievanceStatusFeedback_Action_Model obj_dB_UserWiseGrievanceStatusFeedback_Action)
        {
            try
            {
                var result = await dashboardRepository.DB_UserWiseGrievanceStatusFeedback_Action(obj_dB_UserWiseGrievanceStatusFeedback_Action);
                if (result.Count > 0)
                {
                    foreach (var item in result)
                    {
                        if (item.Responsecode == 1)
                        {
                            res.Code = Convert.ToInt32(HttpStatusCode.OK);
                            res.Message = "Feedback Save Successfully";
                            res.Data = result;
                            res.Status = true;
                            return Ok(res);
                        }
                        else if (item.Responsecode == 2)
                        {
                            res.Code = Convert.ToInt32(HttpStatusCode.OK);
                            res.Message = "Record Not Exists For Update";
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
                res.Code = Convert.ToInt32(HttpStatusCode.Conflict);
                res.Message = "System Error";
                res.Data = ex;
                res.Status = true;
                return Ok(res);
            }

        }

        [Authorize]
        [HttpPatch("Patch_DB_T_GrievanceRegistrationEscalated_Action")]
        public async Task<IActionResult> Patch_DB_T_GrievanceRegistrationEscalated_Action([FromForm] DB_T_GrievanceRegistrationEscalated_Action_Model obj_dB_UserWiseGrievanceStatusFeedback_Action)
        {
            try
            {
                var result = await dashboardRepository.DB_T_GrievanceRegistrationEscalated_Action(obj_dB_UserWiseGrievanceStatusFeedback_Action);
                if (result.Count > 0)
                {
                    foreach (var item in result)
                    {
                        if (item.Responsecode == 1)
                        {
                            res.Code = Convert.ToInt32(HttpStatusCode.OK);
                            res.Message = "Grievance Escalated Successfully";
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
                res.Code = Convert.ToInt32(HttpStatusCode.Conflict);
                res.Message = "System Error";
                res.Data = ex;
                res.Status = true;
                return Ok(res);
            }

        }

        #region StateNodal
        [Authorize]
        [HttpGet("Get_DB_WEB_StateNodalMainCount_Select")]
        public async Task<IActionResult> Get_DB_WEB_StateNodalMainCount_Select(int M_FinancialYearID, int M_MonthID, int M_UserID, string Flag)
        {
            try
            {
                var result = await dashboardRepository.DB_WEB_StateNodalMainCount_Select(M_FinancialYearID, M_MonthID, M_UserID, Flag);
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
                    res.Status = false;
                    return Ok(res);
                }
            }
            catch (Exception ex)
            {
                res.Code = Convert.ToInt32(HttpStatusCode.Conflict);
                res.Message = "System Error";
                res.Data = ex;
                res.Status = false;
                return Ok(res);
            }
        }

        [Authorize]
        [HttpPatch("Patch_DB_T_GrievanceRegistrationWiseActionRemarkStateNodal_Action")]
        public async Task<IActionResult> Patch_DB_T_GrievanceRegistrationWiseActionRemarkStateNodal_Action([FromForm] DB_T_GrievanceRegistrationWiseActionRemarkStateNodal_Action_Model obj_dB_T_GrievanceRegistrationWiseActionRemarkStateNodal_Action)
        {
            try
            {
                var result = await dashboardRepository.DB_T_GrievanceRegistrationWiseActionRemarkStateNodal_Action(obj_dB_T_GrievanceRegistrationWiseActionRemarkStateNodal_Action);
                if (result.Count > 0)
                {
                    foreach (var item in result)
                    {
                        if (item.Responsecode == 1)
                        {
                            if (obj_dB_T_GrievanceRegistrationWiseActionRemarkStateNodal_Action.ActionReportStateNodal != null)
                            {
                                if (!Directory.Exists(RootDir))
                                {
                                    Directory.CreateDirectory(RootDir);
                                }
                                if (!Directory.Exists(StateNodalReport))
                                {
                                    Directory.CreateDirectory(StateNodalReport);
                                }
                                // Convert base64 string to byte array
                                byte[] DocBytes = Convert.FromBase64String(obj_dB_T_GrievanceRegistrationWiseActionRemarkStateNodal_Action.ActionReportStateNodal);
                                var fileName = $"{obj_dB_T_GrievanceRegistrationWiseActionRemarkStateNodal_Action.T_GrievanceRegistrationID}.pdf";
                                var filePath = Path.Combine(Directory.GetCurrentDirectory(), StateNodalReport, fileName);
                                System.IO.File.WriteAllBytes(filePath, DocBytes);
                            }
                            res.Code = Convert.ToInt32(HttpStatusCode.OK);
                            res.Message = "ActionReportStateNodal Save Successfully";
                            res.Data = result;
                            res.Status = true;
                            return Ok(res);
                        }
                        else if (item.Responsecode == 2)
                        {
                            res.Code = Convert.ToInt32(HttpStatusCode.OK);
                            res.Message = "Record Not Exists For Update";
                            res.Data = result;
                            res.Status = false;
                            return Ok(res);
                        }
                    }
                    res.Code = Convert.ToInt32(HttpStatusCode.NotModified);
                    res.Message = "Something went to wrong";
                    res.Data = null;
                    res.Status = false;
                    return Ok(res);
                }
                else
                {
                    res.Code = Convert.ToInt32(HttpStatusCode.NotModified);
                    res.Message = "Something went to wrong";
                    res.Data = null;
                    res.Status = false;
                    return Ok(res);
                }

            }
            catch (Exception ex)
            {
                res.Code = Convert.ToInt32(HttpStatusCode.Conflict);
                res.Message = "System Error";
                res.Data = ex;
                res.Status = false;
                return Ok(res);
            }
        }
        
        [Authorize]
        [HttpGet("Get_DB_T_GrievanceRegistrationStateNodal_Select")]
        public async Task<IActionResult> Get_DB_T_GrievanceRegistrationStateNodal_Select(int M_FinancialYearID, int M_MonthID, DateTime? GrievanceDate, int M_IndicatorGrievanceAreaID, int M_DistrictID, int M_TalukaID, int M_IndicatorGrievanceTypeID, int M_StatusID, string ShowBy, string Flag, string Language, int M_UserID, int FromTop, int ToTop)
        {
            try
            {
                var result = await dashboardRepository.DB_T_GrievanceRegistrationStateNodal_Select(M_FinancialYearID, M_MonthID, GrievanceDate, M_IndicatorGrievanceAreaID, M_DistrictID, M_TalukaID, M_IndicatorGrievanceTypeID, M_StatusID, WebRootPath + "Upload/", ShowBy, Flag, Language, M_UserID, FromTop, ToTop);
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
                    res.Status = false;
                    return Ok(res);
                }
            }
            catch (Exception ex)
            {
                res.Code = Convert.ToInt32(HttpStatusCode.Conflict);
                res.Message = "System Error";
                res.Data = ex;
                res.Status = false;
                return Ok(res);
            }
        }
        #endregion


        [Authorize]
        [HttpGet("Get_DB_UserWiseGrievanceTrack_Select")]
        public async Task<IActionResult> Get_DB_UserWiseGrievanceTrack_Select( int T_GrievanceRegistrationID, int M_UserID)
        {
            try
            {
                var result = await dashboardRepository.DB_UserWiseGrievanceTrack_Select(T_GrievanceRegistrationID, M_UserID);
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
                    res.Status = false;
                    return Ok(res);
                }
            }
            catch (Exception ex)
            {
                res.Code = Convert.ToInt32(HttpStatusCode.Conflict);
                res.Message = "System Error";
                res.Data = ex;
                res.Status = false;
                return Ok(res);
            }
        }

        [Authorize]
        [HttpGet("Get_DB_GrievanceTypeWiseMainCount_Select")]
        public async Task<IActionResult> Get_DB_GrievanceTypeWiseMainCount_Select(int M_FinancialYearID, int M_MonthID, string Flag, int M_UserID)
        {
            try
            {
                var result = await dashboardRepository.DB_GrievanceTypeWiseMainCount_Select(M_FinancialYearID, M_MonthID, Flag, M_UserID);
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
                    res.Status = false;
                    return Ok(res);
                }
            }
            catch (Exception ex)
            {
                res.Code = Convert.ToInt32(HttpStatusCode.Conflict);
                res.Message = "System Error";
                res.Data = ex;
                res.Status = false;
                return Ok(res);
            }
        }

        #region T_GrievanceRegistration_Forward
        [Authorize]
        [HttpPatch("Patch_T_GrievanceRegistration_Forward")]
        public async Task<IActionResult> Patch_T_GrievanceRegistration_Forward([FromForm] T_GrievanceRegistration_Forward_Model obj_t_GrievanceRegistration_Forward)
        {
            try
            {
                var result = await dashboardRepository.T_GrievanceRegistration_Forward(obj_t_GrievanceRegistration_Forward);
                if (result.Count > 0)
                {
                    foreach (var item in result)
                    {
                        if (item.Responsecode == 1)
                        {
                            res.Code = Convert.ToInt32(HttpStatusCode.OK);
                            res.Message = "Forwarded Successfully";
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
                res.Code = Convert.ToInt32(HttpStatusCode.Conflict);
                res.Message = "System Error";
                res.Data = ex;
                res.Status = true;
                return Ok(res);
            }

        }

        #endregion


    }
}

