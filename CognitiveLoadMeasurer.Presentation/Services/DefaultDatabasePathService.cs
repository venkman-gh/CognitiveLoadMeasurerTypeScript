using System.IO;
using CognitiveLoadMeasurer.Infrastructure.Services.Interfaces;
using Microsoft.Maui.Storage;

namespace CognitiveLoadMeasurer.Presentation.Services
{
    public class DefaultDatabasePathService : IDatabasePathService
    {
        public string GetDatabasePath()
        {
            return Path.Combine(FileSystem.AppDataDirectory, "CognitiveLoad.db");
        }
    }
}
