# Learn C#
Learning the basics of C# through Microsoft Learn and freecodecamps Learn C# collection.

Link: https://learn.microsoft.com/en-us/collections/yz26f8y64n7k07?WT.mc_id=dotnet-35129-website

## Lesson 1: Write your first code using C#
### Module 1: Write your first C# code
#### What I accomplished:
- Displayed output to the console using Console.WriteLine() and Console.Write()
- Accepted User input using Console.ReadLine() and stored it in variables
- Maniputlated strings using cncatenation, string interpolation, and string methods
- Built programs that interact with users and display personalized messages

#### Key concepts to remember
- Console.WriteLine() prints text and adds a line break
- Console.Write() prints text without adding a line break
- Consoloe.ReadLine() pauses your program and waits for user input (always returns a string)
- String interpolation with $"..." makes it easy to combine text variables
- String methods like .ToUpper(), .ToLower(), and .Replace() let you modify text
- Escape characters like \n and \t control formatting
- Always end statements with a semicolon (;)
- Text must be enclosed in double quotes (")

### Module 2: Store data with variables in C#
#### What I accomplished:
- Created literal calues of different data types
- Declared and intitialized variables
- Assigned values to variables and retrieve them later
- Combined variables with literal text in formatted messages
- Used var for implicit typing when appropriate

#### Key concepts to remember:
- Literals are hard-coded values (like "hello", 42, or 3.14)
- Variables are containers that store values and can change
- Different data types serve different purposes: string, int, decimal, bool, char
- Variables must be declared witha  type before you can use them
- You assign values using the = operator (right to left)
- Variable names should be descriptive and use camelCase
- The var keyword lets the compiler infer the type from the value

### Module 3: Perform basic operations on numbers in C#
#### What I accomplished:
- Chose the right data types for my calculations
- Performed arithmetic operations on numeric variables
- Converted user input from strings to numbers
- Built interactive programs that calculate real results

#### Key concepts to remember:
- Numeric data types - int for whole numbers, decimal for precise decimals (like money), double for genreal decimal calculations
- Arithmetic operators - +, =, *, /, and % for basic math
- Order of operations - C# follows PEMDAS; use parentheses to control it
- Compound assignment - +=, -=, *=, /= for updating a variable
- Increment and decrement - ++ and -- for adding or subtracting 1
- Type conversion - Convert.ToInt32(), Convert.ToDecimal(), cast like (int) and (decimal)
- User input conversion - always convert Console.ReadLine() values before using them for math

### Module 4: Add decision logic to your code in C#
#### What I accomplished:
- Used Boolean expressions and comparison operators to evaluate conditions, if, else if, and else statements to control which code runs
- Used logical operators (&&, ||, !) to combine multiple conditions

#### Key concepts to remember:
- if statements evaluate a statement to be true or false and if true will execute the code inside of the statement
- if else statements are used to chain if statements and control code flow
- && is used to evaluate if 2 things are true and if they are will return true
- || is used to evaluate if 1 of 2 things are true and if one is will return true
- ! is used to flip the value of a Boolean

## Lesson 2: Create and run simple C# console applications
### Module 1: Repeat actions with loops in C#
#### What I accomplished:
- Used loops to repeat actions in C#

#### Key concepts to remember:
- Use for loops to repeat an action a known number of times
- Use while loops to repeat until a condition changes
- Use do-while loops to gurantee that a block of code runs at least once
- Use break to exit a loop early
- Use continue to skip the individual iterations of a loop

### Module 2: Organize data with arrays and lists in C#
#### What I accomplished:
- Learned how to organize related data using C#'s two most fundamental collection types

#### Key concepts to remember:
- Use arrays to store a fixed-size sequence of items and access them by index
- Use List< > to store a resizable sequence of items and add, remove, or update them as your program runs