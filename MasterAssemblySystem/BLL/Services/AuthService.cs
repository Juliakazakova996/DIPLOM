using System;
using System.Data;
using System.Data.SqlClient;
using MasterAssemblySystem.DAL;
using MasterAssemblySystem.Helpers;

namespace MasterAssemblySystem.BLL.Services
{
    public class AuthService
    {
        public (bool Success, int UserId, string UserFio, string Role, string Message) Authenticate(string login, string password)
        {
            try
            {
                string passwordHash = PasswordHelper.HashPassword(password);

                SqlParameter[] parameters = {
                    new SqlParameter("@login", login),
                    new SqlParameter("@password_hash", passwordHash)
                };

                DataTable result = DatabaseHelper.ExecuteStoredProcedure("sp_AuthenticateUser", parameters);

                if (result.Rows.Count > 0)
                {
                    DataRow row = result.Rows[0];
                    return (true, Convert.ToInt32(row["user_id"]), row["fio"].ToString(), row["role"].ToString(), "Успешный вход");
                }
                return (false, 0, "", "", "Неверный логин или пароль");
            }
            catch (Exception ex)
            {
                return (false, 0, "", "", $"Ошибка: {ex.Message}");
            }
        }
    }
}
