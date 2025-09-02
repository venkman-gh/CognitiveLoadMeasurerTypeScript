using CognitiveLoadMeasurer.Presentation.Views;
using CognitiveLoadMeasurer.Presentation.Views.MenuBar;

namespace CognitiveLoadMeasurer.Presentation
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute(nameof(ParticipantTaskPage), typeof(ParticipantTaskPage));
            Routing.RegisterRoute(nameof(ParticipantWelcomePage), typeof(ParticipantWelcomePage));
            Routing.RegisterRoute(nameof(TaskConfigurationPage), typeof(TaskConfigurationPage));
            Routing.RegisterRoute(nameof(AllExperimentsPage), typeof(AllExperimentsPage));
            Routing.RegisterRoute(nameof(AllResearchersPage), typeof(AllResearchersPage));
            Routing.RegisterRoute(nameof(ResearcherDetailPage), typeof(ResearcherDetailPage));
            Routing.RegisterRoute(nameof(ExperimentDetailPage), typeof(ExperimentDetailPage));
            Routing.RegisterRoute(nameof(TaskConfigurationPreviewPage), typeof(TaskConfigurationPreviewPage));
            Routing.RegisterRoute(nameof(AllParticipantsPage), typeof(AllParticipantsPage));
            Routing.RegisterRoute(nameof(ExperimentResultsPage), typeof(ExperimentResultsPage));
            Routing.RegisterRoute(nameof(EyeTrackerCalibrationPage), typeof(EyeTrackerCalibrationPage));
            Routing.RegisterRoute(nameof(GeneralSettingsPage), typeof(GeneralSettingsPage));
            Routing.RegisterRoute(nameof(EmotivSettingsPage), typeof(EmotivSettingsPage));
            Routing.RegisterRoute(nameof(EyeTrackerSettingsPage), typeof(EyeTrackerSettingsPage));
            Routing.RegisterRoute(nameof(AllShapeImagesPage), typeof(AllShapeImagesPage));
            Routing.RegisterRoute(nameof(EditShapeImagePage), typeof(EditShapeImagePage));
            Routing.RegisterRoute(nameof(StartPage), typeof(StartPage));
            Routing.RegisterRoute(nameof(ExperimentResultsEyeTrackingPage), typeof(ExperimentResultsEyeTrackingPage));

        }
    }
}
