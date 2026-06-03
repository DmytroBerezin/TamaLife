/**
 * =====================================================================
 *  TamaLife — Virtual Pet Simulator
 *  Курсова робота з ООП на C#
 *  Тема: Симуляція віртуального світу (Тамагочі)
 * =====================================================================
 *
 *  Архітектура проєкту:
 *  ┌─────────────┐     ┌─────────────┐     ┌──────────────┐
 *  │   Program   │────▶│ GameManager │────▶│  PetOwner    │
 *  │  (точка     │     │ (Singleton) │     │  (власник)   │
 *  │  входу)     │     └──────┬──────┘     └──────┬───────┘
 *  └─────────────┘            │                   │
 *         │             ┌─────┴──────┐      ┌─────┴──────┐
 *         │             │    Shop    │      │   Pet[]    │
 *    ConsoleUI          │  EventSys  │      │  Cat/Dog/  │
 *    (лише UI)          │  FileMgr   │      │  Dragon    │
 *                       └────────────┘      └────────────┘
 *
 *  Принципи ООП:
 *  ✔ Абстракція   — абстрактні класи Pet, Item
 *  ✔ Інкапсуляція — приватні поля з публічними властивостями
 *  ✔ Успадкування — Cat/Dog/Dragon : Pet; Food/Toy/Medicine : Item
 *  ✔ Поліморфізм  — перевизначення Eat(), Play(), Sleep(), Tick()
 *  ✔ Інтерфейси   — IUsable, ISerializable
 *  ✔ Singleton    — GameManager
 * =====================================================================
 */

using TamaLife.Exceptions;
using TamaLife.Models;
using TamaLife.Services;
using TamaLife.UI;

// ─── Налаштування консолі ────────────────────────────────────────────────────
Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.Title = "TamaLife — Virtual Pet Simulator";

// ─── Точка входу ─────────────────────────────────────────────────────────────
ConsoleUI.ShowTitle();

var gm = GameManager.Instance;

// ─── Стартове меню ───────────────────────────────────────────────────────────
bool started = false;
while (!started)
{
    int startChoice = ConsoleUI.ShowStartMenu();
    switch (startChoice)
    {
        case 1: // Нова гра
            string ownerName = ConsoleUI.AskOwnerName();
            var newOwner = new PetOwner(ownerName, 150);
            gm.Initialize(newOwner);

            // Додаємо стартового улюбленця
            Console.WriteLine("\n  🎉 Вітаємо! Час обрати свого першого улюбленця.");
            var (petName, petType) = ConsoleUI.AskNewPet();
            try
            {
                gm.AddNewPet(petName, petType);
                ConsoleUI.PrintSuccess($"Ласкаво просимо до TamaLife, {ownerName}!");
            }
            catch (ArgumentException ex)
            {
                ConsoleUI.PrintError(ex.Message);
            }
            started = true;
            break;

        case 2: // Завантаження
            if (!FileManager.SaveExists())
            {
                ConsoleUI.PrintWarning("Файл збереження не знайдено. Спочатку збережіть гру.");
                ConsoleUI.Pause();
            }
            else
            {
                if (gm.LoadGame())
                    started = true;
                else
                    ConsoleUI.Pause();
            }
            break;

        case 0:
            Console.WriteLine("\n  До побачення! 🐾");
            return;
    }
}

// ─── Головний ігровий цикл ───────────────────────────────────────────────────
while (gm.IsRunning)
{
    Console.Clear();
    ConsoleUI.ShowTitle();

    int choice;
    try
    {
        choice = ConsoleUI.ShowMainMenu(gm.Owner);
    }
    catch (Exception ex)
    {
        ConsoleUI.PrintError($"Несподівана помилка меню: {ex.Message}");
        ConsoleUI.Pause();
        continue;
    }

    Console.WriteLine();

    switch (choice)
    {
        // ── 1. Переглянути улюбленців ────────────────────────────────────
        case 1:
            ConsoleUI.ShowAllPets(gm.Owner);
            ConsoleUI.Pause();
            break;

        // ── 2. Використати предмет ───────────────────────────────────────
        case 2:
            if (gm.Owner.Inventory.TotalItems == 0)
            {
                ConsoleUI.PrintWarning("Інвентар порожній! Придбайте предмети в магазині.");
                ConsoleUI.Pause();
                break;
            }
            if (!gm.Owner.Pets.Any(p => p.IsAlive))
            {
                ConsoleUI.PrintWarning("Немає живих улюбленців.");
                ConsoleUI.Pause();
                break;
            }

            ConsoleUI.ShowInventory(gm.Owner);
            int itemIdx = ConsoleUI.SelectInventoryItem(gm.Owner);

            ConsoleUI.ShowAllPets(gm.Owner);
            int petIdx = ConsoleUI.SelectPet(gm.Owner);

            gm.UseItemOnPet(itemIdx, petIdx);
            ConsoleUI.Pause();
            break;

        // ── 3. Покласти спати ────────────────────────────────────────────
        case 3:
            if (!gm.Owner.Pets.Any(p => p.IsAlive))
            {
                ConsoleUI.PrintWarning("Немає живих улюбленців.");
                ConsoleUI.Pause();
                break;
            }
            ConsoleUI.ShowAllPets(gm.Owner);
            int sleepPetIdx = ConsoleUI.SelectPet(gm.Owner);
            gm.PutPetToSleep(sleepPetIdx);
            ConsoleUI.Pause();
            break;

        // ── 4. Поспілкуватися ────────────────────────────────────────────
        case 4:
            if (!gm.Owner.Pets.Any())
            {
                ConsoleUI.PrintWarning("У вас немає улюбленців.");
                ConsoleUI.Pause();
                break;
            }
            ConsoleUI.ShowAllPets(gm.Owner);
            int speakPetIdx = ConsoleUI.SelectPet(gm.Owner);
            gm.PetSpeak(speakPetIdx);
            ConsoleUI.Pause();
            break;

        // ── 5. Магазин ───────────────────────────────────────────────────
        case 5:
            bool inShop = true;
            while (inShop)
            {
                Console.Clear();
                Console.WriteLine($"\n  💰 Ваші монети: {gm.Owner.Coins}");
                gm.Shop.PrintCatalog();
                int shopChoice = ConsoleUI.AskShopItem(gm.Shop.Catalog.Count);
                if (shopChoice == 0) { inShop = false; break; }
                gm.BuyItem(shopChoice);
                ConsoleUI.Pause();
            }
            break;

        // ── 6. Новий улюбленець ──────────────────────────────────────────
        case 6:
            var (newName, newType) = ConsoleUI.AskNewPet();
            try
            {
                gm.AddNewPet(newName, newType);
                ConsoleUI.Pause();
            }
            catch (ArgumentException ex)
            {
                ConsoleUI.PrintError(ex.Message);
                ConsoleUI.Pause();
            }
            break;

        // ── 7. Пропустити тік ────────────────────────────────────────────
        case 7:
            Console.Write("  Скільки тіків пропустити? (1-20): ");
            int ticks = ConsoleUI.ReadInt(1, 20);
            for (int t = 0; t < ticks; t++)
                gm.Tick();
            Console.WriteLine($"\n  ⏭️  Пройшло {ticks} ігрових тіків.");
            ConsoleUI.Pause();
            break;

        // ── 8. Зберегти ──────────────────────────────────────────────────
        case 8:
            gm.SaveGame();
            ConsoleUI.Pause();
            break;

        // ── 0. Вийти ─────────────────────────────────────────────────────
        case 0:
            Console.Write("  Зберегти перед виходом? (т/н): ");
            string? saveAns = Console.ReadLine()?.Trim().ToLower();
            if (saveAns == "т" || saveAns == "y" || saveAns == "yes")
                gm.SaveGame();
            gm.Quit();
            Console.WriteLine("\n  До побачення! Дбайте про своїх улюбленців! 🐾");
            break;
    }
}
