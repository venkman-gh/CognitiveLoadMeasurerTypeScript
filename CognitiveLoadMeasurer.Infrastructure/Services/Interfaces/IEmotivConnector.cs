using CortexAccess;

namespace CognitiveLoadMeasurer.Infrastructure.Services.Interfaces
{
    public interface IEmotivConnector
    {
        event EventHandler<string> HeadsetConnected;
        event EventHandler<bool> HeadsetDisconnected;
        bool IsConnected { get;   }
        string CortexToken { get;  }
        string HeadsetId { get; }
        Task<bool> ConnectAsync(string wantedHeadsetId);
        void Disconnect();
    }
}
