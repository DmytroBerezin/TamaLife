using TamaLife.Models;

namespace TamaLife.Services;

/// <summary>
/// Система випадкових подій: генерує події, що впливають на стан улюбленців та монети.
/// </summary>
public class EventSystem
{
    private static readonly Random _rng = new();

    private record GameEvent(
        string Message,
        int HealthDelta,
        int HungerDelta,
        int HappinessDelta,
        int EnergyDelta,
        int CoinsDelta
    );

    private readonly List<GameEvent> _positiveEvents = new()
    {
        new("🌟 Чудовий день! {0} знайшов(ла) монетку!",       5,  0, 10,  5, 20),
        new("🌈 {0} зустрів(ла) друга і пограв(ла) з ним!",    0,  5, 20,  -10, 0),
        new("🎁 Сусід пригостив {0} смаколиком!",              3, -20, 5,  5, 0),
        new("☀️ Ідеальна погода — {0} в чудовому настрої!",    5,  0, 15,  10, 0),
        new("🏆 {0} виграв(ла) міні-конкурс! +30 монет!",      0,  0, 20,  0, 30),
    };

    private readonly List<GameEvent> _negativeEvents = new()
    {
        new("🌧️ Дощ засмутив {0}.",                           0,  5, -15,  -5, 0),
        new("🤧 {0} трошки застудився(лась).",                -15,  5, -10,  -10, 0),
        new("😴 {0} не міг(ла) спати вночі.",                  0,  5,  -5,  -20, 0),
        new("🐜 {0} злякав(ла) комаха!",                       0,  0, -10,  0, 0),
        new("💸 Ви випадково загубили 15 монет!",               0,  0,  -5,  0, -15),
    };

    /// <summary>
    /// З ймовірністю 30% генерує випадкову подію для живого улюбленця.
    /// </summary>
    public void TryTriggerEvent(Pet pet, Models.PetOwner owner)
    {
        if (!pet.IsAlive) return;
        if (_rng.Next(100) >= 30) return;  // 70% — нічого не відбувається

        bool isPositive = _rng.Next(2) == 0;
        var events = isPositive ? _positiveEvents : _negativeEvents;
        var ev = events[_rng.Next(events.Count)];

        string msg = string.Format(ev.Message, pet.Name);
        Console.ForegroundColor = isPositive ? ConsoleColor.Green : ConsoleColor.Yellow;
        Console.WriteLine($"\n  ⚡ ПОДІЯ: {msg}");
        Console.ResetColor();

        // Застосовуємо ефекти через рефлексію захищених властивостей — 
        // замість цього використовуємо публічний метод ApplyEvent
        pet.ApplyEvent(ev.HealthDelta, ev.HungerDelta, ev.HappinessDelta, ev.EnergyDelta);

        if (ev.CoinsDelta > 0)  owner.EarnCoins(ev.CoinsDelta);
        else if (ev.CoinsDelta < 0) owner.SpendCoins(Math.Abs(ev.CoinsDelta));
    }
}
