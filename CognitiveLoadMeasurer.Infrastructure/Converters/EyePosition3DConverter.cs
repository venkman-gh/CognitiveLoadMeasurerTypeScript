using System.Text.Json;
using System.Text.Json.Serialization;
using UXI.GazeToolkit;

namespace CognitiveLoadMeasurer.Infrastructure.Converters
{
    public class EyePosition3DConverter : JsonConverter<Point3>
    {
        public override Point3 Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType != JsonTokenType.StartObject)
            {
                throw new JsonException("Expected StartObject token.");
            }

            double x = double.NaN;
            double y = double.NaN;
            double z = double.NaN;

            while (reader.Read())
            {
                if (reader.TokenType == JsonTokenType.EndObject)
                {
                    return new Point3(x, y, z);
                }

                if (reader.TokenType == JsonTokenType.PropertyName)
                {
                    string propertyName = reader.GetString();
                    reader.Read();

                    if (propertyName == "X")
                    {
                        x = reader.TokenType == JsonTokenType.String && reader.GetString() == "NaN"
                            ? double.NaN
                            : reader.GetDouble();
                    }
                    else if (propertyName == "Y")
                    {
                        y = reader.TokenType == JsonTokenType.String && reader.GetString() == "NaN"
                            ? double.NaN
                            : reader.GetDouble();
                    }
                    else if (propertyName == "Z")
                    {
                        z = reader.TokenType == JsonTokenType.String && reader.GetString() == "NaN"
                            ? double.NaN
                            : reader.GetDouble();
                    }
                }
            }

            throw new JsonException("Malformed JSON for Point3.");
        }

        public override void Write(Utf8JsonWriter writer, Point3 value, JsonSerializerOptions options)
        {
            writer.WriteStartObject();
            writer.WritePropertyName("X");
            writer.WriteNumberValue(double.IsNaN(value.X) ? double.NaN : value.X);
            writer.WritePropertyName("Y");
            writer.WriteNumberValue(double.IsNaN(value.Y) ? double.NaN : value.Y);
            writer.WritePropertyName("Z");
            writer.WriteNumberValue(double.IsNaN(value.Z) ? double.NaN : value.Z);
            writer.WriteEndObject();
        }
    }
}
