using TamaLife.Interfaces;

namespace TamaLife.Models;

// ============================================================
//  ІНВЕНТАР
// ============================================================

/// <summary>
/// Інвентар гравця — зберігає предмети та їх кількість.
/// </summary>
public class Inventory : ISerializable
{
    private readonly Dictionary<string, (Item Item, int Count)> _items = new();

    public int TotalItems => _items.Values.Sum(x => x.Count);

    /// <summary>Додає предмет до інвентарю.</summary>
    public void Add(Item item, int count = 1)
    {
        if (count <= 0) throw new ArgumentOutOfRangeException(nameof(count));
        if (_items.TryGetValue(item.Name, out var existing))
            _items[item.Name] = (existing.Item, existing.Count + count);
        else
            _items[item.Name] = (item, count);
    }

    /// <summary>Видаляє один екземпляр предмета. Повертає false, якщо предмета немає.</summary>
    public bool Remove(string itemName)
    {
        if (!_items.TryGetValue(itemName, out var entry)) return false;
        if (entry.Count <= 1)
            _items.Remove(itemName);
        else
            _items[itemName] = (entry.Item, entry.Count - 1);
        return true;
    }

    /// <summary>Повертає список усіх предметів у інвентарі.</summary>
    public IReadOnlyList<(Item Item, int Count)> GetAll() =>
        _items.Values.ToList().AsReadOnly();

    /// <summary>Знаходить предмет за номером зі списку (1-based).</summary>
    public Item? GetByIndex(int index)
    {
        var list = _items.Values.ToList();
        if (index < 1 || index > list.Count) return null;
        return list[index - 1].Item;
    }

    public bool HasItem(string name) => _items.ContainsKey(name);

    public void PrintInventory()
    {
        if (!_items.Any())
        {
            Console.WriteLine("  Інвентар порожній.");
            return;
        }
        int i = 1;
        foreach (var (item, count) in _items.Values)
            Console.WriteLine($"  {i++,2}. {item}  x{count}");
    }

    public Dictionary<string, object> ToDictionary()
    {
        var list = _items.Values
            .Select(x =>
            {
                var d = x.Item.ToDictionary();
                d["count"] = x.Count;
                return d;
            }).ToList<object>();
        return new() { ["items"] = list };
    }
}


// ============================================================
//  ВЛАСНИК УЛЮБЛЕНЦЯ
// ============================================================

/// <summary>
/// Клас власника — зберігає монети, список улюбленців та інвентар.
/// </summary>
public class PetOwner : ISerializable
{
    // --- Поля ---
    private string _name;
    private int _coins;
    private readonly List<Pet> _pets = new();

    // --- Конструктор ---
    public PetOwner(string name, int startingCoins = 150)
    {
        _name = !string.IsNullOrWhiteSpace(name)
            ? name
            : throw new ArgumentException("Ім'я власника не може бути порожнім.");
        _coins = startingCoins >= 0 ? startingCoins : 0;
        Inventory = new Inventory();
    }

    // --- Властивості ---
    public string Name
    {
        get => _name;
        set => _name = !string.IsNullOrWhiteSpace(value)
            ? value
            : throw new ArgumentException("Ім'я не може бути порожнім.");
    }

    public int Coins
    {
        get => _coins;
        private set => _coins = Math.Max(value, 0);
    }

    public Inventory Inventory { get; init; }

    public IReadOnlyList<Pet> Pets => _pets.AsReadOnly();

    public int AlivePetsCount => _pets.Count(p => p.IsAlive);

    // --- Методи ---
    public void AddPet(Pet pet)
    {
        ArgumentNullException.ThrowIfNull(pet);
        _pets.Add(pet);
        Console.WriteLine($"  🎉 {pet.Name} ({pet.Type}) тепер ваш улюбленець!");
    }

    public bool SpendCoins(int amount)
    {
        if (amount <= 0) throw new ArgumentOutOfRangeException(nameof(amount));
        if (_coins < amount) return false;
        _coins -= amount;
        return true;
    }

    public void EarnCoins(int amount)
    {
        if (amount <= 0) throw new ArgumentOutOfRangeException(nameof(amount));
        _coins += amount;
    }

    public Pet? GetPetByIndex(int index)
    {
        if (index < 1 || index > _pets.Count) return null;
        return _pets[index - 1];
    }

    /// <summary>Серіалізує власника у словник для збереження.</summary>
    public Dictionary<string, object> ToDictionary() => new()
    {
        ["name"]      = Name,
        ["coins"]     = Coins,
        ["pets"]      = _pets.Select(p => p.ToDictionary()).ToList<object>(),
        ["inventory"] = Inventory.ToDictionary()
    };

    public override string ToString() => $"👤 {Name} | 💰 {Coins} монет | 🐾 {AlivePetsCount} живих улюбленців";
}
