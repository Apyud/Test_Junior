using Microsoft.AspNetCore.Mvc;
using System.Collections.Concurrent;

namespace AdService.Controllers
{
    public class AdPlatform
    {
        public string Name { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
    }

    public static class PlatformStorage
    {
        // ключ = локация, значение = список площадок
        private static ConcurrentDictionary<string, List<AdPlatform>> _data
            = new ConcurrentDictionary<string, List<AdPlatform>>();

        public static void ReplaceAll(IEnumerable<AdPlatform> platforms)
        {
            var dict = new ConcurrentDictionary<string, List<AdPlatform>>();

            foreach (var p in platforms)
            {
                if (string.IsNullOrWhiteSpace(p.Location)) continue;

                dict.AddOrUpdate(
                    p.Location.ToLower(),
                    new List<AdPlatform> { p },
                    (key, list) =>
                    {
                        list.Add(p);
                        return list;
                    });
            }

            _data = dict;
        }

        public static IEnumerable<AdPlatform> GetByLocation(string location)
        {
            if (string.IsNullOrWhiteSpace(location))
                return Enumerable.Empty<AdPlatform>();

            return _data.TryGetValue(location.ToLower(), out var list)
                ? list
                : Enumerable.Empty<AdPlatform>();
        }
    }

    [ApiController]
    [Route("api/[controller]")]
    public class PlatformsController : ControllerBase
    {
        /// <summary>
        /// Загрузка CSV файла с площадками.
        /// Формат строки: Name;Location;Description
        /// </summary>
        [HttpPost("upload")]
        public IActionResult Upload(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("Файл не предоставлен или пустой.");

            var platforms = new List<AdPlatform>();

            try
            {
                using var reader = new StreamReader(file.OpenReadStream());
                string? line;
                while ((line = reader.ReadLine()) != null)
                {
                    var parts = line.Split(';');
                    if (parts.Length >= 2)
                    {
                        platforms.Add(new AdPlatform
                        {
                            Name = parts[0].Trim(),
                            Location = parts[1].Trim(),
                            Description = parts.Length > 2 ? parts[2].Trim() : string.Empty
                        });
                    }
                }

                PlatformStorage.ReplaceAll(platforms);

                return Ok(new { Message = $"Загружено {platforms.Count} площадок." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Ошибка при обработке файла: {ex.Message}");
            }
        }

        /// <summary>
        /// Получение списка площадок по локации
        /// </summary>
        [HttpGet("{location}")]
        public IActionResult GetByLocation(string location)
        {
            var result = PlatformStorage.GetByLocation(location);
            return Ok(result);
        }
    }
}
