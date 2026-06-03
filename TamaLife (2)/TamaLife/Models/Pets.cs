using TamaLife.Enums;
using TamaLife.Exceptions;

namespace TamaLife.Models;

// ============================================================
//  КІТ — помірна динаміка, любить спати
// ============================================================

/// <summary>
/// Кіт: незалежний характер, дуже любить їжу та сон.
/// Демонструє: успадкування, перевизначення методів (поліморфізм).
/// </summary>
public class Cat : Pet
{
    public Cat(string name) : base(name, PetType.Cat) { }

    // Конструктор для завантаження збереження
    public Cat(string name, int health, int hunger, int happiness,
               int energy, int age, bool isAlive, DateTime bornAt)
        : base(name, PetType.Cat, health, hunger, happiness, energy, age, isAlive, bornAt) { }

    public override string MakeSound() => "Муррр... 🐱";

    public override string GetDescription() =>
        "Кіт — загадкова і незалежна тварина. Любить тепло, їжу і сон. " +
        "Менш активний, але дуже ніжний, коли в доброму настрої.";

    // Перевизначення: кіт отримує +10 щастя від сну (любить спати)
    public override void Sleep()
    {
        ThrowIfDead();
        Energy    += 50;
        Happiness += 10;
        Health    += 5;
        Console.WriteLine($"  💤 {Name} згорнувся(лась) клубочком і солодко поспав(ла). Мурр~");
    }

    // Перевизначення: кіт їсть повільно, але дає більше здоров'я
    public override void Eat(FoodItem food)
    {
        ThrowIfDead();
        Hunger -= (int)(food.HungerRestore * 0.9);
        Health += food.HealthBoost + 2;
        Happiness += 8;
        Console.WriteLine($"  🐱 {Name} вишукано з'їв(ла) «{food.Name}». Мурр!");
    }

    // Особливий тік: кіт повільніше витрачає енергію
    public override void Tick()
    {
        if (!IsAlive) return;
        Hunger    += 4;    // повільніше голодніє
        Energy    -= 2;    // повільніше втомлюється
        Happiness -= 2;
        if (Hunger >= 90) Health -= 10;
        if (Energy <= 10) Happiness -= 5;
        Age++;
        if (Health <= 0)
        {
            IsAlive = false;
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"\n  💀 {Name} пішов(ла) за веселкою...\n");
            Console.ResetColor();
        }
    }
}


// ============================================================
//  ПЕС — активний, любить гру
// ============================================================

/// <summary>
/// Пес: вірний і грайливий. Гра підвищує щастя більше, але й енергію витрачає більше.
/// </summary>
public class Dog : Pet
{
    public Dog(string name) : base(name, PetType.Dog) { }

    public Dog(string name, int health, int hunger, int happiness,
               int energy, int age, bool isAlive, DateTime bornAt)
        : base(name, PetType.Dog, health, hunger, happiness, energy, age, isAlive, bornAt) { }

    public override string MakeSound() => "Гав-гав! 🐶";

    public override string GetDescription() =>
        "Пес — найвірніший друг! Активний і грайливий, завжди радіє хазяїну. " +
        "Потребує більше активності та уваги, але й дарує більше радості.";

    // Перевизначення: пес грає з більшим ентузіазмом
    public override void Play(ToyItem toy)
    {
        ThrowIfDead();
        if (Energy < 15)
            throw new InvalidActionException($"{Name} занадто втомлений для гри! Спочатку відпочиньте.");

        Happiness += (int)(toy.HappinessBoost * 1.5);  // +50% від щастя
        Energy    -= 25;
        Hunger    += 15;
        Console.WriteLine($"  🐶 {Name} із захватом пограв(ла) з «{toy.Name}»! Гав-гав!");
    }

    // Особливий тік: пес швидше голодніє та швидше втрачає щастя без гри
    public override void Tick()
    {
        if (!IsAlive) return;
        Hunger    += 7;    // швидше голодніє
        Energy    -= 4;
        Happiness -= 3;    // потребує більше уваги
        if (Hunger >= 90) Health -= 10;
        if (Energy <= 10) Happiness -= 5;
        Age++;
        if (Health <= 0)
        {
            IsAlive = false;
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"\n  💀 {Name} пішов(ла) за веселкою...\n");
            Console.ResetColor();
        }
    }
}


// ============================================================
//  ДРАКОН — рідкісний, потужний, непередбачуваний
// ============================================================

/// <summary>
/// Дракон: особливий улюбленець з унікальними характеристиками.
/// Їсть лише особливу їжу, але дуже міцний.
/// </summary>
public class Dragon : Pet
{
    private static readonly Random _rng = new();

    public Dragon(string name) : base(name, PetType.Dragon)
    {
        // Дракон починає з вищим здоров'ям (protected set доступний з похідного класу)
        Health = 90;
        Energy = 90;
    }

    public Dragon(string name, int health, int hunger, int happiness,
                  int energy, int age, bool isAlive, DateTime bornAt)
        : base(name, PetType.Dragon, health, hunger, happiness, energy, age, isAlive, bornAt) { }

    public override string MakeSound() => "РРРААА!!! 🐉🔥";

    public override string GetDescription() =>
        "Дракон — легендарний улюбленець. Дуже міцний і незалежний. " +
        "Вимогливий до їжі — краще годувати особливими стравами. " +
        "Іноді може дихнути вогнем... просто так.";

    // Перевизначення: дракон їсть менш ефективно від звичайної їжі
    public override void Eat(FoodItem food)
    {
        ThrowIfDead();
        // Дракон отримує лише 70% від ефекту звичайної їжі
        int restore = (int)(food.HungerRestore * 0.7);
        Hunger  -= restore;
        Health  += food.HealthBoost;
        Happiness += 3;
        Console.WriteLine($"  🐉 {Name} проковтнув(ла) «{food.Name}» одним ковтком.");

        // Є шанс 20%, що дракон дихне вогнем після їжі 🔥
        if (_rng.Next(100) < 20)
            Console.WriteLine($"  🔥 {Name} задоволено дихнув(ла) вогнем!");
    }

    // Особливий тік: дракон стійкіший, але зростає повільніше
    public override void Tick()
    {
        if (!IsAlive) return;
        Hunger    += 3;    // найповільніше голодніє
        Energy    -= 2;
        Happiness -= 1;
        if (Hunger >= 90) Health -= 7;  // менше шкоди від голоду
        if (Energy <= 10) Happiness -= 3;
        Age++;
        if (Health <= 0)
        {
            IsAlive = false;
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"\n  💀 Навіть дракони смертні... {Name} пішов(ла)...\n");
            Console.ResetColor();
        }
    }
}
