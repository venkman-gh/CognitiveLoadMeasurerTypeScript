using Tobii.Research;

namespace CognitiveLoadMeasurer.UseCases.Services.Interfaces
{
    public interface IDataTransferService
    {
        IEyeTracker EyeTracker { get; set; }
        string DirResearcher { get; set; }
        string DirExp { get; set; }
        string DirPart { get; set; }
        //string DirPartTask { get; set; }
        public string GetResearcherFolderPath(string baseFolder);
        public string GetExperimentFolderPath(string baseFolder);
        public string GetParticipantFolderPath(string baseFolder);
        string GetParticipantTaskFolderPath(string baseFolder, string taskFolder);
        List<GazeDataEventArgs> GazeDataEvents { get; }
        void AddGazeData(GazeDataEventArgs gazeDataEventArgs);
        void ClearGazeData();

    }
}