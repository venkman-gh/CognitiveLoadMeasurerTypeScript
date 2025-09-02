using CognitiveLoadMeasurer.UseCases.Factories.Dtos;
using CognitiveLoadMeasurer.UseCases.Factories.Dtos.Interfaces;
using CognitiveLoadMeasurer.UseCases.Repository.Interfaces;
using CognitiveLoadMeasurer.UseCases.UseCases.AllShapeImagesPage;
using CognitiveLoadMeasurer.UseCases.UseCases.AllShapeImagesPage.Facade;
using CognitiveLoadMeasurer.UseCases.UseCases.AllShapeImagesPage.Interfaces;
using CognitiveLoadMeasurer.UseCases.UseCases.ParticipantTaskPage;
using CognitiveLoadMeasurer.UseCases.UseCases.ParticipantTaskPage.Interfaces;
using CognitiveLoadMeasurer.Domain.Factories;
using CognitiveLoadMeasurer.Domain.Interfaces;
using CognitiveLoadMeasurer.Domain.Visualizations.Factories;
using CognitiveLoadMeasurer.Domain.Visualizations.Models;
using CognitiveLoadMeasurer.Infrastructure.Data;
using CognitiveLoadMeasurer.Infrastructure.Repository;
using CognitiveLoadMeasurer.Presentation.Services;
using CognitiveLoadMeasurer.Presentation.Services.Dialogs;
using CognitiveLoadMeasurer.Presentation.ViewModels;
using CognitiveLoadMeasurer.Presentation.ViewModels.MenuBar;
using CognitiveLoadMeasurer.Presentation.Views;
using CognitiveLoadMeasurer.Presentation.Views.MenuBar;
using CognitiveLoadMeasurer.UseCases.Converters;
using CognitiveLoadMeasurer.UseCases.EyeTrackerAccess.Converters;
using CognitiveLoadMeasurer.UseCases.EyeTrackerAccess.Services;
using CognitiveLoadMeasurer.UseCases.Factories;
using CognitiveLoadMeasurer.UseCases.Factories.Dtos.EyeTrackers;
using CognitiveLoadMeasurer.UseCases.Factories.EyeTrackers;
using CognitiveLoadMeasurer.UseCases.Factories.Interfaces;
using CognitiveLoadMeasurer.UseCases.Repository;
using CognitiveLoadMeasurer.UseCases.Services;
using CognitiveLoadMeasurer.UseCases.Services.Interfaces;
using CognitiveLoadMeasurer.UseCases.UseCases.PartipantTaskPage.Facade;
using CognitiveLoadMeasurer.UseCases.UseCases.TaskConfigurationPreviewPage.Facade;
using CognitiveLoadMeasurer.UseCases.Visualizations.Factories;
using CognitiveLoadMeasurer.UseCases.Visualizations.Services;
using CommunityToolkit.Maui;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging;
using System.Text.Json.Serialization;
using Tobii.Research;
using CognitiveLoadMeasurer.Infrastructure.Services.Interfaces;
using CognitiveLoadMeasurer.UseCases.UseCases.Shared.Interfaces;
using CognitiveLoadMeasurer.UseCases.UseCases.Shared;
using CognitiveLoadMeasurer.UseCases.UseCases.TaskConfigurationPage.Facade;
using CognitiveLoadMeasurer.UseCases.UseCases.TaskConfigurationPage.Interfaces;
using CognitiveLoadMeasurer.UseCases.UseCases.TaskConfigurationPage;
using CognitiveLoadMeasurer.Domain.Factories.Interfaces;
using CognitiveLoadMeasurer.Presentation.Services.Interfaces;
using CognitiveLoadMeasurer.UseCases.UseCases.ExperimentDetailPage.Facade;
using CognitiveLoadMeasurer.UseCases.UseCases.ExperimentDetailPage.Interfaces;
using CognitiveLoadMeasurer.UseCases.UseCases.ExperimentDetailPage;
using CognitiveLoadMeasurer.UseCases.UseCases.ParticipantWelcomePage.Facade;
using CognitiveLoadMeasurer.UseCases.UseCases.SettingsPage.Facade;
using CognitiveLoadMeasurer.UseCases.UseCases.EditShapeImagePage.Facade;
using CognitiveLoadMeasurer.UseCases.UseCases.EditShapeImagePage;
using CognitiveLoadMeasurer.UseCases.UseCases.EditShapeImagePage.Interfaces;
using CognitiveloadMeasurer.UseCases.UseCases.TaskConfigurationPage.Interfaces;
using CognitiveloadMeasurer.UseCases.UseCases.TaskConfigurationPage;
using CognitiveLoadMeasurer.Infrastructure.Services;
using CognitiveLoadMeasurer.UseCases.EyeTrackerAccess.Services.Interfaces;
using CognitiveloadMeasurer.UseCases.UseCases.ParticipantTaskPage;
using CognitiveloadMeasurer.UseCases.UseCases.ParticipantTaskPage.Interfaces;
using CognitiveloadMeasurer.UseCases.UseCases.ParticipantWelcomePage;
using CognitiveloadMeasurer.UseCases.UseCases.ParticipantWelcomePage.Interfaces;
using CognitiveLoadMeasurer.Infrastructure.Factories;
using CognitiveloadMeasurer.UseCases.Services.Interfaces;
using CognitiveloadMeasurer.UseCases.UseCases.MenuBar.EyeTrackerSettingsPage.Facade;
using CognitiveloadMeasurer.UseCases.UseCases.MenuBar.EyeTrackerSettingsPage.Interfaces;
using CognitiveloadMeasurer.UseCases.UseCases.MenuBar.EyeTrackerSettingsPage;
using CognitiveLoadMeasurer.Domain.Visualizations.Factories.Interfaces;
using CognitiveLoadMeasurer.UseCases.Visualizations.Factories.Interfaces;
using CognitiveLoadMeasurer.UseCases.Visualizations.Services.Interfaces;
using CognitiveLoadMeasurer.UseCases.Visualizations.Repository;
using CognitiveLoadMeasurer.UseCases.Visualizations.Repository.Interfaces;
using CognitiveloadMeasurer.UseCases.UseCases.Shared.Interfaces;
using CognitiveloadMeasurer.UseCases.UseCases.Shared;
using CognitiveLoadMeasurer.Infrastructure.Mappers;
using CognitiveLoadMeasurer.UseCases.EyeTrackerAccess.Factories.Interfaces;
using CognitiveLoadMeasurer.UseCases.EyeTrackerAccess.Mappers.Interfaces;
using CognitiveLoadMeasurer.Infrastructure.Factories.Interfaces;
using CognitiveLoadMeasurer.Infrastructure.Converters;
using UXI.GazeToolkit;
using CognitiveloadMeasurer.UseCases.UseCases.AllParticipantsPage.Facade;
using CognitiveloadMeasurer.UseCases.UseCases.AllParticipantsPage.Interfaces;
using CognitiveloadMeasurer.UseCases.UseCases.AllParticipantsPage;
using CognitiveloadMeasurer.UseCases.UseCases.ExperimentResultsEyeTrackingPage.Facade;
using CognitiveloadMeasurer.UseCases.UseCases.AllExperimentsPage.Facade;
using CognitiveloadMeasurer.UseCases.UseCases.AllExperimentsPage.Interfaces;
using CognitiveloadMeasurer.UseCases.UseCases.AllExperimentsPage;
using CognitiveloadMeasurer.UseCases.UseCases.ExperimentDetailPage.Interfaces;
using CognitiveloadMeasurer.UseCases.UseCases.ExperimentDetailPage;
using CognitiveloadMeasurer.UseCases.UseCases.ExperimentResultsHomePage.Facade;
using CognitiveloadMeasurer.UseCases.UseCases.ExperimentResultsHomePage;
using CognitiveloadMeasurer.UseCases.Factories.Dtos.Interfaces;
using CognitiveloadMeasurer.UseCases.UseCases.ExperimentResultsPage.Facade;
using SkiaSharp.Views.Maui.Controls.Hosting;
using LiveChartsCore.SkiaSharpView.Maui;
using CognitiveLoadMeasurer.UseCases.Visualizations.Factories.Charts;
using CognitiveloadMeasurer.UseCases.UseCases.ExperimentResultsEyeTrackingPage;
using CognitiveloadMeasurer.UseCases.UseCases.ExperimentResultsEyeTrackingPage.Interfaces;
using CognitiveLoadMeasurer.UseCases.Visualizations.Processor;
using CognitiveloadMeasurer.UseCases.UseCases.ExperimentResultsChartsPage;
using CognitiveloadMeasurer.UseCases.UseCases.ExperimentResultsChartsPage.Interfaces;
using CognitiveloadMeasurer.UseCases.UseCases.ExperimentResultsChartsPage.Facade;
using CognitiveLoadMeasurer.Domain.Visualizations.Models.Charts;
using CognitiveLoadMeasurer.Presentation.ChartBuilders;

using CognitiveLoadMeasurer.UseCases.Visualizations.Models.DTOs.Charts;
using CognitiveloadMeasurer.UseCases.UseCases.ExperimentResultsHomePage.Interfaces;
using CognitiveloadMeasurer.UseCases.UseCases.ExperimentResultsBrainwavePage.Facade;
using CognitiveloadMeasurer.UseCases.UseCases.ExperimentResultsBrainwavePage.Interfaces;
using CognitiveloadMeasurer.UseCases.UseCases.ExperimentResultsBrainwavePage;
using Microsoft.Maui.LifecycleEvents;
using Serilog;

using Serilog.Events;
using CognitiveLoadMeasurer.Domain;
using CognitiveloadMeasurer.UseCases.UseCases.MenuBar.GeneralSettingsPage.Facade;
using CognitiveloadMeasurer.UseCases.UseCases.MenuBar.GeneralSettingsPage.Interfaces;
using CognitiveloadMeasurer.UseCases.UseCases.MenuBar.GeneralSettingsPage;
using CortexAccess;
using CognitiveloadMeasurer.UseCases.Services;
using System.Diagnostics;








#if WINDOWS
using CognitiveLoadMeasurer.Presentation.Platforms.Windows;
#endif

namespace CognitiveLoadMeasurer.Presentation
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();

            //  var builder = MauiApp.CreateBuilder();
            //  builder.Services.AddDbContext<ApplicationDbContext>(
            //     opt => opt.UseSqlite($"Data Source={PresentationConstants.DatabasePath}")
            //  );

            
            string logFilePath = Path.Combine(
           Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), CoreConstants.AppName);

            Log.Logger = new LoggerConfiguration()
                .MinimumLevel.Debug()
                .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
                .WriteTo.File(
                    path: logFilePath,
                    rollingInterval: RollingInterval.Day, //one log per day
                    rollOnFileSizeLimit: true,
                    fileSizeLimitBytes: 10_000_000,              // max 10 MB per file
                    retainedFileCountLimit: 10,                  // Keep the last 10 files (≈ 100 MB total)
                    shared: true,
                    outputTemplate: "[{Timestamp:HH:mm:ss} {Level:u3}] {Message:lj}{NewLine}{Exception}"
            )

                .CreateLogger();
            builder
                .UseMauiApp<App>()
                .UseMauiCommunityToolkit()
                .UseSkiaSharp()
                .UseLiveCharts()

                 .ConfigureLifecycleEvents(events =>
                 {
                #if WINDOWS
                     events.AddWindows(windows => windows.OnLaunched((app, args) =>
                     {
                         RegisterGlobalExceptionHandlers();
                     }));
                #else
                        RegisterGlobalExceptionHandlers();
                #endif
                 })
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

            //            | Use Case                                                 | Will `RegisterGlobalExceptionHandlers()` help ?            |
            //| -------------------------------------------------------- | --------------------------------------------------------- |
            //| `throw` in background thread                             | ✅ Yes — caught by `TaskScheduler.UnobservedTaskException` |
            //| `throw` in `Task.Run()` without `await`                  | ✅ Yes                                                     |
            //| `throw` in code with no `try-catch` and no `async/await` | ✅ Yes — `AppDomain.UnhandledException`                    |
            //| `throw` inside `async void` or UI thread                 | ❌ Not caught unless you wrap it yourself                  |
            //| XAML errors like missing `StaticResource`                | ❌ Not caught — runtime XAML exceptions terminate the app  |

            static void RegisterGlobalExceptionHandlers()
            {
                AppDomain.CurrentDomain.UnhandledException += (sender, e) =>
                {
                    try
                    {
                        var exception = e.ExceptionObject as Exception;
                        var message = exception != null
                            ? exception.ToString()
                            : e.ExceptionObject?.ToString() ?? "Unknown exception";

                        Log.Fatal(exception, "Unhandled exception occurred in AppDomain");
                    }
                    catch (Exception ex)
                    {//File.WriteAllText is here a fallback mechanism in case serilog fails
                        File.WriteAllText(
                            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "log-fail.txt"),
                            $"Failed to log AppDomain unhandled exception: {ex.Message}"
                        );
                    }
                };

                TaskScheduler.UnobservedTaskException += (sender, e) =>
                {
                    try
                    {
                        Log.Fatal(e.Exception, "Unobserved task exception occurred");
                    }
                    catch (Exception ex)
                    { //File.WriteAllText is here a fallback mechanism in case serilog fails
                        File.WriteAllText(
                            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "log-fail.txt"),
                            $"Failed to log unobserved task exception: {ex.Message}"
                        );
                    }
                };
            }

            

#if DEBUG
            builder.Logging.AddDebug();
#endif

            //Services
            builder.Services.AddTransient<IActionSheetDialogService, ActionSheetDialogService>();
            builder.Services.AddTransient<IDisplayAlertDialogService, DisplayAlertDialogService>();
            builder.Services.AddTransient<IPromptDialogService, PromptDialogService>();
            builder.Services.AddScoped<IFileDirectoryManager, FileDirectoryManager>();
            builder.Services.AddScoped<IEyeTrackerDataCollector, EyeTrackerDataCollector>();
            builder.Services.AddScoped<IEyeTrackerStatusService, EyeTrackerStatusService>();
            builder.Services.AddScoped<IEyeTrackerCalibrationLauncher, EyeTrackerCalibrationLauncher>();
            builder.Services.AddScoped<ImageUtilitiesService>();
            builder.Services.AddTransient<IFolderPickerService, FolderPickerService>();
            builder.Services.AddSingleton<IGridCacheService, GridCacheService>(); // Needs to be singleton so that the grid per page are not recreated.
            builder.Services.AddSingleton<IPageCacheService, PageCacheService>();
            builder.Services.AddTransient<IGridInteractionService, GridInteractionService>();
            //Services in Infrastructure
            //Services in Domain.Visualizations
            builder.Services.AddTransient<IVisualizationRenderer<GazeVisualizationData>, GazeHeatmapRenderer>();
            builder.Services.AddTransient<IVisualizationRenderer<GazeVisualizationData>, GazePointRenderer>();
            builder.Services.AddTransient<IVisualizationCoordinator, VisualizationCoordinator>();
            builder.Services.AddTransient<IVisualizationBatchProcessor, VisualizationBatchProcessor>();

#if WINDOWS
            builder.Services.AddTransient<IScreenshotHelper, ScreenshotHelper>();
            builder.Services.AddTransient<IFilePickerService, FilePickerService>();
#endif

            //Singleton Service classes
            builder.Services.AddSingleton<Debouncer>();
            builder.Services.AddSingleton<VisualizationCreator>();
            builder.Services.AddSingleton<IDataTransferService, DataTransferService>();
            builder.Services.AddSingleton<IEyeTrackerService, EyeTrackerService>();
            builder.Services.AddSingleton<IGazeDataService, GazeDataService>();
            builder.Services.AddSingleton<ILocalAppSettings, LocalAppSettings>();
            builder.Services.AddSingleton<IAnimationService, AnimationService>();
            builder.Services.AddSingleton<AppWindowService>();
            builder.Services.AddSingleton<IInvalidateCacheHelper, InvalidateCacheHelper>();
            builder.Services.AddSingleton<IEmotivConnector, EmotivConnector>();
            builder.Services.AddSingleton<IEmotivStreamManager, EmotivStreamManager>();
            builder.Services.AddSingleton<CortexAppSettingsProvider>();
            builder.Services.AddSingleton<IGazeDataFilterService, GazeDataFilterService>();
            builder.Services.AddSingleton<IFullScreenService, FullScreenService>();
            builder.Services.AddSingleton<IChartBuilder<ScatterChartData>, ScatterChartBuilder>();
            builder.Services.AddSingleton<IChartBuilder<HistogramChartInputDto>, HistogramChartBuilder>();
            builder.Services.AddSingleton<IChartBuilder<LineChartData>, LineChartBuilder>();
            builder.Services.AddSingleton<IPowerBandsCsvParser, PowerBandsCsvParser>();
            builder.Services.AddSingleton<IAppLogger, SerilogAppLogger>();
            builder.Services.AddSingleton<IAppLoggerFileManager, AppLoggerFileManager>();
            builder.Services.AddSingleton<ICortexLogger, CortexLogger>();
            builder.Services.AddSingleton<IMunznerRankingSerializer, MunznerRankingSerializer>();
            builder.Services.AddSingleton<IEmotivDataRecorder, EmotivDataRecorder>(); 


            //Repository
            builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
            builder.Services.AddScoped<IParticipantRepository, ParticipantRepository>();
            builder.Services.AddScoped<IExperimentRepository, ExperimentRepository>();
            builder.Services.AddScoped<IResearcherRepository, ResearcherRepository>();
            builder.Services.AddScoped<ITaskConfigurationRepository, TaskConfigurationRepository>();
            builder.Services.AddScoped<IExperimentTaskRepository, ExperimentTaskRepository>();
            builder.Services.AddScoped<IParticipantExperimentRepository, ParticipantExperimentRepository>();
            builder.Services.AddScoped<IParticipantTaskRepository, ParticipantTaskRepository>();
            builder.Services.AddTransient<IShapeImageRepository, ShapeImageRepository>();
            builder.Services.AddTransient<ITaskConfigurationShapeImageRepository, TaskConfigurationShapeImageRepository>();
            builder.Services.AddScoped<IParticipantTaskRecordedDataRepository, ParticipantTaskRecordedDataRepository>();
            builder.Services.AddScoped<IVisualizationRepository, VisualizationRepository>();


            //Factory
            builder.Services.AddSingleton<IExperimentFactory, ExperimentFactory>();
            builder.Services.AddSingleton<IParticipantFactory, ParticipantFactory>();
            builder.Services.AddSingleton<IResearcherFactory, ResearcherFactory>();
            builder.Services.AddSingleton<ITaskConfigurationFactory, TaskConfigurationFactory>();
            builder.Services.AddSingleton<IExperimentTaskFactory, ExperimentTaskFactory>();
            builder.Services.AddSingleton<IParticipantExperimentFactory, ParticipantExperimentFactory>();
            builder.Services.AddSingleton<IParticipantTaskFactory, ParticipantTaskFactory>();
            builder.Services.AddSingleton<ITaskConfigurationShapeImageFactory, TaskConfigurationShapeImageFactory>();
            //  builder.Services.AddSingleton<IEyeTrackerFactory, EyeTrackerFactory>();
            //builder.Services.AddSingleton<IGazeDataFactoryResolver, GazeDataFactoryResolver>();
            builder.Services.AddSingleton<IParticipantTaskRecordedDataFactory, ParticipantTaskRecordedDataFactory>();
            builder.Services.AddSingleton<IVisualizationRendererFactory, VisualizationRendererFactory>();
            builder.Services.AddSingleton<IGazeDataProviderFactory, GazeDataProviderFactory>();
            builder.Services.AddSingleton<IVisualizationSelectionFactory, VisualizationSelectionFactory>();
            builder.Services.AddSingleton<IVisualizationFactory, VisualizationFactory>();
            builder.Services.AddSingleton<IShapeImageFactory, ShapeImageFactory>();
            builder.Services.AddSingleton<IGridFactory, GridFactory>();
            builder.Services.AddSingleton<IGazeDataFactory, GazeDataFactory>();
            builder.Services.AddSingleton<IEyeMovementVisualizationFactory, EyeMovementVisualizationFactory>();

            // Factory DTO
            builder.Services.AddSingleton<IExperimentDtoFactory, ExperimentDtoFactory>();
            builder.Services.AddSingleton<IParticipantDtoFactory, ParticipantDtoFactory>();
            builder.Services.AddSingleton<IResearcherDtoFactory, ResearcherDtoFactory>();
            builder.Services.AddSingleton<ITaskConfigurationDtoFactory, TaskConfigurationDtoFactory>();
            builder.Services.AddSingleton<IParticipantExperimentDtoFactory, ParticipantExperimentDtoFactory>();
            builder.Services.AddSingleton<IExperimentTaskDtoFactory, ExperimentTaskDtoFactory>();
            builder.Services.AddTransient<IParticipantTaskDtoFactory, ParticipantTaskDtoFactory>();
            builder.Services.AddTransient<IParticipantTaskRecordedDataDtoFactory, ParticipantTaskRecordedDataDtoFactory>();
            builder.Services.AddSingleton<IVisualizationSelectionDtoFactory, VisualizationSelectionDtoFactory>();
            builder.Services.AddSingleton<IVisualizationDtoFactory, VisualizationDtoFactory>();
            builder.Services.AddSingleton<IShapeImageDtoFactory, ShapeImageDtoFactory>();
            builder.Services.AddSingleton<ITaskConfigurationShapeImageDtoFactory, TaskConfigurationShapeImageDtoFactory>();
            builder.Services.AddSingleton<IParticipantTaskFlatExportDtoFactory, ParticipantTaskFlatExportDtoFactory>();

            // Factory Charts
            builder.Services.AddSingleton<IComplexityVsDurationChartFactory, ComplexityVsDurationChartFactory>();
            builder.Services.AddSingleton<IParticipantTaskChartDataFactory, ParticipantTaskChartDataFactory>();

            // Converters
            // for Tobii.Research
            builder.Services.AddSingleton<JsonConverter<double>, NaNConverter>();
            builder.Services.AddSingleton<JsonConverter<NormalizedPoint2D>, NormalizedPoint2DConverter>();
            builder.Services.AddSingleton<JsonConverter<Point3D>, Point3DConverter>();
            builder.Services.AddSingleton<JsonConverter<PupilData>, PupilDataConverter>();
            // For UXI.GazeToolkit
            builder.Services.AddSingleton<JsonConverter<Point2>, GazePoint2DConverter>();
            builder.Services.AddSingleton<JsonConverter<Point3>, GazePoint3DConverter>();
            builder.Services.AddSingleton<JsonConverter<Point3>, EyePosition3DConverter>();
            builder.Services.AddSingleton<JsonConverter<double>, PupilDiameterConverter>();




            // Other
            builder.Services.AddSingleton<ImageFormatTypeConverter>();

            // Mappers
            builder.Services.AddTransient<ITobiiGazeDataMapper, TobiiGazeDataMapper>();


            //ViewModels
            builder.Services.AddTransient<ParticipantTaskViewModel>();
            builder.Services.AddTransient<ParticipantWelcomeViewModel>();
            builder.Services.AddTransient<TaskConfigurationViewModel>();
            builder.Services.AddTransient<AllExperimentsViewModel>();
            builder.Services.AddTransient<AllResearchersViewModel>();
            builder.Services.AddTransient<ResearcherDetailViewModel>();
            builder.Services.AddTransient<ExperimentDetailViewModel>();
            builder.Services.AddTransient<TaskConfigurationPreviewViewModel>();
            builder.Services.AddTransient<AllParticipantsViewModel>();
            builder.Services.AddTransient<ExperimentResultsViewModel>();
            builder.Services.AddTransient<EyeTrackerCalibrationViewModel>();
            builder.Services.AddTransient<BaseViewModel>();
            builder.Services.AddTransient<GeneralSettingsViewModel>();
            builder.Services.AddTransient<EmotivSettingsViewModel>();
            builder.Services.AddSingleton<EyeTrackerSettingsViewModel>();
            builder.Services.AddTransient<AllShapeImagesViewModel>();
            builder.Services.AddTransient<EditShapeImageViewModel>();
            builder.Services.AddTransient<StartViewModel>();
            builder.Services.AddSingleton<EmotivControlPanelViewModel>();
            builder.Services.AddSingleton<EyeTrackerControlPanelViewModel>();
            builder.Services.AddTransient<ExperimentResultsEyeTrackingViewModel>();
            builder.Services.AddTransient<ExperimentResultsHomeViewModel>();
            builder.Services.AddTransient<ExperimentResultsEyeTrackingViewModel>();
            builder.Services.AddTransient<ExperimentResultsBrainwaveViewModel>();
            builder.Services.AddTransient<ExperimentResultsCombinedViewModel>();
            builder.Services.AddTransient<ExperimentResultsChartsViewModel>();
            //Pages
            builder.Services.AddTransient<ExperimentDetailPage>();
            builder.Services.AddTransient<ResearcherDetailPage>();
            builder.Services.AddTransient<AllResearchersPage>();
            builder.Services.AddTransient<AllExperimentsPage>();
            builder.Services.AddTransient<ParticipantTaskPage>();
            builder.Services.AddTransient<ParticipantWelcomePage>();
            builder.Services.AddTransient<TaskConfigurationPage>();
            builder.Services.AddTransient<TaskConfigurationPreviewPage>();
            builder.Services.AddTransient<AllParticipantsPage>();
            builder.Services.AddTransient<ExperimentResultsPage>();
            builder.Services.AddTransient<EyeTrackerCalibrationPage>();
            builder.Services.AddTransient<GeneralSettingsPage>();
            builder.Services.AddTransient<EyeTrackerSettingsPage>();
            builder.Services.AddTransient<EmotivSettingsPage>();
            builder.Services.AddTransient<AllShapeImagesPage>();
            builder.Services.AddTransient<EditShapeImagePage>();
            builder.Services.AddTransient<StartPage>();
            builder.Services.AddTransient<ExperimentResultsEyeTrackingPage>();
            builder.Services.AddTransient<ExperimentResultsPage>();
            builder.Services.AddTransient<ExperimentResultsHomePage>();
            builder.Services.AddTransient<ExperimentResultsEyeTrackingPage>();
            builder.Services.AddTransient<ExperimentResultsBrainwavePage>();
            builder.Services.AddTransient<ExperimentResultsCombinedPage>();
            builder.Services.AddTransient<ExperimentResultsChartsPage>();
            // Shared Use Cases
            builder.Services.AddTransient<IGetExperimentUseCase, GetExperimentUseCase>();
            builder.Services.AddTransient<ICheckIfFileExistsOnDiskUseCase, CheckIfFileExistsOnDiskUseCase>();
            builder.Services.AddTransient<IGetExperimentUseCase, GetExperimentUseCase>();
            builder.Services.AddTransient<IGetTaskConfigurationUseCase, GetTaskConfigurationUseCase>();
            builder.Services.AddTransient<IGetResearcherUseCase, GetResearcherUseCase>();
            builder.Services.AddTransient<IGetParticipantUseCase, GetParticipantUseCase>();
            builder.Services.AddTransient<ISaveVisualizationSelectionsUseCase, SaveVisualizationSelectionsUseCase>();
            builder.Services.AddTransient<IBuildVisualizationSelectionsUseCase, BuildVisualizationSelectionsUseCase>();
            builder.Services.AddTransient<IGetResultsDataForExperimentUseCase, GetResultsDataForExperimentUseCase>();

            // Facade with Use Cases
            builder.Services.AddTransient<ITaskConfigurationPreviewPageFacade, TaskConfigurationPreviewPageFacade>();

            //
            builder.Services.AddTransient<IParticipantTaskPageFacade, ParticipantTaskPageFacade>();
            builder.Services.AddTransient<ILoadParticipantTaskDataUseCase, LoadParticipantTaskDataUseCase>();
            builder.Services.AddTransient<ISaveTaskResultsUseCase, SaveTaskResultsUseCase>();
            builder.Services.AddTransient<IStartOrStopCollectingEmotivCortexDataUseCase, StartOrStopCollectingEmotivCortexDataUseCase>();
            builder.Services.AddTransient<ICollectGazeDataUseCase, CollectGazeDataUseCase>();
            builder.Services.AddTransient<ICalculateFixationsUseCase, CalculateFixationsUseCase>();
            builder.Services.AddTransient<ISaveScreenshotToDiskUseCase, SaveScreenshotToDiskUseCase>();
            builder.Services.AddTransient<ISaveGazeDataToDiskUseCase, SaveGazeDataToDiskUseCase>();
            //
            builder.Services.AddTransient<IAllShapeImagesPageFacade, AllShapeImagesPageFacade>();
            builder.Services.AddTransient<IGetAllShapeImagesUseCase, GetAllShapeImagesUseCase>();
            builder.Services.AddTransient<ISaveOrUpdateShapeImageUseCase, SaveOrUpdateShapeImageUseCase>();
            builder.Services.AddTransient<IExportShapeImageAsSvgToDiskUseCase, ExportShapeImageAsSvgToDiskUseCase>();
            builder.Services.AddTransient<IDeleteShapeImageUseCase, DeleteShapeImageUseCase>();
            builder.Services.AddTransient<IDeleteShapeImageFromDiskUseCase, DeleteShapeImageFromDiskUseCase>();
            builder.Services.AddTransient<ICheckIfShapeImageFileNameOccursInDbUseCase, CheckIfShapeImageFileNameOccursInDbUseCase>();
            //
            builder.Services.AddTransient<ITaskConfigurationPageFacade, TaskConfigurationPageFacade>();
            builder.Services.AddTransient<IGetSelectedShapeImagesUseCase, GetSelectedShapeImagesUseCase>();
            builder.Services.AddTransient<ISaveOrUpdateTaskConfigurationUseCase, SaveOrUpdateTaskConfigurationUseCase>();
            builder.Services.AddTransient<IGetSolutionShapeImageUseCase, GetSolutionShapeImageUseCase>();
            builder.Services.AddTransient<IGetTaskConfigurationShapeImageAndDtosUseCase, GetTaskConfigurationShapeImageAndDtosUseCase>();
            //
            builder.Services.AddTransient<IExperimentDetailPageFacade, ExperimentDetailPageFacade>();
            builder.Services.AddTransient<IDeleteTaskConfigurationUseCase, DeleteTaskConfigurationUseCase>();
            builder.Services.AddTransient<IUpdateExperimentUseCase, UpdateExperimentUseCase>();
            builder.Services.AddTransient<ICreateVisualizationsUseCase, CreateVisualizationsUseCase>();
            builder.Services.AddTransient<IGetParticipantsInExperimentUseCase, GetParticipantsInExperimentUseCase>();
            builder.Services.AddTransient<IGetTasksInExperimentUseCase, GetTasksInExperimentUseCase>();
            builder.Services.AddTransient<ICloneTaskConfigurationUseCase, CloneTaskConfigurationUseCase>();
            //
            builder.Services.AddTransient<IParticipantWelcomePageFacade, ParticipantWelcomePageFacade>();
            builder.Services.AddTransient<IStartEmotivSessionUseCase, StartEmotivSessionUseCase>();
            //
            builder.Services.AddTransient<ISettingsPageFacade, SettingsPageFacade>();
            //
            builder.Services.AddTransient<IEditShapeImagePageFacade, EditShapeImagePageFacade>();
            builder.Services.AddTransient<IGetShapeImageUseCase, GetShapeImageUseCase>();
            builder.Services.AddTransient<ISaveOrUpdateShapeImageUseCase, SaveOrUpdateShapeImageUseCase>();
            //
            builder.Services.AddTransient<IEyeTrackerSettingsPageFacade, EyeTrackerSettingsPageFacade>();
            builder.Services.AddTransient<ICreateVisualizationsFromFolderUseCase, CreateVisualizationsFromFolderUseCase>();
            //
            builder.Services.AddTransient<IAllParticipantsPageFacade, AllParticipantsPageFacade>();
            builder.Services.AddTransient<IDeleteParticipantUseCase, DeleteParticipantUseCase>();
            builder.Services.AddTransient<IGetExperimentParticipantsUseCase, GetExperimentParticipantsUseCase>();
            builder.Services.AddTransient<IRemoveParticipantTaskResultsUseCase, RemoveParticipantTaskResultsUseCase>();
            builder.Services.AddTransient<ISaveNewParticipantUseCase, SaveNewParticipantUseCase>();
            //
            builder.Services.AddTransient<IExperimentResultsEyeTrackingPageFacade, ExperimentResultsEyeTrackingPageFacade>();
            builder.Services.AddTransient<ICreateAggregatedGaussianHeatmapVisualizationJobUseCase, CreateAggregatedGaussianHeatmapVisualizationJobUseCase>();
            //
            builder.Services.AddTransient<IExperimentResultsHomePageFacade, ExperimentResultsHomePageFacade>();
            builder.Services.AddTransient<ISaveResultsToDiskUseCase, SaveResultsToDiskUseCase>();
            //
            builder.Services.AddTransient<IAllExperimentsPageFacade, AllExperimentsPageFacade>();
            builder.Services.AddTransient<IGetExperimentsForResearcherUseCase, GetExperimentsForResearcherUseCase>();
            builder.Services.AddTransient<ISaveNewExperimentUseCase, SaveNewExperimentUseCase>();
            builder.Services.AddTransient<IDeleteExperimentUseCase, DeleteExperimentUseCase>();
            //
            builder.Services.AddTransient<IExperimentResultsPageFacade, ExperimentResultsPageFacade>();
            //
            builder.Services.AddTransient<IExperimentResultsChartsPageFacade, ExperimentResultsChartsPageFacade>();
            builder.Services.AddTransient<IGetDataForComplexityVsDurationChartForExperimentUseCase, GetDataForComplexityVsDurationChartForExperimentUseCase>();
            builder.Services.AddTransient<IGetDataForDurationHistogramUseCase, GetDataForDurationHistogramUseCase>();
            //
            builder.Services.AddTransient<IExperimentResultsBrainwavePageFacade, ExperimentResultsBrainwavePageFacade>();
            builder.Services.AddTransient<IGetDataForPowerBandsChartUseCase, GetDataForPowerBandsChartUseCase>();
            builder.Services.AddTransient<IGetParticipantTaskRecordedDataCollectionUseCase, GetParticipantTaskRecordedDataCollectionUseCase>();
            //
            builder.Services.AddTransient<IGeneralSettingsPageFacade, GeneralSettingsPageFacade>();
            builder.Services.AddTransient<ICopyLogToOutputFolderUseCase, CopyLogToOutputFolderUseCase>();

#if WINDOWS
            builder.Services.AddSingleton<IDatabasePathService, WindowsDatabasePathService>();
#else
            builder.Services.AddSingleton<IDatabasePathService, DefaultDatabasePathService>();
#endif

#if DEBUG
            // Redirect XAML binding warnings to IAppLogger for easier diagnostics during development.
            // By default, binding errors are only visible in Visual Studio's output window.
            // This setup allows you to log those messages to the concrete implementation of IAppLogger.
            // Resolve your app-wide logger instance from the service provider
            var logger = builder.Services.BuildServiceProvider().GetRequiredService<IAppLogger>();
            // Add a custom TextWriter that sends Debug/Trace output to the logger
            Trace.Listeners.Add(new TextWriterTraceListener(new DebugToAppLoggerWriter(logger)));
            // Enable data binding warning output from the MAUI/XAML binding engine
            PresentationTraceSources.DataBindingSource.Switch.Level = SourceLevels.Warning;
#endif



            // Register the DbContext normally.
            builder.Services.AddDbContext<ApplicationDbContext>();

            var app = builder.Build();
            var cortexSettings = app.Services.GetRequiredService<CortexAppSettingsProvider>();
            var cortexLogger = builder.Services.BuildServiceProvider().GetRequiredService<ICortexLogger>();
            CortexAccess.Config.SetLogger(cortexLogger);
            CortexAccess.Config.AppClientId = cortexSettings.AppClientId;
            CortexAccess.Config.AppClientSecret = cortexSettings.AppClientSecret;
            CortexClient.Initialize(cortexLogger); //CortexClient.Initialize is a static method that injects the logger


            return app;
        }
    }
}
