using DnDGen.Api.EncounterGen.Models.Legacy;
using DnDGen.Api.EncounterGen.Dependencies;
using DnDGen.Api.EncounterGen.Functions;
using DnDGen.Api.Tests.Unit.Helpers;
using DnDGen.CharacterGen.Abilities;
using DnDGen.CharacterGen.Characters;
using DnDGen.CharacterGen.Skills;
using DnDGen.EncounterGen.Generators;
using DnDGen.EncounterGen.Models;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;
using Moq;
using System.Collections.Specialized;
using System.Net;

namespace DnDGen.Api.EncounterGen.Tests.Unit.Functions
{
    internal class GenerateFunctionTests
    {
        private GenerateFunction _function;
        private Mock<IEncounterValidator> mockEncounterValidator;
        private Mock<IEncounterGenerator> mockEncounterGenerator;
        private Mock<ILogger<GenerateFunction>> mockLogger;
        private RequestHelper requestHelper;

        [SetUp]
        public void Setup()
        {
            mockEncounterValidator = new Mock<IEncounterValidator>();
            mockEncounterGenerator = new Mock<IEncounterGenerator>();
            mockLogger = new Mock<ILogger<GenerateFunction>>();

            var mockLoggerFactory = new Mock<ILoggerFactory>();
            mockLogger.Setup(l => l.Log(
                It.IsAny<LogLevel>(),
                It.IsAny<EventId>(),
                It.IsAny<It.IsAnyType>(),
                It.IsAny<Exception?>(),
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()));

            mockLoggerFactory.Setup(f => f.CreateLogger("DnDGen.Api.EncounterGen.Functions.GenerateFunction")).Returns(mockLogger.Object);

            var mockDependencyFactory = new Mock<IDependencyFactory>();
            mockDependencyFactory.Setup(f => f.Get<IEncounterValidator>()).Returns(mockEncounterValidator.Object);
            mockDependencyFactory.Setup(f => f.Get<IEncounterGenerator>()).Returns(mockEncounterGenerator.Object);

            _function = new GenerateFunction(mockLoggerFactory.Object, mockDependencyFactory.Object);
            requestHelper = new RequestHelper();
        }

        [Test]
        public async Task RunV1_ValidSpecifications_ReturnsEncounter()
        {
            mockEncounterValidator
                .Setup(v => v.ValidEncounterExists(It.Is<EncounterSpecifications>(s =>
                    s.Summary == "Level 1 Temperate Plains Day")))
                .Returns(true);

            var expectedEncounter = new Encounter { Description = "My encounter description" };
            mockEncounterGenerator
                .Setup(v => v.Generate(It.Is<EncounterSpecifications>(s =>
                    s.Summary == "Level 1 Temperate Plains Day")))
                .Returns(expectedEncounter);

            var request = requestHelper.BuildRequest();

            var response = await _function.RunV1(request, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var encounter = StreamHelper.Read<EncounterV1>(response.Body);
            Assert.That(encounter.Description, Is.EqualTo(expectedEncounter.Description));
        }

        [Test]
        public async Task RunV1_EncounterWithCreatures_ReturnsCreaturesInTheV1Shape()
        {
            mockEncounterValidator
                .Setup(v => v.ValidEncounterExists(It.Is<EncounterSpecifications>(s =>
                    s.Summary == "Level 1 Temperate Plains Day")))
                .Returns(true);

            var expectedEncounter = new Encounter
            {
                Creatures = [new EncounterCreature { Name = "Goblin", Description = "Chieftain", Quantity = 4, ChallengeRating = ChallengeRatingConstants.OneThird }]
            };
            mockEncounterGenerator
                .Setup(v => v.Generate(It.Is<EncounterSpecifications>(s =>
                    s.Summary == "Level 1 Temperate Plains Day")))
                .Returns(expectedEncounter);

            var request = requestHelper.BuildRequest();

            var response = await _function.RunV1(request, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));

            var encounter = StreamHelper.Read<EncounterV1>(response.Body);
            var creature = encounter.Creatures.Single();
            Assert.That(creature.Creature.Name, Is.EqualTo("Goblin"));
            Assert.That(creature.Creature.Description, Is.EqualTo("Chieftain"));
            Assert.That(creature.Quantity, Is.EqualTo(4));
            Assert.That(creature.ChallengeRating, Is.EqualTo(ChallengeRatingConstants.OneThird));
        }

        [Test]
        public async Task RunV1_NoValidEncounter_ReturnsBadRequest()
        {
            mockEncounterValidator
                .Setup(v => v.ValidEncounterExists(It.Is<EncounterSpecifications>(s =>
                    s.Summary == "Level 1 Temperate Plains Day")))
                .Returns(false);

            var request = requestHelper.BuildRequest();

            var response = await _function.RunV1(request, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
            Assert.That(response.Body, Is.Not.Null);

            var responseBody = StreamHelper.Read(response.Body);
            Assert.That(responseBody, Is.Empty);
        }

        [Test]
        public async Task RunV1_AllowAquatic_ReturnsEncounter()
        {
            var query = new NameValueCollection
            {
                { "allowAquatic", bool.TrueString }
            };
            mockEncounterValidator
                .Setup(v => v.ValidEncounterExists(It.Is<EncounterSpecifications>(s =>
                    s.Summary == "Level 1 Temperate Plains Day, allowing aquatic")))
                .Returns(true);

            var expectedEncounter = new Encounter { Description = "My encounter description" };
            mockEncounterGenerator
                .Setup(v => v.Generate(It.Is<EncounterSpecifications>(s =>
                    s.Summary == "Level 1 Temperate Plains Day, allowing aquatic")))
                .Returns(expectedEncounter);

            var request = requestHelper.BuildRequest(query);

            var response = await _function.RunV1(request, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var encounter = StreamHelper.Read<EncounterV1>(response.Body);
            Assert.That(encounter.Description, Is.EqualTo(expectedEncounter.Description));
        }

        [Test]
        public async Task RunV1_AllowAquaticWithNoValidEncounter_ReturnsBadRequest()
        {
            var query = new NameValueCollection
            {
                { "allowAquatic", bool.TrueString }
            };
            mockEncounterValidator
                .Setup(v => v.ValidEncounterExists(It.Is<EncounterSpecifications>(s =>
                    s.Summary == "Level 1 Temperate Plains Day, allowing aquatic")))
                .Returns(false);

            var request = requestHelper.BuildRequest(query);

            var response = await _function.RunV1(request, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
            Assert.That(response.Body, Is.Not.Null);

            var responseBody = StreamHelper.Read(response.Body);
            Assert.That(responseBody, Is.Empty);
        }

        [Test]
        public async Task RunV1_AllowUnderground_ReturnsEncounter()
        {
            var query = new NameValueCollection
            {
                { "allowUnderground", bool.TrueString }
            };
            mockEncounterValidator
                .Setup(v => v.ValidEncounterExists(It.Is<EncounterSpecifications>(s =>
                    s.Summary == "Level 1 Temperate Plains Day, allowing underground")))
                .Returns(true);

            var expectedEncounter = new Encounter { Description = "My encounter description" };
            mockEncounterGenerator
                .Setup(v => v.Generate(It.Is<EncounterSpecifications>(s =>
                    s.Summary == "Level 1 Temperate Plains Day, allowing underground")))
                .Returns(expectedEncounter);

            var request = requestHelper.BuildRequest(query);

            var response = await _function.RunV1(request, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var encounter = StreamHelper.Read<EncounterV1>(response.Body);
            Assert.That(encounter.Description, Is.EqualTo(expectedEncounter.Description));
        }

        [Test]
        public async Task RunV1_AllowUndergroundWithNoValidEncounter_ReturnsBadRequest()
        {
            var query = new NameValueCollection
            {
                { "allowUnderground", bool.TrueString }
            };
            mockEncounterValidator
                .Setup(v => v.ValidEncounterExists(It.Is<EncounterSpecifications>(s =>
                    s.Summary == "Level 1 Temperate Plains Day, allowing underground")))
                .Returns(false);

            var request = requestHelper.BuildRequest(query);

            var response = await _function.RunV1(request, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
            Assert.That(response.Body, Is.Not.Null);

            var responseBody = StreamHelper.Read(response.Body);
            Assert.That(responseBody, Is.Empty);
        }

        [Test]
        public async Task RunV1_CreatureTypeFilter_ReturnsEncounter()
        {
            var query = new NameValueCollection
            {
                { "creatureTypeFilters", EncounterCreatureConstants.Types.Humanoid }
            };
            mockEncounterValidator
                .Setup(v => v.ValidEncounterExists(It.Is<EncounterSpecifications>(s =>
                    s.Summary == "Level 1 Temperate Plains Day, allowing [Humanoid]")))
                .Returns(true);

            var expectedEncounter = new Encounter { Description = "My encounter description" };
            mockEncounterGenerator
                .Setup(v => v.Generate(It.Is<EncounterSpecifications>(s =>
                    s.Summary == "Level 1 Temperate Plains Day, allowing [Humanoid]")))
                .Returns(expectedEncounter);

            var request = requestHelper.BuildRequest(query);

            var response = await _function.RunV1(request, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var encounter = StreamHelper.Read<EncounterV1>(response.Body);
            Assert.That(encounter.Description, Is.EqualTo(expectedEncounter.Description));
        }

        [Test]
        public async Task RunV1_CreatureTypeFilterWithNoValidEncounter_ReturnsBadRequest()
        {
            var query = new NameValueCollection
            {
                { "creatureTypeFilters", EncounterCreatureConstants.Types.Humanoid }
            };
            mockEncounterValidator
                .Setup(v => v.ValidEncounterExists(It.Is<EncounterSpecifications>(s =>
                    s.Summary == "Level 1 Temperate Plains Day, allowing [Humanoid]")))
                .Returns(false);

            var request = requestHelper.BuildRequest(query);

            var response = await _function.RunV1(request, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
            Assert.That(response.Body, Is.Not.Null);

            var responseBody = StreamHelper.Read(response.Body);
            Assert.That(responseBody, Is.Empty);
        }

        [Test]
        public async Task RunV1_MultipleCreatureTypeFilters_ReturnsEncounter()
        {
            var query = new NameValueCollection
            {
                { "creatureTypeFilters", EncounterCreatureConstants.Types.Humanoid },
                { "creatureTypeFilters", EncounterCreatureConstants.Types.Animal },
            };
            mockEncounterValidator
                .Setup(v => v.ValidEncounterExists(It.Is<EncounterSpecifications>(s =>
                    s.Summary == "Level 1 Temperate Plains Day, allowing [Animal, Humanoid]")))
                .Returns(true);

            var expectedEncounter = new Encounter { Description = "My encounter description" };
            mockEncounterGenerator
                .Setup(v => v.Generate(It.Is<EncounterSpecifications>(s =>
                    s.Summary == "Level 1 Temperate Plains Day, allowing [Animal, Humanoid]")))
                .Returns(expectedEncounter);

            var request = requestHelper.BuildRequest(query);

            var response = await _function.RunV1(request, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var encounter = StreamHelper.Read<EncounterV1>(response.Body);
            Assert.That(encounter.Description, Is.EqualTo(expectedEncounter.Description));
        }

        [Test]
        public async Task RunV1_MultipleCreatureTypeFiltersWithNoValidEncounter_ReturnsBadRequest()
        {
            var query = new NameValueCollection
            {
                { "creatureTypeFilters", EncounterCreatureConstants.Types.Humanoid },
                { "creatureTypeFilters", EncounterCreatureConstants.Types.Animal },
            };
            mockEncounterValidator
                .Setup(v => v.ValidEncounterExists(It.Is<EncounterSpecifications>(s =>
                    s.Summary == "Level 1 Temperate Plains Day, allowing [Animal, Humanoid]")))
                .Returns(false);

            var request = requestHelper.BuildRequest(query);

            var response = await _function.RunV1(request, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
            Assert.That(response.Body, Is.Not.Null);

            var responseBody = StreamHelper.Read(response.Body);
            Assert.That(responseBody, Is.Empty);
        }

        [Test]
        public async Task RunV1_AllParameters_ReturnsEncounter()
        {
            var query = new NameValueCollection
            {
                { "allowAquatic", bool.TrueString },
                { "allowUnderground", bool.TrueString },
                { "creatureTypeFilters", EncounterCreatureConstants.Types.Humanoid },
                { "creatureTypeFilters", EncounterCreatureConstants.Types.Animal },
            };
            mockEncounterValidator
                .Setup(v => v.ValidEncounterExists(It.Is<EncounterSpecifications>(s =>
                    s.Summary == "Level 1 Temperate Plains Day, allowing aquatic, allowing underground, allowing [Animal, Humanoid]")))
                .Returns(true);

            var expectedEncounter = new Encounter { Description = "My encounter description" };
            mockEncounterGenerator
                .Setup(v => v.Generate(It.Is<EncounterSpecifications>(s =>
                    s.Summary == "Level 1 Temperate Plains Day, allowing aquatic, allowing underground, allowing [Animal, Humanoid]")))
                .Returns(expectedEncounter);

            var request = requestHelper.BuildRequest(query);

            var response = await _function.RunV1(request, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var encounter = StreamHelper.Read<EncounterV1>(response.Body);
            Assert.That(encounter.Description, Is.EqualTo(expectedEncounter.Description));
        }

        [Test]
        public async Task RunV1_AllParametersWithNoValidEncounter_ReturnsBadRequest()
        {
            var query = new NameValueCollection
            {
                { "allowAquatic", bool.TrueString },
                { "allowUnderground", bool.TrueString },
                { "creatureTypeFilters", EncounterCreatureConstants.Types.Humanoid },
                { "creatureTypeFilters", EncounterCreatureConstants.Types.Animal },
            };
            mockEncounterValidator
                .Setup(v => v.ValidEncounterExists(It.Is<EncounterSpecifications>(s =>
                    s.Summary == "Level 1 Temperate Plains Day, allowing aquatic, allowing underground, allowing [Animal, Humanoid]")))
                .Returns(false);

            var request = requestHelper.BuildRequest(query);

            var response = await _function.RunV1(request, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
            Assert.That(response.Body, Is.Not.Null);

            var responseBody = StreamHelper.Read(response.Body);
            Assert.That(responseBody, Is.Empty);
        }

        [Test]
        public async Task RunV1_InvalidTemperature_ReturnsBadRequest()
        {
            var request = requestHelper.BuildRequest();

            var response = await _function.RunV1(request, "invalid", EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
            Assert.That(response.Body, Is.Not.Null);

            var responseBody = StreamHelper.Read(response.Body);
            Assert.That(responseBody, Is.Empty);
        }

        [Test]
        public async Task RunV1_InvalidEnvironment_ReturnsBadRequest()
        {
            var request = requestHelper.BuildRequest();

            var response = await _function.RunV1(request, EnvironmentConstants.Temperatures.Temperate, "invalid", EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
            Assert.That(response.Body, Is.Not.Null);

            var responseBody = StreamHelper.Read(response.Body);
            Assert.That(responseBody, Is.Empty);
        }

        [Test]
        public async Task RunV1_InvalidTimeOfDay_ReturnsBadRequest()
        {
            var request = requestHelper.BuildRequest();

            var response = await _function.RunV1(request, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, "invalid", 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
            Assert.That(response.Body, Is.Not.Null);

            var responseBody = StreamHelper.Read(response.Body);
            Assert.That(responseBody, Is.Empty);
        }

        [TestCase(EncounterSpecifications.MinimumLevel - 1)]
        [TestCase(EncounterSpecifications.MaximumLevel + 1)]
        public async Task RunV1_InvalidLevel_ReturnsBadRequest(int badLevel)
        {
            var request = requestHelper.BuildRequest();

            var response = await _function.RunV1(request, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, badLevel);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
            Assert.That(response.Body, Is.Not.Null);

            var responseBody = StreamHelper.Read(response.Body);
            Assert.That(responseBody, Is.Empty);
        }

        [Test]
        public async Task RunV1_EncounterWithCharacters_SortsCharacterSkills()
        {
            mockEncounterValidator
                .Setup(v => v.ValidEncounterExists(It.Is<EncounterSpecifications>(s =>
                    s.Summary == "Level 1 Temperate Plains Day")))
                .Returns(true);

            var character = new Character();
            var otherCharacter = new Character();

            character.Skills =
            [
                new Skill("zzzz", new Ability(string.Empty), 123456) { Ranks = 42 },
                new Skill("aaaa", new Ability(string.Empty), 123456, "ccccc") { Ranks = 600 },
                new Skill("aaaa", new Ability(string.Empty), 123456, "bbbbb") { Ranks = 1234 },
                new Skill("kkkk", new Ability(string.Empty), 123456) { Ranks = 1337 },
            ];

            otherCharacter.Skills =
            [
                new Skill("zzzz", new Ability(string.Empty), 123456) { Ranks = 2345 },
                new Skill("aaaa", new Ability(string.Empty), 123456, "ccccc") { Ranks = 3456 },
                new Skill("aaaa", new Ability(string.Empty), 123456, "bbbbb") { Ranks = 4567 },
                new Skill("kkkk", new Ability(string.Empty), 123456) { Ranks = 5678 },
            ];

            var expectedEncounter = new Encounter
            {
                Description = "My encounter description",
                Characters = [character, otherCharacter]
            };
            mockEncounterGenerator
                .Setup(v => v.Generate(It.Is<EncounterSpecifications>(s =>
                    s.Summary == "Level 1 Temperate Plains Day")))
                .Returns(expectedEncounter);

            var request = requestHelper.BuildRequest();

            var response = await _function.RunV1(request, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var encounter = StreamHelper.Read<EncounterV1>(response.Body);
            Assert.That(encounter.Description, Is.EqualTo(expectedEncounter.Description));

            foreach (var encounterCharacter in encounter.Characters)
            {
                Assert.That(encounterCharacter.Skills, Is.Ordered.By("Name").Then.By("Focus"));
            }

            Assert.That(encounter.Characters.Count(), Is.EqualTo(2));
        }

        [Test]
        public async Task BUG_RunV1_CharacterWithWeapon_ReturnsWeaponDamageSummary()
        {
            mockEncounterValidator
                .Setup(v => v.ValidEncounterExists(It.Is<EncounterSpecifications>(s =>
                    s.Summary == "Level 1 Temperate Plains Day")))
                .Returns(true);

            var expectedEncounter = new Encounter
            {
                Description = "My encounter description",
                Characters =
                [
                    new()
                    {
                        Equipment = new()
                        {
                            PrimaryHand = new()
                            {
                                Name = "Sword",
                                Quantity = 1,
                                Damages = [new() { Roll = "92d66", Type = "psychic" }],
                            }
                        }
                    }
                ]
            };
            mockEncounterGenerator
                .Setup(v => v.Generate(It.Is<EncounterSpecifications>(s =>
                    s.Summary == "Level 1 Temperate Plains Day")))
                .Returns(expectedEncounter);

            var request = requestHelper.BuildRequest();

            var response = await _function.RunV1(request, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());
            using (Assert.EnterMultipleScope())
            {
                Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
                Assert.That(response.Body, Is.Not.Null);
            }

            var encounter = StreamHelper.Read<EncounterV1>(response.Body);
            using (Assert.EnterMultipleScope())
            {
                Assert.That(encounter.Description, Is.EqualTo(expectedEncounter.Description));
                Assert.That(encounter.Characters.Count(), Is.EqualTo(1));
                Assert.That(encounter.Characters.Single().Equipment.PrimaryHand, Is.Not.Null);
                Assert.That(encounter.Characters.Single().Equipment.PrimaryHand.DamageSummary, Is.Not.Empty);
            }
        }

        [Test]
        public async Task RunV2_ValidSpecifications_ReturnsEncounter()
        {
            mockEncounterValidator
                .Setup(v => v.ValidEncounterExists(It.Is<EncounterSpecifications>(s =>
                    s.Summary == "Level 1 Temperate Plains Day")))
                .Returns(true);

            var expectedEncounter = new Encounter { Description = "My encounter description" };
            mockEncounterGenerator
                .Setup(v => v.Generate(It.Is<EncounterSpecifications>(s =>
                    s.Summary == "Level 1 Temperate Plains Day")))
                .Returns(expectedEncounter);

            var request = requestHelper.BuildRequest();

            var response = await _function.RunV2(request, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var encounter = StreamHelper.Read<Encounter>(response.Body);
            Assert.That(encounter.Description, Is.EqualTo(expectedEncounter.Description));
        }

        [Test]
        public async Task RunV2_EncounterWithCreatures_ReturnsCreaturesInTheV2Shape()
        {
            mockEncounterValidator
                .Setup(v => v.ValidEncounterExists(It.Is<EncounterSpecifications>(s =>
                    s.Summary == "Level 1 Temperate Plains Day")))
                .Returns(true);

            var expectedEncounter = new Encounter
            {
                Creatures = [new EncounterCreature { Name = "Goblin", Description = "Chieftain", Quantity = 4, ChallengeRating = ChallengeRatingConstants.OneThird }]
            };
            mockEncounterGenerator
                .Setup(v => v.Generate(It.Is<EncounterSpecifications>(s =>
                    s.Summary == "Level 1 Temperate Plains Day")))
                .Returns(expectedEncounter);

            var request = requestHelper.BuildRequest();

            var response = await _function.RunV2(request, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));

            var encounter = StreamHelper.Read<Encounter>(response.Body);
            var creature = encounter.Creatures.Single();
            Assert.That(creature.Name, Is.EqualTo("Goblin"));
            Assert.That(creature.Description, Is.EqualTo("Chieftain"));
            Assert.That(creature.Quantity, Is.EqualTo(4));
            Assert.That(creature.ChallengeRating, Is.EqualTo(ChallengeRatingConstants.OneThird));
        }

        [Test]
        public async Task RunV2_NoValidEncounter_ReturnsBadRequest()
        {
            mockEncounterValidator
                .Setup(v => v.ValidEncounterExists(It.Is<EncounterSpecifications>(s =>
                    s.Summary == "Level 1 Temperate Plains Day")))
                .Returns(false);

            var request = requestHelper.BuildRequest();

            var response = await _function.RunV2(request, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
            Assert.That(response.Body, Is.Not.Null);

            var responseBody = StreamHelper.Read(response.Body);
            Assert.That(responseBody, Is.Empty);
        }

        [Test]
        public async Task RunV2_AllowAquatic_ReturnsEncounter()
        {
            var query = new NameValueCollection
            {
                { "allowAquatic", bool.TrueString }
            };
            mockEncounterValidator
                .Setup(v => v.ValidEncounterExists(It.Is<EncounterSpecifications>(s =>
                    s.Summary == "Level 1 Temperate Plains Day, allowing aquatic")))
                .Returns(true);

            var expectedEncounter = new Encounter { Description = "My encounter description" };
            mockEncounterGenerator
                .Setup(v => v.Generate(It.Is<EncounterSpecifications>(s =>
                    s.Summary == "Level 1 Temperate Plains Day, allowing aquatic")))
                .Returns(expectedEncounter);

            var request = requestHelper.BuildRequest(query);

            var response = await _function.RunV2(request, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var encounter = StreamHelper.Read<Encounter>(response.Body);
            Assert.That(encounter.Description, Is.EqualTo(expectedEncounter.Description));
        }

        [Test]
        public async Task RunV2_AllowAquaticWithNoValidEncounter_ReturnsBadRequest()
        {
            var query = new NameValueCollection
            {
                { "allowAquatic", bool.TrueString }
            };
            mockEncounterValidator
                .Setup(v => v.ValidEncounterExists(It.Is<EncounterSpecifications>(s =>
                    s.Summary == "Level 1 Temperate Plains Day, allowing aquatic")))
                .Returns(false);

            var request = requestHelper.BuildRequest(query);

            var response = await _function.RunV2(request, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
            Assert.That(response.Body, Is.Not.Null);

            var responseBody = StreamHelper.Read(response.Body);
            Assert.That(responseBody, Is.Empty);
        }

        [Test]
        public async Task RunV2_AllowUnderground_ReturnsEncounter()
        {
            var query = new NameValueCollection
            {
                { "allowUnderground", bool.TrueString }
            };
            mockEncounterValidator
                .Setup(v => v.ValidEncounterExists(It.Is<EncounterSpecifications>(s =>
                    s.Summary == "Level 1 Temperate Plains Day, allowing underground")))
                .Returns(true);

            var expectedEncounter = new Encounter { Description = "My encounter description" };
            mockEncounterGenerator
                .Setup(v => v.Generate(It.Is<EncounterSpecifications>(s =>
                    s.Summary == "Level 1 Temperate Plains Day, allowing underground")))
                .Returns(expectedEncounter);

            var request = requestHelper.BuildRequest(query);

            var response = await _function.RunV2(request, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var encounter = StreamHelper.Read<Encounter>(response.Body);
            Assert.That(encounter.Description, Is.EqualTo(expectedEncounter.Description));
        }

        [Test]
        public async Task RunV2_AllowUndergroundWithNoValidEncounter_ReturnsBadRequest()
        {
            var query = new NameValueCollection
            {
                { "allowUnderground", bool.TrueString }
            };
            mockEncounterValidator
                .Setup(v => v.ValidEncounterExists(It.Is<EncounterSpecifications>(s =>
                    s.Summary == "Level 1 Temperate Plains Day, allowing underground")))
                .Returns(false);

            var request = requestHelper.BuildRequest(query);

            var response = await _function.RunV2(request, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
            Assert.That(response.Body, Is.Not.Null);

            var responseBody = StreamHelper.Read(response.Body);
            Assert.That(responseBody, Is.Empty);
        }

        [Test]
        public async Task RunV2_CreatureTypeFilter_ReturnsEncounter()
        {
            var query = new NameValueCollection
            {
                { "creatureTypeFilters", EncounterCreatureConstants.Types.Humanoid }
            };
            mockEncounterValidator
                .Setup(v => v.ValidEncounterExists(It.Is<EncounterSpecifications>(s =>
                    s.Summary == "Level 1 Temperate Plains Day, allowing [Humanoid]")))
                .Returns(true);

            var expectedEncounter = new Encounter { Description = "My encounter description" };
            mockEncounterGenerator
                .Setup(v => v.Generate(It.Is<EncounterSpecifications>(s =>
                    s.Summary == "Level 1 Temperate Plains Day, allowing [Humanoid]")))
                .Returns(expectedEncounter);

            var request = requestHelper.BuildRequest(query);

            var response = await _function.RunV2(request, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var encounter = StreamHelper.Read<Encounter>(response.Body);
            Assert.That(encounter.Description, Is.EqualTo(expectedEncounter.Description));
        }

        [Test]
        public async Task RunV2_CreatureTypeFilterWithNoValidEncounter_ReturnsBadRequest()
        {
            var query = new NameValueCollection
            {
                { "creatureTypeFilters", EncounterCreatureConstants.Types.Humanoid }
            };
            mockEncounterValidator
                .Setup(v => v.ValidEncounterExists(It.Is<EncounterSpecifications>(s =>
                    s.Summary == "Level 1 Temperate Plains Day, allowing [Humanoid]")))
                .Returns(false);

            var request = requestHelper.BuildRequest(query);

            var response = await _function.RunV2(request, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
            Assert.That(response.Body, Is.Not.Null);

            var responseBody = StreamHelper.Read(response.Body);
            Assert.That(responseBody, Is.Empty);
        }

        [Test]
        public async Task RunV2_MultipleCreatureTypeFilters_ReturnsEncounter()
        {
            var query = new NameValueCollection
            {
                { "creatureTypeFilters", EncounterCreatureConstants.Types.Humanoid },
                { "creatureTypeFilters", EncounterCreatureConstants.Types.Animal },
            };
            mockEncounterValidator
                .Setup(v => v.ValidEncounterExists(It.Is<EncounterSpecifications>(s =>
                    s.Summary == "Level 1 Temperate Plains Day, allowing [Animal, Humanoid]")))
                .Returns(true);

            var expectedEncounter = new Encounter { Description = "My encounter description" };
            mockEncounterGenerator
                .Setup(v => v.Generate(It.Is<EncounterSpecifications>(s =>
                    s.Summary == "Level 1 Temperate Plains Day, allowing [Animal, Humanoid]")))
                .Returns(expectedEncounter);

            var request = requestHelper.BuildRequest(query);

            var response = await _function.RunV2(request, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var encounter = StreamHelper.Read<Encounter>(response.Body);
            Assert.That(encounter.Description, Is.EqualTo(expectedEncounter.Description));
        }

        [Test]
        public async Task RunV2_MultipleCreatureTypeFiltersWithNoValidEncounter_ReturnsBadRequest()
        {
            var query = new NameValueCollection
            {
                { "creatureTypeFilters", EncounterCreatureConstants.Types.Humanoid },
                { "creatureTypeFilters", EncounterCreatureConstants.Types.Animal },
            };
            mockEncounterValidator
                .Setup(v => v.ValidEncounterExists(It.Is<EncounterSpecifications>(s =>
                    s.Summary == "Level 1 Temperate Plains Day, allowing [Animal, Humanoid]")))
                .Returns(false);

            var request = requestHelper.BuildRequest(query);

            var response = await _function.RunV2(request, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
            Assert.That(response.Body, Is.Not.Null);

            var responseBody = StreamHelper.Read(response.Body);
            Assert.That(responseBody, Is.Empty);
        }

        [Test]
        public async Task RunV2_AllParameters_ReturnsEncounter()
        {
            var query = new NameValueCollection
            {
                { "allowAquatic", bool.TrueString },
                { "allowUnderground", bool.TrueString },
                { "creatureTypeFilters", EncounterCreatureConstants.Types.Humanoid },
                { "creatureTypeFilters", EncounterCreatureConstants.Types.Animal },
            };
            mockEncounterValidator
                .Setup(v => v.ValidEncounterExists(It.Is<EncounterSpecifications>(s =>
                    s.Summary == "Level 1 Temperate Plains Day, allowing aquatic, allowing underground, allowing [Animal, Humanoid]")))
                .Returns(true);

            var expectedEncounter = new Encounter { Description = "My encounter description" };
            mockEncounterGenerator
                .Setup(v => v.Generate(It.Is<EncounterSpecifications>(s =>
                    s.Summary == "Level 1 Temperate Plains Day, allowing aquatic, allowing underground, allowing [Animal, Humanoid]")))
                .Returns(expectedEncounter);

            var request = requestHelper.BuildRequest(query);

            var response = await _function.RunV2(request, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var encounter = StreamHelper.Read<Encounter>(response.Body);
            Assert.That(encounter.Description, Is.EqualTo(expectedEncounter.Description));
        }

        [Test]
        public async Task RunV2_AllParametersWithNoValidEncounter_ReturnsBadRequest()
        {
            var query = new NameValueCollection
            {
                { "allowAquatic", bool.TrueString },
                { "allowUnderground", bool.TrueString },
                { "creatureTypeFilters", EncounterCreatureConstants.Types.Humanoid },
                { "creatureTypeFilters", EncounterCreatureConstants.Types.Animal },
            };
            mockEncounterValidator
                .Setup(v => v.ValidEncounterExists(It.Is<EncounterSpecifications>(s =>
                    s.Summary == "Level 1 Temperate Plains Day, allowing aquatic, allowing underground, allowing [Animal, Humanoid]")))
                .Returns(false);

            var request = requestHelper.BuildRequest(query);

            var response = await _function.RunV2(request, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
            Assert.That(response.Body, Is.Not.Null);

            var responseBody = StreamHelper.Read(response.Body);
            Assert.That(responseBody, Is.Empty);
        }

        [Test]
        public async Task RunV2_InvalidTemperature_ReturnsBadRequest()
        {
            var request = requestHelper.BuildRequest();

            var response = await _function.RunV2(request, "invalid", EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
            Assert.That(response.Body, Is.Not.Null);

            var responseBody = StreamHelper.Read(response.Body);
            Assert.That(responseBody, Is.Empty);
        }

        [Test]
        public async Task RunV2_InvalidEnvironment_ReturnsBadRequest()
        {
            var request = requestHelper.BuildRequest();

            var response = await _function.RunV2(request, EnvironmentConstants.Temperatures.Temperate, "invalid", EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
            Assert.That(response.Body, Is.Not.Null);

            var responseBody = StreamHelper.Read(response.Body);
            Assert.That(responseBody, Is.Empty);
        }

        [Test]
        public async Task RunV2_InvalidTimeOfDay_ReturnsBadRequest()
        {
            var request = requestHelper.BuildRequest();

            var response = await _function.RunV2(request, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, "invalid", 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
            Assert.That(response.Body, Is.Not.Null);

            var responseBody = StreamHelper.Read(response.Body);
            Assert.That(responseBody, Is.Empty);
        }

        [TestCase(EncounterSpecifications.MinimumLevel - 1)]
        [TestCase(EncounterSpecifications.MaximumLevel + 1)]
        public async Task RunV2_InvalidLevel_ReturnsBadRequest(int badLevel)
        {
            var request = requestHelper.BuildRequest();

            var response = await _function.RunV2(request, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, badLevel);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
            Assert.That(response.Body, Is.Not.Null);

            var responseBody = StreamHelper.Read(response.Body);
            Assert.That(responseBody, Is.Empty);
        }

        [Test]
        public async Task RunV2_EncounterWithCharacters_SortsCharacterSkills()
        {
            mockEncounterValidator
                .Setup(v => v.ValidEncounterExists(It.Is<EncounterSpecifications>(s =>
                    s.Summary == "Level 1 Temperate Plains Day")))
                .Returns(true);

            var character = new Character();
            var otherCharacter = new Character();

            character.Skills =
            [
                new Skill("zzzz", new Ability(string.Empty), 123456) { Ranks = 42 },
                new Skill("aaaa", new Ability(string.Empty), 123456, "ccccc") { Ranks = 600 },
                new Skill("aaaa", new Ability(string.Empty), 123456, "bbbbb") { Ranks = 1234 },
                new Skill("kkkk", new Ability(string.Empty), 123456) { Ranks = 1337 },
            ];

            otherCharacter.Skills =
            [
                new Skill("zzzz", new Ability(string.Empty), 123456) { Ranks = 2345 },
                new Skill("aaaa", new Ability(string.Empty), 123456, "ccccc") { Ranks = 3456 },
                new Skill("aaaa", new Ability(string.Empty), 123456, "bbbbb") { Ranks = 4567 },
                new Skill("kkkk", new Ability(string.Empty), 123456) { Ranks = 5678 },
            ];

            var expectedEncounter = new Encounter
            {
                Description = "My encounter description",
                Characters = [character, otherCharacter]
            };
            mockEncounterGenerator
                .Setup(v => v.Generate(It.Is<EncounterSpecifications>(s =>
                    s.Summary == "Level 1 Temperate Plains Day")))
                .Returns(expectedEncounter);

            var request = requestHelper.BuildRequest();

            var response = await _function.RunV2(request, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var encounter = StreamHelper.Read<Encounter>(response.Body);
            Assert.That(encounter.Description, Is.EqualTo(expectedEncounter.Description));

            foreach (var encounterCharacter in encounter.Characters)
            {
                Assert.That(encounterCharacter.Skills, Is.Ordered.By("Name").Then.By("Focus"));
            }

            Assert.That(encounter.Characters.Count(), Is.EqualTo(2));
        }

        [Test]
        public async Task BUG_RunV2_CharacterWithWeapon_ReturnsWeaponDamageSummary()
        {
            mockEncounterValidator
                .Setup(v => v.ValidEncounterExists(It.Is<EncounterSpecifications>(s =>
                    s.Summary == "Level 1 Temperate Plains Day")))
                .Returns(true);

            var expectedEncounter = new Encounter
            {
                Description = "My encounter description",
                Characters =
                [
                    new()
                    {
                        Equipment = new()
                        {
                            PrimaryHand = new()
                            {
                                Name = "Sword",
                                Quantity = 1,
                                Damages = [new() { Roll = "92d66", Type = "psychic" }],
                            }
                        }
                    }
                ]
            };
            mockEncounterGenerator
                .Setup(v => v.Generate(It.Is<EncounterSpecifications>(s =>
                    s.Summary == "Level 1 Temperate Plains Day")))
                .Returns(expectedEncounter);

            var request = requestHelper.BuildRequest();

            var response = await _function.RunV2(request, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());
            using (Assert.EnterMultipleScope())
            {
                Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
                Assert.That(response.Body, Is.Not.Null);
            }

            var encounter = StreamHelper.Read<Encounter>(response.Body);
            using (Assert.EnterMultipleScope())
            {
                Assert.That(encounter.Description, Is.EqualTo(expectedEncounter.Description));
                Assert.That(encounter.Characters.Count(), Is.EqualTo(1));
                Assert.That(encounter.Characters.Single().Equipment.PrimaryHand, Is.Not.Null);
                Assert.That(encounter.Characters.Single().Equipment.PrimaryHand.DamageSummary, Is.Not.Empty);
            }
        }
    }
}
