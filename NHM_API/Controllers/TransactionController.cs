using BOL.Model;
using DAL.Context;
using DAL.Repository.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using NHM_API.Responses;
using System;
using System.Globalization;
using System.Net;
using System.Net.Http.Headers;
using System.Security.Policy;
using System.Text;
using BasicHeaderAuthentication.AspNetCore;
using IHostingEnvironment = Microsoft.AspNetCore.Hosting.IHostingEnvironment;
using System.Net.Http;
using System.Data;
using System.ServiceModel.Channels;
using Microsoft.AspNetCore.Cors;

namespace NHM_API.Controllers
{
  
    [Route("Transaction")]
    [ApiController]
    public class TransactionController : Controller
    {
        private readonly string RootDir = "wwwroot\\Upload\\";
        private readonly string NationalityProof = "wwwroot\\Upload\\NationalityProof\\";
        private readonly string SigningAuthorityLetter = "wwwroot\\Upload\\SigningAuthorityLetter\\";
        private readonly string Documents = "wwwroot\\Upload\\Document_" + DateTime.Now.Year.ToString() + "\\";
        private readonly string ApplicantForm = "wwwroot\\Upload\\ApplicantForm_" + DateTime.Now.Year.ToString() + "\\";
        private readonly string SitePhoto = "wwwroot\\Upload\\SitePhoto_" + DateTime.Now.Year.ToString() + "\\";
        private IConfiguration config;
        private readonly IHostingEnvironment hostingEnvironment;
        private readonly ITransactionRepository transactionRepository;
        private readonly string WebRootPath;
        RequestResponse res;
        CultureInfo provider = CultureInfo.InvariantCulture;

        public TransactionController(IConfiguration _config, ITransactionRepository _transactionRepository, IHostingEnvironment _hostingEnvironment)
        {
            res = new RequestResponse();
            this.transactionRepository = _transactionRepository;
            this.hostingEnvironment = _hostingEnvironment;
            this.config = _config;
            WebRootPath = _hostingEnvironment.WebRootPath;
        }

        #region T_GrievanceRegistration

        [HttpPost("Post_T_GrievanceRegistration_Insert")]
        public async Task<IActionResult> Post_T_GrievanceRegistration_Insert([FromForm] T_GrievanceRegistration_Insert_Model objT_GrievanceRegistration_Insert_Model)
        {
            try
            {
                var result = await transactionRepository.T_GrievanceRegistration_Insert(objT_GrievanceRegistration_Insert_Model);
                if (result.Count > 0)
                {
                    foreach (var item in result)
                    {
                        if (item.Responsecode == 1)
                        {
                            res.Code = Convert.ToInt32(HttpStatusCode.OK);
                            res.Message = "Grievance Registration Insert Successfully";
                            res.Data = result;
                            res.Status = true;
                            return Ok(res);
                        }
                        else if (item.Responsecode == 2)
                        {
                            res.Code = Convert.ToInt32(HttpStatusCode.OK);
                            res.Message = "Record Already Exists";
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
                res.Code = Convert.ToInt32(HttpStatusCode.NotFound);
                res.Message = "System Error";
                res.Data = ex;
                res.Status = false;
                return Ok(res);
            }

        }


        //[Authorize]
        //[HttpGet("Get_M_ApplicantRegister_Select")]
        //public async Task<IActionResult> Get_M_ApplicantRegister_Select(int M_FinancialYearID, int M_MonthID, int M_ApplicantRegisterID, int M_UserID, string Flag)
        //{
        //    try
        //    {
        //        var result = await transactionRepository.M_ApplicantRegister_Select(M_FinancialYearID, M_MonthID, M_ApplicantRegisterID, WebRootPath + "Upload/", M_UserID, Flag);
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
        //            res.Code = Convert.ToInt32(HttpStatusCode.OK);
        //            res.Message = "Record Not Found";
        //            res.Data = result;
        //            res.Status = false;
        //            return Ok(res);
        //        }

        //    }
        //    catch (Exception ex)
        //    {
        //        res.Code = Convert.ToInt32(HttpStatusCode.NotFound);
        //        res.Message = "System Error";
        //        res.Data = ex;
        //        res.Status = false;
        //        return Ok(res);
        //    }

        //}

        #endregion




    }
}
