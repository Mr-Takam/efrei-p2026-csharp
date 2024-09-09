using System.Reflection;
using Moq;

namespace Shard.Takam.Sisinni.UnitTests.Tests
{
    [TestFixture]
    public class SystemServiceTests
    {
        private SystemService _systemService;
        private object _sectorSpecification;
        
        [SetUp]
        public void SetUp()
        {
            // Fixer la graine pour le générateur aléatoire pour que les résultats soient reproductibles
            var seed = 42;  // Tu peux choisir n'importe quel nombre comme graine
            var random = new Random(seed);
    
            // Utiliser la réflexion pour accéder au constructeur interne de SectorSpecification
            var constructor = typeof(SectorSpecification).GetConstructor(
                BindingFlags.Instance | BindingFlags.NonPublic,
                null,
                new Type[] { typeof(Random) },
                null);

            _sectorSpecification = constructor.Invoke(new object[] { random });

            // Utiliser SectorSpecification pour initialiser SystemService
            _systemService = new SystemService((SectorSpecification)_sectorSpecification);
        }
        
        [Test]
        public void GetAllSystems_ShouldReturnAllSystems()
        {
            // Act
            var result = _systemService.GetAllSystems();

            // Assert
            Assert.NotNull(result);
            Assert.IsNotEmpty(result);
        }
    


        [Test]
        public void GetSystemByName_ShouldReturnCorrectSystem_WhenSystemExists()
        {
            // Act
            var result = _systemService.GetSystemByName("96ba173e-04ae-3bcd-9986-9e56f0adbf3a");

            // Assert
            //Assert.NotNull(result);
            Assert.AreEqual("96ba173e-04ae-3bcd-9986-9e56f0adbf3a", result.Name);
            Assert.AreEqual(5, result.Planets.Count);
            Assert.AreEqual("55254db7-5d17-6ecc-8b09-14579ab036cf", result.Planets.First().Name);
        }

        [Test]
        public void GetSystemByName_ShouldReturnNull_WhenSystemDoesNotExist()
        {
            // Act
            var result = _systemService.GetSystemByName("non-existent-system");

            // Assert
            Assert.IsNull(result);
        }

        [Test]
        public void GetPlanetsBySystemName_ShouldReturnAllPlanets_WhenSystemExists()
        {
            // Act
            var result = _systemService.GetPlanetsBySystemName("96ba173e-04ae-3bcd-9986-9e56f0adbf3a");

            // Assert
            Assert.NotNull(result);
            Assert.AreEqual(5, result.Count());
            Assert.AreEqual("55254db7-5d17-6ecc-8b09-14579ab036cf", result.First().Name);
        }

        [Test]
        public void GetPlanetsBySystemName_ShouldReturnNull_WhenSystemDoesNotExist()
        {
            // Act
            var result = _systemService.GetPlanetsBySystemName("non-existent-system");

            // Assert
            Assert.IsNull(result);
        }

        [Test]
        public void GetPlanetByName_ShouldReturnCorrectPlanet_WhenPlanetExistsInSystem()
        {
            // Act
            var result = _systemService.GetPlanetByName("96ba173e-04ae-3bcd-9986-9e56f0adbf3a", "55254db7-5d17-6ecc-8b09-14579ab036cf");

            // Assert
            Assert.NotNull(result);
            Assert.AreEqual("55254db7-5d17-6ecc-8b09-14579ab036cf", result.Name);
            Assert.AreEqual(42, result.Size);
        }

        [Test]
        public void GetPlanetByName_ShouldReturnNull_WhenPlanetDoesNotExistInSystem()
        {
            // Act
            var result = _systemService.GetPlanetByName("a1bb8033-9144-23be-387c-6b841d97a809", "af69bbe5-7f7b-17b3-7550-49aae3392ad8");

            // Assert
            Assert.IsNull(result);
        }
    }
}
