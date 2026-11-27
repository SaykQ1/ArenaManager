using System;

class Program
{
    static void Main()
    {
        Random rnd = new Random();

        // 5 kahramandan oluşan nesne dizisi
        Hero[] heroes = new Hero[5];
        heroes[0] = new Hero("Mira", 100, 15);
        heroes[1] = new Hero("Alex", 100, 14);
        heroes[2] = new Hero("Luna", 100, 16);
        heroes[3] = new Hero("Kai", 100, 13);
        heroes[4] = new Hero("Zed", 100, 17);

        bool running = true;

        while (running)
        {
            Console.WriteLine("\n1) List  2) Duel  3) Heal  4) Champion");
            Console.WriteLine("0) Exit");
            Console.Write("> ");

            if (!int.TryParse(Console.ReadLine(), out int choice))
            {
                Console.WriteLine("Geçersiz giriş! Lütfen bir sayı girin.");
                continue;
            }

            switch (choice)
            {
                case 1: // List all
                    for (int i = 0; i < heroes.Length; i++)
                    {
                        Console.Write($"[{i}] ");
                        heroes[i].ShowInfo();
                    }
                    break;

                case 2: // Duel
                    Console.Write("Hero 1 (0-4)? ");
                    bool valid1 = int.TryParse(Console.ReadLine(), out int h1);

                    Console.Write("Hero 2 (0-4)? ");
                    bool valid2 = int.TryParse(Console.ReadLine(), out int h2);

                    if (!valid1 || !valid2 || h1 < 0 || h1 >= heroes.Length || h2 < 0 || h2 >= heroes.Length || h1 == h2)
                    {
                        Console.WriteLine("Geçersiz kahraman seçimi! Farklı ve 0-4 arası iki numara seçin.");
                        break;
                    }

                    if (!heroes[h1].IsAlive() || !heroes[h2].IsAlive())
                    {
                        Console.WriteLine("Seçilen kahramanlardan biri yenilmiş! Önce iyileştirin (3).");
                        break;
                    }

                    // Biri düşene kadar sırayla saldırı
                    while (heroes[h1].IsAlive() && heroes[h2].IsAlive())
                    {
                        heroes[h1].Attack(heroes[h2], rnd);
                        if (!heroes[h2].IsAlive()) break;

                        heroes[h2].Attack(heroes[h1], rnd);
                    }

                    Hero winner = heroes[h1].IsAlive() ? heroes[h1] : heroes[h2];
                    winner.wins++;
                    Console.WriteLine($"🏆 {winner.name} wins! (wins: {winner.wins})");
                    break;

                case 3: // Heal all
                    for (int i = 0; i < heroes.Length; i++)
                    {
                        heroes[i].Heal();
                    }
                    Console.WriteLine("Tüm kahramanlar iyileştirildi! (HP: 100)");
                    break;

                case 4: // Champion
                    Hero champ = heroes[0];
                    for (int i = 1; i < heroes.Length; i++)
                    {
                        if (heroes[i].wins > champ.wins)
                        {
                            champ = heroes[i];
                        }
                    }
                    Console.WriteLine($"👑 Şampiyon: {champ.name} ({champ.wins} galibiyet)");
                    break;

                case 0: // Exit
                    running = false;
                    Console.WriteLine("Çıkış yapılıyor...");
                    break;

                default:
                    Console.WriteLine("Lütfen 0 ile 4 arasında bir seçenek girin.");
                    break;
            }
        }
    }
}