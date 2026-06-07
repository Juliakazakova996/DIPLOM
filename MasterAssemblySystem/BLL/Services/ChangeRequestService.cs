using System;
using System.Data;
using System.Data.SqlClient;
using MasterAssemblySystem.DAL;

namespace MasterAssemblySystem.BLL.Services
{
    public class ChangeRequestService
    {
        public DataTable GetPendingRequests()
        {
            string query = @"SELECT cr.request_id, o.name AS operation_name, cr.requested_norm, cr.reason, u.fio AS master_name, cr.created_at, cr.status
                             FROM ChangeRequests cr
                             JOIN TechRoutes tr ON cr.route_id = tr.route_id
                             JOIN Operations o ON tr.operation_id = o.operation_id
                             JOIN Users u ON cr.master_id = u.user_id
                             WHERE cr.status = N'Новый'
                             ORDER BY cr.created_at DESC";
            return DatabaseHelper.ExecuteQuery(query);
        }

        public void AddRequest(int routeId, decimal requestedNorm, string reason, int masterId)
        {
            string query = @"INSERT INTO ChangeRequests (route_id, requested_norm, reason, master_id, status, created_at) 
                             VALUES (@routeId, @requestedNorm, @reason, @masterId, N'Новый', GETDATE())";
            SqlParameter[] parameters = {
                new SqlParameter("@routeId", routeId),
                new SqlParameter("@requestedNorm", requestedNorm),
                new SqlParameter("@reason", reason),
                new SqlParameter("@masterId", masterId)
            };
            DatabaseHelper.ExecuteNonQuery(query, parameters);
        }

        public void ApproveRequest(int requestId)
        {
            using (var connection = DatabaseHelper.GetConnection())
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                        // Получаем route_id и requested_norm
                        string selectQuery = "SELECT route_id, requested_norm FROM ChangeRequests WHERE request_id = @requestId";
                        SqlParameter[] selectParams = { new SqlParameter("@requestId", requestId) };
                        DataTable dt = DatabaseHelper.ExecuteQuery(selectQuery, selectParams);
                        if (dt.Rows.Count == 0) throw new Exception("Запрос не найден");

                        int routeId = Convert.ToInt32(dt.Rows[0]["route_id"]);
                        decimal newNorm = Convert.ToDecimal(dt.Rows[0]["requested_norm"]);

                        // Обновляем норму в TechRoutes
                        string updateQuery = "UPDATE TechRoutes SET norm_hours = @newNorm WHERE route_id = @routeId";
                        SqlParameter[] updateParams = {
                            new SqlParameter("@newNorm", newNorm),
                            new SqlParameter("@routeId", routeId)
                        };
                        DatabaseHelper.ExecuteNonQuery(updateQuery, updateParams);

                        // Обновляем статус запроса
                        string updateRequestQuery = "UPDATE ChangeRequests SET status = N'Одобрен' WHERE request_id = @requestId";
                        SqlParameter[] updateRequestParams = { new SqlParameter("@requestId", requestId) };
                        DatabaseHelper.ExecuteNonQuery(updateRequestQuery, updateRequestParams);

                        transaction.Commit();
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        public void RejectRequest(int requestId, string comment)
        {
            string query = "UPDATE ChangeRequests SET status = N'Отклонён', admin_comment = @comment WHERE request_id = @requestId";
            SqlParameter[] parameters = {
                new SqlParameter("@comment", comment),
                new SqlParameter("@requestId", requestId)
            };
            DatabaseHelper.ExecuteNonQuery(query, parameters);
        }
    }
}
