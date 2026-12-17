using DnDGen.EncounterGen.Generators;
using DnDGen.EncounterGen.Models;

namespace DnDGen.Api.Web.Models
{
    public class EncounterViewModel
    {
        public IEnumerable<string> Environments { get; set; }
        public IEnumerable<string> TimesOfDay { get; set; }
        public IEnumerable<string> Temperatures { get; set; }
        public IEnumerable<string> CreatureTypes { get; set; }
        public EncounterSpecifications Defaults { get; set; }

        public EncounterViewModel()
        {
            Environments =
            [
                EnvironmentConstants.Aquatic,
                EnvironmentConstants.Civilized,
                EnvironmentConstants.Desert,
                EnvironmentConstants.Forest,
                EnvironmentConstants.Hills,
                EnvironmentConstants.Marsh,
                EnvironmentConstants.Mountain,
                EnvironmentConstants.Plains,
                EnvironmentConstants.Underground,
            ];

            Temperatures =
            [
                EnvironmentConstants.Temperatures.Cold,
                EnvironmentConstants.Temperatures.Temperate,
                EnvironmentConstants.Temperatures.Warm,
            ];

            TimesOfDay =
            [
                EnvironmentConstants.TimesOfDay.Day,
                EnvironmentConstants.TimesOfDay.Night,
            ];

            CreatureTypes =
            [
                EncounterCreatureConstants.Types.Aberration,
                EncounterCreatureConstants.Types.Animal,
                EncounterCreatureConstants.Types.Construct,
                EncounterCreatureConstants.Types.Dragon,
                EncounterCreatureConstants.Types.Elemental,
                EncounterCreatureConstants.Types.Fey,
                EncounterCreatureConstants.Types.Giant,
                EncounterCreatureConstants.Types.Humanoid,
                EncounterCreatureConstants.Types.MagicalBeast,
                EncounterCreatureConstants.Types.MonstrousHumanoid,
                EncounterCreatureConstants.Types.Ooze,
                EncounterCreatureConstants.Types.Outsider,
                EncounterCreatureConstants.Types.Plant,
                EncounterCreatureConstants.Types.Undead,
                EncounterCreatureConstants.Types.Vermin,
            ];

            Defaults = new EncounterSpecifications
            {
                Temperature = EnvironmentConstants.Temperatures.Temperate,
                Environment = EnvironmentConstants.Plains,
                TimeOfDay = EnvironmentConstants.TimesOfDay.Day,
                Level = 1
            };
        }
    }
}