/* Common literal data types */

/*
    string: Text (multiple characters) Examples: "Hello", "Alice", "123 Main St"
    
    char: A single character Examples: 'a', 'z', '1'

    int: Whole numbers Examples: 42, -5, 1000
    
    decimal: Numbers with decimals Examples: 3.14, 99.99, -0.5

    bool: True or false Examples: true, false
*/


/* Using different literals */

// When using a literal value in your code C# needs to know what type it is
Console.WriteLine("Hello"); // string literal - uses double quotes
Console.WriteLine('H');     // char literal - uses single quote for ONE character
Console.WriteLine(42);      // int literal - just a number
Console.WriteLine(3.14);    // decimal literal - needs the decimal point
Console.WriteLine(true);    // bool literal - true or false


/* Why literals matter */

// Different data types are treated differently in C#. A string "42" is text and cannot be used for math but the integer 42 can
Console.WriteLine("42" + "1");  // Text concatenation: "421"
Console.WriteLine(42 + 1);      // Math: 43