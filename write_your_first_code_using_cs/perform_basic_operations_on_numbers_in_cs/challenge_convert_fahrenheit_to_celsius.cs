// Store a Fahrenheit temperature
Console.Write("Enter a temperature in Fahrenheit: ");
decimal temperatureInFahrenheit = Convert.ToDecimal(Console.ReadLine());

// Convert it to Celsius
decimal temperatureInCelsius = (temperatureInFahrenheit - 32) * 5 / 9;

// Display the result
Console.WriteLine($"Temperature in Fahrenheit: {temperatureInFahrenheit}");
Console.WriteLine($"Temperature in Celsius: {temperatureInCelsius}");


/* Bonus Challenge: Convert it the other way around */
Console.Write("Enter a temperature in Celsius: ");
decimal celsius = Convert.ToDecimal(Console.ReadLine());

decimal fahrenheit = (celsius * 9 / 5) + 32;

Console.WriteLine($"Temperature in Celsius: {celsius}");
Console.WriteLine($"Temperature in Fahrenheit: {fahrenheit}");