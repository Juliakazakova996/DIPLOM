using System.Data;
using System.Data.SqlClient;
using MasterAssemblySystem.DAL;

namespace MasterAssemblySystem.BLL.Services
{
    public class WorkerService
    {
        private string GetConnectionString()
        {
            return @"Server=LAPTOP-73SMOQ95\SQLEXPRESS;Database=MasterAssemblyDB;Integrated Security=True;";
        }

        public DataTable GetAllWorkers()
        {
            string query = "SELECT worker_id, fio, rank, monthly_plan_hours, actual_hours, is_active FROM Workers ORDER BY fio";

            using (SqlConnection conn = new SqlConnection(GetConnectionString()))
            {
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public DataTable GetActiveWorkers()
        {
            string query = "SELECT worker_id, fio, rank, monthly_plan_hours, actual_hours FROM Workers WHERE is_active = 1 ORDER BY fio";

            using (SqlConnection conn = new SqlConnection(GetConnectionString()))
            {
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public void AddWorker(string fio, int rank, decimal monthlyPlanHours)
        {
            string query = "INSERT INTO Workers (fio, rank, monthly_plan_hours, actual_hours, is_active) VALUES (@fio, @rank, @monthlyPlanHours, 0, 1)";

            using (SqlConnection conn = new SqlConnection(GetConnectionString()))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@fio", fio);
                    cmd.Parameters.AddWithValue("@rank", rank);
                    cmd.Parameters.AddWithValue("@monthlyPlanHours", monthlyPlanHours);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void UpdateWorker(int workerId, string fio, int rank, decimal monthlyPlanHours)
        {
            string query = "UPDATE Workers SET fio = @fio, rank = @rank, monthly_plan_hours = @monthlyPlanHours WHERE worker_id = @workerId";

            using (SqlConnection conn = new SqlConnection(GetConnectionString()))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@fio", fio);
                    cmd.Parameters.AddWithValue("@rank", rank);
                    cmd.Parameters.AddWithValue("@monthlyPlanHours", monthlyPlanHours);
                    cmd.Parameters.AddWithValue("@workerId", workerId);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void DeleteWorker(int workerId)
        {
            // Меняем is_active на противоположное (0->1, 1->0)
            string query = "UPDATE Workers SET is_active = CASE WHEN is_active = 1 THEN 0 ELSE 1 END WHERE worker_id = @workerId";

            using (SqlConnection conn = new SqlConnection(GetConnectionString()))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@workerId", workerId);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}