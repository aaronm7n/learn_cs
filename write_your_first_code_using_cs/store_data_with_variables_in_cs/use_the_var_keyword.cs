/* Using the var keyword */

// When you assign a value to a var variable, C# automatically determines its data type based on the assigned value:
var name = "Aaron"; // C# sees a string, so name is a string
var age = 24;       // C# sees a whole number, so age is an int
var price = 19.99;  // C# sees a decimal, so pricew is double

// This si equivelent to this:
string name = "Aaron";
int age = 24;
double price = 19.99;


/* When to use var */

// You should use var when:
/*
    The type is obvious from the value (like var count  = 5; clearly creates an int)
    
    It makes your code easier to read

    You're working with complex types
*/

// You should use explicit types when:
/*
    You want to be extra clear about what type something is

    You're just starting out (it helps you learn the data types)
*/


/* Important: var is still typed */

// Don't think of var as "any type." Once C# determines the type, that variable is locked to that type:
var count = 10;     // count is an int
count = "five";     // ERROR! Can't assign a string to an int variable