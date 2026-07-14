Console.WriteLine("Welcome to How Cold is it Really?!");
Console.WriteLine();
Console.WriteLine("Please enter your temperature in degrees Farenheit: ");
int temperature = Convert.ToInt32(Console.ReadLine());
CheckTemperature(temperature);


void CheckTemperature(int temperature)
{

    switch (temperature)
    {
        case <= 10:
            Console.WriteLine("Freezing weather");
            break;
        case <= 20:
            Console.WriteLine("Very Cold weather");
            break;
        case <= 35:
            Console.WriteLine("Cold weather");
            break;
        case <= 50:
            Console.WriteLine("Normal in weather");
            break;
        case <= 65:
            Console.WriteLine("It's hot");
            break;
        case <= 80:
            Console.WriteLine("It's very hot");
            break;

    }
}

