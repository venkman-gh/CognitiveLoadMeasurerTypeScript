using System.Text.Json;
using System.Text.Json.Serialization;
using Tobii.Research;

namespace CognitiveLoadMeasurer.UseCases.EyeTrackerAccess.Converters
{
    public class NormalizedPoint2DConverter : JsonConverter<NormalizedPoint2D>
    {
        public override NormalizedPoint2D Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType != JsonTokenType.StartObject)
            {
                throw new JsonException("Expected StartObject token.");
            }

            float x = float.NaN;
            float y = float.NaN;

            while (reader.Read())
            {
                if (reader.TokenType == JsonTokenType.EndObject)
                {
                    return new NormalizedPoint2D(x, y);
                }

                if (reader.TokenType == JsonTokenType.PropertyName)
                {
                    string propertyName = reader.GetString();
                    reader.Read(); // move to the value

                    if (propertyName == "X")
                    {
                        if (reader.TokenType == JsonTokenType.String && reader.GetString() == "NaN")
                        {
                            x = float.NaN;
                        }
                        else if (reader.TokenType == JsonTokenType.Number)
                        {
                            x = (float)reader.GetDouble();
                        }
                        else
                        {
                            throw new JsonException("Unexpected token type for X.");
                        }
                    }
                    else if (propertyName == "Y")
                    {
                        if (reader.TokenType == JsonTokenType.String && reader.GetString() == "NaN")
                        {
                            y = float.NaN;
                        }
                        else if (reader.TokenType == JsonTokenType.Number)
                        {
                            y = (float)reader.GetDouble();
                        }
                        else
                        {
                            throw new JsonException("Unexpected token type for Y.");
                        }
                    }
                }
            }

            throw new JsonException("Malformed JSON for NormalizedPoint2D.");
        }


        public override void Write(Utf8JsonWriter writer, NormalizedPoint2D value, JsonSerializerOptions options)
        {
            writer.WriteStartObject();
            writer.WritePropertyName("X");
            writer.WriteNumberValue(float.IsNaN(value.X) ? double.NaN : value.X);
            writer.WritePropertyName("Y");
            writer.WriteNumberValue(float.IsNaN(value.Y) ? double.NaN : value.Y);
            writer.WriteEndObject();
        }
    }
}
