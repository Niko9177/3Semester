using JustTickIt.DataAccess.Model;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace JustTickIt.DataAccess.DatabaseAccess
{
    public class UserAccess : IUserAccess
    {
        private readonly string? _connectionString;


        public UserAccess(IConfiguration inConfig)
        {
            _connectionString = inConfig.GetConnectionString("JustTickItConnection");
        }


        public IEnumerable<User>? GetUserAll()
        {
            List<User>? foundUser = null;
            User readUser;

            string queryString = @"
            SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED;

            SELECT userId, name, email, phoneNo FROM [User]";

            using (SqlConnection con = new SqlConnection(_connectionString))
            using (SqlCommand readCommand = new SqlCommand(queryString, con))
            {
                con.Open();
                SqlDataReader userReader = readCommand.ExecuteReader();

                foundUser = new List<User>();
                while (userReader.Read())
                {
                    readUser = GetUserFromReader(userReader);
                    foundUser.Add(readUser);
                }
            }
            return foundUser;
        }

        //henter user på id 
        public User? GetUserById(int targetId)
        {
            User foundUser;

            string queryString = @"
            SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED;
            
            SELECT userId, name, email, phoneNo FROM [User] where userId = @userId";
            using (SqlConnection con = new SqlConnection(_connectionString))
            using (SqlCommand readCommand = new SqlCommand(queryString, con))
            {

                // forbereder Sql 
                SqlParameter idParam = new SqlParameter("@userId", targetId);
                readCommand.Parameters.Add(idParam);

                con.Open();
                // udføre read
                SqlDataReader userReader = readCommand.ExecuteReader();
                foundUser = new User();
                if (userReader.Read())
                {
                    foundUser = GetUserFromReader(userReader);

                }
            }
            return foundUser;
        }

        public User? GetUserByUsername(string targetUsername)
        {
            User foundUser = null;
            string queryString = @" 
SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED;

SELECT userId, name, email, phoneNo From [User] where name = @name";
            using (SqlConnection con = new SqlConnection(_connectionString))
            using (SqlCommand readCommand = new SqlCommand(queryString, con))
            {

                //Forbereder SQL 
                SqlParameter nameParam = new SqlParameter("@name", targetUsername);
                readCommand.Parameters.Add(nameParam);

                con.Open();
                //udføre read
                SqlDataReader userReader = readCommand.ExecuteReader();

                if (userReader.Read())
                {
                    foundUser = GetUserFromReader(userReader);


                }
            }
            return foundUser;
        }

        public bool UpdateUser(User userToUpdate)
        {
            bool updatedUser = false;
            String queryString = " UPDATE [User] " + "SET name = @name, email = @email, phoneNo = @phoneNo " + "Where userId = @userId";
            using (SqlConnection con = new SqlConnection(_connectionString))
            using (SqlCommand updateCommand = new SqlCommand(queryString, con))
            {
                //Forbereder Sql 
                updateCommand.Parameters.Add(new SqlParameter("@userId", userToUpdate.Id));
                updateCommand.Parameters.Add(new SqlParameter("@name", userToUpdate.Name));
                updateCommand.Parameters.Add(new SqlParameter("@email", (object?)userToUpdate.Mail ?? DBNull.Value));
                updateCommand.Parameters.Add(new SqlParameter("@phoneNo", (object?)userToUpdate.Phone ?? DBNull.Value));

                con.Open();

                int rowsAffected = updateCommand.ExecuteNonQuery();

                if (rowsAffected > 0)
                {
                    updatedUser = true;
                }
            }
            return updatedUser;
        }
        private User GetUserFromReader(SqlDataReader userReader)
        {
            int id = userReader.GetInt32(userReader.GetOrdinal("userId"));
            string name = userReader.GetString(userReader.GetOrdinal("name"));
            string? email = userReader.IsDBNull(userReader.GetOrdinal("email")) ? null : userReader.GetString(userReader.GetOrdinal("email"));
            string? phoneNo = userReader.IsDBNull(userReader.GetOrdinal("phoneNo")) ? null : userReader.GetString(userReader.GetOrdinal("phoneNo"));

            return new User
            {
                Id = id,
                Name = name,
                Mail = email,
                Phone = phoneNo
            };
        }

        // Ikke implementerede metoder under
        public int CreateUser(User userToAdd)
        {
            throw new NotImplementedException();
        }
        public bool DeleteUserById(int id)
        {
            throw new NotImplementedException();
        }
    }
}
