namespace CognitiveLoadMeasurer.UseCases.Models.Dtos
{
    public class ParticipantTaskRecordedDataDto
    {
        public Guid ParticipantTaskRecordedDataDtoId { get; set; }
        public Guid ParticipantTaskId { get; set; } //for EF navigation
        public ParticipantTaskDto ParticipantTaskDto { get; set; }
        public string GazeDataFilePath { get; set; } // Path to the JSON file storing gaze data
        public string ScreenshotFilePath { get; set; } // Path to screenshot of task
        public string GazeToolkitOutputFilePath { get; set; } // Path the file that holds the fixations calculated by GazeToolkit
        public string EmotivCortexOutputFolderPath { get; set; }
        public string EmotivStreamsSelected { get; set; }
        public DateTime RecordedAt { get; set; } // Optional: timestamp for when the recording was created
        public List<string> EmotivStreamFilePaths { get; set; } = new();


    }
}
