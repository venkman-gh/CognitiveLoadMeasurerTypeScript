using System.Text.Json;
using System.Text.Json.Serialization;
using Tobii.Research;

namespace CognitiveLoadMeasurer.UseCases.EyeTrackerAccess.Converters
{
    public class Point3DConverter : JsonConverter<Point3D>
    {
        public override Point3D Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType != JsonTokenType.StartObject)
            {
                throw new JsonException("Expected StartObject token.");
            }

            float x = float.NaN;
            float y = float.NaN;
            float z = float.NaN;

            while (reader.Read())
            {
                if (reader.TokenType == JsonTokenType.EndObject)
                {
                    return new Point3D(x, y, z);
                }

                if (reader.TokenType == JsonTokenType.PropertyName)
                {
                    string propertyName = reader.GetString();
                    reader.Read(); // Move to the value token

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
                    else if (propertyName == "Z")
                    {
                        if (reader.TokenType == JsonTokenType.String && reader.GetString() == "NaN")
                        {
                            z = float.NaN;
                        }
                        else if (reader.TokenType == JsonTokenType.Number)
                        {
                            z = (float)reader.GetDouble();
                        }
                        else
                        {
                            throw new JsonException("Unexpected token type for Z.");
                        }
                    }
                }
            }

            throw new JsonException("Malformed JSON for Point3D.");
        }

        public override void Write(Utf8JsonWriter writer, Point3D value, JsonSerializerOptions options)
        {
            writer.WriteStartObject();
            writer.WritePropertyName("X");
            writer.WriteNumberValue(value.X);
            writer.WritePropertyName("Y");
            writer.WriteNumberValue(value.Y);
            writer.WritePropertyName("Z");
            writer.WriteNumberValue(value.Z);
            writer.WriteEndObject();
        }
    }
}
