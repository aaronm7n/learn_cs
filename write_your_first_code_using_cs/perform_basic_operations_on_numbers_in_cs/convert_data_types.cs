/* Why conversion matters */

// Consider this common scenerio:
Console.Write("Enter your age: ");
string ageInput = Console.ReadLine();
int nextYear = ageInput + 1;        // ERROR! Can't add int to string
// To do math with user input, you need to convert the string to a number first


/* Convert methods */

// C# provides Convert methods to change values between data types:
/*
    Convert.ToInt32()   || Converts to int          Example: Convert.ToInt32("42")          Result: 42

    Convert.ToDecimal() || Converts to decimal      Example: Convert.ToDecimal("19.99")     Result: 19.99m

    Convert.ToDouble()  || Converts to double       Example: Convert.ToDouble("3.14")       Result: 3.14

    Convert.ToString()  || Converts to string       Example: Convert.ToString(42)           Result: 42
*/

// Here's how to fix the earlier scenario:
Console.Write("Enter your age: ");
string ageInput = Console.ReadLine();
int age = Convert.ToInt32(ageInput);
int nextYear = age + 1;
Console.WriteLine($"Next year you'll be {nextYear}");


/* Parse methods */

// Another way to convert strings to numbers is with the Parse methods:
int age = int.Parse("25");
decimal price = decimal.Parse("19.99");
double avergae = double.Parse("87.5");
// Both Convert.ToInt32() and int.Parse() do similar things, use whichever style you prefer.


/* Casting between numeric types */

// To convert between numeric types (like decimal to int), use a cast by placing the target type in parentheses:
decimal proce = 19.99m;
int wholePrice = (int)price;        // Cast to int: 19 (decimal dropped)
Console.WriteLine(wholePrice);      // Output: 19

// You can also cast to keep decimal precision during division:
int first = 7;
int second = 2;
decimal result = (decimal)first / (decimal)second;
Console.WriteLine(result);          // Output: 3.5


/* What happens with invalid conversions? */

// If you try to convert a value that can't be interpreted as a number, C# throws an error:
int number = Convert.ToInt32("hello");      //  ERROR!: Input string was not in a correct format