/* Define a method */

// You define a method with a return type, a name, and parentheses. Use void when the method doesn't return a value
// The braces beneath make up the body.
void Greet()
{
    Console.WriteLine("Hello, world!");
}

Greet(); // Output: Hello, world!
// Method names use PascalCase by convention, and should describe what the method does.


/* Adding parameters */

// Parameters are named inputs lsited inside the parentheses, each with its own type. They let you pass information into the method each time you call it.
void Greet(string name)
{
    Console.WriteLine($"Hello, {name}!");
}

Greet("Aaron"); // Output: Hello, Aaron!
Greet("Joe");   // Output: Hello, Joe!

// You can define multiple parameters by seperating them with commas.
void Greet(string name, string greeting)
{
    Console.WriteLine($"{greeting}, {name}!");
}

Greet("Aaron", "Hi"); // Output: Hi, Aaron!


/* Optional parameters with default values */

// You can give a parameter a default value by assigning it with = in the method definition. If the caller doesn't provide that
// argument, the default is used.
void Greet(string name, string greeting = "Hello")
{
    Console.WriteLine($"{greeting}, {name}!");
}

Greet("Aaron");             // Output: Hello, Aaron!
Greet("Aaron", "Welcome");  // Output: Welcome, Aaron!


/* Named arguments */

// You can also pass arguments by name, which makes your code easier to read, especially when a method has several parameters.
Greet(name: "Aaron", greeting: "Welcome");
// Named arguments can appear in any order, but any positional argumetns must still come first.