/* Arithmetic operators */

// C# uses standard symbols for basic math:
/*
    + || Addition               Example: 10 + 3     Result: 13

    - || Subtraction            Example: 10 - 3     Result: 7

    * || Multiplication         Example: 10 * 3     Result: 30

    / || Division               Example: 10 / 3     Result: 3 (integer division)

    % || Modulus (remainder)    Example: 10 % 3     Result: 1
*/


/* Understanding modulus (%) */

// The modulus operator % returns whatever is left over after diviosion. It's useful for checking whether a number divides evenly:
Console.WriteLine(10 % 2);      // Output: 0 (10 is even)
Console.WriteLine(11 % 2);      // Output: 1 (11 is odd)


/* Order of operations */

// C# follows standard math order of operations (PEMDAS): Parentheses, then Mi=ultiplication/Division, then Addition/Subtraction. Use parentheses to control the order:
int standard = 2 + 3 * 4;       // Multiplication first: 14
int forced = (2 + 3) * 4;       // Parentheses first: 20


/* Compound assignment operators */

// A common pattern is updating a variable using its own value, like adding to a scor or subtracting from a balance. C# has shorthand operator for this:
int score = 50;
score = score + 10;     // Standard way: score is 60
score += 10;            // Shorthand: score is 70

// The same shorthand works for other operators:
/*
    += || Add and assign        Example: x += 5   Result (starting at 10): 15

    -= || Subtract and assign   Example: x -= 5   Result (starting at 10): 5

    *= || Multiply and assign   Example: x *= 5   Result (starting at 10): 50

    /= || Divide and assign     Example: x /= 5   Result (starting at 10): 2
*/


/* Increment and decrement operators */

// For adding or subtracting 1, C# has even shorter operators: ++ and --:
int count = 5;
count++;                    // Same as count = count + 1
Console.WriteLine(count);   // Output: 6

count--;                    // Same as count = count - 1
Console.WriteLine(count);   // Output: 5


/* Position matters: pre-increment vs. post-increment */

// The ++ and -- operators behave differently depending on whether they appear before or after the variable:
//      Post-increment (value++): Uses the current value first, then increments
//      Pre-increment  (++value): Increments first, then uses the new value
int a = 5;
Console.WriteLine(a++);     // Output: 5 (uses old value, then increments)
Console.WriteLine(a);       // Output: 6 (a was incremented)

int b = 5;
Console.WriteLine(++b);     // Output: 6 (increments first, then uses new value)
Console.WriteLine(b);       // Output: 6
// The same rule applies to -- (decrement)


/* Division with integers vs. decimals */

// When you divide two integers, C# truncates (drops) the decimal portion:
int result = 7 / 2;
Console.WriteLine(result);      // Output: 3 (not 3.5)

// To keep the decimal point, at least one of the numbers must be a deciaml type:
decimal result = 7m / 2m;
Console.WriteLine(result);      // Output: 3.5