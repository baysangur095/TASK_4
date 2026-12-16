using TASK_4.Models;

namespace TASK_4.Models
{
    public class GameRound
    {
        public Guid Id { get; set; }

        public Move ComputerMove { get; set; }

        public byte[] SecretKey { get; set; }

        public string Hmac { get; set; }
    }
}
