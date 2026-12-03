namespace Vehicles;

public static class Helper
{
    public static string[] Read()
    {
        string[] result = Console.ReadLine().Split(" ").ToArray();
        return result;
    }
    public static dynamic Parser(string text,string type)
    {
        if(type == "int")
        {
            int result;
            if(int.TryParse(text,out result) && result > 0)
            {
                return (int)result;
            }
        }
        else
        {
            double result;
            if(double.TryParse(text,out result) && result > 0)
            {
                return (double)result;
            }
        }
        return -1;
    } 
}
