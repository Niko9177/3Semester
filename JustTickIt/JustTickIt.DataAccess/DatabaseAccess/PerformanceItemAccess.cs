using JustTickIt.DataAccess.Model;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace JustTickIt.DataAccess.DatabaseAccess
{
    public class PerformanceItemAccess : IPerformanceItemAccess
    {
        private readonly string? _connectionString;
        public PerformanceItemAccess(IConfiguration inConfig)
        {
            _connectionString = inConfig.GetConnectionString("JustTickItConnection");
        }

        // Henter alle performanceItems fra databasen.
        public IEnumerable<PerformanceItem> GetPerformanceItemAll()
        {
            {
                List<PerformanceItem>? foundPerformanceItems = null;
                PerformanceItem readPerformanceItem;
                
                string queryString = @"
                SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED;

                SELECT performanceItemId, date, performanceStart, performanceEnd, performanceId, stageNo FROM PerformanceItem";
                using (SqlConnection con = new SqlConnection(_connectionString))
                using (SqlCommand readCommand = new SqlCommand(queryString, con))
                {
                    con.Open();
                    // Execute read
                    SqlDataReader performanceItemReader = readCommand.ExecuteReader();
                    // Collect data
                    foundPerformanceItems = new List<PerformanceItem>();
                    while (performanceItemReader.Read())
                    {
                        readPerformanceItem = GetPerformanceItemFromReader(performanceItemReader);
                        foundPerformanceItems.Add(readPerformanceItem);
                    }
                }
                return foundPerformanceItems;

            }
        }

        // Henter et performance item baseret på performanceItemId.
        public PerformanceItem? GetPerformanceItemById(int targetItemId)      
        {
            PerformanceItem foundPerformanceItem;
            
            string queryString = @"
            SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED;

            SELECT performanceItemId, date, performanceStart, performanceEnd, " +
                "performanceId, stageNo FROM PerformanceItem WHERE performanceItemId = @Id";

            using (SqlConnection con = new SqlConnection(_connectionString))
            using (SqlCommand readCommand = new SqlCommand(queryString, con))
            {
                // Prepare SQL
                SqlParameter idParam = new SqlParameter("@Id", targetItemId);
                readCommand.Parameters.Add(idParam);
                con.Open();
                // Execute 
                SqlDataReader PerformanceItemReader = readCommand.ExecuteReader();
                foundPerformanceItem = new PerformanceItem();
                if (PerformanceItemReader.Read())
                {
                    foundPerformanceItem = GetPerformanceItemFromReader(PerformanceItemReader);
                }
            }
            return foundPerformanceItem;

        }


        // Mapper SqlDataReader‑data til et PerformanceItem‑objekt.
        private PerformanceItem GetPerformanceItemFromReader(SqlDataReader performanceItemReader)
        {
            PerformanceItem foundPerformanceItem;

            int performanceItemId;
            DateOnly date;
            TimeOnly performanceStart;
            TimeOnly performanceEnd;
            int performanceId;
            int stageNo;

            performanceItemId = performanceItemReader.GetInt32(performanceItemReader.GetOrdinal("performanceItemId"));
            date = DateOnly.FromDateTime(performanceItemReader.GetDateTime(performanceItemReader.GetOrdinal("date")));
            performanceStart = TimeOnly.FromTimeSpan(performanceItemReader.GetTimeSpan(performanceItemReader.GetOrdinal("performanceStart")));
            performanceEnd = TimeOnly.FromTimeSpan(performanceItemReader.GetTimeSpan(performanceItemReader.GetOrdinal("performanceEnd")));
            performanceId = performanceItemReader.GetInt32(performanceItemReader.GetOrdinal("performanceId"));
            stageNo = performanceItemReader.GetInt32(performanceItemReader.GetOrdinal("stageNo"));

            foundPerformanceItem = new PerformanceItem(date, performanceStart, performanceEnd, performanceId, stageNo)
            {
                PerformanceItemId = performanceItemId
            };

            return foundPerformanceItem;
        }

        // Ikke implementerede metoder under
        public int CreatePerformanceItem(PerformanceItem itemToAdd)
        {
            throw new NotImplementedException();
        }
        public bool UpdatePerformanceItem(PerformanceItem itemToUpdate)
        {
            throw new NotImplementedException();
        }
        public bool DeletePerformanceItem(int PerformanceItemId)
        {
            throw new NotImplementedException();
        }
    }
}


