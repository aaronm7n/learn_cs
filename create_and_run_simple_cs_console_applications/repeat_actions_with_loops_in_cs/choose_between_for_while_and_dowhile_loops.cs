/* The for loop (known number of repetitions) */

// Use a for loop when you want to repeat an action a known number of times.

// A for loop has three parts, seperated by semicolons: a starting value, a condition, and an update step.
for (int i = 0; i < 5; i++)
{
    Console.WriteLine(i);
}
/*
    Output:
    0
    1
    2
    3
    4
*/
// The loop starts with i set to 0. Before each pass, C# checks whether i < 5. If it's true, the loop body runs, then i++
// increases i by 1. Once i reaches 5, the consition becomes false, and the loop stops. This loop runs exaclty 5 times.


/* The while loop */

// Use a while loop when you want to repeat something as long as a condition remains true. Choose this loop when you
// don't know how many times you'll need to repeat the action ahead of time.
int health = 3;

while (health > 0)
{
    Console.WriteLine($"Player is alive. Health: {health}");
    health--;
}
/*
    Output:
    Player is alive. Health: 3
    Player is alive. Health: 2
    Player is alive. Health: 1
*/


/* Avoid infinite loops */

// A while loop checks its condition before each iteration. If the condition is always true, the loop never stops. This behavior
// is called an infinite loop, and it freezes your program.

// Always make sure your code updates the condition so it eventually becomes false


/* The do-while loop */

// Use a do-while loop when you need the loop body to run at least once, no matter what the condition is. Unlike for and while, a do-while loop
// checks its condition after the body runs.
int attempts = 0;

do
{
    attempts++;
    Console.WriteLine($"Attempt number {attempts}");
}
while (attempts < 3);
/*
    Output:
    Attempt number 1
    Attempt number 2
    Attempt number 3
*/