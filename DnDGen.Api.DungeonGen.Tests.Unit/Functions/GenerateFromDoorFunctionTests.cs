using DnDGen.Api.DungeonGen.Models.Legacy;
using DnDGen.Api.DungeonGen.Dependencies;
using DnDGen.Api.DungeonGen.Functions;
using DnDGen.Api.Tests.Unit.Helpers;
using DnDGen.CharacterGen.Abilities;
using DnDGen.CharacterGen.Characters;
using DnDGen.CharacterGen.Skills;
using DnDGen.DungeonGen.Generators;
using DnDGen.DungeonGen.Models;
using DnDGen.EncounterGen.Generators;
using DnDGen.EncounterGen.Models;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;
using Moq;
using System.Collections.Specialized;
using System.Net;

namespace DnDGen.Api.DungeonGen.Tests.Unit.Functions
{
    internal class GenerateFromDoorFunctionTests
    {
        private GenerateFromDoorFunction _function;
        private Mock<IEncounterValidator> mockEncounterValidator;
        private Mock<IDungeonGenerator> mockDungeonGenerator;
        private Mock<ILogger<GenerateFromDoorFunction>> mockLogger;
        private RequestHelper requestHelper;

        [SetUp]
        public void Setup()
        {
            mockEncounterValidator = new Mock<IEncounterValidator>();
            mockDungeonGenerator = new Mock<IDungeonGenerator>();
            mockLogger = new Mock<ILogger<GenerateFromDoorFunction>>();

            var mockLoggerFactory = new Mock<ILoggerFactory>();
            mockLogger.Setup(l => l.Log(
                It.IsAny<LogLevel>(),
                It.IsAny<EventId>(),
                It.IsAny<It.IsAnyType>(),
                It.IsAny<Exception?>(),
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()));

            mockLoggerFactory.Setup(f => f.CreateLogger("DnDGen.Api.DungeonGen.Functions.GenerateFromDoorFunction")).Returns(mockLogger.Object);

            var mockDependencyFactory = new Mock<IDependencyFactory>();
            mockDependencyFactory.Setup(f => f.Get<IEncounterValidator>()).Returns(mockEncounterValidator.Object);
            mockDependencyFactory.Setup(f => f.Get<IDungeonGenerator>()).Returns(mockDungeonGenerator.Object);

            _function = new GenerateFromDoorFunction(mockLoggerFactory.Object, mockDependencyFactory.Object);
            requestHelper = new RequestHelper();
        }

        [Test]
        public async Task RunV1_ValidSpecifications_ReturnsAreas()
        {
            mockEncounterValidator
                .Setup(v => v.ValidEncounterExists(It.Is<EncounterSpecifications>(s =>
                    s.Summary == "Level 1 Temperate Plains Day")))
                .Returns(true);

            var expectedAreas = new[] {
                new Area { Type = "my area" },
                new Area { Type = "my other area" },
            };
            mockDungeonGenerator
                .Setup(v => v.GenerateFromDoor(9266, It.Is<EncounterSpecifications>(s =>
                    s.Summary == "Level 1 Temperate Plains Day")))
                .Returns(expectedAreas);

            var request = requestHelper.BuildRequest();

            var response = await _function.RunV1(request, 9266, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());
            using (Assert.EnterMultipleScope())
            {
                Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
                Assert.That(response.Body, Is.Not.Null);
            }

            var areas = StreamHelper.Read<AreaV1[]>(response.Body);
            Assert.That(areas, Has.Length.EqualTo(2));
            using (Assert.EnterMultipleScope())
            {
                Assert.That(areas[0].Type, Is.EqualTo(expectedAreas[0].Type));
                Assert.That(areas[1].Type, Is.EqualTo(expectedAreas[1].Type));
            }
        }

        [Test]
        public async Task RunV1_AreasWithEncounters_ReturnsCreaturesInTheV1Shape()
        {
            mockEncounterValidator
                .Setup(v => v.ValidEncounterExists(It.Is<EncounterSpecifications>(s =>
                    s.Summary == "Level 1 Temperate Plains Day")))
                .Returns(true);

            var expectedArea = new Area { Type = "my area" };
            expectedArea.Contents.Encounters = [new Encounter { Creatures = [new EncounterCreature { Name = "Goblin", Quantity = 4, ChallengeRating = ChallengeRatingConstants.OneThird }] }];
            expectedArea.Contents.Pool = new Pool { Encounter = new Encounter { Creatures = [new EncounterCreature { Name = "Crocodile", Quantity = 1, ChallengeRating = ChallengeRatingConstants.Two }] } };
            mockDungeonGenerator
                .Setup(v => v.GenerateFromDoor(9266, It.Is<EncounterSpecifications>(s =>
                    s.Summary == "Level 1 Temperate Plains Day")))
                .Returns([expectedArea]);

            var request = requestHelper.BuildRequest();

            var response = await _function.RunV1(request, 9266, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));

            var areas = StreamHelper.Read<AreaV1[]>(response.Body);
            var contents = areas.Single().Contents;
            var roomCreature = contents.Encounters.Single().Creatures.Single();
            var poolCreature = contents.Pool!.Encounter!.Creatures.Single();
            Assert.That(roomCreature.Creature.Name, Is.EqualTo("Goblin"));
            Assert.That(roomCreature.Quantity, Is.EqualTo(4));
            Assert.That(poolCreature.Creature.Name, Is.EqualTo("Crocodile"));
            Assert.That(poolCreature.Quantity, Is.EqualTo(1));
        }

        [Test]
        public async Task RunV1_PoolWithoutEncounter_ReturnsPoolWithoutEncounter()
        {
            mockEncounterValidator
                .Setup(v => v.ValidEncounterExists(It.Is<EncounterSpecifications>(s =>
                    s.Summary == "Level 1 Temperate Plains Day")))
                .Returns(true);

            var expectedArea = new Area { Type = "my area" };
            expectedArea.Contents.Pool = new Pool { MagicPower = "Talking pool" };
            mockDungeonGenerator
                .Setup(v => v.GenerateFromDoor(9266, It.Is<EncounterSpecifications>(s =>
                    s.Summary == "Level 1 Temperate Plains Day")))
                .Returns([expectedArea]);

            var request = requestHelper.BuildRequest();

            var response = await _function.RunV1(request, 9266, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));

            var areas = StreamHelper.Read<AreaV1[]>(response.Body);
            var pool = areas.Single().Contents.Pool;
            Assert.That(pool, Is.Not.Null);
            Assert.That(pool!.MagicPower, Is.EqualTo("Talking pool"));
            Assert.That(pool.Encounter, Is.Null);
        }

        [Test]
        public async Task RunV1_NoValidEncounter_ReturnsBadRequest()
        {
            mockEncounterValidator
                .Setup(v => v.ValidEncounterExists(It.Is<EncounterSpecifications>(s =>
                    s.Summary == "Level 1 Temperate Plains Day")))
                .Returns(false);

            var request = requestHelper.BuildRequest();

            var response = await _function.RunV1(request, 9266, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
            Assert.That(response.Body, Is.Not.Null);

            var responseBody = StreamHelper.Read(response.Body);
            Assert.That(responseBody, Is.Empty);
        }

        [Test]
        public async Task RunV1_AllowAquatic_ReturnsAreas()
        {
            var query = new NameValueCollection
            {
                { "allowAquatic", bool.TrueString }
            };
            mockEncounterValidator
                .Setup(v => v.ValidEncounterExists(It.Is<EncounterSpecifications>(s =>
                    s.Summary == "Level 1 Temperate Plains Day, allowing aquatic")))
                .Returns(true);

            var expectedAreas = new[] {
                new Area { Type = "my area" },
                new Area { Type = "my other area" },
            };
            mockDungeonGenerator
                .Setup(v => v.GenerateFromDoor(9266, It.Is<EncounterSpecifications>(s =>
                    s.Summary == "Level 1 Temperate Plains Day, allowing aquatic")))
                .Returns(expectedAreas);

            var request = requestHelper.BuildRequest(query);

            var response = await _function.RunV1(request, 9266, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var areas = StreamHelper.Read<AreaV1[]>(response.Body);
            Assert.That(areas.Length, Is.EqualTo(2));
            Assert.That(areas[0].Type, Is.EqualTo(expectedAreas[0].Type));
            Assert.That(areas[1].Type, Is.EqualTo(expectedAreas[1].Type));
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

            var response = await _function.RunV1(request, 9266, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
            Assert.That(response.Body, Is.Not.Null);

            var responseBody = StreamHelper.Read(response.Body);
            Assert.That(responseBody, Is.Empty);
        }

        [Test]
        public async Task RunV1_AllowUnderground_ReturnsAreas()
        {
            var query = new NameValueCollection
            {
                { "allowUnderground", bool.TrueString }
            };
            mockEncounterValidator
                .Setup(v => v.ValidEncounterExists(It.Is<EncounterSpecifications>(s =>
                    s.Summary == "Level 1 Temperate Plains Day, allowing underground")))
                .Returns(true);

            var expectedAreas = new[] {
                new Area { Type = "my area" },
                new Area { Type = "my other area" },
            };
            mockDungeonGenerator
                .Setup(v => v.GenerateFromDoor(9266, It.Is<EncounterSpecifications>(s =>
                    s.Summary == "Level 1 Temperate Plains Day, allowing underground")))
                .Returns(expectedAreas);

            var request = requestHelper.BuildRequest(query);

            var response = await _function.RunV1(request, 9266, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var areas = StreamHelper.Read<AreaV1[]>(response.Body);
            Assert.That(areas.Length, Is.EqualTo(2));
            Assert.That(areas[0].Type, Is.EqualTo(expectedAreas[0].Type));
            Assert.That(areas[1].Type, Is.EqualTo(expectedAreas[1].Type));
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

            var response = await _function.RunV1(request, 9266, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
            Assert.That(response.Body, Is.Not.Null);

            var responseBody = StreamHelper.Read(response.Body);
            Assert.That(responseBody, Is.Empty);
        }

        [Test]
        public async Task RunV1_CreatureTypeFilter_ReturnsAreas()
        {
            var query = new NameValueCollection
            {
                { "creatureTypeFilters", EncounterCreatureConstants.Types.Humanoid }
            };
            mockEncounterValidator
                .Setup(v => v.ValidEncounterExists(It.Is<EncounterSpecifications>(s =>
                    s.Summary == "Level 1 Temperate Plains Day, allowing [Humanoid]")))
                .Returns(true);

            var expectedAreas = new[] {
                new Area { Type = "my area" },
                new Area { Type = "my other area" },
            };
            mockDungeonGenerator
                .Setup(v => v.GenerateFromDoor(9266, It.Is<EncounterSpecifications>(s =>
                    s.Summary == "Level 1 Temperate Plains Day, allowing [Humanoid]")))
                .Returns(expectedAreas);

            var request = requestHelper.BuildRequest(query);

            var response = await _function.RunV1(request, 9266, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var areas = StreamHelper.Read<AreaV1[]>(response.Body);
            Assert.That(areas.Length, Is.EqualTo(2));
            Assert.That(areas[0].Type, Is.EqualTo(expectedAreas[0].Type));
            Assert.That(areas[1].Type, Is.EqualTo(expectedAreas[1].Type));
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

            var response = await _function.RunV1(request, 9266, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
            Assert.That(response.Body, Is.Not.Null);

            var responseBody = StreamHelper.Read(response.Body);
            Assert.That(responseBody, Is.Empty);
        }

        [Test]
        public async Task RunV1_MultipleCreatureTypeFilters_ReturnsAreas()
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

            var expectedAreas = new[] {
                new Area { Type = "my area" },
                new Area { Type = "my other area" },
            };
            mockDungeonGenerator
                .Setup(v => v.GenerateFromDoor(9266, It.Is<EncounterSpecifications>(s =>
                    s.Summary == "Level 1 Temperate Plains Day, allowing [Animal, Humanoid]")))
                .Returns(expectedAreas);

            var request = requestHelper.BuildRequest(query);

            var response = await _function.RunV1(request, 9266, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var areas = StreamHelper.Read<AreaV1[]>(response.Body);
            Assert.That(areas.Length, Is.EqualTo(2));
            Assert.That(areas[0].Type, Is.EqualTo(expectedAreas[0].Type));
            Assert.That(areas[1].Type, Is.EqualTo(expectedAreas[1].Type));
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

            var response = await _function.RunV1(request, 9266, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
            Assert.That(response.Body, Is.Not.Null);

            var responseBody = StreamHelper.Read(response.Body);
            Assert.That(responseBody, Is.Empty);
        }

        [Test]
        public async Task RunV1_AllParameters_ReturnsAreas()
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

            var expectedAreas = new[] {
                new Area { Type = "my area" },
                new Area { Type = "my other area" },
            };
            mockDungeonGenerator
                .Setup(v => v.GenerateFromDoor(9266, It.Is<EncounterSpecifications>(s =>
                    s.Summary == "Level 1 Temperate Plains Day, allowing aquatic, allowing underground, allowing [Animal, Humanoid]")))
                .Returns(expectedAreas);

            var request = requestHelper.BuildRequest(query);

            var response = await _function.RunV1(request, 9266, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var areas = StreamHelper.Read<AreaV1[]>(response.Body);
            Assert.That(areas.Length, Is.EqualTo(2));
            Assert.That(areas[0].Type, Is.EqualTo(expectedAreas[0].Type));
            Assert.That(areas[1].Type, Is.EqualTo(expectedAreas[1].Type));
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

            var response = await _function.RunV1(request, 9266, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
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

            var response = await _function.RunV1(request, 9266, "invalid", EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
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

            var response = await _function.RunV1(request, 9266, EnvironmentConstants.Temperatures.Temperate, "invalid", EnvironmentConstants.TimesOfDay.Day, 1);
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

            var response = await _function.RunV1(request, 9266, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, "invalid", 1);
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

            var response = await _function.RunV1(
                request,
                9266,
                EnvironmentConstants.Temperatures.Temperate,
                EnvironmentConstants.Plains,
                EnvironmentConstants.TimesOfDay.Day,
                badLevel);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
            Assert.That(response.Body, Is.Not.Null);

            var responseBody = StreamHelper.Read(response.Body);
            Assert.That(responseBody, Is.Empty);
        }

        [Test]
        public async Task RunV1_AreasWithCharacters_SortsCharacterSkills()
        {
            mockEncounterValidator
                .Setup(v => v.ValidEncounterExists(It.Is<EncounterSpecifications>(s =>
                    s.Summary == "Level 1 Temperate Plains Day")))
                .Returns(true);

            var expectedCharacters = new List<Character>();
            while (expectedCharacters.Count < 12)
            {
                var character = new Character
                {
                    InterestingTrait = $"Character {expectedCharacters.Count}",
                    Skills =
                    [
                        new Skill("zzzz", new Ability(string.Empty), int.MaxValue) { Ranks = 42 + expectedCharacters.Count },
                        new Skill("aaaa", new Ability(string.Empty), int.MaxValue, "ccccc") { Ranks = 600 + expectedCharacters.Count },
                        new Skill("aaaa", new Ability(string.Empty), int.MaxValue, "bbbbb") { Ranks = 1234 + expectedCharacters.Count },
                        new Skill("kkkk", new Ability(string.Empty), int.MaxValue) { Ranks = 1337 + expectedCharacters.Count },
                        new Skill($"Skill {expectedCharacters.Count}", new Ability(string.Empty), int.MaxValue) { Ranks = 96 + expectedCharacters.Count },
                    ]
                };
                expectedCharacters.Add(character);
            }

            var expectedAreas = new[] {
                new Area
                {
                    Type = "my area",
                    Contents = new Contents
                    {
                        Encounters = [
                            new Encounter
                            {
                                Description = "My encounter description",
                                Characters = [expectedCharacters[0], expectedCharacters[1]]
                            },
                            new Encounter
                            {
                                Description = "My other encounter description",
                                Characters = [expectedCharacters[2], expectedCharacters[3]]
                            }],
                        Pool = new Pool
                        {
                            MagicPower = "I grant wishes",
                            Encounter = new Encounter
                            {
                                Description = "My pool encounter description",
                                Characters = [expectedCharacters[8], expectedCharacters[9]]
                            }
                        }
                    }
                },
                new Area
                {
                    Type = "my other area",
                    Contents = new Contents
                    {
                        Encounters = [
                            new Encounter
                            {
                                Description = "My OTHER encounter description",
                                Characters = [expectedCharacters[4], expectedCharacters[5]]
                            },
                            new Encounter
                            {
                                Description = "My OTHER other encounter description",
                                Characters = [expectedCharacters[6], expectedCharacters[7]]
                            }],
                        Pool = new Pool
                        {
                            MagicPower = "I grant curses",
                            Encounter = new Encounter
                            {
                                Description = "My other pool encounter description",
                                Characters = [expectedCharacters[10], expectedCharacters[11]]
                            }
                        }
                    }
                },
            };
            mockDungeonGenerator
                .Setup(v => v.GenerateFromDoor(9266, It.Is<EncounterSpecifications>(s =>
                    s.Summary == "Level 1 Temperate Plains Day")))
                .Returns(expectedAreas);

            var request = requestHelper.BuildRequest();

            var response = await _function.RunV1(request, 9266, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var areas = StreamHelper.Read<AreaV1[]>(response.Body);
            Assert.That(areas.Length, Is.EqualTo(2));
            Assert.That(areas[0].Type, Is.EqualTo(expectedAreas[0].Type));
            Assert.That(areas[1].Type, Is.EqualTo(expectedAreas[1].Type));

            var characters = areas.SelectMany(a => a.Contents.Encounters).SelectMany(e => e.Characters)
                .Union(areas.SelectMany(a => a.Contents.Pool.Encounter.Characters));

            foreach (var character in characters)
            {
                Assert.That(character.Skills, Is.Ordered.By("Name").Then.By("Focus"), character.InterestingTrait);
            }

            Assert.That(characters.Select(c => c.InterestingTrait), Is.EquivalentTo(expectedCharacters.Select(c => c.InterestingTrait)));
        }

        [Test]
        public async Task BUG_RunV1_CharacterWithWeapon_ReturnsWeaponDamageSummary()
        {
            mockEncounterValidator
                .Setup(v => v.ValidEncounterExists(It.Is<EncounterSpecifications>(s =>
                    s.Summary == "Level 1 Temperate Plains Day")))
                .Returns(true);

            var expectedAreas = new[] {
                new Area { Type = "my area" },
                new Area
                {
                    Type = "my other area",
                    Contents = new()
                    {
                        Encounters = [
                            new()
                            {
                                Description = "My OTHER encounter description",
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
                            }
                        ]
                    }
                },
            };
            mockDungeonGenerator
                .Setup(v => v.GenerateFromDoor(9266, It.Is<EncounterSpecifications>(s =>
                    s.Summary == "Level 1 Temperate Plains Day")))
                .Returns(expectedAreas);

            var request = requestHelper.BuildRequest();

            var response = await _function.RunV1(request, 9266, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());
            using (Assert.EnterMultipleScope())
            {
                Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
                Assert.That(response.Body, Is.Not.Null);
            }

            var areas = StreamHelper.Read<AreaV1[]>(response.Body);
            Assert.That(areas, Has.Length.EqualTo(2));
            using (Assert.EnterMultipleScope())
            {
                Assert.That(areas[0].Type, Is.EqualTo(expectedAreas[0].Type));
                Assert.That(areas[1].Type, Is.EqualTo(expectedAreas[1].Type));
                Assert.That(areas[1].Contents.Encounters.Count(), Is.EqualTo(1));
                Assert.That(areas[1].Contents.Encounters.Single().Characters.Count(), Is.EqualTo(1));
                Assert.That(areas[1].Contents.Encounters.Single().Characters.Single().Equipment.PrimaryHand, Is.Not.Null);
                Assert.That(areas[1].Contents.Encounters.Single().Characters.Single().Equipment.PrimaryHand.DamageSummary, Is.Not.Empty);
            }
        }

        [Test]
        public async Task RunV2_ValidSpecifications_ReturnsAreas()
        {
            mockEncounterValidator
                .Setup(v => v.ValidEncounterExists(It.Is<EncounterSpecifications>(s =>
                    s.Summary == "Level 1 Temperate Plains Day")))
                .Returns(true);

            var expectedAreas = new[] {
                new Area { Type = "my area" },
                new Area { Type = "my other area" },
            };
            mockDungeonGenerator
                .Setup(v => v.GenerateFromDoor(9266, It.Is<EncounterSpecifications>(s =>
                    s.Summary == "Level 1 Temperate Plains Day")))
                .Returns(expectedAreas);

            var request = requestHelper.BuildRequest();

            var response = await _function.RunV2(request, 9266, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());
            using (Assert.EnterMultipleScope())
            {
                Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
                Assert.That(response.Body, Is.Not.Null);
            }

            var areas = StreamHelper.Read<Area[]>(response.Body);
            Assert.That(areas, Has.Length.EqualTo(2));
            using (Assert.EnterMultipleScope())
            {
                Assert.That(areas[0].Type, Is.EqualTo(expectedAreas[0].Type));
                Assert.That(areas[1].Type, Is.EqualTo(expectedAreas[1].Type));
            }
        }

        [Test]
        public async Task RunV2_AreasWithEncounters_ReturnsCreaturesInTheV2Shape()
        {
            mockEncounterValidator
                .Setup(v => v.ValidEncounterExists(It.Is<EncounterSpecifications>(s =>
                    s.Summary == "Level 1 Temperate Plains Day")))
                .Returns(true);

            var expectedArea = new Area { Type = "my area" };
            expectedArea.Contents.Encounters = [new Encounter { Creatures = [new EncounterCreature { Name = "Goblin", Quantity = 4, ChallengeRating = ChallengeRatingConstants.OneThird }] }];
            expectedArea.Contents.Pool = new Pool { Encounter = new Encounter { Creatures = [new EncounterCreature { Name = "Crocodile", Quantity = 1, ChallengeRating = ChallengeRatingConstants.Two }] } };
            mockDungeonGenerator
                .Setup(v => v.GenerateFromDoor(9266, It.Is<EncounterSpecifications>(s =>
                    s.Summary == "Level 1 Temperate Plains Day")))
                .Returns([expectedArea]);

            var request = requestHelper.BuildRequest();

            var response = await _function.RunV2(request, 9266, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));

            var areas = StreamHelper.Read<Area[]>(response.Body);
            var contents = areas.Single().Contents;
            var roomCreature = contents.Encounters.Single().Creatures.Single();
            var poolCreature = contents.Pool!.Encounter!.Creatures.Single();
            Assert.That(roomCreature.Name, Is.EqualTo("Goblin"));
            Assert.That(roomCreature.Quantity, Is.EqualTo(4));
            Assert.That(poolCreature.Name, Is.EqualTo("Crocodile"));
            Assert.That(poolCreature.Quantity, Is.EqualTo(1));
        }

        [Test]
        public async Task RunV2_PoolWithoutEncounter_ReturnsPoolWithoutEncounter()
        {
            mockEncounterValidator
                .Setup(v => v.ValidEncounterExists(It.Is<EncounterSpecifications>(s =>
                    s.Summary == "Level 1 Temperate Plains Day")))
                .Returns(true);

            var expectedArea = new Area { Type = "my area" };
            expectedArea.Contents.Pool = new Pool { MagicPower = "Talking pool" };
            mockDungeonGenerator
                .Setup(v => v.GenerateFromDoor(9266, It.Is<EncounterSpecifications>(s =>
                    s.Summary == "Level 1 Temperate Plains Day")))
                .Returns([expectedArea]);

            var request = requestHelper.BuildRequest();

            var response = await _function.RunV2(request, 9266, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));

            var areas = StreamHelper.Read<Area[]>(response.Body);
            var pool = areas.Single().Contents.Pool;
            Assert.That(pool, Is.Not.Null);
            Assert.That(pool!.MagicPower, Is.EqualTo("Talking pool"));
            Assert.That(pool.Encounter, Is.Null);
        }

        [Test]
        public async Task RunV2_NoValidEncounter_ReturnsBadRequest()
        {
            mockEncounterValidator
                .Setup(v => v.ValidEncounterExists(It.Is<EncounterSpecifications>(s =>
                    s.Summary == "Level 1 Temperate Plains Day")))
                .Returns(false);

            var request = requestHelper.BuildRequest();

            var response = await _function.RunV2(request, 9266, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
            Assert.That(response.Body, Is.Not.Null);

            var responseBody = StreamHelper.Read(response.Body);
            Assert.That(responseBody, Is.Empty);
        }

        [Test]
        public async Task RunV2_AllowAquatic_ReturnsAreas()
        {
            var query = new NameValueCollection
            {
                { "allowAquatic", bool.TrueString }
            };
            mockEncounterValidator
                .Setup(v => v.ValidEncounterExists(It.Is<EncounterSpecifications>(s =>
                    s.Summary == "Level 1 Temperate Plains Day, allowing aquatic")))
                .Returns(true);

            var expectedAreas = new[] {
                new Area { Type = "my area" },
                new Area { Type = "my other area" },
            };
            mockDungeonGenerator
                .Setup(v => v.GenerateFromDoor(9266, It.Is<EncounterSpecifications>(s =>
                    s.Summary == "Level 1 Temperate Plains Day, allowing aquatic")))
                .Returns(expectedAreas);

            var request = requestHelper.BuildRequest(query);

            var response = await _function.RunV2(request, 9266, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var areas = StreamHelper.Read<Area[]>(response.Body);
            Assert.That(areas.Length, Is.EqualTo(2));
            Assert.That(areas[0].Type, Is.EqualTo(expectedAreas[0].Type));
            Assert.That(areas[1].Type, Is.EqualTo(expectedAreas[1].Type));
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

            var response = await _function.RunV2(request, 9266, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
            Assert.That(response.Body, Is.Not.Null);

            var responseBody = StreamHelper.Read(response.Body);
            Assert.That(responseBody, Is.Empty);
        }

        [Test]
        public async Task RunV2_AllowUnderground_ReturnsAreas()
        {
            var query = new NameValueCollection
            {
                { "allowUnderground", bool.TrueString }
            };
            mockEncounterValidator
                .Setup(v => v.ValidEncounterExists(It.Is<EncounterSpecifications>(s =>
                    s.Summary == "Level 1 Temperate Plains Day, allowing underground")))
                .Returns(true);

            var expectedAreas = new[] {
                new Area { Type = "my area" },
                new Area { Type = "my other area" },
            };
            mockDungeonGenerator
                .Setup(v => v.GenerateFromDoor(9266, It.Is<EncounterSpecifications>(s =>
                    s.Summary == "Level 1 Temperate Plains Day, allowing underground")))
                .Returns(expectedAreas);

            var request = requestHelper.BuildRequest(query);

            var response = await _function.RunV2(request, 9266, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var areas = StreamHelper.Read<Area[]>(response.Body);
            Assert.That(areas.Length, Is.EqualTo(2));
            Assert.That(areas[0].Type, Is.EqualTo(expectedAreas[0].Type));
            Assert.That(areas[1].Type, Is.EqualTo(expectedAreas[1].Type));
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

            var response = await _function.RunV2(request, 9266, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
            Assert.That(response.Body, Is.Not.Null);

            var responseBody = StreamHelper.Read(response.Body);
            Assert.That(responseBody, Is.Empty);
        }

        [Test]
        public async Task RunV2_CreatureTypeFilter_ReturnsAreas()
        {
            var query = new NameValueCollection
            {
                { "creatureTypeFilters", EncounterCreatureConstants.Types.Humanoid }
            };
            mockEncounterValidator
                .Setup(v => v.ValidEncounterExists(It.Is<EncounterSpecifications>(s =>
                    s.Summary == "Level 1 Temperate Plains Day, allowing [Humanoid]")))
                .Returns(true);

            var expectedAreas = new[] {
                new Area { Type = "my area" },
                new Area { Type = "my other area" },
            };
            mockDungeonGenerator
                .Setup(v => v.GenerateFromDoor(9266, It.Is<EncounterSpecifications>(s =>
                    s.Summary == "Level 1 Temperate Plains Day, allowing [Humanoid]")))
                .Returns(expectedAreas);

            var request = requestHelper.BuildRequest(query);

            var response = await _function.RunV2(request, 9266, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var areas = StreamHelper.Read<Area[]>(response.Body);
            Assert.That(areas.Length, Is.EqualTo(2));
            Assert.That(areas[0].Type, Is.EqualTo(expectedAreas[0].Type));
            Assert.That(areas[1].Type, Is.EqualTo(expectedAreas[1].Type));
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

            var response = await _function.RunV2(request, 9266, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
            Assert.That(response.Body, Is.Not.Null);

            var responseBody = StreamHelper.Read(response.Body);
            Assert.That(responseBody, Is.Empty);
        }

        [Test]
        public async Task RunV2_MultipleCreatureTypeFilters_ReturnsAreas()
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

            var expectedAreas = new[] {
                new Area { Type = "my area" },
                new Area { Type = "my other area" },
            };
            mockDungeonGenerator
                .Setup(v => v.GenerateFromDoor(9266, It.Is<EncounterSpecifications>(s =>
                    s.Summary == "Level 1 Temperate Plains Day, allowing [Animal, Humanoid]")))
                .Returns(expectedAreas);

            var request = requestHelper.BuildRequest(query);

            var response = await _function.RunV2(request, 9266, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var areas = StreamHelper.Read<Area[]>(response.Body);
            Assert.That(areas.Length, Is.EqualTo(2));
            Assert.That(areas[0].Type, Is.EqualTo(expectedAreas[0].Type));
            Assert.That(areas[1].Type, Is.EqualTo(expectedAreas[1].Type));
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

            var response = await _function.RunV2(request, 9266, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
            Assert.That(response.Body, Is.Not.Null);

            var responseBody = StreamHelper.Read(response.Body);
            Assert.That(responseBody, Is.Empty);
        }

        [Test]
        public async Task RunV2_AllParameters_ReturnsAreas()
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

            var expectedAreas = new[] {
                new Area { Type = "my area" },
                new Area { Type = "my other area" },
            };
            mockDungeonGenerator
                .Setup(v => v.GenerateFromDoor(9266, It.Is<EncounterSpecifications>(s =>
                    s.Summary == "Level 1 Temperate Plains Day, allowing aquatic, allowing underground, allowing [Animal, Humanoid]")))
                .Returns(expectedAreas);

            var request = requestHelper.BuildRequest(query);

            var response = await _function.RunV2(request, 9266, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var areas = StreamHelper.Read<Area[]>(response.Body);
            Assert.That(areas.Length, Is.EqualTo(2));
            Assert.That(areas[0].Type, Is.EqualTo(expectedAreas[0].Type));
            Assert.That(areas[1].Type, Is.EqualTo(expectedAreas[1].Type));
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

            var response = await _function.RunV2(request, 9266, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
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

            var response = await _function.RunV2(request, 9266, "invalid", EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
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

            var response = await _function.RunV2(request, 9266, EnvironmentConstants.Temperatures.Temperate, "invalid", EnvironmentConstants.TimesOfDay.Day, 1);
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

            var response = await _function.RunV2(request, 9266, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, "invalid", 1);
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

            var response = await _function.RunV2(
                request,
                9266,
                EnvironmentConstants.Temperatures.Temperate,
                EnvironmentConstants.Plains,
                EnvironmentConstants.TimesOfDay.Day,
                badLevel);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
            Assert.That(response.Body, Is.Not.Null);

            var responseBody = StreamHelper.Read(response.Body);
            Assert.That(responseBody, Is.Empty);
        }

        [Test]
        public async Task RunV2_AreasWithCharacters_SortsCharacterSkills()
        {
            mockEncounterValidator
                .Setup(v => v.ValidEncounterExists(It.Is<EncounterSpecifications>(s =>
                    s.Summary == "Level 1 Temperate Plains Day")))
                .Returns(true);

            var expectedCharacters = new List<Character>();
            while (expectedCharacters.Count < 12)
            {
                var character = new Character
                {
                    InterestingTrait = $"Character {expectedCharacters.Count}",
                    Skills =
                    [
                        new Skill("zzzz", new Ability(string.Empty), int.MaxValue) { Ranks = 42 + expectedCharacters.Count },
                        new Skill("aaaa", new Ability(string.Empty), int.MaxValue, "ccccc") { Ranks = 600 + expectedCharacters.Count },
                        new Skill("aaaa", new Ability(string.Empty), int.MaxValue, "bbbbb") { Ranks = 1234 + expectedCharacters.Count },
                        new Skill("kkkk", new Ability(string.Empty), int.MaxValue) { Ranks = 1337 + expectedCharacters.Count },
                        new Skill($"Skill {expectedCharacters.Count}", new Ability(string.Empty), int.MaxValue) { Ranks = 96 + expectedCharacters.Count },
                    ]
                };
                expectedCharacters.Add(character);
            }

            var expectedAreas = new[] {
                new Area
                {
                    Type = "my area",
                    Contents = new Contents
                    {
                        Encounters = [
                            new Encounter
                            {
                                Description = "My encounter description",
                                Characters = [expectedCharacters[0], expectedCharacters[1]]
                            },
                            new Encounter
                            {
                                Description = "My other encounter description",
                                Characters = [expectedCharacters[2], expectedCharacters[3]]
                            }],
                        Pool = new Pool
                        {
                            MagicPower = "I grant wishes",
                            Encounter = new Encounter
                            {
                                Description = "My pool encounter description",
                                Characters = [expectedCharacters[8], expectedCharacters[9]]
                            }
                        }
                    }
                },
                new Area
                {
                    Type = "my other area",
                    Contents = new Contents
                    {
                        Encounters = [
                            new Encounter
                            {
                                Description = "My OTHER encounter description",
                                Characters = [expectedCharacters[4], expectedCharacters[5]]
                            },
                            new Encounter
                            {
                                Description = "My OTHER other encounter description",
                                Characters = [expectedCharacters[6], expectedCharacters[7]]
                            }],
                        Pool = new Pool
                        {
                            MagicPower = "I grant curses",
                            Encounter = new Encounter
                            {
                                Description = "My other pool encounter description",
                                Characters = [expectedCharacters[10], expectedCharacters[11]]
                            }
                        }
                    }
                },
            };
            mockDungeonGenerator
                .Setup(v => v.GenerateFromDoor(9266, It.Is<EncounterSpecifications>(s =>
                    s.Summary == "Level 1 Temperate Plains Day")))
                .Returns(expectedAreas);

            var request = requestHelper.BuildRequest();

            var response = await _function.RunV2(request, 9266, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Body, Is.Not.Null);

            var areas = StreamHelper.Read<Area[]>(response.Body);
            Assert.That(areas.Length, Is.EqualTo(2));
            Assert.That(areas[0].Type, Is.EqualTo(expectedAreas[0].Type));
            Assert.That(areas[1].Type, Is.EqualTo(expectedAreas[1].Type));

            var characters = areas.SelectMany(a => a.Contents.Encounters).SelectMany(e => e.Characters)
                .Union(areas.SelectMany(a => a.Contents.Pool.Encounter.Characters));

            foreach (var character in characters)
            {
                Assert.That(character.Skills, Is.Ordered.By("Name").Then.By("Focus"), character.InterestingTrait);
            }

            Assert.That(characters.Select(c => c.InterestingTrait), Is.EquivalentTo(expectedCharacters.Select(c => c.InterestingTrait)));
        }

        [Test]
        public async Task BUG_RunV2_CharacterWithWeapon_ReturnsWeaponDamageSummary()
        {
            mockEncounterValidator
                .Setup(v => v.ValidEncounterExists(It.Is<EncounterSpecifications>(s =>
                    s.Summary == "Level 1 Temperate Plains Day")))
                .Returns(true);

            var expectedAreas = new[] {
                new Area { Type = "my area" },
                new Area
                {
                    Type = "my other area",
                    Contents = new()
                    {
                        Encounters = [
                            new()
                            {
                                Description = "My OTHER encounter description",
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
                            }
                        ]
                    }
                },
            };
            mockDungeonGenerator
                .Setup(v => v.GenerateFromDoor(9266, It.Is<EncounterSpecifications>(s =>
                    s.Summary == "Level 1 Temperate Plains Day")))
                .Returns(expectedAreas);

            var request = requestHelper.BuildRequest();

            var response = await _function.RunV2(request, 9266, EnvironmentConstants.Temperatures.Temperate, EnvironmentConstants.Plains, EnvironmentConstants.TimesOfDay.Day, 1);
            Assert.That(response, Is.InstanceOf<HttpResponseData>());
            using (Assert.EnterMultipleScope())
            {
                Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
                Assert.That(response.Body, Is.Not.Null);
            }

            var areas = StreamHelper.Read<Area[]>(response.Body);
            Assert.That(areas, Has.Length.EqualTo(2));
            using (Assert.EnterMultipleScope())
            {
                Assert.That(areas[0].Type, Is.EqualTo(expectedAreas[0].Type));
                Assert.That(areas[1].Type, Is.EqualTo(expectedAreas[1].Type));
                Assert.That(areas[1].Contents.Encounters.Count(), Is.EqualTo(1));
                Assert.That(areas[1].Contents.Encounters.Single().Characters.Count(), Is.EqualTo(1));
                Assert.That(areas[1].Contents.Encounters.Single().Characters.Single().Equipment.PrimaryHand, Is.Not.Null);
                Assert.That(areas[1].Contents.Encounters.Single().Characters.Single().Equipment.PrimaryHand.DamageSummary, Is.Not.Empty);
            }
        }
    }
}
