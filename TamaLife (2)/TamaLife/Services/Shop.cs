using TamaLife.Exceptions;
using TamaLife.Models;

namespace TamaLife.Services;

/// <summary>
/// Магазин: містить список товарів, дозволяє купувати предмети за монети.
/// </summary>
public class Shop
{
    private readonly List<Item> _catalog;

    public Shop()
    {
        _catalog = new List<Item>
        {
            // ─── Їжа ───────────────────────────────────────────────────────
            new FoodItem("Кібл",            15,  30,  0,  "🥣"),
            new FoodItem("Рибка",           25,  40,  5,  "🐟"),
            new FoodItem("М'ясо",           35,  55, 10,  "🥩"),
            new FoodItem("Делікатес",       60,  70, 20,  "🍗"),
            new FoodItem("Магічне зілля",   80,  50, 30,  "🧪"),

            // ─── Іграшки ──────────────────────────────────────────────────
            new ToyItem("М'яч",             20,  20, "⚽"),
            new ToyItem("Мотузка",          15,  15, "🪢"),
            new ToyItem("Лазерна указка",   30,  30, "🔦"),
            new ToyItem("Інтерактивна іграшка", 50, 45, "🎮"),

            // ─── Ліки ─────────────────────────────────────────────────────
            new MedicineItem("Краплі",           30, 20, "💧"),
            new MedicineItem("Таблетки",         50, 40, "💊"),
            new MedicineItem("Чудо-мікстура",   100, 70, "🧬"),
        };
    }

    public IReadOnlyList<Item> Catalog => _catalog.AsReadOnly();

    /// <summary>
    /// Виводить каталог магазину на консоль.
    /// </summary>
    public void PrintCatalog()
    {
        Console.WriteLine("\n  ╔══════════════════════════════════════════════╗");
        Console.WriteLine("  ║           🏪  МАГАЗИН TAMALIFE              ║");
        Console.WriteLine("  ╠══════════════════════════════════════════════╣");

        Console.WriteLine("  ║  🍖 ЇЖА                                     ║");
        int index = 1;
        foreach (var item in _catalog.OfType<FoodItem>())
            Console.WriteLine($"  ║  {index++,2}. {item.Emoji} {item.Name,-20} {item.Price,4} монет  ║");

        Console.WriteLine("  ╠══════════════════════════════════════════════╣");
        Console.WriteLine("  ║  🎾 ІГРАШКИ                                 ║");
        foreach (var item in _catalog.OfType<ToyItem>())
            Console.WriteLine($"  ║  {index++,2}. {item.Emoji} {item.Name,-20} {item.Price,4} монет  ║");

        Console.WriteLine("  ╠══════════════════════════════════════════════╣");
        Console.WriteLine("  ║  💊 ЛІКИ                                    ║");
        foreach (var item in _catalog.OfType<MedicineItem>())
            Console.WriteLine($"  ║  {index++,2}. {item.Emoji} {item.Name,-20} {item.Price,4} монет  ║");

        Console.WriteLine("  ╚══════════════════════════════════════════════╝");
    }

    /// <summary>
    /// Купує предмет за індексом (1-based) і додає до інвентарю власника.
    /// </summary>
    /// <exception cref="InsufficientFundsException">Якщо монет недостатньо.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Якщо індекс некоректний.</exception>
    public Item Buy(PetOwner owner, int itemIndex)
    {
        if (itemIndex < 1 || itemIndex > _catalog.Count)
            throw new ArgumentOutOfRangeException(nameof(itemIndex),
                $"Оберіть товар від 1 до {_catalog.Count}.");

        var item = _catalog[itemIndex - 1];

        if (owner.Coins < item.Price)
            throw new InsufficientFundsException(item.Price, owner.Coins);

        owner.SpendCoins(item.Price);
        owner.Inventory.Add(item);

        Console.WriteLine($"  ✅ Куплено: {item.Emoji} {item.Name} за {item.Price} монет. " +
                          $"Залишок: {owner.Coins} монет.");
        return item;
    }

    public Item? GetByIndex(int index)
    {
        if (index < 1 || index > _catalog.Count) return null;
        return _catalog[index - 1];
    }
}
