namespace Farm_O_True
{
    public class Cow : Animal
    {
        public double MilkLiters { get; set; }
        public override double CalculateProfit() => MilkLiters * 50;
    }
}