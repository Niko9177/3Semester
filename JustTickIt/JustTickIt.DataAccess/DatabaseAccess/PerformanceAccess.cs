using JustTickIt.DataAccess.Model;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
namespace JustTickIt.DataAccess.DatabaseAccess
{
    public class PerformanceAccess : IPerformanceAccess
    {
        private readonly string? _connectionString;
        public PerformanceAccess(IConfiguration inConfig)
        {
            _connectionString = inConfig.GetConnectionString("JustTickItConnection");
        }

        // Opretter en ny performance og returnerer det genererede performanceId.
        public int CreatePerformance(Performance performanceToAdd)
        {
            int insertedId = -1;
            string queryString = @"
            SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED;

            INSERT INTO Performance (title, basisPrice, description) " + "OUTPUT INSERTED.performanceId " + "Values (@title, @basisPrice, @description)";

            using (SqlConnection con = new SqlConnection(_connectionString))
            using (SqlCommand insertCommand = new SqlCommand(queryString, con))
            {
                // Forberede SQL Parameter 
                insertCommand.Parameters.AddWithValue("@title", performanceToAdd.Title);
                insertCommand.Parameters.AddWithValue("@basisPrice", performanceToAdd.BasisPrice);
                insertCommand.Parameters.AddWithValue("@description", performanceToAdd.Description);

                // åbner connections
                con.Open();

                // Udføre insert Command
                insertedId = (int)insertCommand.ExecuteScalar();
            }

            return insertedId;
        }


        // Henter alle performances fra databasen.
        public IEnumerable<Performance>? GetPerformanceAll()
        {
            List<Performance>? foundPerformances = null;
            Performance readPerformance;

            string queryString = @"
            SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED;

            SELECT performanceId, title, basisPrice, description FROM Performance";
            using (SqlConnection con = new SqlConnection(_connectionString))
            using (SqlCommand readCommand = new SqlCommand(queryString, con))
            {
                con.Open();
                // Execute read
                SqlDataReader performanceReader = readCommand.ExecuteReader();
                // Collect data
                foundPerformances = new List<Performance>();
                while (performanceReader.Read())
                {
                    readPerformance = GetPerformanceFromReader(performanceReader);
                    foundPerformances.Add(readPerformance);
                }
            }
            return foundPerformances;
        }

        // Henter en performance baseret på titel.
        public Performance? GetPerformanceByTitle(string title)
        {
            Performance? foundTitle = null;

            String queryString = @"
            SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED;

            SELECT performanceId, title, basisPrice, description FROM [Performance] where title  = @title";
            using (SqlConnection con = new SqlConnection(_connectionString))
            using (SqlCommand readCommand = new SqlCommand(queryString, con))
            {

                // prepare Sql
                readCommand.Parameters.AddWithValue("@title", title);

                // opens connection 
                con.Open();

                // execute read
                SqlDataReader performanceReader = readCommand.ExecuteReader();

                //Collect data
                if (performanceReader.Read())
                {
                    foundTitle = GetPerformanceFromReader(performanceReader);
                }
                return foundTitle;
            }
        }

        // Henter en performance baseret på performanceId.
        public Performance? GetPerformanceById(int performanceId)
        {
            Performance? foundPerformance = null;

            string queryString =
                @"
            SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED;
            SELECT performanceId, title, basisPrice, description " +
                "FROM [Performance] WHERE performanceId = @performanceId";

            using (SqlConnection con = new SqlConnection(_connectionString))
            using (SqlCommand readCommand = new SqlCommand(queryString, con))
            {
                // prepare SQL
                readCommand.Parameters.AddWithValue("@performanceId", performanceId);

                // open connection
                con.Open();

                // execute read
                SqlDataReader performanceReader = readCommand.ExecuteReader();

                // collect data
                if (performanceReader.Read())
                {
                    foundPerformance = GetPerformanceFromReader(performanceReader);
                }
            }
            return foundPerformance;
        }


        // Mapper SqlDataReader‑data til et Performance‑objekt.
        private Performance GetPerformanceFromReader(SqlDataReader performanceReader)
        {
            Performance foundPerformance;

            int performanceId;
            string title;
            decimal basisPrice;
            string description;

            performanceId = performanceReader.GetInt32(performanceReader.GetOrdinal("performanceId"));
            title = performanceReader.GetString(performanceReader.GetOrdinal("title"));
            basisPrice = performanceReader.GetDecimal(performanceReader.GetOrdinal("basisPrice"));
            description = performanceReader.GetString(performanceReader.GetOrdinal("description"));

            // Create object
            foundPerformance = new Performance(title, basisPrice, description)
            {
                PerformanceId = performanceId
            };

            return foundPerformance;
        }

        // Ikke implementerede metoder under
        public bool UpdatePerformance(Performance performanceToUpdate)
        {
            throw new NotImplementedException();
        }
        public bool DeletePerformance(int PerformanceId)
        {
            throw new NotImplementedException();
        }
    }
}
