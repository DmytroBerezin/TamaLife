using TamaLife.Enums;
using TamaLife.Interfaces;

namespace TamaLife.Models;

// ============================================================
//  АБСТРАКТНИЙ БАЗОВИЙ КЛАС ПРЕДМЕТА
// ============================================================

/// <summary>
/// Абстрактний базовий клас для всіх ігрових предметів.
/// Демонструє принципи: абстракція, інкапсуляція.
/// </summary>
public abstract class Item : IUsable, ISerializable
{
    // --- Поля ---
    private string _name;
    private int _price;

    // --- Конструктор ---
    protected Item(string name, int price, ItemType itemType, string emoji)
    {
        _name = !string.IsNullOrWhiteSpace(name)
            ? name
            : throw new ArgumentException("Назва предмета не може бути порожньою.");
        _price = price > 0
            ? price
            : throw new ArgumentOutOfRangeException(nameof(price), "Ціна має бути більше 0.");
        ItemType = itemType;
        Emoji = emoji;
    }

    // --- Властивості ---
    public string Name
    {
        get => _name;
        protected set => _name = !string.IsNullOrWhiteSpace(value)
            ? value
            : throw new ArgumentException("Назва не може бути порожньою.");
    }

    public int Price
    {
        get => _price;
        protected set => _price = value > 0
            ? value
            : throw new ArgumentOutOfRangeException(nameof(value));
    }

    public ItemType ItemType { get; init; }
    public string Emoji { get; init; }

    // --- Абстрактні методи (обов'язкові для реалізації в підкласах) ---
    public abstract void Use(Pet pet);
    public abstract string GetEffectDescription();

    // --- Реалізація інтерфейсу ---
    public virtual Dictionary<string, object> ToDictionary() =>
        new() { ["name"] = Name, ["price"] = Price, ["type"] = ItemType.ToString() };

    public override string ToString() =>
        $"{Emoji} {Name} — {Price} монет ({GetEffectDescription()})";
}


// ============================================================
//  ЇЖА
// ============================================================

/// <summary>
/// Предмет типу "Їжа". Відновлює голод та може підвищувати здоров'я.
/// </summary>
public class FoodItem : Item
{
    public int HungerRestore { get; private set; }
    public int HealthBoost { get; private set; }

    public FoodItem(string name, int price, int hungerRestore, int healthBoost = 0, string emoji = "🍖")
        : base(name, price, ItemType.Food, emoji)
    {
        HungerRestore = hungerRestore >= 0
            ? hungerRestore
            : throw new ArgumentOutOfRangeException(nameof(hungerRestore));
        HealthBoost = healthBoost;
    }

    public override void Use(Pet pet) => pet.Eat(this);

    public override string GetEffectDescription() =>
        $"-{HungerRestore} голоду" + (HealthBoost > 0 ? $", +{HealthBoost} здоров'я" : "");

    public override Dictionary<string, object> ToDictionary()
    {
        var dict = base.ToDictionary();
        dict["hungerRestore"] = HungerRestore;
        dict["healthBoost"] = HealthBoost;
        return dict;
    }
}


// ============================================================
//  ІГРАШКА
// ============================================================

/// <summary>
/// Предмет типу "Іграшка". Підвищує щастя, але витрачає енергію.
/// </summary>
public class ToyItem : Item
{
    public int HappinessBoost { get; private set; }

    public ToyItem(string name, int price, int happinessBoost, string emoji = "🎾")
        : base(name, price, ItemType.Toy, emoji)
    {
        HappinessBoost = happinessBoost >= 0
            ? happinessBoost
            : throw new ArgumentOutOfRangeException(nameof(happinessBoost));
    }

    public override void Use(Pet pet) => pet.Play(this);

    public override string GetEffectDescription() => $"+{HappinessBoost} щастя";

    public override Dictionary<string, object> ToDictionary()
    {
        var dict = base.ToDictionary();
        dict["happinessBoost"] = HappinessBoost;
        return dict;
    }
}


// ============================================================
//  ЛІКИ
// ============================================================

/// <summary>
/// Предмет типу "Ліки". Відновлює здоров'я улюбленця.
/// </summary>
public class MedicineItem : Item
{
    public int HealAmount { get; private set; }

    public MedicineItem(string name, int price, int healAmount, string emoji = "💊")
        : base(name, price, ItemType.Medicine, emoji)
    {
        HealAmount = healAmount >= 0
            ? healAmount
            : throw new ArgumentOutOfRangeException(nameof(healAmount));
    }

    public override void Use(Pet pet) => pet.TakeMedicine(this);

    public override string GetEffectDescription() => $"+{HealAmount} здоров'я";

    public override Dictionary<string, object> ToDictionary()
    {
        var dict = base.ToDictionary();
        dict["healAmount"] = HealAmount;
        return dict;
    }
}
