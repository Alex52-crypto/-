using System;

namespace CasinoGame
{
    class Program
    {
        static void Main(string[] args)
        {
            Casino casino = new Casino(1000);
            Console.WriteLine("Добро пожаловать в Казино!");

            while (true)
            {
                Console.WriteLine("\nВыберите игру:");
                Console.WriteLine("1 - Игровой автомат");
                Console.WriteLine("2 - 🎡 Рулетка");
                Console.WriteLine("3 - Блэкджек");
                Console.WriteLine("0 - Выход");
                Console.Write($"Баланс: {casino.Balance} монет\nВаш выбор: ");

                string input = Console.ReadLine();
                if (input == "0")
                {
                    Console.WriteLine("Спасибо за игру!");
                    break;
                }

                switch (input)
                {
                    case "1":
                        SlotMachine.Play(casino);
                        break;
                    case "2":
                        Roulette.Play(casino);
                        break;
                    case "3":
                        Blackjack.Play(casino);
                        break;
                    default:
                        Console.WriteLine("Неверный выбор");
                        break;
                }
            }
        }
    }

    class Casino
    {
        public int Balance { get; private set; }

        public Casino(int startBalance)
        {
            Balance = startBalance;
        }

        public bool PlaceBet(int bet)
        {
            if (bet <= 0)
            {
                Console.WriteLine("Ставка должна быть больше нуля.");
                return false;
            }
            if (bet > Balance)
            {
                Console.WriteLine("Недостаточно средств.");
                return false;
            }
            Balance -= bet;
            return true;
        }

        public void AddWinnings(int amount)
        {
            Balance += amount;
        }
    }

    static class SlotMachine
    {
        private static readonly string[] Symbols = new string[] { "🍒", "🍋", "🔔", "⭐️", "7" };
        private static Random random = new Random();

        public static void Play(Casino casino)
        {
            Console.Write("Введите ставку: ");
            if (!int.TryParse(Console.ReadLine(), out int bet))
            {
                Console.WriteLine("Неверный ввод ставки.");
                return;
            }
            if (!casino.PlaceBet(bet)) return;

            string[] result = new string[3];
            for (int i = 0; i < 3; i++)
                result[i] = Symbols[random.Next(Symbols.Length)];

            Console.WriteLine("Результат: " + string.Join(" | ", result));

            int uniqueCount = new System.Collections.Generic.HashSet<string>(result).Count;
            if (uniqueCount == 1)
            {
                int win = bet * 10;
                casino.AddWinnings(win);
                Console.WriteLine($"Джекпот! Вы выиграли {win} монет!");
            }
            else if (uniqueCount == 2)
            {
                int win = bet * 2;
                casino.AddWinnings(win);
                Console.WriteLine($"Вы выиграли {win} монет!");
            }
            else
            {
                Console.WriteLine("Вы проиграли.");
            }
        }
    }

    static class Roulette
    {
        private static Random random = new Random();

        private static string GetRouletteWheel(int number)
        {
            // Упрощённое текстовое "изображение" рулетки — колесо с числами вокруг
            // Используем для наглядности окна консоли
            string wheel =
                "🎡 Рулетка 🎡\n" +
                "╔════════════════════════════════╗\n" +
                "║ 0 ║ 32 ║ 15 ║ 19 ║ 4  ║ 21 ║ 2  ║\n" +
                "║ 25║ 17 ║ 34 ║ 6  ║ 27 ║ 13 ║ 36 ║\n" +
                "║ 11║ 30 ║ 8  ║ 23 ║ 10 ║ 5  ║ 24 ║\n" +
                "║ 16║ 33 ║ 1  ║ 20 ║ 14 ║ 31 ║ 9  ║\n" +
                "║ 22║ 18 ║ 29 ║ 7  ║ 28 ║ 12 ║ 35 ║\n" +
                "╚════════════════════════════════╝\n";

            // Добавим выделение выбранного числа
            // Например, обернём выбранное число в [ ]
            string highlight = number.ToString();

            wheel = wheel.Replace(highlight, "[" + highlight + "]");

            return wheel;
        }

        public static void Play(Casino casino)
        {
            Console.Write("Введите ставку: ");
            if (!int.TryParse(Console.ReadLine(), out int bet))
            {
                Console.WriteLine("Неверный ввод ставки.");
                return;
            }
            if (!casino.PlaceBet(bet)) return;

            Console.Write("Выберите число от 0 до 36: ");
            if (!int.TryParse(Console.ReadLine(), out int choice) || choice < 0 || choice > 36)
            {
                Console.WriteLine("Число должно быть от 0 до 36.");
                casino.AddWinnings(bet); // вернуть ставку
                return;
            }

            int result = random.Next(0, 37);
            Console.WriteLine(GetRouletteWheel(result));

            Console.WriteLine($"Выпало число: {result}");

            if (result == choice)
            {
                int win = bet * 35;
                casino.AddWinnings(win);
                Console.WriteLine($"Поздравляем! Вы выиграли {win} монет!");
            }
            else if (result != 0 && (result % 2 == choice % 2))
            {
                int win = bet * 2;
                casino.AddWinnings(win);
                Console.WriteLine($"Вы выиграли {win} монет за совпадение по цвету.");
            }
            else
            {
                Console.WriteLine("Вы проиграли.");
            }
        }
    }

    static class Blackjack
    {
        private static Random random = new Random();

        public static void Play(Casino casino)
        {
            Console.Write("Введите ставку: ");
            if (!int.TryParse(Console.ReadLine(), out int bet))
            {
                Console.WriteLine("Неверный ввод ставки.");
                return;
            }
            if (!casino.PlaceBet(bet)) return;

            int playerScore = DrawHand();
            int dealerScore = DrawHand();

            Console.WriteLine($"Ваш счет: {playerScore}");
            Console.WriteLine($"Счет дилера: {dealerScore}");

            if (playerScore > 21)
            {
                Console.WriteLine("Перебор! Вы проиграли.");
            }
            else if (dealerScore > 21 || playerScore > dealerScore)
            {
                int win = bet * 2;
                casino.AddWinnings(win);
                Console.WriteLine($"Вы выиграли {win} монет!");
            }
            else if (playerScore == dealerScore)
            {
                casino.AddWinnings(bet); // возврат ставки
                Console.WriteLine("Ничья.");
            }
            else
            {
                Console.WriteLine("Вы проиграли.");
            }
        }

        private static int DrawHand()
        {
            int[] cards = new int[] { 2, 3, 4, 5, 6, 7, 8, 9, 10, 10, 10, 10, 11 };
            var hand = new System.Collections.Generic.List<int>();
            int total = 0;

            while (total < 17)
            {
                int card = cards[random.Next(cards.Length)];
                hand.Add(card);
                total = SumHand(hand);

                if (total > 21 && hand.Contains(11))
                {
                    int aceIndex = hand.IndexOf(11);
                    hand[aceIndex] = 1;
                    total = SumHand(hand);
                }
            }
            return total;
        }

        private static int SumHand(System.Collections.Generic.List<int> hand)
        {
            int sum = 0;
            foreach (var card in hand)
                sum += card;
            return sum;
        }
    }
}