using System.ComponentModel.Design;
using System.IO;
using System.Linq.Expressions;
using System.Net.Sockets;
using System.Threading;
namespace nooooooooooo;

class Program
{
    static int intPositiveInput(string msg = null)
    {
        Console.WriteLine(msg);
        do
        {
            string input = Console.ReadLine();
            if (int.TryParse(input, out int intInput) && intInput >= 0) return intInput; else Console.WriteLine("да нормально введи уже");
        }
        while (true);
    }

    static void Save(List<PlayerProfile> players, string path)
    {
        string playerData = "";
        foreach (PlayerProfile p in players)
        {
            playerData += $"PlayerName: {p.PlayerName}\nMaxLevel: {p.MaxLevel}\nScore: {p.Score}\n---\n";
        }
        File.WriteAllText(path, playerData);
    }

    static void Game(PlayerProfile currentPlayer, List<PlayerProfile> players, string path)
    {
        string path2 = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "leaderboard.txt");
        int lvl = intPositiveInput($"выберите уровень от 1 до {currentPlayer.MaxLevel}.");
        if (lvl > currentPlayer.MaxLevel || lvl == 0)
        { Console.WriteLine($"уровень {lvl} не доступен"); Game(currentPlayer, players, path); }
        else
        {
            int maxVal = 0;
            switch (lvl)
            {
                case 1:
                    maxVal = 10;
                    break;
                case 2:
                    maxVal = 50;
                    break;
                case 3:
                    maxVal = 100;
                    break;
                case 4:
                    maxVal = 250;
                    break;
                case 5:
                    maxVal = 1000;
                    break;
            }
            Random random = new Random();
            int number = random.Next(1, maxVal);
            int answer;
            Console.WriteLine($"угадай число от 1 до {maxVal}");
            do
            {
                answer = intPositiveInput();
                if (answer > number) Console.WriteLine("меньше");
                else if (answer < number) Console.WriteLine("больше");
            } while (answer != number);
            Console.WriteLine("угадал!!!11!");
            currentPlayer.Score += lvl * lvl * 10;

            if (lvl == currentPlayer.MaxLevel && lvl < 5)
            { currentPlayer.MaxLevel += 1; }
            Console.WriteLine($"уровень {lvl} пройден!! Текущие данные: Игрок {currentPlayer.PlayerName}, Макс. уровень {currentPlayer.MaxLevel}, Счёт {currentPlayer.Score}.\r\n ");
            Save(players, path);
            int menu;
            do
            {
                menu = intPositiveInput("1 - Выбрать уровень, 2 - Выйти");
                if (menu == 1) Game(currentPlayer, players, path);
                else if (menu == 2)
                { LeaderboardSave(players, path2); LeaderBoardShow(path2); break; }
            } while (menu != 1 || menu != 2);
        }
    }

    static void LeaderboardSave(List<PlayerProfile> players, string path)
    {
        if (!File.Exists(path))
        {
            using (File.Create(path)) { } 
        }
        string data = "";
        players.Sort((p1, p2) => p2.Score.CompareTo(p1.Score));
        foreach (PlayerProfile player in players)
        {
            data += $"PlayerName: {player.PlayerName}, Level: {player.MaxLevel}, Score: {player.Score}\n---\n";
        }
        File.WriteAllText(path, data);
    }

    static void LeaderBoardShow(string path)
    {
        try
        {
            string[] lines = File.ReadAllLines(path);
            Console.WriteLine("игрок        |   уровень |   счёт");
            string name; string level; string score;
            for (int i = 0; i < lines.Length; i+= 2) 
            {
                string[] linee = lines[i].Split(", ");
                name = linee[0].Split(": ")[1];
                level = linee[1].Split(": ")[1];
                score = linee[2].Split(": ")[1];
                Console.WriteLine($"{name}      |   {level} |   {score}");
            }
        }
        catch { }
    }

    static void Main()
    {
        string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "players.txt");
        List<PlayerProfile> players = new List<PlayerProfile>();
        if (!File.Exists(path))
        {
            using (File.Create(path)) { }
        }

        List<string> data = File.ReadAllLines(path).ToList<string>();

        try
        {
            string name; int maxLvl; int score;
            for (int i = 0; i < data.Count; i += 4)
            {
                name = data[i].Split(": ")[1];
                maxLvl = int.Parse(data[i + 1].Split(": ")[1]);
                score = int.Parse(data[i + 2].Split(": ")[1]);
                players.Add(new PlayerProfile(name, maxLvl, score));
            }
        }
        catch { }
            
        Console.WriteLine("введите имя игрока:");
        string enterName = Console.ReadLine();
        PlayerProfile currentPlayer = null;
        foreach (PlayerProfile player in players)
        {
            if (player.PlayerName == enterName)
            {
                currentPlayer = player;
            }
        }
        if (currentPlayer == null)
        {
            currentPlayer = new PlayerProfile(enterName, 1, 0);
            players.Add(currentPlayer);
        }

        Game(currentPlayer, players, path);        
        Save(players, path);
    }
}   