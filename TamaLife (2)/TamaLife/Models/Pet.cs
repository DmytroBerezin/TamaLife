using TamaLife.Enums;
using TamaLife.Exceptions;
using TamaLife.Interfaces;

namespace TamaLife.Models;

/// <summary>
/// Абстрактний базовий клас для всіх типів віртуальних улюбленців.
/// Демонструє: абстракцію, інкапсуляцію, поліморфізм.
/// </summary>
public abstract class Pet : ISerializable
{
    // ─── Приватні поля (інкапсуляція) ────────────────────────────────────────
    private string _name;
    private int _health;
    private int _hunger;
    private int _happiness;
    private int _energy;
    private int _age;

    // ─── Константи ───────────────────────────────────────────────────────────
    protected const int MaxStat = 100;
    protected const int MinStat = 0;

    // ─── Конструктор ─────────────────────────────────────────────────────────
    protected Pet(string name, PetType type)
    {
        _name = !string.IsNullOrWhiteSpace(name)
            ? name
            : throw new ArgumentException("Ім'я улюбленця не може бути порожнім.");
        Type = type;
        _health = 80;
        _hunger = 50;
        _happiness = 70;
        _energy = 80;
        _age = 0;
        IsAlive = true;
        BornAt = DateTime.Now;
    }

    // Конструктор для завантаження зі збереження
    protected Pet(string name, PetType type, int health, int hunger,
                  int happiness, int energy, int age, bool isAlive, DateTime bornAt)
    {
        _name = name;
        Type = type;
        _health = health;
        _hunger = hunger;
        _happiness = happiness;
        _energy = energy;
        _age = age;
        IsAlive = isAlive;
        BornAt = bornAt;
    }

    // ─── Властивості ─────────────────────────────────────────────────────────
    public string Name
    {
        get => _name;
        set => _name = !string.IsNullOrWhiteSpace(value)
            ? value
            : throw new ArgumentException("Ім'я не може бути порожнім.");
    }

    public PetType Type { get; init; }

    public int Health
    {
        get => _health;
        protected set => _health = Math.Clamp(value, MinStat, MaxStat);
    }

    public int Hunger
    {
        get => _hunger;
        protected set => _hunger = Math.Clamp(value, MinStat, MaxStat);
    }

    public int Happiness
    {
        get => _happiness;
        protected set => _happiness = Math.Clamp(value, MinStat, MaxStat);
    }

    public int Energy
    {
        get => _energy;
        protected set => _energy = Math.Clamp(value, MinStat, MaxStat);
    }

    public int Age
    {
        get => _age;
        protected set => _age = Math.Max(value, 0);
    }

    public bool IsAlive { get; protected set; }
    public DateTime BornAt { get; init; }

    /// <summary>
    /// Обчислюваний настрій на основі поточних статистик.
    /// </summary>
    public PetMood Mood
    {
        get
        {
            if (!IsAlive) return PetMood.Dead;
            if (Health < 20) return PetMood.Sick;
            int score = (Health + (MaxStat - Hunger) + Happiness + Energy) / 4;
            return score switch
            {
                >= 88 => PetMood.Ecstatic,
                >= 72 => PetMood.Happy,
                >= 55 => PetMood.Content,
                >= 40 => PetMood.Neutral,
                >= 25 => PetMood.Sad,
                _     => PetMood.Miserable
            };
        }
    }

    // ─── Абстрактні методи ───────────────────────────────────────────────────

    /// <summary>Повертає звук, притаманний цьому типу улюбленця.</summary>
    public abstract string MakeSound();

    /// <summary>Повертає унікальний опис улюбленця.</summary>
    public abstract string GetDescription();

    // ─── Віртуальні методи (можна перевизначити) ─────────────────────────────

    /// <summary>Годує улюбленця.</summary>
    public virtual void Eat(FoodItem food)
    {
        ThrowIfDead();
        Hunger -= food.HungerRestore;
        Health += food.HealthBoost;
        Happiness += 5;
        Console.WriteLine($"  {food.Emoji} {Name} з'їв(ла) «{food.Name}».");
    }

    /// <summary>Гра з іграшкою.</summary>
    public virtual void Play(ToyItem toy)
    {
        ThrowIfDead();
        if (Energy < 20)
            throw new InvalidActionException(
                $"{Name} надто втомлений(а) для гри. Спочатку відпочиньте!");

        Happiness += toy.HappinessBoost;
        Energy -= 20;
        Hunger += 10;
        Console.WriteLine($"  {toy.Emoji} {Name} пограв(ла) з «{toy.Name}».");
    }

    /// <summary>Відпочинок — відновлює енергію.</summary>
    public virtual void Sleep()
    {
        ThrowIfDead();
        Energy += 40;
        Health += 5;
        Console.WriteLine($"  💤 {Name} відпочив(ла) і відновив(ла) енергію.");
    }

    /// <summary>Прийом ліків.</summary>
    public virtual void TakeMedicine(MedicineItem medicine)
    {
        ThrowIfDead();
        Health += medicine.HealAmount;
        Console.WriteLine($"  💊 {Name} прийняв(ла) «{medicine.Name}» і почувається краще.");
    }

    /// <summary>
    /// Один ігровий тік: стан улюбленця погіршується з часом.
    /// </summary>
    public virtual void Tick()
    {
        if (!IsAlive) return;

        Hunger    += 5;
        Energy    -= 3;
        Happiness -= 2;

        if (Hunger >= 90)  Health -= 10; // голод шкодить здоров'ю
        if (Energy <= 10)  Happiness -= 5;
        if (Happiness <= 0 && Hunger >= 95) Health -= 5;

        Age++;

        if (Health <= 0)
        {
            IsAlive = false;
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"\n  💀 {Name} не витримав(ла)... Дбайте краще про своїх улюбленців!\n");
            Console.ResetColor();
        }
    }

    // ─── Допоміжні методи ────────────────────────────────────────────────────

    protected void ThrowIfDead()
    {
        if (!IsAlive) throw new PetDeadException(Name);
    }

    public string MoodEmoji() => Mood switch
    {
        PetMood.Ecstatic  => "🤩",
        PetMood.Happy     => "😄",
        PetMood.Content   => "🙂",
        PetMood.Neutral   => "😐",
        PetMood.Sad       => "😢",
        PetMood.Miserable => "😭",
        PetMood.Sick      => "🤒",
        PetMood.Dead      => "💀",
        _                 => "❓"
    };

    public string MoodName() => Mood switch
    {
        PetMood.Ecstatic  => "Захоплений",
        PetMood.Happy     => "Щасливий",
        PetMood.Content   => "Задоволений",
        PetMood.Neutral   => "Нейтральний",
        PetMood.Sad       => "Сумний",
        PetMood.Miserable => "Нещасний",
        PetMood.Sick      => "Хворий",
        PetMood.Dead      => "Помер",
        _                 => "Невідомо"
    };

    public static string StatBar(int value, int max = 100, int width = 20)
    {
        int filled = (int)((double)value / max * width);
        return "[" + new string('█', filled) + new string('░', width - filled) + "]";
    }

    public virtual string GetStatusString()
    {
        string status = IsAlive
            ? $"{MoodEmoji()} {MoodName()}"
            : "💀 Помер";

        return
            $"  ┌──────────────────────────────────────────┐\n" +
            $"  │  🐾 {Name,-10}  ({Type})  Вік: {Age} тіків{new string(' ', Math.Max(0, 10 - Age.ToString().Length))} │\n" +
            $"  ├──────────────────────────────────────────┤\n" +
            $"  │  ❤️  Здоров'я  {StatBar(Health)}  {Health,3}/100  │\n" +
            $"  │  🍖 Голод     {StatBar(Hunger )}  {Hunger,3}/100  │\n" +
            $"  │  😊 Щастя     {StatBar(Happiness)}  {Happiness,3}/100  │\n" +
            $"  │  ⚡ Енергія   {StatBar(Energy )}  {Energy,3}/100  │\n" +
            $"  ├──────────────────────────────────────────┤\n" +
            $"  │  Стан: {status,-35}│\n" +
            $"  └──────────────────────────────────────────┘";
    }

    /// <summary>Застосовує зміни від події системи подій.</summary>
    public void ApplyEvent(int healthDelta, int hungerDelta, int happinessDelta, int energyDelta)
    {
        Health    += healthDelta;
        Hunger    += hungerDelta;
        Happiness += happinessDelta;
        Energy    += energyDelta;
    }

    // ─── Серіалізація ────────────────────────────────────────────────────────

    public virtual Dictionary<string, object> ToDictionary() => new()
    {
        ["petClass"]  = GetType().Name,
        ["name"]      = Name,
        ["type"]      = Type.ToString(),
        ["health"]    = Health,
        ["hunger"]    = Hunger,
        ["happiness"] = Happiness,
        ["energy"]    = Energy,
        ["age"]       = Age,
        ["isAlive"]   = IsAlive,
        ["bornAt"]    = BornAt.ToString("O")
    };

    public override string ToString() =>
        $"{MoodEmoji()} {Name} ({Type}) | Вік: {Age} | {MoodName()}";
}
