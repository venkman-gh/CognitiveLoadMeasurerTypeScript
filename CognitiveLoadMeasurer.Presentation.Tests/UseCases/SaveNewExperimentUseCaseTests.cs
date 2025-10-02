using CognitiveloadMeasurer.UseCases.UseCases.AllExperimentsPage;
using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.UseCases.Models.Dtos;
using CognitiveLoadMeasurer.UseCases.Repository.Interfaces;
using CognitiveLoadMeasurer.UseCases.Services.Interfaces;
using Moq;
using Xunit;

namespace CognitiveLoadMeasurer.Presentation.Tests.UseCases;

public class SaveNewExperimentUseCaseTests
{
    private readonly Mock<IExperimentRepository> _experimentRepositoryMock;
    private readonly Mock<IDataTransferService> _dataTransferServiceMock;
    private readonly Mock<IFileDirectoryManager> _fileDirectoryManagerMock;
    private readonly Mock<ILocalAppSettings> _localAppSettingsMock;
    private readonly SaveNewExperimentUseCase _saveNewExperimentUseCase;

    public SaveNewExperimentUseCaseTests()
    {
        _experimentRepositoryMock = new Mock<IExperimentRepository>();
        _dataTransferServiceMock = new Mock<IDataTransferService>();
        _fileDirectoryManagerMock = new Mock<IFileDirectoryManager>();
        _localAppSettingsMock = new Mock<ILocalAppSettings>();

        _saveNewExperimentUseCase = new SaveNewExperimentUseCase(
            _experimentRepositoryMock.Object,
            _dataTransferServiceMock.Object,
            _fileDirectoryManagerMock.Object,
            _localAppSettingsMock.Object
        );
    }

    #region TC-SE-01: Title validation - Empty string should return error
    [Fact]
    public async Task ExecuteAsync_EmptyTitle_ShouldReturnFailureResult()
    {
        // Arrange
        var experimentDto = new ExperimentDto
        {
            Title = string.Empty,
            Description = "Test description",
            DebriefingDescription = "Test debriefing",
            CreatedBy = Guid.NewGuid()
        };

        // Act
        var result = await _saveNewExperimentUseCase.ExecuteAsync(experimentDto);

        // Assert
        Assert.False(result.Success);
        Assert.Equal("Please enter a valid title.", result.Message);
    }
    #endregion

    #region TC-SE-02: Title validation - Single character should succeed
    [Fact]
    public async Task ExecuteAsync_SingleCharacterTitle_ShouldReturnSuccessResult()
    {
        // Arrange
        var experimentDto = new ExperimentDto
        {
            Title = "A",
            Description = "Test description",
            DebriefingDescription = "Test debriefing",
            CreatedBy = Guid.NewGuid()
        };

        var existingExperiments = new List<ExperimentDto>();
        _experimentRepositoryMock
            .Setup(x => x.GetAllBasicAsync(It.IsAny<Guid>(), false))
            .ReturnsAsync(OperationResult<List<Experiment>>.SuccessResult(new List<Experiment>()));

        //_experimentRepositoryMock
        //    .Setup(x => x.SaveAsync(It.IsAny<ExperimentDto>()))
        //    .ReturnsAsync(OperationResult.SuccessResult());

        _localAppSettingsMock
            .Setup(x => x.GetOutputFolder())
            .Returns("C:\\TestOutput");

        _dataTransferServiceMock
            .Setup(x => x.GetExperimentFolderPath(It.IsAny<string>()))
            .Returns("C:\\TestOutput\\A");

        _fileDirectoryManagerMock
            .Setup(x => x.EnsureDirectoryCreated(It.IsAny<string>()))
            .Returns(OperationResult.SuccessResult());

        // Act
        var result = await _saveNewExperimentUseCase.ExecuteAsync(experimentDto);

        // Assert
        Assert.True(result.Success);
    }
    #endregion

    #region TC-SE-03: Title validation - Random letters/symbols (~20 characters) should succeed
    [Fact]
    public async Task ExecuteAsync_RandomCharactersTitle_ShouldReturnSuccessResult()
    {
        // Arrange
        var experimentDto = new ExperimentDto
        {
            Title = "Test-Exp_2024@Domain",  // ~20 characters with allowed symbols
            Description = "Test description",
            DebriefingDescription = "Test debriefing",
            CreatedBy = Guid.NewGuid()
        };

        var existingExperiments = new List<ExperimentDto>();
        _experimentRepositoryMock
            .Setup(x => x.GetAllBasicAsync(It.IsAny<Guid>(), false))
            .ReturnsAsync(OperationResult<List<Experiment>>.SuccessResult(new List<Experiment>()));

        //_experimentRepositoryMock
        //    .Setup(x => x.SaveAsync(It.IsAny<ExperimentDto>()))
        //    .ReturnsAsync(OperationResult.SuccessResult());

        _localAppSettingsMock
            .Setup(x => x.GetOutputFolder())
            .Returns("C:\\TestOutput");

        _dataTransferServiceMock
            .Setup(x => x.GetExperimentFolderPath(It.IsAny<string>()))
            .Returns("C:\\TestOutput\\Test-Exp_2024@Domain");

        _fileDirectoryManagerMock
            .Setup(x => x.EnsureDirectoryCreated(It.IsAny<string>()))
            .Returns(OperationResult.SuccessResult());

        // Act
        var result = await _saveNewExperimentUseCase.ExecuteAsync(experimentDto);

        // Assert
        Assert.True(result.Success);
    }
    #endregion

    #region TC-SE-04: Welcome description - Empty string should succeed
    [Fact]
    public async Task ExecuteAsync_EmptyWelcomeDescription_ShouldReturnSuccessResult()
    {
        // Arrange
        var experimentDto = new ExperimentDto
        {
            Title = "Valid Title",
            Description = string.Empty,  // Empty welcome description
            DebriefingDescription = "Test debriefing",
            CreatedBy = Guid.NewGuid()
        };

        var existingExperiments = new List<ExperimentDto>();
        _experimentRepositoryMock
            .Setup(x => x.GetAllBasicAsync(It.IsAny<Guid>(), false))
            .ReturnsAsync(OperationResult<List<Experiment>>.SuccessResult(new List<Experiment>()));

        //_experimentRepositoryMock
        //    .Setup(x => x.SaveAsync(It.IsAny<ExperimentDto>()))
        //    .ReturnsAsync(OperationResult.SuccessResult());

        _localAppSettingsMock
            .Setup(x => x.GetOutputFolder())
            .Returns("C:\\TestOutput");

        _dataTransferServiceMock
            .Setup(x => x.GetExperimentFolderPath(It.IsAny<string>()))
            .Returns("C:\\TestOutput\\Valid Title");

        _fileDirectoryManagerMock
            .Setup(x => x.EnsureDirectoryCreated(It.IsAny<string>()))
            .Returns(OperationResult.SuccessResult());

        // Act
        var result = await _saveNewExperimentUseCase.ExecuteAsync(experimentDto);

        // Assert
        Assert.True(result.Success);
    }
    #endregion

    #region TC-SE-05: Welcome description - Random letters/symbols (>20 characters) should succeed
    [Fact]
    public async Task ExecuteAsync_LongWelcomeDescription_ShouldReturnSuccessResult()
    {
        // Arrange
        var experimentDto = new ExperimentDto
        {
            Title = "Valid Title",
            Description = "This is a very long welcome description with more than 20 characters and some symbols @#$%",
            DebriefingDescription = "Test debriefing",
            CreatedBy = Guid.NewGuid()
        };

        var existingExperiments = new List<ExperimentDto>();
        _experimentRepositoryMock
            .Setup(x => x.GetAllBasicAsync(It.IsAny<Guid>(), false))
            .ReturnsAsync(OperationResult<List<Experiment>>.SuccessResult(new List<Experiment>()));

        //_experimentRepositoryMock
        //    .Setup(x => x.SaveAsync(It.IsAny<ExperimentDto>()))
        //    .ReturnsAsync(OperationResult.SuccessResult());

        _localAppSettingsMock
            .Setup(x => x.GetOutputFolder())
            .Returns("C:\\TestOutput");

        _dataTransferServiceMock
            .Setup(x => x.GetExperimentFolderPath(It.IsAny<string>()))
            .Returns("C:\\TestOutput\\Valid Title");

        _fileDirectoryManagerMock
            .Setup(x => x.EnsureDirectoryCreated(It.IsAny<string>()))
            .Returns(OperationResult.SuccessResult());

        // Act
        var result = await _saveNewExperimentUseCase.ExecuteAsync(experimentDto);

        // Assert
        Assert.True(result.Success);
    }
    #endregion

    #region TC-SE-06: Debriefing description - Empty string should succeed
    [Fact]
    public async Task ExecuteAsync_EmptyDebriefingDescription_ShouldReturnSuccessResult()
    {
        // Arrange
        var experimentDto = new ExperimentDto
        {
            Title = "Valid Title",
            Description = "Test description",
            DebriefingDescription = string.Empty,  // Empty debriefing description
            CreatedBy = Guid.NewGuid()
        };

        var existingExperiments = new List<ExperimentDto>();
        _experimentRepositoryMock
            .Setup(x => x.GetAllBasicAsync(It.IsAny<Guid>(), false))
            .ReturnsAsync(OperationResult<List<Experiment>>.SuccessResult(new List<Experiment>()));

        //_experimentRepositoryMock
        //    .Setup(x => x.SaveAsync(It.IsAny<ExperimentDto>()))
        //    .ReturnsAsync(OperationResult.SuccessResult());

        _localAppSettingsMock
            .Setup(x => x.GetOutputFolder())
            .Returns("C:\\TestOutput");

        _dataTransferServiceMock
            .Setup(x => x.GetExperimentFolderPath(It.IsAny<string>()))
            .Returns("C:\\TestOutput\\Valid Title");

        _fileDirectoryManagerMock
            .Setup(x => x.EnsureDirectoryCreated(It.IsAny<string>()))
            .Returns(OperationResult.SuccessResult());

        // Act
        var result = await _saveNewExperimentUseCase.ExecuteAsync(experimentDto);

        // Assert
        Assert.True(result.Success);
    }
    #endregion

    #region TC-SE-07: Debriefing description - Random letters/symbols (>20 characters) should succeed
    [Fact]
    public async Task ExecuteAsync_LongDebriefingDescription_ShouldReturnSuccessResult()
    {
        // Arrange
        var experimentDto = new ExperimentDto
        {
            Title = "Valid Title",
            Description = "Test description",
            DebriefingDescription = "This is a very long debriefing description with more than 20 characters and symbols @#$%",
            CreatedBy = Guid.NewGuid()
        };

        var existingExperiments = new List<ExperimentDto>();
        _experimentRepositoryMock
            .Setup(x => x.GetAllBasicAsync(It.IsAny<Guid>(), false))
            .ReturnsAsync(OperationResult<List<Experiment>>.SuccessResult(new List<Experiment>()));

        //_experimentRepositoryMock
        //    .Setup(x => x.SaveAsync(It.IsAny<ExperimentDto>()))
        //    .ReturnsAsync(OperationResult.SuccessResult());

        _localAppSettingsMock
            .Setup(x => x.GetOutputFolder())
            .Returns("C:\\TestOutput");

        _dataTransferServiceMock
            .Setup(x => x.GetExperimentFolderPath(It.IsAny<string>()))
            .Returns("C:\\TestOutput\\Valid Title");

        _fileDirectoryManagerMock
            .Setup(x => x.EnsureDirectoryCreated(It.IsAny<string>()))
            .Returns(OperationResult.SuccessResult());

        // Act
        var result = await _saveNewExperimentUseCase.ExecuteAsync(experimentDto);

        // Assert
        Assert.True(result.Success);
    }
    #endregion

    #region Additional Tests for Title Validation Edge Cases
    [Fact]
    public async Task ExecuteAsync_NullTitle_ShouldReturnFailureResult()
    {
        // Arrange
        var experimentDto = new ExperimentDto
        {
            Title = null!,
            Description = "Test description",
            DebriefingDescription = "Test debriefing",
            CreatedBy = Guid.NewGuid()
        };

        // Act
        var result = await _saveNewExperimentUseCase.ExecuteAsync(experimentDto);

        // Assert
        Assert.False(result.Success);
        Assert.Equal("Please enter a valid title.", result.Message);
    }

    [Fact]
    public async Task ExecuteAsync_WhitespaceTitle_ShouldReturnFailureResult()
    {
        // Arrange
        var experimentDto = new ExperimentDto
        {
            Title = "   ",  // Only whitespace
            Description = "Test description",
            DebriefingDescription = "Test debriefing",
            CreatedBy = Guid.NewGuid()
        };

        // Act
        var result = await _saveNewExperimentUseCase.ExecuteAsync(experimentDto);

        // Assert
        Assert.False(result.Success);
        Assert.Equal("Please enter a valid title.", result.Message);
    }

    [Fact]
    public async Task ExecuteAsync_TitleWithInvalidFileNameCharacters_ShouldReturnFailureResult()
    {
        // Arrange
        var experimentDto = new ExperimentDto
        {
            Title = "Test<>:|?*\"",  // Contains invalid file name characters
            Description = "Test description",
            DebriefingDescription = "Test debriefing",
            CreatedBy = Guid.NewGuid()
        };

        // Act
        var result = await _saveNewExperimentUseCase.ExecuteAsync(experimentDto);

        // Assert
        Assert.False(result.Success);
        Assert.Equal("Please enter a valid title.", result.Message);
    }

    [Fact]
    public async Task ExecuteAsync_DuplicateTitle_ShouldReturnFailureResult()
    {
        // Arrange
        var existingTitle = "Existing Experiment";
        var experimentDto = new ExperimentDto
        {
            Title = existingTitle,
            Description = "Test description",
            DebriefingDescription = "Test debriefing",
            CreatedBy = Guid.NewGuid()
        };

        var existingExperiments = new List<ExperimentDto>
        {
            new ExperimentDto { Title = existingTitle }
        };

        _experimentRepositoryMock
            .Setup(x => x.GetAllBasicAsync(It.IsAny<Guid>(), false))
            .ReturnsAsync(OperationResult<List<Experiment>>.SuccessResult(new List<Experiment>
            {
                new Experiment { Title = existingTitle }
            }));

        // Act
        var result = await _saveNewExperimentUseCase.ExecuteAsync(experimentDto);

        // Assert
        Assert.False(result.Success);
        Assert.Equal($"Title {existingTitle} already exists.", result.Message);
    }
    #endregion
}