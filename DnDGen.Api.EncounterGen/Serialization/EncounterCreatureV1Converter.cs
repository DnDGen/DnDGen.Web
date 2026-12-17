using DnDGen.EncounterGen.Models;
using Newtonsoft.Json;
using System.Diagnostics.CodeAnalysis;

namespace DnDGen.Api.EncounterGen.Serialization
{
    public class EncounterCreatureV1Converter : JsonConverter<EncounterCreature>
    {
        public override void WriteJson(JsonWriter writer, EncounterCreature? value, JsonSerializer serializer)
        {
            writer.WriteStartObject();

            writer.WritePropertyName("creature");
            writer.WriteStartObject();
            writer.WritePropertyName("name");
            writer.WriteValue(value!.Name);
            writer.WritePropertyName("description");
            writer.WriteValue(value.Description);
            writer.WriteEndObject();

            writer.WritePropertyName("quantity");
            writer.WriteValue(value.Quantity);
            writer.WritePropertyName("challengeRating");
            writer.WriteValue(value.ChallengeRating);

            writer.WriteEndObject();
        }

        [ExcludeFromCodeCoverage(Justification = "The APIs only write responses, and never read them")]
        public override EncounterCreature ReadJson(JsonReader reader, Type objectType, EncounterCreature? existingValue, bool hasExistingValue, JsonSerializer serializer)
        {
            throw new NotSupportedException("The v1 encounter creature shape is only written");
        }
    }
}
