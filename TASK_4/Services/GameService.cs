using TASK_4.Services;
using TASK_4.Models;
using System.Security.Cryptography;

namespace TASK_4.Services
{
    public class GameService
    {
        private readonly Dictionary<Guid, GameRound> _rounds = new();
        private readonly MoveService _moveService;
        private readonly FairPlayService _fairPlayService;

        public GameService(MoveService moveService, FairPlayService fairPlayService)
        {
            _moveService = moveService;
            _fairPlayService = fairPlayService;
        }







        public string DetermineWinner(int playerMoveId, int computerMoveId)
        {

            List<Move> moves = _moveService.GetAllMoves();
            int N = moves.Count;
            if (N % 2 == 0 || N < 3)
            {
                return "Колво ходов неправильное!";
            }
            int playerIndex = moves.FindIndex(move => move.Id == playerMoveId);
            int computerIndex = moves.FindIndex(move => move.Id == computerMoveId);
            
            if (playerIndex < 0 || computerIndex < 0)
            {
                return "Хода не существует";
            }
            if (playerIndex == computerIndex)
            {
                return "DRAW";
            }
            

            int difference = (computerIndex - playerIndex + N) % N;
            if (difference >= 1 && difference <= (N - 1) / 2)
            {
                return "PLAYER WIN";
            }
            return "COMPUTER WIN";
        }

        public Move GetRandomComputerMove()
        {
            List<Move> moves = _moveService.GetAllMoves();

            int N = moves.Count;

            if (N < 3 || N % 2 == 0)
                throw new InvalidOperationException("Количество ходов должно быть нечётным и не меньше трёх.");

            int randomIndex = RandomNumberGenerator.GetInt32(N);

            return moves[randomIndex];

        }



        public GameRound CreateRound()
        {
            Move computerMove = GetRandomComputerMove();

            byte[] secretKey = _fairPlayService.GenerateSecretKey();

            string hmac = _fairPlayService.GeneratorHmac(secretKey, computerMove.Name);

            GameRound round = new GameRound
            {
                Id = Guid.NewGuid(),
                ComputerMove = computerMove,
                SecretKey = secretKey,
                Hmac = hmac
            };
            _rounds.Add(round.Id, round);
            return round;
        }



        public GameRound? GetRound(Guid roundId)
        {
            if (_rounds.TryGetValue(roundId, out GameRound? round))
            {
                return round;
            }

            return null;
        }





        public string FinishRound(Guid roundId, int playerMoveId)
        {
            GameRound? round = GetRound(roundId);

            if (round == null)
                return "Раунд не найден";

            bool isValid = _fairPlayService.VerifyHmac(
                round.SecretKey,
                round.ComputerMove.Name,
                round.Hmac
            );

            if (!isValid)
                return "Проверка HMAC не пройдена";

            string result = DetermineWinner(
                playerMoveId,
                round.ComputerMove.Id
            );

            return result;
        }




    }
}
