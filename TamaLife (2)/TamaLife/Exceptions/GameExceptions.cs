namespace TamaLife.Exceptions;

/// <summary>
/// Виняток, що виникає при спробі взаємодіяти з мертвим улюбленцем.
/// </summary>
public class PetDeadException : Exception
{
    public string PetName { get; }

    public PetDeadException(string petName)
        : base($"Улюбленець '{petName}' помер. Неможливо виконати цю дію.")
    {
        PetName = petName;
    }
}

/// <summary>
/// Виняток, що виникає при недостатній кількості монет для покупки.
/// </summary>
public class InsufficientFundsException : Exception
{
    public int Required { get; }
    public int Available { get; }

    public InsufficientFundsException(int required, int available)
        : base($"Недостатньо монет. Потрібно: {required}, наявно: {available}.")
    {
        Required = required;
        Available = available;
    }
}

/// <summary>
/// Виняток, що виникає при некоректній дії (наприклад, гра при нульовій енергії).
/// </summary>
public class InvalidActionException : Exception
{
    public InvalidActionException(string message) : base(message) { }
}

/// <summary>
/// Виняток, що виникає при помилці читання або запису файлу збереження.
/// </summary>
public class SaveFileException : Exception
{
    public SaveFileException(string message, Exception? inner = null)
        : base(message, inner) { }
}
