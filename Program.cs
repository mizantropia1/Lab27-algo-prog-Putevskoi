using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Json;

List<int> scores = new List<int> { 80, 90, 70 };
string numbersJson = JsonSerializer.Serialize(scores);
Console.WriteLine(numbersJson);

JsonSerializerOptions options = new JsonSerializerOptions {
    WriteIndented = true
};

string formattedJson = JsonSerializer.Serialize(scores, options);
Console.WriteLine(formattedJson);



string inputJson = "[80,90,70]";

List<int> restoredScores = JsonSerializer.Deserialize<List<int>>(inputJson)
    ?? throw new JsonException("Ожидается массив чисел, а не null");

Console.WriteLine(restoredScores.Count);
Console.WriteLine(restoredScores[1]);



Dictionary<string, int> resultsExample = new Dictionary<string, int>  {
    { "анна", 80 },
    { "борис", 90 }
};

string dictionaryJson = JsonSerializer.Serialize(
    resultsExample, new JsonSerializerOptions { WriteIndented = true });
Console.WriteLine(dictionaryJson);

Dictionary<string, int> restoredResults =
    JsonSerializer.Deserialize<Dictionary<string, int>>(dictionaryJson)
    ?? throw new JsonException("Ожидается объект результатов");

Console.WriteLine(restoredResults["анна"]);



string correctedJson = JsonSerializer.Serialize(resultsExample);
Console.WriteLine(correctedJson);

Dictionary<string, int> checkCorrected =
    JsonSerializer.Deserialize<Dictionary<string, int>>(correctedJson)
    ?? throw new JsonException("Ожидается объект результатов");
Console.WriteLine($"Пар восстановлено: {checkCorrected.Count}");



void SaveResults(string path, Dictionary<string, int> results) {
    JsonSerializerOptions options = new JsonSerializerOptions {
        WriteIndented = true
    };

    string json = JsonSerializer.Serialize(results, options);
    File.WriteAllText(path, json, Encoding.UTF8);
}



Dictionary<string, int> LoadResults(string path) {
    string json = File.ReadAllText(path, Encoding.UTF8);

    Dictionary<string, int> results =
        JsonSerializer.Deserialize<Dictionary<string, int>>(json)
        ?? throw new JsonException("Ожидается объект результатов, а не null");

    foreach (KeyValuePair<string, int> entry in results) {
        if (entry.Key.Length == 0 ||
            entry.Key != entry.Key.Trim().ToLowerInvariant() ||
            entry.Value < 0 || entry.Value > 100) {
            throw new InvalidDataException("Недопустимое имя или результат в журнале");
        }
    }

    return results;
}



Directory.CreateDirectory("data");
string examplePath = Path.Combine("data", "example-results.json");

SaveResults(examplePath, resultsExample);
Dictionary<string, int> reloaded = LoadResults(examplePath);

Console.WriteLine($"Пар после загрузки: {reloaded.Count}, анна = {reloaded["анна"]}");



string damagedPath = Path.Combine("data", "damaged-example.json");

Dictionary<string, int> loaded;
try {
    loaded = LoadResults(damagedPath);
}
catch (JsonException) {
    Console.WriteLine("Ошибка JSON: журнал не изменён");
    return;
}

SaveResults(damagedPath, loaded);
Console.WriteLine("Файл перезаписан (этого быть не должно)");



