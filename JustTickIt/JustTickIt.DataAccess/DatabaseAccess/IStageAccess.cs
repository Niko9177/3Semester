using JustTickIt.DataAccess.Model;

namespace JustTickIt.DataAccess.DatabaseAccess
{
    public interface IStageAccess
    {


        Stage GetStageById(int targetId);
        IEnumerable<Stage>? GetAllStages();

        // NotImplemented
        Stage GetStage(Stage stage);
        IEnumerable<Stage> GetStages();
        bool DeleteStage(int stageNo);
        int CreateStage(Stage StageToAdd);
    }
}
