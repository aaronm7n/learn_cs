/* Common numeric types */

/*
    Integer: int        || Whole numbers (positive or negative)
        Examples: 42, -7, 1000

    Decimal: decimal    || Precise decimal numbers, great for money
        Examples: 19.99m, 3.14m

    Double: double      || Larger decimal numbers, common for calculations
        Examples: 3.14, 2.71828

    // NOTE: When your write a decimal literal, C# assumes its a double by default. To create a decimal literal add the letter m at the end: 19.99m
*/


/* Declaring numeric variables */

int score = 95;
decimal price = 19.99m;
double average = 87.5;


/* C# is strongly typed */

// Unlike some other languages, C# is a strongly typed language. That means once you declare a variable as a certain type, it can only hold that type of value:
int count = 10;
count = "ten";      // ERROR! Can't assign a string to an int
// This might seem strict, but it helps cath mistakes early and makes your code more predictable.


/* Why the type matters */

// The data type affects how C# performs calculations:
int a = 7;
int b = 2;
Console.WriteLine(a / b);       // Output: 3 (integer division truncates)

decimal c = 7m;
decimal d = 2m;
Console.WriteLine(c / d);       // Output: 3.5 (keeps the decimal)
// When both values are integers, C# performs integer division and drops the decimal portion. To keep the decimal precision,
// you need to use a decimal type.