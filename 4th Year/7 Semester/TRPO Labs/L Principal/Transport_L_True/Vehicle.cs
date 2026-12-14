namespace Transport_L_True
{
    // Базовый класс БЕЗ метода Float. Он только знает имя и топливо.
    public abstract class Vehicle
    {
        public string Name { get; set; }
        public double FuelAmount { get; set; }
    }
}