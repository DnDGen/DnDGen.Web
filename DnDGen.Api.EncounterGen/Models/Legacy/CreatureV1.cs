namespace DnDGen.Api.EncounterGen.Models.Legacy
{
    public class CreatureV1
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public CreatureV1? SubCreature { get; set; }
    }
}
