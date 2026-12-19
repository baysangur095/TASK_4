
using TASK_4.Models;

namespace TASK_4.Services
{
    public class MoveService
    {
       private readonly List<Move> _moves = new List<Move>
       {
            new Move(1, "Rock"),
            new Move(2, "Paper"),
            new Move(3, "Scissors")
       };

        public List<Move> GetAllMoves()
        {
            return _moves;
        }

        public string AddMove(int id)
        {
            if (id <= 0 || _moves.Any(move => move.Id == id))
            {
                return "Вы ввели некорректные данные";
            }

            string name = GenerateRandomMoveName();

            _moves.Add(new Move(id, name));

            if (_moves.Count % 2 == 0)
            {
                _moves.RemoveAt(_moves.Count - 1);
                return "Количество ходов должно оставаться нечётным";
            }

            return $"Ход {name} успешно добавлен!";
        }


        public string ChangeMoveName(int id, string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                return "Имя не может быть пустым";
            }
            foreach (Move move in _moves)
            {
                if (move.Id == id)
                {
                    move.Name = name;
                    return "Имя успешно обновлено!";
                }
            }
            return $"Ход с {id} не найден";
        }

        public string DeleteMove(int id)
        {
            Move? move = _moves.FirstOrDefault(move => move.Id == id);

            if (move == null)
            {
                return "Ход с таким ID не найден";
            }

            if (_moves.Count <= 3)
            {
                return "Нельзя оставить меньше трёх ходов";
            }

            _moves.Remove(move);

            return "Ход успешно удалён!";
        }


        public string ChangeMoveOrder(List<int> moveIds)
        {
            if (moveIds.Count != _moves.Count)
                return "Некорректное количество ходов";

            if (moveIds.Distinct().Count() != _moves.Count)
                return "Повторяющиеся ID";

            List<Move> reorderedMoves = new();

            foreach (int id in moveIds)
            {
                Move? move = _moves.FirstOrDefault(m => m.Id == id);

                if (move == null)
                    return "Ход не найден";

                reorderedMoves.Add(move);
            }

            _moves.Clear();
            _moves.AddRange(reorderedMoves);

            return "Порядок ходов изменён";
        }

        public string GenerateRandomMoveName()
        {
            const string consonants = "bcdfghjklmnprstvz";
            const string vowels = "aeiou";

            int syllableCount = Random.Shared.Next(2, 4);

            string name = "";

            for (int i = 0; i < syllableCount; i++)
            {
                name += consonants[Random.Shared.Next(consonants.Length)];
                name += vowels[Random.Shared.Next(vowels.Length)];
            }

            return char.ToUpper(name[0]) + name.Substring(1);
        }


        public string SaveMoves(List<Move> newMoves)
        {
            if (newMoves == null)
            {
                return "Список ходов не может быть пустым";
            }

            if (newMoves.Count < 3)
            {
                return "Необходимо добавить минимум три хода";
            }

            if (newMoves.Count % 2 == 0)
            {
                return "Количество ходов должно быть нечётным";
            }

            if (newMoves.Any(move => move == null))
            {
                return "Список не может содержать пустые элементы";
            }

            if (newMoves.Any(move => string.IsNullOrWhiteSpace(move.Name)))
            {
                return "Названия ходов не могут быть пустыми";
            }

            if (newMoves
                .Select(move => move.Name.Trim())
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .Count() != newMoves.Count)
            {
                return "Названия ходов не должны повторяться";
            }

            if (newMoves.Select(move => move.Id).Distinct().Count() != newMoves.Count)
            {
                return "ID ходов должны быть уникальными";
            }

            if (newMoves.Any(move => move.Id <= 0))
            {
                return "ID должны быть положительными";
            }

            _moves.Clear();
            _moves.AddRange(newMoves);

            return "Настройки успешно сохранены!";
        }



    }
}
