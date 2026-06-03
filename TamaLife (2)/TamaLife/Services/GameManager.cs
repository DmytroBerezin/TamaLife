using TamaLife.Enums;
using TamaLife.Exceptions;
using TamaLife.Models;

namespace TamaLife.Services;

/// <summary>
/// Головний менеджер гри. Управляє ігровим циклом, тіками та взаємодіями.
/// Реалізує патерн Singleton.
/// </summary>
public class GameManager
{
    // ─── Singleton ───────────────────────────────────────────────────────────
    private static GameManager? _instance;
    public static GameManager Instance => _instance ??= new GameManager();
    private GameManager() { }

    // ─── Поля ────────────────────────────────────────────────────────────────
    private PetOwner? _owner;
    private readonly Shop _shop = new();
    private readonly EventSystem _eventSystem = new();
    private int _tickCount = 0;
    private bool _running = false;

    // ─── Ініціалізація ───────────────────────────────────────────────────────

    public void Initialize(PetOwner owner)
    {
        _owner = owner ?? throw new ArgumentNullException(nameof(owner));
        _running = true;
    }

    public bool IsRunning => _running;
    public PetOwner Owner => _owner ?? throw new InvalidOperationException("Гра не ініціалізована.");
    public Shop Shop => _shop;

    // ─── Головний цикл гри ───────────────────────────────────────────────────

    /// <summary>Виконує один ігровий тік: оновлює всіх улюбленців і тригерить події.</summary>
    public void Tick()
    {
        if (_owner == null) return;
        _tickCount++;

        foreach (var pet in _owner.Pets)
        {
            pet.Tick();
            _eventSystem.TryTriggerEvent(pet, _owner);
        }

        // Кожні 10 тіків — нараховуємо бонусні монети
        if (_tickCount % 10 == 0)
        {
            int bonus = 5 * _owner.AlivePetsCount;
            if (bonus > 0)
            {
                _owner.EarnCoins(bonus);
                Console.WriteLine($"\n  💰 Бонус за доглянутих улюбленців: +{bonus} монет!");
            }
        }
    }

    // ─── Дії з улюбленцями ───────────────────────────────────────────────────

    /// <summary>Використовує предмет з інвентарю на вибраному улюбленці.</summary>
    public void UseItemOnPet(int itemIndex, int petIndex)
    {
        EnsureInitialized();
        var pet  = _owner!.GetPetByIndex(petIndex)
            ?? throw new ArgumentOutOfRangeException(nameof(petIndex), "Такого улюбленця не існує.");
        var item = _owner.Inventory.GetByIndex(itemIndex)
            ?? throw new ArgumentOutOfRangeException(nameof(itemIndex), "Такого предмета немає.");

        try
        {
            item.Use(pet);
            _owner.Inventory.Remove(item.Name);
            Tick(); // кожна дія — це тік часу
        }
        catch (PetDeadException ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"  ❌ {ex.Message}");
            Console.ResetColor();
        }
        catch (InvalidActionException ex)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"  ⚠️  {ex.Message}");
            Console.ResetColor();
        }
    }

    /// <summary>Вкладає улюбленця спати.</summary>
    public void PutPetToSleep(int petIndex)
    {
        EnsureInitialized();
        var pet = _owner!.GetPetByIndex(petIndex)
            ?? throw new ArgumentOutOfRangeException(nameof(petIndex), "Такого улюбленця не існує.");
        try
        {
            pet.Sleep();
            Tick();
        }
        catch (PetDeadException ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"  ❌ {ex.Message}");
            Console.ResetColor();
        }
    }

    /// <summary>Улюбленець "говорить" (видає звук).</summary>
    public void PetSpeak(int petIndex)
    {
        EnsureInitialized();
        var pet = _owner!.GetPetByIndex(petIndex)
            ?? throw new ArgumentOutOfRangeException(nameof(petIndex));
        if (!pet.IsAlive)
        {
            Console.WriteLine($"  💀 {pet.Name} вже не може говорити...");
            return;
        }
        Console.WriteLine($"  🔊 {pet.Name} каже: «{pet.MakeSound()}»");
    }

    /// <summary>Купівля предмета в магазині.</summary>
    public void BuyItem(int itemIndex)
    {
        EnsureInitialized();
        try
        {
            _shop.Buy(_owner!, itemIndex);
        }
        catch (InsufficientFundsException ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"  ❌ {ex.Message}");
            Console.ResetColor();
        }
        catch (ArgumentOutOfRangeException ex)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"  ⚠️  {ex.Message}");
            Console.ResetColor();
        }
    }

    /// <summary>Додає нового улюбленця.</summary>
    public void AddNewPet(string name, PetType type)
    {
        EnsureInitialized();
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Ім'я улюбленця не може бути порожнім.");

        Pet pet = type switch
        {
            PetType.Cat    => new Cat(name),
            PetType.Dog    => new Dog(name),
            PetType.Dragon => new Dragon(name),
            _ => throw new ArgumentOutOfRangeException(nameof(type))
        };
        _owner!.AddPet(pet);
    }

    // ─── Збереження / завантаження ───────────────────────────────────────────

    public void SaveGame(string? path = null)
    {
        EnsureInitialized();
        try { FileManager.Save(_owner!, path); }
        catch (SaveFileException ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"  ❌ Помилка збереження: {ex.Message}");
            Console.ResetColor();
        }
    }

    public bool LoadGame(string? path = null)
    {
        try
        {
            _owner = FileManager.Load(path);
            _running = true;
            return true;
        }
        catch (SaveFileException ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"  ❌ Помилка завантаження: {ex.Message}");
            Console.ResetColor();
            return false;
        }
    }

    // ─── Допоміжні ───────────────────────────────────────────────────────────

    private void EnsureInitialized()
    {
        if (_owner == null)
            throw new InvalidOperationException("Гра не ініціалізована. Спочатку створіть або завантажте гру.");
    }

    public void Quit() => _running = false;
}
