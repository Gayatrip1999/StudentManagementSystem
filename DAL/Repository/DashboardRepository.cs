using BOL.Model;
using DAL.Context;
using DAL.Repository.Interface;
using Dapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repository
{
    public class DashboardRepository : IDashboardRepository
    {
        private readonly DapperContext context;
        public DashboardRepository(DapperContext _context)
        {
            this.context = _context;
        }

        public async Task<List<DB_GrievanceTypeWiseMainCount_Select_Model>> DB_GrievanceTypeWiseMainCount_Select(int M_FinancialYearID, int M_MonthID, string Flag, int M_UserID)
        {
            var SP = "DB_GrievanceTypeWiseMainCount_Select";
            using (var connection = context.CreateConnection)
            {
                var result = await connection.QueryAsync<DB_GrievanceTypeWiseMainCount_Select_Model>(SP,
                    new
                    {
                        M_FinancialYearID = M_FinancialYearID,
                        M_MonthID = M_MonthID,
                        Flag = Flag,
                        M_UserID = M_UserID,
                    }, commandType: CommandType.StoredProcedure);

                return result.ToList();
            }
        }

        public async Task<List<ResponsesCode_Validation>> DB_T_GrievanceRegistrationEscalated_Action(DB_T_GrievanceRegistrationEscalated_Action_Model obj_dB_T_GrievanceRegistrationEscalated_Action)
        {
            var sp = "DB_T_GrievanceRegistrationEscalated_Action";
            using (var connection = context.CreateConnection)
            {
                var result = await connection.QueryAsync<ResponsesCode_Validation>(sp, obj_dB_T_GrievanceRegistrationEscalated_Action
                    , commandType: CommandType.StoredProcedure);
                return result.ToList();
            }
        }

        public async Task<List<DB_T_GrievanceRegistrationStateNodal_Select_Model>> DB_T_GrievanceRegistrationStateNodal_Select(int M_FinancialYearID, int M_MonthID, DateTime? GrievanceDate, int M_IndicatorGrievanceAreaID, int M_DistrictID, int M_TalukaID, int M_IndicatorGrievanceTypeID, int M_StatusID, string PhotoPath, string ShowBy, string Flag, string Language, int M_UserID, int FromTop, int ToTop)
        {
            var SP = "DB_T_GrievanceRegistrationStateNodal_Select";
            using (var connection = context.CreateConnection)
            {
                var result = await connection.QueryAsync<DB_T_GrievanceRegistrationStateNodal_Select_Model>(SP,
                    new
                    {
                        M_FinancialYearID = M_FinancialYearID,
                        M_MonthID = M_MonthID,
                        GrievanceDate = GrievanceDate,
                        M_IndicatorGrievanceAreaID = M_IndicatorGrievanceAreaID,
                        M_DistrictID = M_DistrictID,
                        M_TalukaID = M_TalukaID,
                        M_IndicatorGrievanceTypeID = M_IndicatorGrievanceTypeID,
                        M_StatusID = M_StatusID,
                        PhotoPath = PhotoPath,
                        ShowBy = ShowBy,
                        Flag = Flag,
                        Language = Language,
                        M_UserID = M_UserID,
                        FromTop = FromTop,
                        ToTop = ToTop,

                    }, commandType: CommandType.StoredProcedure);

                return result.ToList();
            }
        }

        public async Task<List<ResponsesCode_Validation>> DB_T_GrievanceRegistrationWiseActionRemarkStateNodal_Action(DB_T_GrievanceRegistrationWiseActionRemarkStateNodal_Action_Model obj_dB_T_GrievanceRegistrationWiseActionRemarkStateNodal_Action)
        {
            var sp = "DB_T_GrievanceRegistrationWiseActionRemarkStateNodal_Action";
            using (var connection = context.CreateConnection)
            {
                var result = await connection.QueryAsync<ResponsesCode_Validation>(sp, obj_dB_T_GrievanceRegistrationWiseActionRemarkStateNodal_Action
                    , commandType: CommandType.StoredProcedure);
                return result.ToList();
            }
        }

        public async Task<List<ResponsesCode_Validation>> DB_T_GrievanceRegistrationWiseReport_Action(DB_T_GrievanceRegistrationWiseReport_Action_Model obj_dB_T_GrievanceRegistrationWiseReport_Action)
        {
            var sp = "DB_T_GrievanceRegistrationWiseReport_Action";
            using (var connection = context.CreateConnection)
            {
                var result = await connection.QueryAsync<ResponsesCode_Validation>(sp, obj_dB_T_GrievanceRegistrationWiseReport_Action
                    , commandType: CommandType.StoredProcedure);
                return result.ToList();
            }
        }

        public async Task<List<ResponsesCode_Validation>> DB_T_GrievanceRegistrationWiseSiteVisit_Action(DB_T_GrievanceRegistrationWiseSiteVisit_Action_Model obj_dB_T_GrievanceRegistrationWiseSiteVisit_Action)
        {
            var sp = "DB_T_GrievanceRegistrationWiseSiteVisit_Action";
            using (var connection = context.CreateConnection)
            {
                var result = await connection.QueryAsync<ResponsesCode_Validation>(sp, obj_dB_T_GrievanceRegistrationWiseSiteVisit_Action
                    , commandType: CommandType.StoredProcedure);
                return result.ToList();
            }
        }

        public async Task<List<DB_T_GrievanceRegistration_Select_Model>> DB_T_GrievanceRegistration_Select(int M_FinancialYearID, int M_MonthID, DateTime? GrievanceDate, int M_IndicatorGrievanceAreaID, int M_DistrictID, int M_TalukaID, int M_IndicatorGrievanceTypeID, int M_StatusID, string PhotoPath, string ShowBy, string Flag, string Language, int M_UserID, int FromTop, int ToTop)
        {
            var SP = "DB_T_GrievanceRegistration_Select";
            using (var connection = context.CreateConnection)
            {
                var result = await connection.QueryAsync<DB_T_GrievanceRegistration_Select_Model>(SP,
                    new
                    {
                        M_FinancialYearID = M_FinancialYearID,
                        M_MonthID = M_MonthID,
                        GrievanceDate = GrievanceDate,
                        M_IndicatorGrievanceAreaID = M_IndicatorGrievanceAreaID,
                        M_DistrictID = M_DistrictID,
                        M_TalukaID = M_TalukaID,
                        M_IndicatorGrievanceTypeID = M_IndicatorGrievanceTypeID,
                        M_StatusID = M_StatusID,
                        PhotoPath = PhotoPath,
                        ShowBy = ShowBy,
                        Flag = Flag,
                        Language = Language,
                        M_UserID = M_UserID,
                        FromTop = FromTop,
                        ToTop = ToTop,

                    }, commandType: CommandType.StoredProcedure);

                return result.ToList();
            }
        }

        public async Task<List<ResponsesCode_Validation>> DB_T_GrievanceTransfer_Action(DB_T_GrievanceTransfer_Action_Model obj_dB_T_GrievanceTransfer_Action)
        {
            var sp = "DB_T_GrievanceTransfer_Action";
            using (var connection = context.CreateConnection)
            {
                var result = await connection.QueryAsync<ResponsesCode_Validation>(sp, obj_dB_T_GrievanceTransfer_Action
                   , commandType: CommandType.StoredProcedure);

                return result.ToList();
            }
        }

        public async Task<List<ResponsesCode_Validation>> DB_UserWiseGrievanceStatusFeedback_Action(DB_UserWiseGrievanceStatusFeedback_Action_Model obj_dB_UserWiseGrievanceStatusFeedback_Action)
        {
            var sp = "DB_UserWiseGrievanceStatusFeedback_Action";
            using (var connection = context.CreateConnection)
            {
                var result = await connection.QueryAsync<ResponsesCode_Validation>(sp, obj_dB_UserWiseGrievanceStatusFeedback_Action
                    , commandType: CommandType.StoredProcedure);
                return result.ToList();
            }
        }

        public async Task<List<DB_UserWiseGrievanceStatus_Select_Model>> DB_UserWiseGrievanceStatus_Select(DateTime? GrievanceDate, int M_IndicatorGrievanceTypeID, int M_StatusID, string PhotoPath, string Flag, string Language, int M_UserID, int FromTop, int ToTop)
        {
            var SP = "DB_UserWiseGrievanceStatus_Select";
            using (var connection = context.CreateConnection)
            {
                var result = await connection.QueryAsync<DB_UserWiseGrievanceStatus_Select_Model>(SP,
                    new
                    {
                        GrievanceDate = GrievanceDate,
                        M_IndicatorGrievanceTypeID = M_IndicatorGrievanceTypeID,
                        M_StatusID = M_StatusID,
                        PhotoPath = PhotoPath,
                        Flag = Flag,
                        Language = Language,
                        M_UserID = M_UserID,
                        FromTop = FromTop,
                        ToTop = ToTop,

                    }, commandType: CommandType.StoredProcedure);

                return result.ToList();
            }
        }

        public async Task<List<DB_UserWiseGrievanceTrack_Select_Model>> DB_UserWiseGrievanceTrack_Select(int T_GrievanceRegistrationID, int M_UserID)
        {
            var SP = "DB_UserWiseGrievanceTrack_Select";
            using (var connection = context.CreateConnection)
            {
                var result = await connection.QueryAsync<DB_UserWiseGrievanceTrack_Select_Model>(SP,
                    new
                    {
                        T_GrievanceRegistrationID = T_GrievanceRegistrationID,
                        M_UserID = M_UserID
                    }, commandType: CommandType.StoredProcedure);

                return result.ToList();
            }
        }

        public async Task<List<DB_WEB_MainCount_Select_Model>> DB_WEB_MainCount_Select(int M_FinancialYearID, int M_MonthID, int M_UserID, string Flag)
        {
            var SP = "DB_WEB_MainCount_Select";
            using (var connection = context.CreateConnection)
            {
                var result = await connection.QueryAsync<DB_WEB_MainCount_Select_Model>(SP,
                    new
                    {
                        M_FinancialYearID = M_FinancialYearID,
                        M_MonthID = M_MonthID,
                        M_UserID = M_UserID,
                        Flag = Flag

                    }, commandType: CommandType.StoredProcedure);

                return result.ToList();
            }
        }

        public async Task<List<DB_WEB_StateNodalMainCount_Select_Model>> DB_WEB_StateNodalMainCount_Select(int M_FinancialYearID, int M_MonthID, int M_UserID, string Flag)
        {
            var SP = "DB_WEB_StateNodalMainCount_Select";
            using (var connection = context.CreateConnection)
            {
                var result = await connection.QueryAsync<DB_WEB_StateNodalMainCount_Select_Model>(SP,
                    new
                    {
                        M_FinancialYearID = M_FinancialYearID,
                        M_MonthID = M_MonthID,
                        M_UserID = M_UserID,
                        Flag = Flag

                    }, commandType: CommandType.StoredProcedure);

                return result.ToList();
            }
        }

        #region T_GrievanceRegistration_Forward
        public async Task<List<ResponsesCode_Validation>> T_GrievanceRegistration_Forward(T_GrievanceRegistration_Forward_Model obj_t_GrievanceRegistration_Forward)
        {
            var sp = "T_GrievanceRegistration_Forward";
            using (var connection = context.CreateConnection)
            {
                var result = await connection.QueryAsync<ResponsesCode_Validation>(sp, obj_t_GrievanceRegistration_Forward
                    , commandType: CommandType.StoredProcedure);
                return result.ToList();
            }
        }
        #endregion

    }
}
