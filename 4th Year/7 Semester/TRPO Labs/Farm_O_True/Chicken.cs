namespace Farm_O_True
{
    public class Chicken : Animal
    {
        public int EggsCount { get; set; }
        public override double CalculateProfit() => EggsCount * 10;
    }
}