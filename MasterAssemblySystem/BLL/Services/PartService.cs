using MasterAssemblySystem.DAL;
using System;
using System.Data;
using System.Data.SqlClient;

namespace MasterAssemblySystem.BLL.Services
{
    public class PartService
    {
        public DataTable GetAllParts()
        {
            string query = "SELECT part_id, part_number, name, material FROM Parts ORDER BY name";
            return DatabaseHelper.ExecuteQuery(query);
        }

        public DataTable GetProducts()
        {
            string query = "SELECT product_id, product_number, name FROM Products ORDER BY name";
            return DatabaseHelper.ExecuteQuery(query);
        }

        public DataTable GetProductParts(int productId)
        {
            string query = @"SELECT p.part_id, p.part_number, p.name, p.material, pp.quantity
                             FROM ProductParts pp
                             JOIN Parts p ON pp.part_id = p.part_id
                             WHERE pp.product_id = @productId";
            SqlParameter[] parameters = { new SqlParameter("@productId", productId) };
            return DatabaseHelper.ExecuteQuery(query, parameters);
        }

        public DataTable GetTechRoute(int partId)
        {
            string query = @"SELECT tr.route_id, tr.operation_order, o.name AS operation_name, tr.norm_hours, tr.required_rank
                             FROM TechRoutes tr
                             JOIN Operations o ON tr.operation_id = o.operation_id
                             WHERE tr.part_id = @partId
                             ORDER BY tr.operation_order";
            SqlParameter[] parameters = { new SqlParameter("@partId", partId) };
            return DatabaseHelper.ExecuteQuery(query, parameters);
        }

        public void AddPart(string partNumber, string name, string material)
        {
            string query = "INSERT INTO Parts (part_number, name, material) VALUES (@partNumber, @name, @material)";
            SqlParameter[] parameters = {
                new SqlParameter("@partNumber", partNumber),
                new SqlParameter("@name", name),
                new SqlParameter("@material", (object)material ?? DBNull.Value)
            };
            DatabaseHelper.ExecuteNonQuery(query, parameters);
        }

        public void UpdatePart(int partId, string partNumber, string name, string material)
        {
            string query = "UPDATE Parts SET part_number = @partNumber, name = @name, material = @material WHERE part_id = @partId";
            SqlParameter[] parameters = {
                new SqlParameter("@partNumber", partNumber),
                new SqlParameter("@name", name),
                new SqlParameter("@material", (object)material ?? DBNull.Value),
                new SqlParameter("@partId", partId)
            };
            DatabaseHelper.ExecuteNonQuery(query, parameters);
        }

        public void DeletePart(int partId)
        {
            string query = "DELETE FROM Parts WHERE part_id = @partId";
            SqlParameter[] parameters = { new SqlParameter("@partId", partId) };
            DatabaseHelper.ExecuteNonQuery(query, parameters);
        }

        public void AddTechRoute(int partId, int operationOrder, int operationId, decimal normHours, int requiredRank)
        {
            string query = @"INSERT INTO TechRoutes (part_id, operation_order, operation_id, norm_hours, required_rank) 
                             VALUES (@partId, @operationOrder, @operationId, @normHours, @requiredRank)";
            SqlParameter[] parameters = {
                new SqlParameter("@partId", partId),
                new SqlParameter("@operationOrder", operationOrder),
                new SqlParameter("@operationId", operationId),
                new SqlParameter("@normHours", normHours),
                new SqlParameter("@requiredRank", requiredRank)
            };
            DatabaseHelper.ExecuteNonQuery(query, parameters);
        }

        public void DeleteTechRoute(int routeId)
        {
            string query = "DELETE FROM TechRoutes WHERE route_id = @routeId";
            SqlParameter[] parameters = { new SqlParameter("@routeId", routeId) };
            DatabaseHelper.ExecuteNonQuery(query, parameters);
        }

        public void UpdateTechRouteOrder(int routeId, int newOrder)
        {
            string query = "UPDATE TechRoutes SET operation_order = @newOrder WHERE route_id = @routeId";
            SqlParameter[] parameters = {
                new SqlParameter("@newOrder", newOrder),
                new SqlParameter("@routeId", routeId)
            };
            DatabaseHelper.ExecuteNonQuery(query, parameters);
        }
    }
}