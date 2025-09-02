

namespace CognitiveLoadMeasurer.Domain.Models
{
    public class ParticipantTaskRecordedData: BaseEntity
    {
        public Guid ParticipantTaskId { get; set; } //for EF navigation
        public ParticipantTask ParticipantTask { get; set; }
        public string GazeDataFilePath { get; set; } // Path to the JSON file storing gaze data
        public string ScreenshotFilePath { get; set; } // Path to screenshot of task
        public string GazeToolkitOutputFilePath { get; set; } // Path the file that holds the fixations calculated by GazeToolkit
        public string EmotivCortexOutputFolderPath { get; set; }
        public string EmotivStreamsSelected { get; set; } // "pow,mot,met"
        public DateTime RecordedAt { get; set; } // Optional: timestamp for when the recording was created

    }

}
