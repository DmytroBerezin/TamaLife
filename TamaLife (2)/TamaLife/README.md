# 🐾 TamaLife — Virtual Pet Simulator
### Курсова робота з ООП на C# | Тема 3: Симуляція віртуального світу

---

## 📋 Технічне завдання

### Мета
Розробити консольну симуляцію віртуального улюбленця ("тамагочі") мовою C#
з використанням принципів об'єктно-орієнтованого програмування.

### Функціональні вимоги
- Створення та управління кількома улюбленцями різних типів (кіт, пес, дракон)
- Годування, гра, сон, лікування улюбленців
- Система статів: здоров'я, голод, щастя, енергія
- Ігровий магазин із різними предметами
- Ігровий інвентар
- Система випадкових подій
- Збереження/завантаження стану гри у JSON-файл
- Система нарахування монет та бонусів
- Обробка виключних ситуацій

---

## 🏗️ Архітектура проєкту

```
TamaLife/
├── Enums/
│   ├── PetMood.cs       — стани настрою улюбленця
│   └── ItemType.cs      — типи предметів та улюбленців
│
├── Exceptions/
│   └── GameExceptions.cs — PetDeadException, InsufficientFundsException,
│                           InvalidActionException, SaveFileException
│
├── Interfaces/
│   └── IInterfaces.cs   — IUsable, ISerializable
│
├── Models/
│   ├── Pet.cs           — абстрактний базовий клас Pet
│   ├── Pets.cs          — Cat, Dog, Dragon (успадкування)
│   ├── Item.cs          — абстрактний Item; FoodItem, ToyItem, MedicineItem
│   └── PetOwner.cs      — власник + Inventory
│
├── Services/
│   ├── GameManager.cs   — Singleton, ігровий цикл
│   ├── Shop.cs          — магазин предметів
│   ├── EventSystem.cs   — випадкові події
│   └── FileManager.cs   — збереження/завантаження (потоковий I/O)
│
├── UI/
│   └── ConsoleUI.cs     — весь консольний інтерфейс
│
└── Program.cs           — точка входу, головний цикл
```

---

## 🎯 Принципи ООП

### 1. Абстракція
- `Pet` — абстрактний клас з абстрактними методами `MakeSound()`, `GetDescription()`
- `Item` — абстрактний клас з абстрактними методами `Use()`, `GetEffectDescription()`
- Конкретні деталі реалізації приховані від зовнішнього коду

### 2. Інкапсуляція
- Всі стати (`_health`, `_hunger` тощо) — приватні поля
- Доступ лише через властивості з валідацією та `Math.Clamp()`
- `protected set` — дозволяє зміну лише з класу та підкласів

### 3. Успадкування
```
Pet (abstract)
├── Cat     — переопределяє Eat(), Sleep(), Tick()
├── Dog     — переопределяє Play(), Tick()
└── Dragon  — переопределяє Eat(), Tick()

Item (abstract)
├── FoodItem
├── ToyItem
└── MedicineItem
```

### 4. Поліморфізм
```csharp
// Виклик одного методу — різна поведінка для різних типів
List<Pet> pets = new() { new Cat("Мурко"), new Dog("Рекс"), new Dragon("Смог") };
foreach (var pet in pets)
    pet.Tick();  // кожен тип виконує свою реалізацію Tick()
```

### 5. Інтерфейси
- `IUsable` — предмети, що використовуються на улюбленці (метод `Use(Pet)`)
- `ISerializable` — об'єкти, що можна серіалізувати у `Dictionary<string, object>`

### 6. Патерн Singleton
```csharp
// GameManager — єдиний екземпляр на весь час гри
var gm = GameManager.Instance;
```

---

## 🔗 Відношення між класами

| Відношення | Пара класів | Тип |
|---|---|---|
| Успадкування | Cat/Dog/Dragon → Pet | IS-A |
| Успадкування | FoodItem/ToyItem/MedicineItem → Item | IS-A |
| Реалізація | Item → IUsable, ISerializable | implements |
| Реалізація | Pet → ISerializable | implements |
| Агрегація | PetOwner має List<Pet> | HAS-A |
| Агрегація | PetOwner має Inventory | HAS-A |
| Асоціація | GameManager використовує Shop, EventSystem, FileManager | USES |
| Залежність | Item.Use() приймає Pet | dependency |

---

## ⚙️ Ключові технічні рішення

### Потоковий ввід/вивід (FileManager)
```csharp
using var stream = new FileStream(filePath, FileMode.Create, FileAccess.Write);
using var writer = new StreamWriter(stream, Encoding.UTF8);
writer.Write(json);
```
Формат збереження: JSON (System.Text.Json).

### Обробка виключень
```csharp
// Спеціалізовані виключення для ігрових ситуацій:
throw new PetDeadException(Name);          // дія на мертвого улюбленця
throw new InsufficientFundsException(req, avail); // нестача монет
throw new InvalidActionException(message); // неможлива дія (гра без енергії)
throw new SaveFileException(message, ex);  // помилка I/O
```

### Обмеження статів (Clamp)
```csharp
protected set => _health = Math.Clamp(value, MinStat, MaxStat); // [0, 100]
```

### Обчислювані властивості
```csharp
public PetMood Mood => IsAlive ? ComputeMood() : PetMood.Dead;
```

---

## 🧪 Тестування (TamaLife.Tests)

Файл `TamaLife.Tests/Tests.cs` містить **15 секцій тестів** (~50 тест-кейсів):

| # | Секція | Що перевіряється |
|---|--------|-----------------|
| 1 | Створення улюбленців | початкові значення, типи |
| 2 | Властивості / інкапсуляція | Clamp, захист від виходу за межі |
| 3 | Годування | FoodItem, зміни статів |
| 4 | Іграшки | ToyItem, поліморфізм, InvalidActionException |
| 5 | Сон | особлива поведінка кота |
| 6 | Ліки | MedicineItem, відновлення здоров'я |
| 7 | Ігровий тік | деградація статів, вік |
| 8 | Смерть | PetDeadException, IsAlive, Mood |
| 9 | Власник / монети | нарахування, списання |
| 10 | Інвентар | Add/Remove/HasItem |
| 11 | Магазин | Shop.Buy, InsufficientFundsException |
| 12 | Некоректні дані | ArgumentException, валідація конструкторів |
| 13 | Серіалізація | ToDictionary, структура даних |
| 14 | Збереження/завантаження | FileManager, збіг даних |
| 15 | Поліморфізм | різна поведінка Tick() для різних типів |

---

## 🚀 Запуск

```bash
# Основна гра
cd TamaLife
dotnet run

# Тести
cd TamaLife.Tests
dotnet run
```

---

## 📌 Структура збереження (JSON)

```json
{
  "name": "Гравець",
  "coins": 185,
  "savedAt": "2024-01-15T14:30:00",
  "version": "1.0",
  "pets": [
    {
      "petClass": "Cat",
      "name": "Мурко",
      "health": 80,
      "hunger": 45,
      "happiness": 72,
      "energy": 65,
      "age": 12,
      "isAlive": true,
      "bornAt": "2024-01-15T12:00:00"
    }
  ],
  "inventory": {
    "items": [
      { "type": "Food", "name": "Кібл", "price": 15,
        "hungerRestore": 30, "healthBoost": 0, "count": 2 }
    ]
  }
}
```

---

## 👤 Автор
Курсова робота з курсу «Об'єктно-орієнтоване програмування C#»
