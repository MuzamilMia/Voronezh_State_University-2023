namespace Farm_O_False
{
    public enum AnimalType
    {
        Cow,    // Корова
        Chicken // Курица
    }

    public class Animal
    {
        public string Name { get; set; }
        public AnimalType Type { get; set; }
        public double MilkLiters { get; set; } // Для коровы
        public int EggsCount { get; set; }     // Для курицы
    }
}