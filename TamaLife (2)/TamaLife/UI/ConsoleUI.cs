using TamaLife.Enums;
using TamaLife.Models;
using TamaLife.Services;

namespace TamaLife.UI;

/// <summary>
/// Клас відповідає виключно за відображення інтерфейсу та читання введення користувача.
/// Відокремлює UI-логіку від ігрової логіки (принцип єдиної відповідальності).
/// </summary>
public static class ConsoleUI
{
    // ─── Заголовок ───────────────────────────────────────────────────────────

    public static void ShowTitle()
    {
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine(@"
  ╔══════════════════════════════════════════════════════╗
  ║                                                      ║
  ║    🐾  T A M A L I F E  —  Virtual Pet Simulator    ║
  ║                                                      ║
  ║         Доглядайте за своїм улюбленцем!             ║
  ║                                                      ║
  ╚══════════════════════════════════════════════════════╝
");
        Console.ResetColor();
    }

    // ─── Головне меню ────────────────────────────────────────────────────────

    public static int ShowMainMenu(PetOwner owner)
    {
        Console.WriteLine($"\n  {owner}");
        Console.WriteLine();
        Console.WriteLine("  ┌─────────────────────────────────┐");
        Console.WriteLine("  │         ГОЛОВНЕ МЕНЮ            │");
        Console.WriteLine("  ├─────────────────────────────────┤");
        Console.WriteLine("  │  1. 🐾 Переглянути улюбленців   │");
        Console.WriteLine("  │  2. 🎒 Використати предмет      │");
        Console.WriteLine("  │  3. 💤 Покласти спати           │");
        Console.WriteLine("  │  4. 🔊 Поспілкуватися           │");
        Console.WriteLine("  │  5. 🏪 Магазин                  │");
        Console.WriteLine("  │  6. ➕ Новий улюбленець         │");
        Console.WriteLine("  │  7. ⏭️  Пропустити час (тік)    │");
        Console.WriteLine("  │  8. 💾 Зберегти гру             │");
        Console.WriteLine("  │  0. 🚪 Вийти                    │");
        Console.WriteLine("  └─────────────────────────────────┘");
        Console.Write("  Ваш вибір: ");
        return ReadInt(0, 8);
    }

    // ─── Улюбленці ───────────────────────────────────────────────────────────

    public static void ShowAllPets(PetOwner owner)
    {
        Console.WriteLine("\n  ═══════════════ ВАШІ УЛЮБЛЕНЦІ ═══════════════");
        if (!owner.Pets.Any())
        {
            Console.WriteLine("  У вас ще немає улюбленців. Придбайте першого!");
            return;
        }
        for (int i = 0; i < owner.Pets.Count; i++)
        {
            Console.WriteLine($"\n  [{i + 1}] {owner.Pets[i].GetDescription()}");
            Console.WriteLine(owner.Pets[i].GetStatusString());
        }
    }

    public static int SelectPet(PetOwner owner)
    {
        Console.WriteLine("\n  Оберіть улюбленця:");
        for (int i = 0; i < owner.Pets.Count; i++)
            Console.WriteLine($"    {i + 1}. {owner.Pets[i]}");
        Console.Write("  Номер: ");
        return ReadInt(1, owner.Pets.Count);
    }

    // ─── Предмети ────────────────────────────────────────────────────────────

    public static void ShowInventory(PetOwner owner)
    {
        Console.WriteLine("\n  ═══════════════ ІНВЕНТАР ═══════════════");
        owner.Inventory.PrintInventory();
    }

    public static int SelectInventoryItem(PetOwner owner)
    {
        Console.Write("  Номер предмета: ");
        return ReadInt(1, owner.Inventory.TotalItems > 0 ? owner.Inventory.GetAll().Count : 1);
    }

    // ─── Новий улюбленець ────────────────────────────────────────────────────

    public static (string Name, PetType Type) AskNewPet()
    {
        Console.Write("\n  Введіть ім'я улюбленця: ");
        string name = Console.ReadLine()?.Trim() ?? "Безіменний";
        if (string.IsNullOrWhiteSpace(name)) name = "Безіменний";

        Console.WriteLine("  Оберіть тип:");
        Console.WriteLine("    1. 🐱 Кіт    — незалежний, любить сон");
        Console.WriteLine("    2. 🐶 Пес    — вірний, любить гру");
        Console.WriteLine("    3. 🐉 Дракон — рідкісний, дуже витривалий");
        Console.Write("  Номер: ");
        int choice = ReadInt(1, 3);
        PetType type = choice switch { 1 => PetType.Cat, 2 => PetType.Dog, _ => PetType.Dragon };
        return (name, type);
    }

    // ─── Старт / завантаження ────────────────────────────────────────────────

    public static int ShowStartMenu()
    {
        Console.WriteLine("  ┌─────────────────────────────────┐");
        Console.WriteLine("  │  1. 🆕 Нова гра                 │");
        Console.WriteLine("  │  2. 📂 Завантажити збереження   │");
        Console.WriteLine("  │  0. 🚪 Вийти                    │");
        Console.WriteLine("  └─────────────────────────────────┘");
        Console.Write("  Ваш вибір: ");
        return ReadInt(0, 2);
    }

    public static string AskOwnerName()
    {
        Console.Write("  Введіть ваше ім'я: ");
        string name = Console.ReadLine()?.Trim() ?? "Гравець";
        return string.IsNullOrWhiteSpace(name) ? "Гравець" : name;
    }

    public static int AskShopItem(int maxIndex)
    {
        Console.Write($"\n  Оберіть товар (1-{maxIndex}), або 0 — вихід: ");
        return ReadInt(0, maxIndex);
    }

    // ─── Утиліти ─────────────────────────────────────────────────────────────

    public static void Pause()
    {
        Console.WriteLine("\n  Натисніть будь-яку клавішу...");
        Console.ReadKey(true);
    }

    public static void PrintSuccess(string msg)
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"  ✅ {msg}");
        Console.ResetColor();
    }

    public static void PrintError(string msg)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"  ❌ {msg}");
        Console.ResetColor();
    }

    public static void PrintWarning(string msg)
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine($"  ⚠️  {msg}");
        Console.ResetColor();
    }

    /// <summary>Безпечне читання цілого числа в діапазоні [min, max].</summary>
    public static int ReadInt(int min, int max)
    {
        while (true)
        {
            string? input = Console.ReadLine();
            if (int.TryParse(input, out int value) && value >= min && value <= max)
                return value;
            Console.Write($"  Введіть число від {min} до {max}: ");
        }
    }
}
