/* Declaring a variable */

// To create a variable, you declare its data type and give it a name:
string name;
// This creates a variable called name that can only hold string values.
// Once you declare a variable with a type, it can never hold a different type.


/* Assigning a value */

// To put a value into a variable, use the assignment operator (=):
string name2;
name2 = "Aaron";
// Assignment flows from right to left: the value on the right ("aaron") gets stored int the variable on the left (name2)

// You can declare and assign in one line like so:
string name3 = "Aaron";
int age = 24;
decimal temperature = 39.2;
bool isRaining = false;


/* Using your varaibles */

// Once you've assigned a value, you can use tghe variable anywhere you'd use the literal:
string greeting = "Hello";
Console.WriteLine(greeting);            // Output: Hello

int messageCount = 5;                   
Console.WriteLine(messageCount + 1);    // Output: 6


/* Variable naming */

// Keep these conventions in mind when naming variables:
/*
    Use camelCase: Start with a lowercase letter, then capatalize the first letter of each subsequent word after that
        Example: firstName, totalPrice, isActive
    
    Use descriptive names that clearly show what the variable holds
        Example: userName instead of u

    Use full words, not abbreviations
        Example: name instead of nm
*/