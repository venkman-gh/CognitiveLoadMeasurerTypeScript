using CognitiveLoadMeasurer.Domain.Models.Emotiv;
using Newtonsoft.Json.Linq;

public interface IEmotivStreamManager
{
    bool IsSessionActive { get; }
    event EventHandler<EmotivStreamData> OnDataReceived;
    event EventHandler<Dictionary<string, JArray>> OnStreamSubscribed;
    Task<bool> StartSessionAsync(IEnumerable<string> streamKeys);
    Task StopSessionAsync();

}
