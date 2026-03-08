using SimKinema2D.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SimKinema2D.Services;

public interface IConfigService
{
    Task SaveAsync(string filePath, IEnumerable<SimObject> objects);
    Task<IEnumerable<SimObject>> LoadAsync(string filePath);
}
