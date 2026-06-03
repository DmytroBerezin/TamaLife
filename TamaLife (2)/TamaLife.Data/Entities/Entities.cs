using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TamaLife.Data.Entities;

// ============================================================
//  ТАБЛИЦЯ: Owners (власники)
// ============================================================

/// <summary>
/// Сутність власника улюбленця у базі даних.
/// Кожен рядок = один власник (один сейв).
/// </summary>
[Table("owners")]
public class OwnerEntity
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Required]
    [MaxLength(50)]
    [Column("name")]
    public string Name { get; set; } = "";

    [Column("coins")]
    public int Coins { get; set; }

    [Column("saved_at")]
    public DateTime SavedAt { get; set; } = DateTime.Now;

    // Навігаційні властивості — EF Core автоматично JOIN-ить таблиці
    public List<PetEntity> Pets { get; set; } = new();
    public List<InventoryItemEntity> InventoryItems { get; set; } = new();
}


// ============================================================
//  ТАБЛИЦЯ: Pets (улюбленці)
// ============================================================

/// <summary>
/// Сутність улюбленця у базі даних.
/// Один власник може мати багато улюбленців (One-to-Many).
/// </summary>
[Table("pets")]
public class PetEntity
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    // Зовнішній ключ на таблицю Owners
    [Column("owner_id")]
    public int OwnerId { get; set; }

    [Required]
    [MaxLength(50)]
    [Column("name")]
    public string Name { get; set; } = "";

    /// <summary>Тип: "Cat", "Dog" або "Dragon"</summary>
    [Required]
    [MaxLength(20)]
    [Column("type")]
    public string Type { get; set; } = "Cat";

    [Column("health")]
    public int Health { get; set; }

    [Column("hunger")]
    public int Hunger { get; set; }

    [Column("happiness")]
    public int Happiness { get; set; }

    [Column("energy")]
    public int Energy { get; set; }

    [Column("age")]
    public int Age { get; set; }

    [Column("is_alive")]
    public bool IsAlive { get; set; } = true;

    [Column("born_at")]
    public DateTime BornAt { get; set; } = DateTime.Now;

    // Навігаційна властивість назад до власника
    [ForeignKey("OwnerId")]
    public OwnerEntity? Owner { get; set; }
}


// ============================================================
//  ТАБЛИЦЯ: InventoryItems (інвентар)
// ============================================================

/// <summary>
/// Сутність предмета у інвентарі власника.
/// Зберігає всі типи предметів (їжа, іграшки, ліки) в одній таблиці.
/// </summary>
[Table("inventory_items")]
public class InventoryItemEntity
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    // Зовнішній ключ на таблицю Owners
    [Column("owner_id")]
    public int OwnerId { get; set; }

    [Required]
    [MaxLength(50)]
    [Column("item_name")]
    public string ItemName { get; set; } = "";

    /// <summary>Тип: "Food", "Toy" або "Medicine"</summary>
    [Required]
    [MaxLength(20)]
    [Column("item_type")]
    public string ItemType { get; set; } = "Food";

    [Column("price")]
    public int Price { get; set; }

    [MaxLength(10)]
    [Column("emoji")]
    public string Emoji { get; set; } = "🎁";

    // Поля специфічні для Food
    [Column("hunger_restore")]
    public int HungerRestore { get; set; }

    [Column("health_boost")]
    public int HealthBoost { get; set; }

    // Поле специфічне для Toy
    [Column("happiness_boost")]
    public int HappinessBoost { get; set; }

    // Поле специфічне для Medicine
    [Column("heal_amount")]
    public int HealAmount { get; set; }

    /// <summary>Кількість цього предмета в інвентарі.</summary>
    [Column("count")]
    public int Count { get; set; } = 1;

    [ForeignKey("OwnerId")]
    public OwnerEntity? Owner { get; set; }
}
