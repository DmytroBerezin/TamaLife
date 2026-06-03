using TamaLife.Data;
using TamaLife.Enums;
using TamaLife.Exceptions;
using TamaLife.Models;
using TamaLife.Services;

namespace TamaLife.Web.Services;

public enum LogType { Normal, Success, Warning, Error, Event }

public record LogEntry(string Message, LogType Type, DateTime Time);

/// <summary>
/// Сервіс стану гри для Blazor.
/// Тепер зберігає дані у MySQL через DatabaseRepository замість JSON файлів.
/// </summary>
public class GameStateService
{
    // ─── Залежності (Dependency Injection) ───────────────────────────────────
    private readonly DatabaseRepository _db;

    public GameStateService(DatabaseRepository db)
    {
        _db = db;
    }

    // ─── Стан ────────────────────────────────────────────────────────────────
    public PetOwner? Owner { get; private set; }
    public List<LogEntry> GameLog { get; } = new();
    public bool IsGameStarted => Owner != null;

    private readonly Shop _shop = new();
    private readonly EventSystem _eventSystem = new();
    private int _tickCount = 0;

    public Shop Shop => _shop;



    // ─── Подія зміни стану (Blazor re-render) ────────────────────────────────
    public event Action? OnChange;
    private void Notify() => OnChange?.Invoke();

    // ─── Ініціалізація ───────────────────────────────────────────────────────

    public void StartNewGame(string ownerName, string petName, PetType petType)
    {
        Owner = new PetOwner(ownerName, 150);
        var pet = CreatePet(petName, petType);
        Owner.AddPet(pet);
        GameLog.Clear();
        _tickCount = 0;
        AddLog($"🎉 Ласкаво просимо, {ownerName}! Ваш перший улюбленець — {petName}.", LogType.Success);
        AddLog("💰 Стартовий капітал: 150 монет.", LogType.Normal);
        Notify();
    }

    /// <summary>Зберігає поточний стан гри у MySQL.</summary>
    public async Task SaveGameAsync()
    {
        if (Owner == null) return;
        try
        {
            await _db.SaveAsync(Owner);
            AddLog("💾 Гру збережено у базу даних!", LogType.Success);
        }
        catch (SaveFileException ex)
        {
            AddLog($"❌ Помилка збереження: {ex.Message}", LogType.Error);
        }
        Notify();
    }

    /// <summary>Завантажує останній збережений стан з MySQL.</summary>
    public async Task<bool> LoadGameAsync()
    {
        try
        {
            Owner = await _db.LoadLatestAsync();
            GameLog.Clear();
            _tickCount = 0;
            AddLog($"📂 Гру завантажено з бази даних! Вітаємо, {Owner.Name}!", LogType.Success);
            Notify();
            return true;
        }
        catch (SaveFileException ex)
        {
            AddLog($"❌ Помилка завантаження: {ex.Message}", LogType.Error);
            Notify();
            return false;
        }
    }

    /// <summary>Завантажує гру конкретного власника за іменем.</summary>
    public async Task<bool> LoadGameByNameAsync(string ownerName)
    {
        try
        {
            Owner = await _db.LoadAsync(ownerName);
            GameLog.Clear();
            _tickCount = 0;
            AddLog($"📂 Збереження «{ownerName}» завантажено!", LogType.Success);
            Notify();
            return true;
        }
        catch (SaveFileException ex)
        {
            AddLog($"❌ {ex.Message}", LogType.Error);
            Notify();
            return false;
        }
    }

    /// <summary>Повертає список усіх збережень з БД.</summary>
    public Task<List<(string Name, int Coins, DateTime SavedAt)>> GetAllSavesAsync()
        => _db.GetAllSavesAsync();

    public Task<bool> HasAnySaveAsync() => _db.HasAnySaveAsync();

    // ─── Дії з улюбленцями ───────────────────────────────────────────────────

    public void FeedPet(int petIndex, int itemIndex)
    {
        if (Owner == null) return;
        var pet  = Owner.GetPetByIndex(petIndex);
        var item = Owner.Inventory.GetByIndex(itemIndex);
        if (pet == null || item == null) return;
        try
        {
            CaptureAndRun(() => item.Use(pet), out string msg);
            Owner.Inventory.Remove(item.Name);
            AddLog(msg.Length > 0 ? msg : $"✅ {pet.Name} отримав «{item.Name}».", LogType.Success);
            DoTick();
        }
        catch (PetDeadException ex)       { AddLog(ex.Message, LogType.Error); }
        catch (InvalidActionException ex) { AddLog(ex.Message, LogType.Warning); }
        Notify();
    }

    public void PutToSleep(int petIndex)
    {
        if (Owner == null) return;
        var pet = Owner.GetPetByIndex(petIndex);
        if (pet == null) return;
        try
        {
            CaptureAndRun(() => pet.Sleep(), out string msg);
            AddLog(msg.Length > 0 ? msg : $"💤 {pet.Name} відпочиває.", LogType.Normal);
            DoTick();
        }
        catch (PetDeadException ex) { AddLog(ex.Message, LogType.Error); }
        Notify();
    }

    public void PetSpeak(int petIndex)
    {
        if (Owner == null) return;
        var pet = Owner.GetPetByIndex(petIndex);
        if (pet == null) return;
        if (!pet.IsAlive) { AddLog($"💀 {pet.Name} вже не може говорити.", LogType.Error); Notify(); return; }
        AddLog($"🔊 {pet.Name}: «{pet.MakeSound()}»", LogType.Normal);
        Notify();
    }

    public void SkipTicks(int count)
    {
        for (int i = 0; i < count; i++) DoTick();
        AddLog($"⏭️ Пройшло {count} ігрових тіків.", LogType.Normal);
        Notify();
    }

    public void AddNewPet(string name, PetType type)
    {
        if (Owner == null || string.IsNullOrWhiteSpace(name)) return;
        Owner.AddPet(CreatePet(name, type));
        AddLog($"🎉 Новий улюбленець — {name} ({type})!", LogType.Success);
        Notify();
    }

    public void BuyItem(int itemIndex)
    {
        if (Owner == null) return;
        try
        {
            var item = _shop.Buy(Owner, itemIndex);
            AddLog($"🛒 Куплено: {item.Emoji} {item.Name} за {item.Price} монет. Залишок: {Owner.Coins}.", LogType.Success);
        }
        catch (InsufficientFundsException ex) { AddLog($"💸 {ex.Message}", LogType.Error); }
        catch (ArgumentOutOfRangeException)   { AddLog("❌ Невірний вибір товару.", LogType.Error); }
        Notify();
    }

    // ─── Внутрішні методи ────────────────────────────────────────────────────

    private void DoTick()
    {
        if (Owner == null) return;
        _tickCount++;
        foreach (var pet in Owner.Pets)
        {
            bool wasAlive = pet.IsAlive;
            CaptureAndRun(() => pet.Tick(), out _);
            if (wasAlive && !pet.IsAlive)
                AddLog($"💀 {pet.Name} помер... Дбайте краще про улюбленців!", LogType.Error);
            TryEvent(pet);
        }
        if (_tickCount % 10 == 0)
        {
            int bonus = 5 * Owner.AlivePetsCount;
            if (bonus > 0) { Owner.EarnCoins(bonus); AddLog($"💰 Бонус: +{bonus} монет!", LogType.Success); }
        }
    }

    private void TryEvent(Pet pet)
    {
        if (!pet.IsAlive) return;
        var rng = new Random();
        if (rng.Next(100) >= 30) return;
        var events = new[]
        {
            ("🌟 {0} знайшов(ла) монетку!",       5, 0,  10,  5,  20,  true),
            ("🌈 {0} пограв(ла) з другом!",        0, 5,  20,-10,   0,  true),
            ("🎁 Сусід пригостив {0} смаколиком!", 3,-20,  5,  5,   0,  true),
            ("☀️ Ідеальна погода!",                5, 0,  15, 10,   0,  true),
            ("🏆 {0} виграв(ла) конкурс!",         0, 0,  20,  0,  30,  true),
            ("🌧️ Дощ засмутив {0}.",               0, 5, -15, -5,   0, false),
            ("🤧 {0} трохи застудився(лась).",    -15, 5,-10,-10,   0, false),
            ("😴 {0} не міг(ла) спати вночі.",     0, 5,  -5,-20,   0, false),
            ("💸 Ви загубили 15 монет!",            0, 0,  -5,  0, -15, false),
        };
        var (msg, hp, hunger, happy, energy, coins, positive) = events[rng.Next(events.Length)];
        pet.ApplyEvent(hp, hunger, happy, energy);
        if (Owner != null)
        {
            if (coins > 0) Owner.EarnCoins(coins);
            else if (coins < 0) Owner.SpendCoins(-coins);
        }
        AddLog($"⚡ ПОДІЯ: {string.Format(msg, pet.Name)}", positive ? LogType.Event : LogType.Warning);
    }

    private static void CaptureAndRun(Action action, out string captured)
    {
        var sw = new StringWriter();
        var old = Console.Out;
        Console.SetOut(sw);
        try { action(); } finally { Console.SetOut(old); }
        captured = sw.ToString().Replace("  ", "").Trim();
    }

    private static Pet CreatePet(string name, PetType type) => type switch
    {
        PetType.Cat    => new Cat(name),
        PetType.Dog    => new Dog(name),
        PetType.Dragon => new Dragon(name),
        _ => throw new ArgumentOutOfRangeException()
    };

    private void AddLog(string message, LogType type)
    {
        GameLog.Insert(0, new LogEntry(message, type, DateTime.Now));
        if (GameLog.Count > 60) GameLog.RemoveAt(GameLog.Count - 1);
    }
}
