using System.Text.Json;
using Taskhub.Units;

namespace Taskhub.Services {
  public static class FileManager {
    public static async System.Threading.Tasks.Task SaveAsync<T>(string path, List<T> tasks) {
      ArgumentNullException.ThrowIfNull(tasks);
      try {
        using FileStream stream = new(path, FileMode.Create);
        await JsonSerializer.SerializeAsync(stream, tasks);
      }
      catch (Exception ex) {
        Console.WriteLine($"Save failed: {ex.Message}");
      }
    }

    public static async Task<List<T>> LoadAsync<T>(string path) {
      if (!File.Exists(path)) {
        return [];
      }

      try {
        using FileStream stream = new(path, FileMode.Open);
        var tasks = await JsonSerializer.DeserializeAsync<List<T>>(stream);
        return tasks ?? [];
      }
      catch (JsonException) {
        Console.WriteLine("File is corrupted or invalid JSON.");
        return [];
      }
      catch (Exception ex) {
        Console.WriteLine($"Unexpected error: {ex.Message}");
        return [];
      }
    }
  }
}