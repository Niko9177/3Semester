using JustTickIt.DataAccess.Model;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace JustTickIt.DataAccess.DatabaseAccess
{
    public class StageAccess : IStageAccess
    {
        private readonly string? _connectionString;


        public StageAccess(IConfiguration inConfig)
        {
            _connectionString = inConfig.GetConnectionString("JustTickItConnection");
        }


        public IEnumerable<Stage>? GetAllStages()
        {
            List<Stage>? stages = null;
            Stage readStage;
            string queryString = @" 
            SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED;

            SELECT id, capacity FROM stage";
            using (SqlConnection con = new SqlConnection(_connectionString))
            using (SqlCommand readCommand = new SqlCommand(queryString, con))
            {
                con.Open();
                //Execute read
                SqlDataReader stageReader = readCommand.ExecuteReader();
                stages = new List<Stage>();
                while (stageReader.Read())
                {
                    readStage = GetStageFromReader(stageReader);
                    stages.Add(readStage);
                }
            }
            return stages;
        }


        //henter stage med id
        public Stage? GetStageById(int targetId)
        {
            Stage foundStageId;

            string queryString = @"
            SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED;

            SELECT id, capacity FROM stage WHERE id = @stageNo";
            using (SqlConnection con = new SqlConnection(_connectionString))
            using (SqlCommand readCommand = new SqlCommand(queryString, con))
            {
                //prepare the SQL Command
                SqlParameter idParam = new SqlParameter("@StageId", targetId);
                readCommand.Parameters.Add(idParam);
                con.Open();
                //Execute read 
                SqlDataReader StageIdReader = readCommand.ExecuteReader();
                foundStageId = new Stage();
                if (StageIdReader.Read())
                {
                    foundStageId = GetStageFromReader(StageIdReader);
                }
            }
            return foundStageId;
        }


        // Mapper SqlDataReader‑data til et stage‑objekt.
        private Stage GetStageFromReader(SqlDataReader stageIdReader)
        {
            Stage foundStageId;
            bool differsFromNull; // Tester for null værdier i databasen  
            int tempId;
            int tempCapacity;

            // fanger værdierne 
            tempId = stageIdReader.GetInt32(stageIdReader.GetOrdinal("id"));
            tempCapacity = stageIdReader.GetInt32(stageIdReader.GetOrdinal("capacity"));
            differsFromNull = !stageIdReader.IsDBNull(stageIdReader.GetOrdinal("id"));


            //opretter og returnerer stage objektet
            foundStageId = new Stage(tempId, tempCapacity);
            {
                return foundStageId;
            };
        }

        // Ikke implementerede metoder under
        public Stage GetStage(Stage stage)
        {
            throw new NotImplementedException();
        }
        public IEnumerable<Stage> GetStages()
        {
            throw new NotImplementedException();
        }
        public int CreateStage(Stage StageToAdd)
        {
            throw new NotImplementedException();
        }
        public bool DeleteStage(int stageNo)
        {
            throw new NotImplementedException();
        }
    }
}
