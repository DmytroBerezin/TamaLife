using Microsoft.EntityFrameworkCore;
using TamaLife.Data.Entities;
using TamaLife.Enums;
using TamaLife.Exceptions;
using TamaLife.Models;

namespace TamaLife.Data;

/// <summary>
/// Репозиторій бази даних — замінює FileManager.
/// Відповідає за збереження та завантаження стану гри через MySQL.
/// Використовує патерн Repository для абстрагування доступу до БД.
/// </summary>
public class DatabaseRepository
{
    private readonly AppDbContext _db;

    public DatabaseRepository(AppDbContext db)
    {
        _db = db;
    }

    // ─── Збереження ──────────────────────────────────────────────────────────

    /// <summary>
    /// Зберігає або оновлює стан гри власника у БД.
    /// Якщо власник з таким іменем вже існує — оновлює запис (UPSERT).
    /// </summary>
    /// <exception cref="SaveFileException">При помилці запису до БД.</exception>
    public async Task SaveAsync(PetOwner owner)
    {
        try
        {
            // Шукаємо існуючий запис за іменем
            var existing = await _db.Owners
                .Include(o => o.Pets)
                .Include(o => o.InventoryItems)
                .FirstOrDefaultAsync(o => o.Name == owner.Name);

            if (existing != null)
            {
                // ── Оновлення існуючого запису ────────────────────────────────
                existing.Coins    = owner.Coins;
                existing.SavedAt  = DateTime.Now;

                // Видаляємо старих улюбленців та інвентар — замінюємо новими
                _db.Pets.RemoveRange(existing.Pets);
                _db.InventoryItems.RemoveRange(existing.InventoryItems);

                existing.Pets           = MapPets(owner.Pets, existing.Id);
                existing.InventoryItems = MapInventory(owner.Inventory, existing.Id);
            }
            else
            {
                // ── Новий запис ───────────────────────────────────────────────
                var ownerEntity = new OwnerEntity
                {
                    Name    = owner.Name,
                    Coins   = owner.Coins,
                    SavedAt = DateTime.Now,
                    Pets           = MapPets(owner.Pets, 0),
                    InventoryItems = MapInventory(owner.Inventory, 0)
                };
                await _db.Owners.AddAsync(ownerEntity);
            }

            await _db.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            throw new SaveFileException($"Помилка збереження до БД: {ex.InnerException?.Message ?? ex.Message}", ex);
        }
    }

    // ─── Завантаження ────────────────────────────────────────────────────────

    /// <summary>
    /// Завантажує останній збережений стан гри за іменем власника.
    /// </summary>
    /// <exception cref="SaveFileException">Якщо запис не знайдено або помилка читання.</exception>
    public async Task<PetOwner> LoadAsync(string ownerName)
    {
        try
        {
            var entity = await _db.Owners
                .Include(o => o.Pets)
                .Include(o => o.InventoryItems)
                .FirstOrDefaultAsync(o => o.Name == ownerName);

            if (entity == null)
                throw new SaveFileException($"Збереження для «{ownerName}» не знайдено у базі даних.");

            return MapToPetOwner(entity);
        }
        catch (SaveFileException) { throw; }
        catch (Exception ex)
        {
            throw new SaveFileException($"Помилка читання з БД: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// Завантажує найновіший запис (будь-який власник).
    /// </summary>
    public async Task<PetOwner> LoadLatestAsync()
    {
        try
        {
            var entity = await _db.Owners
                .Include(o => o.Pets)
                .Include(o => o.InventoryItems)
                .OrderByDescending(o => o.SavedAt)
                .FirstOrDefaultAsync();

            if (entity == null)
                throw new SaveFileException("У базі даних немає жодного збереження.");

            return MapToPetOwner(entity);
        }
        catch (SaveFileException) { throw; }
        catch (Exception ex)
        {
            throw new SaveFileException($"Помилка читання з БД: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// Повертає список усіх збережень (ім'я + дата) для вибору на стартовому екрані.
    /// </summary>
    public async Task<List<(string Name, int Coins, DateTime SavedAt)>> GetAllSavesAsync()
    {
        return await _db.Owners
            .OrderByDescending(o => o.SavedAt)
            .Select(o => new ValueTuple<string, int, DateTime>(o.Name, o.Coins, o.SavedAt))
            .ToListAsync();
    }

    /// <summary>Перевіряє чи є хоча б одне збереження у БД.</summary>
    public async Task<bool> HasAnySaveAsync() => await _db.Owners.AnyAsync();

    /// <summary>Видаляє збереження за іменем власника.</summary>
    public async Task DeleteSaveAsync(string ownerName)
    {
        var entity = await _db.Owners.FirstOrDefaultAsync(o => o.Name == ownerName);
        if (entity != null)
        {
            _db.Owners.Remove(entity);
            await _db.SaveChangesAsync();
        }
    }

    // ─── Маппінг: PetOwner → Entities ────────────────────────────────────────

    private static List<PetEntity> MapPets(IEnumerable<Pet> pets, int ownerId) =>
        pets.Select(p => new PetEntity
        {
            OwnerId   = ownerId,
            Name      = p.Name,
            Type      = p.Type.ToString(),
            Health    = p.Health,
            Hunger    = p.Hunger,
            Happiness = p.Happiness,
            Energy    = p.Energy,
            Age       = p.Age,
            IsAlive   = p.IsAlive,
            BornAt    = p.BornAt
        }).ToList();

    private static List<InventoryItemEntity> MapInventory(Inventory inventory, int ownerId) =>
        inventory.GetAll().Select(entry => new InventoryItemEntity
        {
            OwnerId        = ownerId,
            ItemName       = entry.Item.Name,
            ItemType       = entry.Item.ItemType.ToString(),
            Price          = entry.Item.Price,
            Emoji          = entry.Item.Emoji,
            HungerRestore  = (entry.Item as FoodItem)?.HungerRestore  ?? 0,
            HealthBoost    = (entry.Item as FoodItem)?.HealthBoost    ?? 0,
            HappinessBoost = (entry.Item as ToyItem)?.HappinessBoost  ?? 0,
            HealAmount     = (entry.Item as MedicineItem)?.HealAmount ?? 0,
            Count          = entry.Count
        }).ToList();

    // ─── Маппінг: Entities → PetOwner ────────────────────────────────────────

    private static PetOwner MapToPetOwner(OwnerEntity entity)
    {
        var owner = new PetOwner(entity.Name, entity.Coins);

        // Відновлення улюбленців
        foreach (var pe in entity.Pets)
        {
            Pet? pet = pe.Type switch
            {
                "Cat"    => new Cat   (pe.Name, pe.Health, pe.Hunger, pe.Happiness, pe.Energy, pe.Age, pe.IsAlive, pe.BornAt),
                "Dog"    => new Dog   (pe.Name, pe.Health, pe.Hunger, pe.Happiness, pe.Energy, pe.Age, pe.IsAlive, pe.BornAt),
                "Dragon" => new Dragon(pe.Name, pe.Health, pe.Hunger, pe.Happiness, pe.Energy, pe.Age, pe.IsAlive, pe.BornAt),
                _        => null
            };
            if (pet != null) owner.AddPet(pet);
        }

        // Відновлення інвентарю
        foreach (var ie in entity.InventoryItems)
        {
            Item? item = ie.ItemType switch
            {
                "Food"     => new FoodItem    (ie.ItemName, ie.Price, ie.HungerRestore, ie.HealthBoost,    ie.Emoji),
                "Toy"      => new ToyItem     (ie.ItemName, ie.Price, ie.HappinessBoost,                   ie.Emoji),
                "Medicine" => new MedicineItem(ie.ItemName, ie.Price, ie.HealAmount,                       ie.Emoji),
                _          => null
            };
            if (item != null) owner.Inventory.Add(item, ie.Count);
        }

        return owner;
    }
}
