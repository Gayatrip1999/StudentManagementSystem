using AspNetCore.Reporting;
using BOL.Model;
using DAL.Repository.Interface;
using Microsoft.AspNetCore.Mvc;
using NHM_API.Responses;
using System.Net;

namespace NHM_API.Controllers
{
    public class ReportController : Controller
    {
        private readonly IReportRepositories _reportRepositories;
        private readonly IWebHostEnvironment _webHostEnvironment;
        RequestResponse res;
        public ReportController(IReportRepositories reportRepositories, IWebHostEnvironment webHostEnvironment)
        {
            _reportRepositories = reportRepositories;
            _webHostEnvironment = webHostEnvironment;
            res = new RequestResponse();
        }


        //[HttpGet("Get_RM_M_ApplicantRegister_Select")]
        //public async Task<IActionResult> Get_RM_M_ApplicantRegister_Select(int M_ApplicantRegisterID)
        //{
        //    try
        //    {
        //        string mimtype = "";
        //        int extention = 1;
        //        var path = $"wwwroot\\Reports\\Certificate.rdlc";
        //        Dictionary<string, string> parameter = new Dictionary<string, string>();
        //        var result = await _reportRepositories.RM_M_ApplicantRegister_Select(M_ApplicantRegisterID);
        //        LocalReport localReport = new LocalReport(path);
        //        localReport.AddDataSource("DataSet1", result);
        //        var ReortResult = localReport.Execute(RenderType.Pdf, extention, parameter, mimtype);
        //        if (result.Count > 0)
        //        {
        //            foreach (var item in result)
        //            {
        //                return File(ReortResult.MainStream, "application/pdf", item.ApplicantCode + "_Certificate.pdf");
        //            }
        //        }                
        //        return File(ReortResult.MainStream, "application/pdf", "_Certificate.pdf");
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
    }
}
