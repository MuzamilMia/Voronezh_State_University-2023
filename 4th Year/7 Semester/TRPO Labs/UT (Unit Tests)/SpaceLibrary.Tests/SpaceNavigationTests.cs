using Microsoft.VisualStudio.TestTools.UnitTesting;
using SpaceLibrary;
using System;
using System.Collections.Generic;
using System.Diagnostics;



namespace SpaceLibrary.Tests
{
    [TestClass]
    public class StarshipTests
    {
        private StarshipComputer _computer;

        // ТРЕБОВАНИЕ: Использование TestInitialize
        [TestInitialize]
        public void Setup()
        {
            _computer = new StarshipComputer();
            Debug.WriteLine("========================================");
            Debug.WriteLine(" Бортовой компьютер запущен.");
            Debug.WriteLine("========================================");
        }

        // ================= МЕТОД 1: FUEL =================
        [TestMethod]
        public void CalculateJumpFuel_ValidData_ReturnsCorrectFuel()
        {
            double actual = _computer.CalculateJumpFuel(1000, 500);
            Microsoft.VisualStudio.TestTools.UnitTesting.Assert.AreEqual(550.0, actual, 0.01, "Топливо рассчитано неверно.");
        }

        [TestMethod]
        public void CalculateJumpFuel_NegativeData_ThrowsException()
        {
            Microsoft.VisualStudio.TestTools.UnitTesting.Assert.ThrowsExactly<ArgumentException>(() => _computer.CalculateJumpFuel(-100, 500));

        }

        // ================= МЕТОД 2: SAFE JUMP =================
        [TestMethod]
        public void IsJumpSafe_EnoughFuel_ReturnsTrue()
        {
            // Нужно 500, есть 600 (это больше, чем 500 + 10%)
            Microsoft.VisualStudio.TestTools.UnitTesting.Assert.IsTrue(_computer.IsJumpSafe(600, 500));
        }

        [TestMethod]
        public void IsJumpSafe_NotEnoughFuel_ReturnsFalse()
        {
            // Нужно 500, есть 520 (это МЕНЬШЕ, чем 500 + 10% = 550)
            Microsoft.VisualStudio.TestTools.UnitTesting.Assert.IsFalse(_computer.IsJumpSafe(520, 500));
        }

        // ================= МЕТОД 3: ACCESS CODE =================
        [TestMethod]
        public void GenerateAccessCode_ValidData_ReturnsEncryptedString()
        {
            string actual = _computer.GenerateAccessCode("Pilot", 2);
            // Имя Pilot перевернется в toliP, и станет TOLIP
            StringAssert.StartsWith(actual, "ACCESS-TOLIP-200");
        }

        [TestMethod]
        public void GenerateAccessCode_InvalidRank_ReturnsErrorMessage()
        {
            string actual = _computer.GenerateAccessCode("Pilot", 10);
            StringAssert.Contains(actual, "Доступ запрещен");
        }

        // ================= МЕТОД 4: TRAVEL TIME (С DataRow) =================
        // ТРЕБОВАНИЕ: DataRow + Debug.WriteLine
        [TestMethod]
        [DataRow(100, 10, 10.0, DisplayName = "Нормальный полет")]
        [DataRow(0, 10, 0.0, DisplayName = "Стоим на месте")]
        [DataRow(1000, 100, 10.0, DisplayName = "Долгий полет")]
        public void CalculateTravelTime_DataDriven_ReturnsCorrectTime(double distance, double speed, double expected)
        {
            Debug.WriteLine($"[DataRow]: Расстояние={distance} св.лет, Скорость={speed} варп, Ожидается={expected} часов.");

            double actual = _computer.CalculateTravelTime(distance, speed);
            Microsoft.VisualStudio.TestTools.UnitTesting.Assert.AreEqual(expected, actual, 0.01);
        }

        [TestMethod]
        public void CalculateTravelTime_ZeroSpeed_ThrowsDivideByZero()
        {
            Microsoft.VisualStudio.TestTools.UnitTesting.Assert.ThrowsExactly<DivideByZeroException>(() => _computer.CalculateTravelTime(100, 0));
        }

        // ================= МЕТОД 5: CREW READY (Коллекции) =================
        [TestMethod]
        public void IsCrewReady_GoodCrew_ReturnsTrue()
        {
            var crew = new List<string> { "Ivan", "Anna", "Oleg" };

            // Категория: Коллекции (проверяем, что элементы не null)
            CollectionAssert.AllItemsAreNotNull(crew);
            Microsoft.VisualStudio.TestTools.UnitTesting.Assert.IsTrue(_computer.IsCrewReady(crew));
        }

        [TestMethod]
        public void IsCrewReady_CrewWithTraitor_ReturnsFalse()
        {
            var crew = new List<string> { "Ivan", "Anna", "Предатель" };
            Microsoft.VisualStudio.TestTools.UnitTesting.Assert.IsFalse(_computer.IsCrewReady(crew));
        }

        [TestMethod]
        public void IsCrewReady_NullCrew_ThrowsException()
        {
            Microsoft.VisualStudio.TestTools.UnitTesting.Assert.ThrowsExactly<NullReferenceException>(() => _computer.IsCrewReady(null));
        }

        // ================= МЕТОД 6: SHIELD POWER =================
        [TestMethod]
        public void CalculateShieldPower_HighDamage_ReturnsZero()
        {
            // Урон больше, чем энергия щита. Щит не должен уходить в минус.
            int actual = _computer.CalculateShieldPower(50, 100);
            Microsoft.VisualStudio.TestTools.UnitTesting.Assert.AreEqual(0, actual);
        }

        [TestMethod]
        public void CalculateShieldPower_NegativeInput_ThrowsException()
        {
            Microsoft.VisualStudio.TestTools.UnitTesting.Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => _computer.CalculateShieldPower(-10, 5));
        }

        // ================= МЕТОД 7: CRITICAL SYSTEMS (Массивы) =================
        [TestMethod]
        public void GetCriticalSystems_MixedStatuses_ReturnsOnlyCritical()
        {
            double[] statuses = { 50.0, 10.0, 80.0, 5.0 };
            string[] actual = _computer.GetCriticalSystems(statuses);

            // Ожидаем, что критических систем 2 (System_1 и System_3)
            Microsoft.VisualStudio.TestTools.UnitTesting.Assert.AreEqual(2, actual.Length);
            Microsoft.VisualStudio.TestTools.UnitTesting.Assert.AreEqual("System_1", actual[0]);
            Microsoft.VisualStudio.TestTools.UnitTesting.Assert.AreEqual("System_3", actual[1]);
        }

        [TestMethod]
        public void GetCriticalSystems_EmptyArray_ThrowsException()
        {
            Microsoft.VisualStudio.TestTools.UnitTesting.Assert.ThrowsExactly<ArgumentException>(() => _computer.GetCriticalSystems(new double[0]));
        }

        // ================= МЕТОД 8: DISTANCE =================
        [TestMethod]
        public void CalculateDistance_ValidCoordinates_ReturnsCorrectDistance()
        {
            // Расстояние между (0,0) и (3,4) равно 5 (теорема Пифагора)
            double actual = _computer.CalculateDistance(0, 0, 3, 4);
            Microsoft.VisualStudio.TestTools.UnitTesting.Assert.AreEqual(5.0, actual, 0.01);
        }

        [TestMethod]
        public void GenerateAccessCode_EmptyName_ThrowsArgumentException()
        {
            Microsoft.VisualStudio.TestTools.UnitTesting.Assert.ThrowsExactly<ArgumentException>(
                () => _computer.GenerateAccessCode("   ", 2));
        }

        [TestMethod]
        public void IsCrewReady_TwoMembersNoTraitor_ReturnsFalse()
        {
            var crew = new List<string> { "Luky boy", "Girl" };
            Microsoft.VisualStudio.TestTools.UnitTesting.Assert.IsFalse(_computer.IsCrewReady(crew));
        }
    }
}