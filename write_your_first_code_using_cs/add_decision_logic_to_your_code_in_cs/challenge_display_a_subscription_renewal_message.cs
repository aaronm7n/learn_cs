// Generate a random number of days until expiration
Random random = new Random();
int daysUntilExpiration = random.Next(12);
int discountPrecentage = 0;

// Display an expiration message based on the days remaining
if (daysUntilExpiration == 0)
{
    Console.WriteLine("Your subscription has expired.");
    discountPrecentage = 30;
}
else if (daysUntilExpiration == 1)
{
    Console.WriteLine("Your subscription expires within a day!");
    discountPrecentage = 20;
}
else if (daysUntilExpiration <= 5)
{
    Console.WriteLine($"Your subscription expires in {daysUntilExpiration} days.");
    discountPrecentage = 10;
}
else if (daysUntilExpiration <= 10)
{
    Console.WriteLine("Your subscription will expire soon. Renew now!");
}

// Display a discount message if a discount applies
if (discountPrecentage > 0)
{
    Console.WriteLine($"Renew now and save {discountPrecentage}%");
}