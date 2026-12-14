// Roll the dice
Random dice = new Random(); // Creates a random number generator

int roll1 = dice.Next(1, 21); // Returns a random whole number from 1 up to, but not including 7
int roll2 = dice.Next(1, 21);
int roll3 = dice.Next(1, 21);
int total = roll1 + roll2 + roll3;

// Display the roll and total
Console.WriteLine($"Dice roll: {roll1} + {roll2} + {roll3} = {total}");

// Award a bonus for doubles or triples
if ((roll1 == roll2) || (roll2 == roll3) || (roll1 == roll3)) // Checks to see if at least two of the dice rolls are the same
{
    if ((roll1 == roll2) && (roll2 == roll3)) // Checks to see if all dice rolls are the same
    {
        Console.WriteLine("You rolled triplets! +6 bonus to total!");
        total += 6;
    }
    else
    {
        Console.WriteLine("You rolled doubles! +2 bonus to total!");
        total += 2;
    }
}

// Display the final result
if (total >= 16)
{
    Console.WriteLine("You win a new care!");
}
else if (total >= 10)
{
    Console.WriteLine("You win a new laptop!");
}
else if (total == 7)
{
    Console.WriteLine("You win a trip for two!");
}
else
{
    Console.WriteLine("You win a kitten!");
}