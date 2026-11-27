using System;

public class Hero
{
    public string name;
    public int hp;
    public int power;
    public int wins;

    // Extra: Constructor (Yapıcı Metot)
    public Hero(string name, int hp, int power)
    {
        this.name = name;
        this.hp = hp;
        this.power = power;
        this.wins = 0;
    }

    public void ShowInfo()
    {
        Console.WriteLine($"{name} | ❤️ HP: {hp} | ⚔️ Power: {power} | 🏆 Wins: {wins}");
    }

    public void TakeDamage(int amount)
    {
        hp -= amount;
        if (hp < 0)
        {
            hp = 0;
        }
    }

    public void Heal()
    {
        hp = 100;
    }

    public bool IsAlive()
    {
        return hp > 0;
    }

    // Extra: Bir nesnenin başka bir nesneyi kullanması
    public void Attack(Hero target, Random rnd)
    {
        int damage = power + rnd.Next(-5, 6); // Random ± 5
        if (damage < 1) damage = 1;

        target.TakeDamage(damage);
        Console.WriteLine($"{name} hits {target.name}: -{damage} ({target.name} ❤️ {target.hp})");
    }
}