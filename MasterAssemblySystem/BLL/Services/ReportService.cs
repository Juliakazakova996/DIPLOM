using System;
using System.Data;
using System.Data.SqlClient;
using MasterAssemblySystem.DAL;

namespace MasterAssemblySystem.BLL.Services
{
    public class ReportService
    {
        public DataTable GetWorkerReport(int month, int year)
        {
            SqlParameter[] parameters = {
                new SqlParameter("@month", month),
                new SqlParameter("@year", year)
            };
            return DatabaseHelper.ExecuteStoredProcedure("sp_GetWorkerReport", parameters);
        }

        public DataTable GetAssemblyReport(DateTime? dateFrom, DateTime? dateTo)
        {
            SqlParameter[] parameters = {
                new SqlParameter("@date_from", (object)dateFrom ?? DBNull.Value),
                new SqlParameter("@date_to", (object)dateTo ?? DBNull.Value)
            };
            return DatabaseHelper.ExecuteStoredProcedure("sp_GetAssemblyReport", parameters);
        }
    }
}