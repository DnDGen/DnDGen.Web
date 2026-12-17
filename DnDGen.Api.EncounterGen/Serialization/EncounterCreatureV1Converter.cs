using DnDGen.EncounterGen.Models;
using Newtonsoft.Json;

namespace DnDGen.Api.EncounterGen.Serialization
{
    /// <summary>
    /// Writes an EncounterCreature in the v1 response shape, from before EncounterGen 7.0.0 folded Creature into EncounterCreature:
    /// <c>{ "creature": { "name", "description" }, "quantity", "challengeRating" }</c>.
    /// EncounterGen 7 has no subcreatures, so <c>creature.subCreature</c> is never written, as v1 already left it out when it was null.
    /// </summary>
    public class EncounterCreatureV1Converter : JsonConverter<EncounterCreature>
    {
        public override bool CanRead => false;

        public override void WriteJson(JsonWriter writer, EncounterCreature? value, JsonSerializer serializer)
        {
            if (value == null)
            {
                writer.WriteNull();
                return;
            }

            writer.WriteStartObject();

            writer.WritePropertyName("creature");
            writer.WriteStartObject();
            writer.WritePropertyName("name");
            writer.WriteValue(value.Name);
            writer.WritePropertyName("description");
            writer.WriteValue(value.Description);
            writer.WriteEndObject();

            writer.WritePropertyName("quantity");
            writer.WriteValue(value.Quantity);
            writer.WritePropertyName("challengeRating");
            writer.WriteValue(value.ChallengeRating);

            writer.WriteEndObject();
        }

        public override EncounterCreature ReadJson(JsonReader reader, Type objectType, EncounterCreature? existingValue, bool hasExistingValue, JsonSerializer serializer)
        {
            throw new NotSupportedException("The v1 encounter creature shape is only written");
        }
    }
}
