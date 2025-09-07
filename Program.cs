internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("Hello, World!");
        float celsius = 30;
        Console.WriteLine("Celsius = " + celsius);
        float farenheit = (float)((celsius * 1.8) + 32);
        Console.WriteLine("Farenheit = " + farenheit);
        farenheit = 40;
        Console.WriteLine("Farenheit = " + farenheit);
        celsius = (float)((farenheit - 32) * 0.5556);
        Console.WriteLine("Celsius = " + celsius);

    }
}