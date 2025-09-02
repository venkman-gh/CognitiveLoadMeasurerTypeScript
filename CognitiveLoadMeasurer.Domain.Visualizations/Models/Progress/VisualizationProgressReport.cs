namespace CognitiveLoadMeasurer.Domain.Visualizations.Models.Progress
{
    public class VisualizationProgressReport
    {
        public string TaskName { get; set; }
        public string VisualizationType { get; set; }
        public int Current { get; set; }
        public int Total { get; set; }
        public string Status { get; set; } // InProgress, Completed, Error
        public string Message { get; set; }
    }

}
