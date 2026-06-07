using System;
using System.Data;
using System.Data.SqlClient;

namespace MasterAssemblySystem.BLL.Services
{
    public class AssemblyService
    {
        private string GetConnectionString()
        {
            return @"Server=LAPTOP-73SMOQ95\SQLEXPRESS;Database=MasterAssemblyDB;Integrated Security=True;";
        }

        // Получить отфильтрованные сборки
        public DataTable GetFilteredAssemblies(DateTime? dateFrom, DateTime? dateTo, string assemblyIndex, string orderNumber, string status)
        {
            string query = @"
                SELECT a.assembly_id, a.assembly_index, a.order_number, a.issue_date, a.status, 
                       a.planned_completion_date, a.actual_completion_date,
                       a.worker_id, w.fio AS worker_name
                FROM Assemblies a
                LEFT JOIN Workers w ON a.worker_id = w.worker_id
                WHERE 1=1";

            if (dateFrom.HasValue)
                query += " AND a.issue_date >= '" + dateFrom.Value.ToString("yyyy-MM-dd") + "'";

            if (dateTo.HasValue)
                query += " AND a.issue_date <= '" + dateTo.Value.ToString("yyyy-MM-dd") + "'";

            if (!string.IsNullOrEmpty(assemblyIndex))
                query += " AND a.assembly_index LIKE '%" + assemblyIndex + "%'";

            if (!string.IsNullOrEmpty(orderNumber))
                query += " AND a.order_number = '" + orderNumber + "'";

            if (!string.IsNullOrEmpty(status) && status != "Все")
                query += " AND a.status = N'" + status + "'";

            query += " ORDER BY a.issue_date DESC";

            using (SqlConnection conn = new SqlConnection(GetConnectionString()))
            {
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        // Получить все сборки
        public DataTable GetAllAssemblies()
        {
            string query = @"
                SELECT a.assembly_id, a.assembly_index, a.order_number, a.issue_date, a.status, 
                       a.planned_completion_date, a.actual_completion_date,
                       a.worker_id, w.fio AS worker_name
                FROM Assemblies a
                LEFT JOIN Workers w ON a.worker_id = w.worker_id
                ORDER BY a.issue_date DESC";

            using (SqlConnection conn = new SqlConnection(GetConnectionString()))
            {
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        // Добавить сборку
        public int AddAssembly(string assemblyIndex, string orderNumber, DateTime issueDate, string status, int? workerId)
        {
            string query = @"
                INSERT INTO Assemblies (assembly_index, order_number, issue_date, status, worker_id) 
                VALUES (@assemblyIndex, @orderNumber, @issueDate, @status, @workerId);
                SELECT SCOPE_IDENTITY();";

            using (SqlConnection conn = new SqlConnection(GetConnectionString()))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@assemblyIndex", assemblyIndex);
                    cmd.Parameters.AddWithValue("@orderNumber", orderNumber);
                    cmd.Parameters.AddWithValue("@issueDate", issueDate);
                    cmd.Parameters.AddWithValue("@status", status);
                    cmd.Parameters.AddWithValue("@workerId", (object)workerId ?? DBNull.Value);
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        // Получить детали сборки
        public DataTable GetAssemblyParts(int assemblyId)
        {
            string query = @"
                SELECT ap.id, ap.part_id, p.part_number, p.name AS part_name, p.material, ap.required_quantity
                FROM AssemblyParts ap
                JOIN Parts p ON ap.part_id = p.part_id
                WHERE ap.assembly_id = @assemblyId";

            using (SqlConnection conn = new SqlConnection(GetConnectionString()))
            {
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                da.SelectCommand.Parameters.AddWithValue("@assemblyId", assemblyId);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        // Получить техмаршрут детали со статусом
        public DataTable GetTechRouteWithStatus(int assemblyId, int partId)
        {
            string query = @"
                SELECT tr.route_id, tr.operation_order, o.name AS operation_name, tr.norm_hours, tr.required_rank,
                       el.execution_date, w.fio AS worker_name,
                       CASE WHEN el.log_id IS NOT NULL THEN N'Выполнена' ELSE N'Не выполнена' END AS status
                FROM TechRoutes tr
                JOIN Operations o ON tr.operation_id = o.operation_id
                LEFT JOIN ExecutionLog el ON el.part_id = tr.part_id AND el.operation_id = tr.operation_id AND el.assembly_id = @assemblyId
                LEFT JOIN Workers w ON el.worker_id = w.worker_id
                WHERE tr.part_id = @partId
                ORDER BY tr.operation_order";

            using (SqlConnection conn = new SqlConnection(GetConnectionString()))
            {
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                da.SelectCommand.Parameters.AddWithValue("@assemblyId", assemblyId);
                da.SelectCommand.Parameters.AddWithValue("@partId", partId);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        // Получить ожидающие операции
        public DataTable GetPendingOperations(int assemblyId, int partId)
        {
            string query = @"
                SELECT tr.route_id, tr.operation_id, o.name AS operation_name, tr.norm_hours
                FROM TechRoutes tr
                JOIN Operations o ON tr.operation_id = o.operation_id
                WHERE tr.part_id = @partId
                  AND NOT EXISTS (SELECT 1 FROM ExecutionLog el 
                                  WHERE el.assembly_id = @assemblyId 
                                    AND el.part_id = tr.part_id 
                                    AND el.operation_id = tr.operation_id)
                ORDER BY tr.operation_order";

            using (SqlConnection conn = new SqlConnection(GetConnectionString()))
            {
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                da.SelectCommand.Parameters.AddWithValue("@assemblyId", assemblyId);
                da.SelectCommand.Parameters.AddWithValue("@partId", partId);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        // Отметить выполнение операции
        public (bool Success, string Message) CompleteOperation(int assemblyId, int partId, int operationId, int workerId)
        {
            try
            {
                // Получаем норму времени
                string getNormQuery = "SELECT norm_hours FROM TechRoutes WHERE part_id = @partId AND operation_id = @operationId";
                decimal normHours = 0;

                using (SqlConnection conn = new SqlConnection(GetConnectionString()))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(getNormQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@partId", partId);
                        cmd.Parameters.AddWithValue("@operationId", operationId);
                        normHours = Convert.ToDecimal(cmd.ExecuteScalar());
                    }
                }

                // Добавляем запись в журнал
                string insertQuery = @"
                    INSERT INTO ExecutionLog (assembly_id, part_id, operation_id, worker_id, execution_date, norm_hours_applied) 
                    VALUES (@assemblyId, @partId, @operationId, @workerId, GETDATE(), @normHours)";

                using (SqlConnection conn = new SqlConnection(GetConnectionString()))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(insertQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@assemblyId", assemblyId);
                        cmd.Parameters.AddWithValue("@partId", partId);
                        cmd.Parameters.AddWithValue("@operationId", operationId);
                        cmd.Parameters.AddWithValue("@workerId", workerId);
                        cmd.Parameters.AddWithValue("@normHours", normHours);
                        cmd.ExecuteNonQuery();
                    }
                }

                // Обновляем часы рабочего
                string updateWorkerQuery = "UPDATE Workers SET actual_hours = actual_hours + @normHours WHERE worker_id = @workerId";

                using (SqlConnection conn = new SqlConnection(GetConnectionString()))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(updateWorkerQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@normHours", normHours);
                        cmd.Parameters.AddWithValue("@workerId", workerId);
                        cmd.ExecuteNonQuery();
                    }
                }

                return (true, "Операция выполнена");
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }

        // Назначить рабочего на сборку
        public void AssignWorkerToAssembly(int assemblyId, int workerId)
        {
            string query = "UPDATE Assemblies SET worker_id = @workerId WHERE assembly_id = @assemblyId";

            using (SqlConnection conn = new SqlConnection(GetConnectionString()))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@workerId", workerId);
                    cmd.Parameters.AddWithValue("@assemblyId", assemblyId);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // Обновить статус сборки
        public void UpdateAssemblyStatus(int assemblyId, string status, DateTime? actualCompletionDate = null)
        {
            string query = "UPDATE Assemblies SET status = @status, actual_completion_date = @actualCompletionDate WHERE assembly_id = @assemblyId";

            using (SqlConnection conn = new SqlConnection(GetConnectionString()))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@status", status);
                    cmd.Parameters.AddWithValue("@actualCompletionDate", (object)actualCompletionDate ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@assemblyId", assemblyId);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // Добавить деталь в сборку
        public void AddPartToAssembly(int assemblyId, int partId, int quantity)
        {
            string query = "INSERT INTO AssemblyParts (assembly_id, part_id, required_quantity) VALUES (@assemblyId, @partId, @quantity)";

            using (SqlConnection conn = new SqlConnection(GetConnectionString()))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@assemblyId", assemblyId);
                    cmd.Parameters.AddWithValue("@partId", partId);
                    cmd.Parameters.AddWithValue("@quantity", quantity);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // Получить все детали
        public DataTable GetAllParts()
        {
            string query = "SELECT part_id, part_number, name, material FROM Parts ORDER BY name";

            using (SqlConnection conn = new SqlConnection(GetConnectionString()))
            {
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        // Получить статус детали в сборке
        public DataTable GetPartStatus(int assemblyId, int partId)
        {
            string query = @"
                SELECT status 
                FROM AssemblyParts 
                WHERE assembly_id = @assemblyId AND part_id = @partId";

            using (SqlConnection conn = new SqlConnection(GetConnectionString()))
            {
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                da.SelectCommand.Parameters.AddWithValue("@assemblyId", assemblyId);
                da.SelectCommand.Parameters.AddWithValue("@partId", partId);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        // Обновить количество детали в сборке
        public void UpdatePartQuantity(int assemblyId, int partId, int newQuantity)
        {
            string query = @"
                UPDATE AssemblyParts 
                SET required_quantity = @quantity 
                WHERE assembly_id = @assemblyId AND part_id = @partId";

            using (SqlConnection conn = new SqlConnection(GetConnectionString()))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@quantity", newQuantity);
                    cmd.Parameters.AddWithValue("@assemblyId", assemblyId);
                    cmd.Parameters.AddWithValue("@partId", partId);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // Обновить статус детали в сборке
        public void UpdatePartStatus(int assemblyId, int partId, string status)
        {
            string query = @"
                UPDATE AssemblyParts 
                SET status = @status 
                WHERE assembly_id = @assemblyId AND part_id = @partId";

            using (SqlConnection conn = new SqlConnection(GetConnectionString()))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@status", status);
                    cmd.Parameters.AddWithValue("@assemblyId", assemblyId);
                    cmd.Parameters.AddWithValue("@partId", partId);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // Удалить деталь из сборки
        public void RemovePartFromAssembly(int assemblyId, int partId)
        {
            using (SqlConnection conn = new SqlConnection(GetConnectionString()))
            {
                conn.Open();
                using (SqlTransaction transaction = conn.BeginTransaction())
                {
                    try
                    {
                        // 1. Удаляем все выполнения операций для этой детали
                        string deleteOperationsQuery = @"
                            DELETE FROM ExecutionLog 
                            WHERE assembly_id = @assemblyId AND part_id = @partId";

                        using (SqlCommand cmd = new SqlCommand(deleteOperationsQuery, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@assemblyId", assemblyId);
                            cmd.Parameters.AddWithValue("@partId", partId);
                            cmd.ExecuteNonQuery();
                        }

                        // 2. Удаляем связь детали со сборкой
                        string deletePartQuery = @"
                            DELETE FROM AssemblyParts 
                            WHERE assembly_id = @assemblyId AND part_id = @partId";

                        using (SqlCommand cmd = new SqlCommand(deletePartQuery, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@assemblyId", assemblyId);
                            cmd.Parameters.AddWithValue("@partId", partId);
                            cmd.ExecuteNonQuery();
                        }

                        transaction.Commit();
                    }
                    catch (Exception)
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }
    }
}