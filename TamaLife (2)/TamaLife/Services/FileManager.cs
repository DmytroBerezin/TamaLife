using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using TamaLife.Exceptions;
using TamaLife.Models;

namespace TamaLife.Services;

/// <summary>
/// Менеджер файлів: зберігає та завантажує стан гри у форматі JSON.
/// Використовує потоковий ввід/вивід через StreamWriter / StreamReader.
/// </summary>
public static class FileManager
{
    private const string DefaultSaveDir  = "saves";
    private const string DefaultFileName = "tamalife_save.json";
    private static readonly JsonSerializerOptions _jsonOpts = new() { WriteIndented = true };

    // ─── Збереження ──────────────────────────────────────────────────────────

    /// <summary>
    /// Зберігає стан гри у файл JSON.
    /// </summary>
    /// <exception cref="SaveFileException">Якщо збереження не вдалося.</exception>
    public static void Save(PetOwner owner, string? filePath = null)
    {
        filePath ??= GetDefaultPath();

        try
        {
            string? dir = Path.GetDirectoryName(filePath);
            if (!string.IsNullOrEmpty(dir))
                Directory.CreateDirectory(dir);

            var saveData = owner.ToDictionary();
            saveData["savedAt"] = DateTime.Now.ToString("O");
            saveData["version"] = "1.0";

            string json = JsonSerializer.Serialize(saveData, _jsonOpts);

            // Потоковий запис
            using var stream = new FileStream(filePath, FileMode.Create, FileAccess.Write);
            using var writer = new StreamWriter(stream, Encoding.UTF8);
            writer.Write(json);

            Console.WriteLine($"\n  💾 Гру збережено: {filePath}");
        }
        catch (IOException ex)
        {
            throw new SaveFileException($"Не вдалося зберегти файл: {ex.Message}", ex);
        }
    }

    // ─── Завантаження ────────────────────────────────────────────────────────

    /// <summary>
    /// Завантажує стан гри з файлу JSON.
    /// </summary>
    /// <exception cref="SaveFileException">Якщо файл не знайдено або пошкоджено.</exception>
    public static PetOwner Load(string? filePath = null)
    {
        filePath ??= GetDefaultPath();

        if (!File.Exists(filePath))
            throw new SaveFileException($"Файл збереження не знайдено: {filePath}");

        try
        {
            string json;

            // Потоковий читання
            using (var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read))
            using (var reader = new StreamReader(stream, Encoding.UTF8))
                json = reader.ReadToEnd();

            var root = JsonNode.Parse(json)
                ?? throw new SaveFileException("Файл збереження пошкоджено або порожній.");

            string ownerName = root["name"]?.GetValue<string>() ?? "Невідомий";
            int coins = root["coins"]?.GetValue<int>() ?? 0;

            var owner = new PetOwner(ownerName, coins);

            // Завантаження улюбленців
            var petsArray = root["pets"]?.AsArray();
            if (petsArray != null)
            {
                foreach (var petNode in petsArray)
                {
                    if (petNode == null) continue;
                    var pet = DeserializePet(petNode);
                    if (pet != null) owner.AddPet(pet);
                }
            }

            // Завантаження інвентарю
            var invNode = root["inventory"]?["items"]?.AsArray();
            if (invNode != null)
            {
                foreach (var itemNode in invNode)
                {
                    if (itemNode == null) continue;
                    var item = DeserializeItem(itemNode);
                    int count = itemNode["count"]?.GetValue<int>() ?? 1;
                    if (item != null) owner.Inventory.Add(item, count);
                }
            }

            Console.WriteLine($"\n  📂 Гру завантажено з: {filePath}");
            return owner;
        }
        catch (SaveFileException) { throw; }
        catch (Exception ex)
        {
            throw new SaveFileException($"Помилка під час читання файлу: {ex.Message}", ex);
        }
    }

    // ─── Допоміжні методи ────────────────────────────────────────────────────

    private static Pet? DeserializePet(JsonNode node)
    {
        string petClass = node["petClass"]?.GetValue<string>() ?? "";
        string name = node["name"]?.GetValue<string>() ?? "Незнайомець";
        int health    = node["health"]?.GetValue<int>()    ?? 80;
        int hunger    = node["hunger"]?.GetValue<int>()    ?? 50;
        int happiness = node["happiness"]?.GetValue<int>() ?? 70;
        int energy    = node["energy"]?.GetValue<int>()    ?? 80;
        int age       = node["age"]?.GetValue<int>()       ?? 0;
        bool isAlive  = node["isAlive"]?.GetValue<bool>()  ?? true;
        DateTime born = DateTime.TryParse(node["bornAt"]?.GetValue<string>(), out var dt)
            ? dt : DateTime.Now;

        return petClass switch
        {
            "Cat"    => new Cat   (name, health, hunger, happiness, energy, age, isAlive, born),
            "Dog"    => new Dog   (name, health, hunger, happiness, energy, age, isAlive, born),
            "Dragon" => new Dragon(name, health, hunger, happiness, energy, age, isAlive, born),
            _        => null
        };
    }

    private static Item? DeserializeItem(JsonNode node)
    {
        string type = node["type"]?.GetValue<string>() ?? "";
        string name = node["name"]?.GetValue<string>() ?? "Невідомо";
        int price   = node["price"]?.GetValue<int>()   ?? 10;

        return type switch
        {
            "Food"     => new FoodItem    (name, price, node["hungerRestore"]?.GetValue<int>() ?? 20,
                                                        node["healthBoost"]?.GetValue<int>()   ?? 0),
            "Toy"      => new ToyItem     (name, price, node["happinessBoost"]?.GetValue<int>() ?? 15),
            "Medicine" => new MedicineItem(name, price, node["healAmount"]?.GetValue<int>()     ?? 20),
            _          => null
        };
    }

    public static bool SaveExists(string? filePath = null) =>
        File.Exists(filePath ?? GetDefaultPath());

    private static string GetDefaultPath() =>
        Path.Combine(DefaultSaveDir, DefaultFileName);

    /// <summary>Повертає список наявних файлів збереження.</summary>
    public static IEnumerable<string> ListSaveFiles()
    {
        if (!Directory.Exists(DefaultSaveDir)) yield break;
        foreach (var file in Directory.GetFiles(DefaultSaveDir, "*.json"))
            yield return file;
    }
}
