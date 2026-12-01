using JustTickIt.DataAccess.Model;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace JustTickIt.DataAccess.DatabaseAccess
{
    public class AdminstratorAccess : IAdminstratorAccess
    {
        private readonly string? _connectionString;

        public AdminstratorAccess(IConfiguration inConfig)
        {
            _connectionString = inConfig.GetConnectionString("JustTickItConnection");
        }

        // Henter alle administratorer ved join mellem Administrator og User tabellerne.
        public IEnumerable<Adminstrator>? GetAdminstratorAll()
        {
            List<Adminstrator>? foundAdmins = null;
            Adminstrator readAdmin;
            //
            string queryString =
                "SELECT a.adminId, u.name, u.email, u.phoneNo " +
                "FROM Administrator a INNER JOIN[User] u ON a.userId = u.userId";
            using (SqlConnection con = new SqlConnection(_connectionString))
            using (SqlCommand readCommand = new SqlCommand(queryString, con))
            {
                con.Open();
                // Execute read
                SqlDataReader adminReader = readCommand.ExecuteReader();
                // Collect data
                foundAdmins = new List<Adminstrator>();
                while (adminReader.Read())
                {
                    readAdmin = GetAdminFromReader(adminReader);
                    foundAdmins.Add(readAdmin);
                }
            }
            return foundAdmins;
        }

        // Henter en administrator baseret på adminId via join mellem Administrator og User
        public Adminstrator? GetAdminstratorById(int targetId)
        {
            Adminstrator? foundAdmin = null;
            string queryString = @" 
                SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED; 
                SELECT a.adminId, u.name, u.email, u.phoneNo 
                FROM Administrator a 
                INNER JOIN[User] u ON a.adminId = u.userId 
                WHERE a.adminId = @Id";

            using (SqlConnection con = new SqlConnection(_connectionString))
            using (SqlCommand readCommand = new SqlCommand(queryString, con))
            {
                // Prepare SQL
                SqlParameter idParam = new SqlParameter("@Id", targetId);
                readCommand.Parameters.Add(idParam);
                con.Open();
                // Execute 
                SqlDataReader adminReader = readCommand.ExecuteReader();
                if (adminReader.Read())
                {
                    foundAdmin = GetAdminFromReader(adminReader);
                }
            }
            return foundAdmin;
        }


        // Mapper data fra SqlDataReader til et Adminstrator‑objekt
        private Adminstrator GetAdminFromReader(SqlDataReader adminReader)
        {
            int tempId;
            string? tempMail;
            string? tempPhone;
            string tempName;

            tempName = adminReader.GetString(adminReader.GetOrdinal("name"));
            tempMail = adminReader.IsDBNull(adminReader.GetOrdinal("email")) ? null :
                adminReader.GetString(adminReader.GetOrdinal("email"));
            tempPhone = adminReader.IsDBNull(adminReader.GetOrdinal("phoneNo")) ? null :
                adminReader.GetString(adminReader.GetOrdinal("phoneNo"));
            tempId = adminReader.GetInt32(adminReader.GetOrdinal("adminId"));
            Adminstrator foundAdmin;
            foundAdmin = new(tempId, tempName, tempMail, tempPhone);
            return foundAdmin;
        }

        // Ikke implementerede metoder under
        public Adminstrator? GetAdminstratorByUsername(string targetUsername)
        {
            throw new NotImplementedException();
        }
        public bool UpdateAdminstrator(Adminstrator adminstratorToUpdate)
        {
            throw new NotImplementedException();
        }
        public int CreateAdminstrator(Adminstrator adminstratorToAdd)
        {
            throw new NotImplementedException();
        }
        public bool DeleteAdminstratorById(int id)
        {
            throw new NotImplementedException();
        }
    }
}
