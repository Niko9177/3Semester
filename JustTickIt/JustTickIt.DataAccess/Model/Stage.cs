namespace JustTickIt.DataAccess.Model
{
    public class Stage
    {
        public Stage() { }

        public Stage(int inStageNo, int inCapacity)
        {

            StageNo = inStageNo;
            Capacity = inCapacity;
        }

        public int? StageNo { get; set; }
        public int? Capacity { get; set; }
    }
}
