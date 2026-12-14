/* Boolean expressions */

// A Boolean expression is any code that evaluates to true or false. The bool data type stroes exactly one of these two values:
bool isGameOver = true;
bool isWinner = false;


/* Comparison operators */

// Comparison operators compare two values and produce a Boolean result:
/*
    == | Equal to                   Example: 5 == 5     Result: true

    != | Not equal to               Example: 5 != 3     Result: true

    >  | Greater than               Example: 10 > 3     Result: true

    <  | Less than                  Example: 3 < 10     Result: true

    >= | Greater than or equal to   Example: 5 >= 5     Result: true

    <= | Less than or equal to      Example: 4 <= 3     Result: false

    * NOTE: Don't confuse the equality operator (==) with the assignment operator (=). Use == to compare two values, and = to assign a value to a variable *
*/


/* The if statement */

// An if statement runs a block of code only when its Boolean expression is true. The block of code is defined by curly braces { }:
int total = 17;

if (total >= 15)
{
    Console.WriteLine("You win!");
}
// If the expression total >= 15 is false, C# skips the code block entirely and continues with the next line.