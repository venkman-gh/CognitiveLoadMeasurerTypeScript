namespace CognitiveLoadMeasurer.Domain.Models.Emotiv
{
    public class EmotivStreamData
    {
        public string StreamName { get; set; }
        public DateTime Timestamp { get; set; }
        public IList<object> Values { get; set; }
    }


}
