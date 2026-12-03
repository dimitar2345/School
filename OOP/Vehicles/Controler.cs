namespace Vehicles;

public class Controler
{
    Random rand = new Random();
    private Car car;
    private Truck truck;

    public Controler()
    {
        for (int i = 0; i < 2; i++)
        {
            string[] input;
            do
            {
                input = Helper.Read();
            } while (input.Length != 3);

            if (input[0].ToLower() == "car")
            {
                int num = rand.Next(0, 1);
                car = new Car(Helper.Parser(input[1], "double"), Helper.Parser(input[2], "double"), num == 1 ? true : false);
            }
            else
            {
                int num = rand.Next(0, 1);
                truck = new Truck(Helper.Parser(input[1], "double"), Helper.Parser(input[2], "double"), num == 1 ? true : false);
            }
        }
        System.Console.WriteLine("here");
        int countInput;
        do
        {
            countInput = Helper.Parser(Console.ReadLine(), "int");
        } while (countInput <= 0);

        string[] command;
        bool hasError;
        for (int i = 0; i < countInput; i++)
        {
            hasError = false;
            command = Helper.Read();
            if (command.Length != 3)
            {
                hasError = true;
                goto Error;
            }
            if (command[0].ToLower() == "drive")
            {
                if (command[1].ToLower() == "car")
                {
                    car.Drive(Helper.Parser(command[2],"double"));
                }
                else if (command[1].ToLower() == "truck")
                {
                    truck.Drive(Helper.Parser(command[2],"double"));
                }
                else
                {
                    hasError = true;
                    goto Error;
                }
            }
            else if (command[0].ToLower() == "refule")
            {
                if (command[1].ToLower() == "car")
                {
                    car.Refule(Helper.Parser(command[2],"double"));
                }
                else if (command[1].ToLower() == "truck")
                {
                    truck.Refule(Helper.Parser(command[2],"double"));
                }
                else
                {
                    hasError = true;
                    goto Error;
                }
            }
            else
            {
                hasError = true;
                goto Error;
            }
        Error:
            if (hasError)
            {
                System.Console.WriteLine("Error try again");
                i--;
            }
        }

    }
}
