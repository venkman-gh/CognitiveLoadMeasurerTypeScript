using System.Text.Json;
using System.Text.Json.Serialization;
using Tobii.Research;

namespace CognitiveLoadMeasurer.UseCases.EyeTrackerAccess.Converters
{
    public class PupilDataConverter : JsonConverter<PupilData>
    {
        public override PupilData Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType != JsonTokenType.StartObject)
            {
                throw new JsonException("Expected StartObject token.");
            }

            float pupilDiameter = float.NaN;
            Validity validity = Validity.Invalid;

            while (reader.Read())
            {
                if (reader.TokenType == JsonTokenType.EndObject)
                {
                    return new PupilData(pupilDiameter, validity);
                }

                if (reader.TokenType == JsonTokenType.PropertyName)
                {
                    string propertyName = reader.GetString();
                    reader.Read(); // move to the value

                    if (propertyName == "PupilDiameter")
                    {
                        if (reader.TokenType == JsonTokenType.String && reader.GetString() == "NaN")
                        {
                            pupilDiameter = float.NaN;
                        }
                        else if (reader.TokenType == JsonTokenType.Number)
                        {
                            pupilDiameter = (float)reader.GetDouble();
                        }
                        else
                        {
                            throw new JsonException("Unexpected token type for PupilDiameter.");
                        }
                    }
                    else if (propertyName == "Validity")
                    {
                        if (reader.TokenType == JsonTokenType.Number)
                        {
                            int intValue = reader.GetInt32();
                            validity = intValue switch
                            {
                                0 => Validity.Invalid,
                                1 => Validity.Valid,
                                _ => throw new JsonException($"Unexpected validity value: {intValue}")
                            };
                        }
                        else
                        {
                            throw new JsonException("Unexpected token type for Validity.");
                        }
                    }
                }
            }

            throw new JsonException("Malformed JSON for PupilData.");
        }


        public override void Write(Utf8JsonWriter writer, PupilData value, JsonSerializerOptions options)
            {
                writer.WriteStartObject();
                writer.WritePropertyName("PupilDiameter");
                writer.WriteNumberValue(value.PupilDiameter); // Automatically handled as float
                writer.WritePropertyName("Validity");
                writer.WriteNumberValue(value.Validity == Validity.Valid ? 1 : 0); // Serialize enum as integer
                writer.WriteEndObject();
            }
        }
    }
