using System.Collections.ObjectModel;
using System.Diagnostics;
using CognitiveLoadMeasurer.Domain.Models;
using CognitiveLoadMeasurer.Presentation.Mappers;
using CognitiveLoadMeasurer.UseCases.Services.Interfaces;
using Moq;
using Xunit;

namespace CognitiveLoadMeasurer.Presentation.Tests;

public class MunznerRankingMapperTests
{
    [Fact]
    public void ToSelectableWithDelayedSelection_InitializesSelectableList_WithNullSelected()
    {
        // Arrange
        var selectedEnums = new List<MunznerRanking> { MunznerRanking.Area2D, MunznerRanking.ColorHue };
        var availableMetadata = new ObservableCollection<MunznerRankingMetadata>
        {
            new MunznerRankingMetadata(MunznerRanking.Area2D, "Area2D", 1, 1),
            new MunznerRankingMetadata(MunznerRanking.ColorHue, "ColorHue", 2, 2)
        };
        var alertServiceMock = new Mock<IDisplayAlertDialogService>();

        // Act
        var result = MunznerRankingMapper.ToSelectableWithDelayedSelection(selectedEnums, availableMetadata, alertServiceMock.Object);

        // Assert
        Assert.Equal(2, result.Count);
        Assert.All(result, s => Assert.Null(s.Selected));
    }
}