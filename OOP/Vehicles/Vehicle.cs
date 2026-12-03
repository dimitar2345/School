namespace Vehicles;

public abstract class Vehicle
{
    protected double fuelQuantity;
    protected double litersPerKm;

    public Vehicle(double fuelQuantity, double litersPerKm)
    {
        this.fuelQuantity = fuelQuantity;
        this.litersPerKm = litersPerKm;
        
    }

    public abstract void Drive(double km);
    public abstract void Refule(double liters);
    
}
