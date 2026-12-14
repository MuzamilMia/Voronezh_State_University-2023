namespace Auto_DP_True
{
    // ИСПРАВЛЕНИЕ: Абстракция. Теперь мы зависим от интерфейса, а не от конкретных машин.
    public interface IVehicle
    {
        string Model { get; set; }
        double FuelPer100Km { get; set; }

        // Метод только возвращает результат, ничего не печатая!
        double CalculateFuel(double distance);
    }
}