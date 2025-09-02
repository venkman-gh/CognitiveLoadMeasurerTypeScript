namespace CognitiveLoadMeasurer.Presentation
{
    public static  class PresentationConstants
    {
        public const string DatabaseFilename = "ZuydCognitiveLoadStudy.db3";

        public static string DatabasePath
        {
            get
            {
#if WINDOWS
            return Path.Combine(Windows.Storage.ApplicationData.Current.LocalFolder.Path, DatabaseFilename);
#else
                return Path.Combine(FileSystem.AppDataDirectory, DatabaseFilename);
#endif
            }
        }
    }
}
