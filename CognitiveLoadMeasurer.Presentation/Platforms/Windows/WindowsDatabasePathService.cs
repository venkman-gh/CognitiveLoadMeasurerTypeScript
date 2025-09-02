using CognitiveLoadMeasurer.Infrastructure.Services.Interfaces;
using System.IO;
using Windows.Storage;

namespace CognitiveLoadMeasurer.Presentation
{
    public class WindowsDatabasePathService : IDatabasePathService
    {
        private string? _cachedDbPath = null;

        public string GetDatabasePath()
        {
            if (_cachedDbPath == null)
            {
               // _cachedDbPath = Path.Combine(ApplicationData.Current.LocalFolder.Path, "CognitiveLoad.db");
                _cachedDbPath = Path.Combine(FileSystem.AppDataDirectory, "CognitiveLoad.db");
            }
            return _cachedDbPath;
        }
    }
}
