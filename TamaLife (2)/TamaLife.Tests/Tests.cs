/**
 * =====================================================================
 *  TamaLife — Тестова програма
 *  Охоплює: типові ситуації, граничні випадки, обробку виключень
 * =====================================================================
 */

using TamaLife.Enums;
using TamaLife.Exceptions;
using TamaLife.Models;
using TamaLife.Services;

Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.Title = "TamaLife — Tests";

int passed = 0;
int failed = 0;

// ─── Допоміжні методи ────────────────────────────────────────────────────────

void Assert(bool condition, string testName)
{
    if (condition)
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"  ✅ PASSED: {testName}");
        passed++;
    }
    else
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"  ❌ FAILED: {testName}");
        failed++;
    }
    Console.ResetColor();
}

void AssertThrows<TException>(Action action, string testName) where TException : Exception
{
    try
    {
        action();
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"  ❌ FAILED: {testName} (очікувалось {typeof(TException).Name})");
        failed++;
    }
    catch (TException)
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"  ✅ PASSED: {testName} — {typeof(TException).Name} кинуто коректно");
        passed++;
    }
    catch (Exception ex)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"  ❌ FAILED: {testName} — неочікуваний {ex.GetType().Name}: {ex.Message}");
        failed++;
    }
    Console.ResetColor();
}

void Section(string title)
{
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine($"\n  ══════════════════════════════════════");
    Console.WriteLine($"  🧪 {title}");
    Console.WriteLine($"  ══════════════════════════════════════");
    Console.ResetColor();
}

// ═════════════════════════════════════════════════════════════════════════════
Console.ForegroundColor = ConsoleColor.Cyan;
Console.WriteLine(@"
  ╔══════════════════════════════════════════════════╗
  ║   TamaLife — Набір тестів                       ║
  ╚══════════════════════════════════════════════════╝
");
Console.ResetColor();

// ─────────────────────────────────────────────────────────────────────────────
Section("1. СТВОРЕННЯ УЛЮБЛЕНЦІВ — типові ситуації");
// ─────────────────────────────────────────────────────────────────────────────

var cat = new Cat("Мурко");
Assert(cat.Name == "Мурко",           "Cat: ім'я встановлено коректно");
Assert(cat.Type == PetType.Cat,       "Cat: тип встановлено коректно");
Assert(cat.Health == 80,              "Cat: початкове здоров'я = 80");
Assert(cat.Happiness == 70,           "Cat: початкове щастя = 70");
Assert(cat.IsAlive,                   "Cat: народжується живим");
Assert(cat.Mood != PetMood.Dead,      "Cat: настрій не Dead при старті");

var dog = new Dog("Рекс");
Assert(dog.Type == PetType.Dog,       "Dog: тип встановлено коректно");
Assert(dog.IsAlive,                   "Dog: народжується живим");

var dragon = new Dragon("Смог");
Assert(dragon.Type == PetType.Dragon, "Dragon: тип встановлено коректно");
Assert(dragon.Health == 90,           "Dragon: стартове здоров'я = 90 (бонус дракона)");
Assert(dragon.Energy == 90,           "Dragon: стартова енергія = 90 (бонус дракона)");

// ─────────────────────────────────────────────────────────────────────────────
Section("2. СТАНИ ТА ВЛАСТИВОСТІ — інкапсуляція");
// ─────────────────────────────────────────────────────────────────────────────

// Перевірка що Stats не виходять за межі [0, 100]
cat.ApplyEvent(-200, 0, 0, 0);  // спроба знизити здоров'я нижче 0
Assert(cat.Health == 0, "Pet: Health не може бути < 0 (Clamp)");

cat.ApplyEvent(999, 0, 0, 0);   // спроба підняти здоров'я вище 100
Assert(cat.Health == 100, "Pet: Health не може бути > 100 (Clamp)");

// Голод теж обмежений
cat.ApplyEvent(0, -999, 0, 0);
Assert(cat.Hunger == 0, "Pet: Hunger не може бути < 0 (Clamp)");

// ─────────────────────────────────────────────────────────────────────────────
Section("3. ГОДУВАННЯ — FoodItem та взаємодія");
// ─────────────────────────────────────────────────────────────────────────────

var cat2 = new Cat("Рибка");
int hungerBefore = cat2.Hunger;
var food = new FoodItem("М'ясо", 35, 55, 10, "🥩");

cat2.Eat(food);
Assert(cat2.Hunger < hungerBefore,  "Cat.Eat: голод зменшився після годування");
Assert(cat2.Health > 80,            "Cat.Eat: здоров'я зросло від HealthBoost");
Assert(cat2.Happiness > 70,         "Cat.Eat: щастя зросло після їжі");

// Дракон їсть менш ефективно
var dragon2 = new Dragon("Вогонь");
int dHunger = dragon2.Hunger;
dragon2.Eat(food);
// Дракон отримує 70% відновлення голоду
Assert(dragon2.Hunger < dHunger, "Dragon.Eat: голод все одно зменшився");

// ─────────────────────────────────────────────────────────────────────────────
Section("4. ІГРАШКИ — ToyItem та перевизначення");
// ─────────────────────────────────────────────────────────────────────────────

var dog2 = new Dog("Бобик");
int happyBefore = dog2.Happiness;
var toy = new ToyItem("М'яч", 20, 20, "⚽");

dog2.Play(toy);
// Пес отримує +50% до щастя від гри
Assert(dog2.Happiness > happyBefore, "Dog.Play: щастя зросло після гри");
Assert(dog2.Energy < 80,             "Dog.Play: енергія витрачається на гру");
Assert(dog2.Hunger > 50,             "Dog.Play: голод зростає під час гри");

// Якщо немає енергії — гра неможлива
var tiredDog = new Dog("Втомлений");
tiredDog.ApplyEvent(0, 0, 0, -80); // знімаємо майже всю енергію
AssertThrows<InvalidActionException>(
    () => tiredDog.Play(toy),
    "Dog.Play: кидає InvalidActionException при малій енергії");

// ─────────────────────────────────────────────────────────────────────────────
Section("5. СОН — специфіка котів");
// ─────────────────────────────────────────────────────────────────────────────

var cat3 = new Cat("Сонько");
cat3.ApplyEvent(0, 0, 0, -50);  // знижуємо енергію
int energyBefore = cat3.Energy;
int happyBeforeSleep = cat3.Happiness;

cat3.Sleep();
Assert(cat3.Energy > energyBefore,           "Cat.Sleep: енергія відновилась");
Assert(cat3.Happiness > happyBeforeSleep,    "Cat.Sleep: щастя зросло (кіт любить спати)");

// ─────────────────────────────────────────────────────────────────────────────
Section("6. ЛІКИ — MedicineItem");
// ─────────────────────────────────────────────────────────────────────────────

var sickCat = new Cat("Хворий");
sickCat.ApplyEvent(-40, 0, 0, 0);  // пошкоджуємо здоров'я
int healthBefore = sickCat.Health;
var medicine = new MedicineItem("Таблетки", 50, 40, "💊");

sickCat.TakeMedicine(medicine);
Assert(sickCat.Health > healthBefore, "Pet.TakeMedicine: здоров'я відновилось");
Assert(sickCat.Health <= 100,         "Pet.TakeMedicine: здоров'я не перевищує 100");

// ─────────────────────────────────────────────────────────────────────────────
Section("7. ІГРОВИЙ ТІК — деградація статів");
// ─────────────────────────────────────────────────────────────────────────────

var tickPet = new Dog("Тік");
int healthT  = tickPet.Health;
int energyT  = tickPet.Energy;
int happyT   = tickPet.Happiness;

tickPet.Tick();
Assert(tickPet.Energy    < energyT,  "Pet.Tick: енергія знижується кожен тік");
Assert(tickPet.Happiness < happyT,   "Pet.Tick: щастя знижується кожен тік");
Assert(tickPet.Age == 1,             "Pet.Tick: вік зростає після тіку");

// Тік кота повільніший
var tickCat = new Cat("ТікКіт");
int catEnergyBefore = tickCat.Energy;
tickCat.Tick();
Assert(tickCat.Energy > tickPet.Energy - 5, "Cat.Tick: кіт повільніше витрачає енергію");

// ─────────────────────────────────────────────────────────────────────────────
Section("8. СМЕРТЬ — PetDeadException");
// ─────────────────────────────────────────────────────────────────────────────

var dyingPet = new Cat("Помираючий");
dyingPet.ApplyEvent(-100, 0, 0, 0); // здоров'я = 0

// Наступний Tick() вбиває улюбленця
dyingPet.Tick();
Assert(!dyingPet.IsAlive,         "Pet: IsAlive = false при Health <= 0 після тіку");
Assert(dyingPet.Mood == PetMood.Dead, "Pet: Mood = Dead після смерті");

AssertThrows<PetDeadException>(
    () => dyingPet.Eat(food),
    "Pet: кидає PetDeadException при годуванні мертвого улюбленця");

AssertThrows<PetDeadException>(
    () => dyingPet.Play(toy),
    "Pet: кидає PetDeadException при грі з мертвим улюбленцем");

AssertThrows<PetDeadException>(
    () => dyingPet.Sleep(),
    "Pet: кидає PetDeadException при команді сну мертвому улюбленцю");

// ─────────────────────────────────────────────────────────────────────────────
Section("9. ВЛАСНИК ТА МОНЕТИ");
// ─────────────────────────────────────────────────────────────────────────────

var owner = new PetOwner("Тестовий гравець", 100);
Assert(owner.Coins == 100,             "PetOwner: початкові монети 100");
Assert(owner.AlivePetsCount == 0,      "PetOwner: початково немає улюбленців");

owner.AddPet(new Cat("Вусик"));
Assert(owner.AlivePetsCount == 1,      "PetOwner.AddPet: кількість збільшилась");

owner.EarnCoins(50);
Assert(owner.Coins == 150,             "PetOwner.EarnCoins: монети нараховано коректно");

bool spent = owner.SpendCoins(30);
Assert(spent && owner.Coins == 120,    "PetOwner.SpendCoins: монети списано коректно");

bool failed2 = owner.SpendCoins(9999);
Assert(!failed2 && owner.Coins == 120, "PetOwner.SpendCoins: повертає false при нестачі монет");

// ─────────────────────────────────────────────────────────────────────────────
Section("10. ІНВЕНТАР");
// ─────────────────────────────────────────────────────────────────────────────

var inv = new TamaLife.Models.Inventory();
var f1  = new FoodItem("Кібл", 15, 30, 0, "🥣");
var f2  = new FoodItem("Рибка", 25, 40, 5, "🐟");

inv.Add(f1);
inv.Add(f1);       // дублікат — кількість має зрости
inv.Add(f2);

Assert(inv.TotalItems == 3,          "Inventory.Add: TotalItems коректний");
Assert(inv.HasItem("Кібл"),          "Inventory.HasItem: знаходить наявний предмет");
Assert(!inv.HasItem("Неіснуючий"),   "Inventory.HasItem: не знаходить відсутній предмет");

bool removed = inv.Remove("Кібл");
Assert(removed,                       "Inventory.Remove: повертає true при успіху");
Assert(inv.TotalItems == 2,          "Inventory.Remove: кількість зменшилась на 1");

bool removedAgain = inv.Remove("Кібл");
Assert(removedAgain,                  "Inventory.Remove: видаляє другий екземпляр");
Assert(!inv.HasItem("Кібл"),          "Inventory.Remove: предмет видалено повністю");

bool noItem = inv.Remove("Неіснуючий");
Assert(!noItem,                       "Inventory.Remove: повертає false для відсутнього предмета");

// ─────────────────────────────────────────────────────────────────────────────
Section("11. МАГАЗИН — Shop + InsufficientFundsException");
// ─────────────────────────────────────────────────────────────────────────────

var shop = new Shop();
var richOwner = new PetOwner("Багатий", 200);

var boughtItem = shop.Buy(richOwner, 1);  // куп. перший предмет (Кібл = 15)
Assert(boughtItem != null,                "Shop.Buy: повертає куплений предмет");
Assert(richOwner.Coins == 185,            "Shop.Buy: монети списано (200-15=185)");
Assert(richOwner.Inventory.HasItem(boughtItem.Name), "Shop.Buy: предмет в інвентарі");

var poorOwner = new PetOwner("Бідний", 5);
AssertThrows<InsufficientFundsException>(
    () => shop.Buy(poorOwner, 4),         // Делікатес = 60 монет
    "Shop.Buy: кидає InsufficientFundsException при нестачі монет");

AssertThrows<ArgumentOutOfRangeException>(
    () => shop.Buy(richOwner, 999),
    "Shop.Buy: кидає ArgumentOutOfRangeException при невірному індексі");

// ─────────────────────────────────────────────────────────────────────────────
Section("12. НЕКОРЕКТНІ ВХІДНІ ДАНІ — валідація");
// ─────────────────────────────────────────────────────────────────────────────

AssertThrows<ArgumentException>(
    () => new Cat(""),
    "Cat: порожнє ім'я кидає ArgumentException");

AssertThrows<ArgumentException>(
    () => new Cat("   "),
    "Cat: ім'я з пробілів кидає ArgumentException");

AssertThrows<ArgumentException>(
    () => new PetOwner(""),
    "PetOwner: порожнє ім'я кидає ArgumentException");

AssertThrows<ArgumentOutOfRangeException>(
    () => new FoodItem("Test", -1, 10),
    "FoodItem: від'ємна ціна кидає ArgumentOutOfRangeException");

AssertThrows<ArgumentOutOfRangeException>(
    () => new FoodItem("Test", 10, -5),
    "FoodItem: від'ємне відновлення голоду кидає ArgumentOutOfRangeException");

// ─────────────────────────────────────────────────────────────────────────────
Section("13. СЕРІАЛІЗАЦІЯ — ToDictionary");
// ─────────────────────────────────────────────────────────────────────────────

var serCat   = new Cat("Серіал");
var catDict  = serCat.ToDictionary();
Assert(catDict.ContainsKey("petClass"),  "Cat.ToDictionary: містить petClass");
Assert(catDict.ContainsKey("name"),      "Cat.ToDictionary: містить name");
Assert((string)catDict["petClass"] == "Cat", "Cat.ToDictionary: petClass = 'Cat'");
Assert((string)catDict["name"] == "Серіал", "Cat.ToDictionary: name коректне");

var serOwner   = new PetOwner("Власник");
serOwner.AddPet(new Dog("Серпес"));
var ownerDict  = serOwner.ToDictionary();
Assert(ownerDict.ContainsKey("pets"),    "PetOwner.ToDictionary: містить pets");
Assert(ownerDict.ContainsKey("coins"),   "PetOwner.ToDictionary: містить coins");

var foodDict = food.ToDictionary();
Assert(foodDict.ContainsKey("type"),        "FoodItem.ToDictionary: містить type");
Assert(foodDict.ContainsKey("hungerRestore"), "FoodItem.ToDictionary: містить hungerRestore");

// ─────────────────────────────────────────────────────────────────────────────
Section("14. ЗБЕРЕЖЕННЯ ТА ЗАВАНТАЖЕННЯ — FileManager");
// ─────────────────────────────────────────────────────────────────────────────

var saveOwner = new PetOwner("Файловий гравець", 250);
saveOwner.AddPet(new Cat("Збережений Кіт"));
saveOwner.AddPet(new Dog("Збережений Пес"));
saveOwner.Inventory.Add(new FoodItem("Кібл", 15, 30, 0, "🥣"), 3);

string testSavePath = "test_save.json";

try
{
    FileManager.Save(saveOwner, testSavePath);
    Assert(File.Exists(testSavePath), "FileManager.Save: файл збережено на диск");

    var loadedOwner = FileManager.Load(testSavePath);
    Assert(loadedOwner.Name == "Файловий гравець",   "FileManager.Load: ім'я власника збережено");
    Assert(loadedOwner.Coins == 250,                  "FileManager.Load: монети збережено");
    Assert(loadedOwner.Pets.Count == 2,               "FileManager.Load: улюбленців завантажено (2)");
    Assert(loadedOwner.Pets[0].Type == PetType.Cat,   "FileManager.Load: тип Cat збережено");
    Assert(loadedOwner.Pets[1].Type == PetType.Dog,   "FileManager.Load: тип Dog збережено");
    Assert(loadedOwner.Inventory.HasItem("Кібл"),     "FileManager.Load: інвентар завантажено");

    // Прибираємо тестовий файл
    if (File.Exists(testSavePath)) File.Delete(testSavePath);
}
catch (Exception ex)
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine($"  ❌ FAILED: Збереження/Завантаження — {ex.Message}");
    failed++;
    Console.ResetColor();
}

// Некоректний шлях
AssertThrows<SaveFileException>(
    () => FileManager.Load("неіснуючий_файл_xyz.json"),
    "FileManager.Load: кидає SaveFileException для неіснуючого файлу");

// ─────────────────────────────────────────────────────────────────────────────
Section("15. ПОЛІМОРФІЗМ — різна поведінка для різних типів");
// ─────────────────────────────────────────────────────────────────────────────

// Тест: виклик одного методу на базовому типі Pet
var pets = new List<Pet> { new Cat("Кіт"), new Dog("Пес"), new Dragon("Дракон") };
bool allMadeSound = pets.All(p =>
{
    string sound = p.MakeSound();
    return !string.IsNullOrEmpty(sound);
});
Assert(allMadeSound, "Поліморфізм: MakeSound() повертає унікальний звук для кожного типу");

// Перевіряємо, що звуки різні
var sounds = pets.Select(p => p.MakeSound()).ToList();
Assert(sounds.Distinct().Count() == 3, "Поліморфізм: кожен тип видає унікальний звук");

// Тік через базовий клас — різна поведінка
var catPoly    = new Cat("ПолімКіт");
var dogPoly    = new Dog("ПолімПес");
var dragonPoly = new Dragon("ПолімДракон");

catPoly.Tick();
dogPoly.Tick();
dragonPoly.Tick();

// Дракон повинен голодніти найповільніше (3 на тік), пес найшвидше (7)
Assert(dragonPoly.Hunger < dogPoly.Hunger,
    "Поліморфізм: Tick() — Дракон голодніє повільніше за Пса");
Assert(catPoly.Hunger < dogPoly.Hunger,
    "Поліморфізм: Tick() — Кіт голодніє повільніше за Пса");

// ─────────────────────────────────────────────────────────────────────────────
// ПІДСУМОК
// ─────────────────────────────────────────────────────────────────────────────
Console.ForegroundColor = ConsoleColor.Cyan;
Console.WriteLine("\n  ══════════════════════════════════════════════");
Console.ResetColor();

int total = passed + failed;
Console.ForegroundColor = failed == 0 ? ConsoleColor.Green : ConsoleColor.Yellow;
Console.WriteLine($"\n  📊 РЕЗУЛЬТАТИ: {passed}/{total} тестів пройшло");
if (failed > 0)
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine($"  ⚠️  Провалено: {failed} тест(ів)");
}
Console.ResetColor();

Console.WriteLine("\n  Натисніть будь-яку клавішу для виходу...");
Console.ReadKey(true);
