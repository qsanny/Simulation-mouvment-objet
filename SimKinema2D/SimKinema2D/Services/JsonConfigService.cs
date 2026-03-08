using Newtonsoft.Json;
using SimKinema2D.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace SimKinema2D.Services;

public class JsonConfigService : IConfigService
{
    public async Task SaveAsync(string filePath, IEnumerable<SimObject> objects)
    {
        var config = new SimConfig
        {
            Version = 1,
            SavedAt = DateTime.UtcNow.ToString("O"),
            Objects = objects.ToList()
        };

        var json = JsonConvert.SerializeObject(config, Formatting.Indented);
        await File.WriteAllTextAsync(filePath, json);
    }

    public async Task<IEnumerable<SimObject>> LoadAsync(string filePath)
    {
        if (!File.Exists(filePath)) return Enumerable.Empty<SimObject>();

        var json = await File.ReadAllTextAsync(filePath);
        var config = JsonConvert.DeserializeObject<SimConfig>(json);

        return config?.Objects ?? Enumerable.Empty<SimObject>();
    }
}
