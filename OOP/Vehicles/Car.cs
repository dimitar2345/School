namespace Vehicles;

public class Car : Vehicle
{
    public Car(double fuelQuantity, double litersPerKm, bool isSummer):base(fuelQuantity,litersPerKm)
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
            System.Console.WriteLine($"Car drove{km * litersPerKm}");
            fuelQuantity -=km * litersPerKm;
        }
        else
        {
            System.Console.WriteLine("Car does not have enaugh fule");
        }
        System.Console.WriteLine($"Car:{fuelQuantity.ToString("F2")}");
    }

    
    public override void Refule(double liters)
    {
        fuelQuantity += liters;
        System.Console.WriteLine($"Car:{fuelQuantity.ToString("F2")}");
    }

}
