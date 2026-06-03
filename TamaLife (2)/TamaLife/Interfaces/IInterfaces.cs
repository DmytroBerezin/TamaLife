using TamaLife.Models;

namespace TamaLife.Interfaces;

/// <summary>
/// Інтерфейс для предметів, які можна використовувати на улюбленці.
/// </summary>
public interface IUsable
{
    /// <summary>Застосовує предмет до улюбленця.</summary>
    void Use(Pet pet);

    /// <summary>Повертає опис ефекту предмета.</summary>
    string GetEffectDescription();
}

/// <summary>
/// Інтерфейс для об'єктів, стан яких можна серіалізувати.
/// </summary>
public interface ISerializable
{
    /// <summary>Повертає дані об'єкта у вигляді словника для збереження.</summary>
    Dictionary<string, object> ToDictionary();
}
