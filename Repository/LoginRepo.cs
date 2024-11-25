using DAL;
using Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Types;

namespace Repository
{
    public class LoginRepo
    {
        private DataAccess db;

        public LoginRepo()
        {
            db = new DataAccess();
        }

        public Login ValidateUser(string userName, string password)
        {
            Login user = null;

            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@Username", SqlDbType.VarChar, 50, userName, ParameterDirection.Input),
                new ParmStruct("@Password", SqlDbType.VarChar, 255, HashPassword(password), ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spValidateUser", parms);

            if (dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];
                user = PopulateLogin(row);
            }

            return user;
        }

        public bool UpdateLoginTime(int id)
        {
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@DateTime", SqlDbType.DateTime, 0, DateTime.Now, ParameterDirection.Input),
                new ParmStruct("@ID", SqlDbType.Int, 0, id, ParameterDirection.Input)
            };

            return db.SendData("spUpdateLoginTime", parms) > 0;
        }

        private string HashPassword(string password)
        {
            using (SHA256 sha256Hash = SHA256.Create())
            {
                byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(password));

                StringBuilder builder = new StringBuilder();
                for (int i = 0; i < bytes.Length; i++)
                {
                    builder.Append(bytes[i].ToString("x2"));
                }
                return builder.ToString();
            }
        }

        private static Login PopulateLogin(DataRow row)
        {
            Login login = new Login
            {
                ID = Convert.ToInt32(row["ID"]),
                Username = row["Username"].ToString(),
                Password = row["Password"].ToString(),
                Access = Convert.ToInt32(row["Access"]),
                LocationID = Convert.ToInt32(row["LocationID"])
            };

            if (row.IsNull("LastLoggedIn"))
                login.LastLoggedIn = null;
            else
                login.LastLoggedIn = Convert.ToDateTime(row["LastLoggedIn"]);

            return login;
        }
    }
}
