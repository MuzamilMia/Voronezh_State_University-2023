namespace Farm_O_True
{
    public abstract class Animal
    {
        public string Name { get; set; }
        public abstract double CalculateProfit();
    }
}