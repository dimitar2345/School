namespace Vehicles;

public class Truck : Vehicle
{
    public Truck(double fuelQuantity, double litersPerKm, bool isSummer):base(fuelQuantity,litersPerKm)
    {
        if(isSummer)
        {
            litersPerKm+=0.9;
        }
    }
    public override void Drive(double km)
    {
        if (km * litersPerKm >= fuelQuantity)
        {
            System.Console.WriteLine($"Truck drove{km * litersPerKm}");
            fuelQuantity -=km * litersPerKm;
        }
        else
        {
            System.Console.WriteLine("Truck does not have enaugh fule");
        }
        System.Console.WriteLine($"Truck:{fuelQuantity.ToString("F2")}");
    }

    
    public override void Refule(double liters)
    {
        fuelQuantity += liters*95/100;
        System.Console.WriteLine($"Truck:{fuelQuantity.ToString("F2")}");
    }
}
