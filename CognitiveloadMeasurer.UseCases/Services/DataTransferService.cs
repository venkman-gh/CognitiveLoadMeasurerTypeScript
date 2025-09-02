using CognitiveLoadMeasurer.UseCases.Services.Interfaces;
using Tobii.Research;

namespace CognitiveLoadMeasurer.UseCases.Services
{
    //Used for sharing complex objects between pages that are not stored in the db
    public partial class DataTransferService : IDataTransferService
    {
        public IEyeTracker EyeTracker { get; set; }

        public string DirResearcher { get; set; }
        public string DirExp { get; set; }
        public string DirPart { get; set; }
       // public string DirPartTask { get; set; }

        public string GetResearcherFolderPath(string baseFolder)
        {
            return Path.Combine(baseFolder, DirResearcher);
        }
        public string GetExperimentFolderPath(string baseFolder)
        {
            return Path.Combine(baseFolder, DirResearcher, DirExp);
        }
        public string GetParticipantFolderPath(string baseFolder)
        {
            return Path.Combine(baseFolder, DirResearcher, DirExp, DirPart);
        }

        public string GetParticipantTaskFolderPath(string baseFolder, string taskFolder )
        {
            return Path.Combine(baseFolder, DirResearcher, DirExp, DirPart, taskFolder);
        }

        public List<GazeDataEventArgs> GazeDataEvents { get; private set; } = new(); // Makes sure this data can only be modified by allowed methods 


        public void AddGazeData(GazeDataEventArgs gazeData)
        {
                GazeDataEvents.Add(gazeData);
        }



        public void ClearGazeData()
        {
            GazeDataEvents.Clear();
        }


    }
}
