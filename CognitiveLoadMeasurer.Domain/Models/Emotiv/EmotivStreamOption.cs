namespace CognitiveLoadMeasurer.Domain.Models.Emotiv
{
    public class EmotivStreamOption
    {
        public string Name { get; set; }         
        public string Key { get; set; }          // Stream key for SDK (e.g., "pow", "mot")
        public bool IsSelected { get; set; }     
        public EmotivStreamType StreamType { get; set; } 

    }

}
