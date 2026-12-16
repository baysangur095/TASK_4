namespace TASK_4.Models
{
    public class FinishGameRequest
    {
        public Guid RoundId { get; set; }
        public int PlayerMoveId { get; set; }
    }
}
