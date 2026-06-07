using MasterAssemblySystem.DAL;
using System;
using System.Data;
using System.Data.SqlClient;

namespace MasterAssemblySystem.BLL.Services
{
    public class OperationService
    {
        public DataTable GetAllOperations()
        {
            string query = "SELECT operation_id, name, default_norm_hours, description FROM Operations ORDER BY name";
            return DatabaseHelper.ExecuteQuery(query);
        }

        public void AddOperation(string name, decimal defaultNormHours, string description)
        {
            string query = "INSERT INTO Operations (name, default_norm_hours, description) VALUES (@name, @defaultNormHours, @description)";
            SqlParameter[] parameters = {
                new SqlParameter("@name", name),
                new SqlParameter("@defaultNormHours", defaultNormHours),
                new SqlParameter("@description", (object)description ?? DBNull.Value)
            };
            DatabaseHelper.ExecuteNonQuery(query, parameters);
        }

        public void UpdateOperation(int operationId, string name, decimal defaultNormHours, string description)
        {
            string query = "UPDATE Operations SET name = @name, default_norm_hours = @defaultNormHours, description = @description WHERE operation_id = @operationId";
            SqlParameter[] parameters = {
                new SqlParameter("@name", name),
                new SqlParameter("@defaultNormHours", defaultNormHours),
                new SqlParameter("@description", (object)description ?? DBNull.Value),
                new SqlParameter("@operationId", operationId)
            };
            DatabaseHelper.ExecuteNonQuery(query, parameters);
        }

        public void DeleteOperation(int operationId)
        {
            string query = "DELETE FROM Operations WHERE operation_id = @operationId";
            SqlParameter[] parameters = { new SqlParameter("@operationId", operationId) };
            DatabaseHelper.ExecuteNonQuery(query, parameters);
        }
    }
}
