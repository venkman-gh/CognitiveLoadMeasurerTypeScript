namespace CognitiveloadMeasurer.UseCases.Models.Dtos
{
    public class ParticipantTaskFlatExportDto
    {
        public string ResearcherFirstName { get; set; }
        public string ResearcherLastName { get; set; }
        public string ExperimentTitle { get; set; }
        public string ExperimentDescription { get; set; }
        public string ExperimentDebriefingDescription { get; set; }
        public Guid TaskId { get; set; }
        public string TaskNr { get; set; }
        public string TaskDescription { get; set; }
        public int TaskRows { get; set; }
        public int TaskColumns { get; set; }
        public int TaskSolutionRow { get; set; }
        public int TaskSolutionColumn { get; set; }
        public bool TaskEnableEnimation { get; set; }
        public double TaskComplexityScore { get; set; }
        public Guid ParticipantId { get; set; }
        public string ParticipantName { get; set; }
        public double WindowWidth { get; set; }
        public double WindowHeight { get; set; }
        public DateTime DateTime { get; set; }
        public TimeSpan Duration { get; set; }
        public int NrOfClicks { get; set; }
        public string DurationSeconds { get; set; } //
        public string DateFormatted { get; set; } //


        public ParticipantTaskFlatExportDto(
              string ResearcherFirstName,
              string ResearcherLastName,
              string ExperimentTitle,
              string ExperimentDescription,
              string ExperimentDebriefingDescription,
              Guid TaskId,
              string TaskNr,
              string TaskDescription,
              int TaskRows,
              int TaskColumns,
              int TaskSolutionRow,
              int TaskSolutionColumn,
              bool TaskEnableEnimation,
              double TaskComplexityScore,
              Guid ParticipantId,
              string ParticipantName,
              double WindowWidth,
              double WindowHeight,
              DateTime DateTime,
              TimeSpan Duration,
              int NrOfClicks)
        {
            this.ResearcherFirstName = ResearcherFirstName;
            this.ResearcherLastName = ResearcherLastName;
            this.ExperimentTitle = ExperimentTitle;
            this.ExperimentDescription = ExperimentDescription;
            this.ExperimentDebriefingDescription = ExperimentDebriefingDescription;
            this.TaskId = TaskId;
            this.TaskNr = TaskNr;
            this.TaskDescription = TaskDescription;
            this.TaskRows = TaskRows;
            this.TaskColumns = TaskColumns;
            this.TaskSolutionRow = TaskSolutionRow;
            this.TaskSolutionColumn = TaskSolutionColumn;
            this.TaskEnableEnimation = TaskEnableEnimation;
            this.TaskComplexityScore = TaskComplexityScore;
            this.ParticipantId = ParticipantId;
            this.ParticipantName = ParticipantName;
            this.WindowWidth = WindowWidth;
            this.WindowHeight = WindowHeight;
            this.DateTime = DateTime;
            this.Duration = Duration;
            this.NrOfClicks = NrOfClicks;
            this.DurationSeconds = $"{Duration.TotalSeconds:0.##}s";
            this.DateFormatted = DateTime.ToString("yyyy-MM-dd HH:mm");

    }

}

}