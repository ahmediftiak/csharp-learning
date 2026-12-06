// ===== Module 1: Write Your First C# Code =====

Console.WriteLine("===== Module 1: Write Your First C# Code =====\n");
// Ask for the user's name
Console.Write("What is your name? ");
string name = Console.ReadLine();

// Ask for the user's age
Console.Write("How old are you? ");
string age = Console.ReadLine();

// Display a personalized message that includes both pieces of information
Console.WriteLine($"Hello, {name}! You are {age} years old.");

// ===== Module 2: Store data with variables in C# =====
Console.WriteLine("\n\n===== Module 2: Store data with variables in C# =====\n");
 // Declare variables using an explicit type

string favoriteFood = "pizza";

int slicesEaten = 3;

bool isHungry = false;

 // Declare a variable using var

var favoriteColor = "blue";

 // Display the values of your variables

Console.WriteLine($"Favorite food: {favoriteFood}");
Console.WriteLine($"Slices eaten: {slicesEaten}");
Console.WriteLine($"Is hungry: {isHungry}");
Console.WriteLine($"Favorite color: {favoriteColor}");

 // Reassign a variable to a new value

Console.WriteLine($"Slice eaten before dessert: {slicesEaten}");

slicesEaten = 5;

Console.WriteLine($"Slices eaten after dessert: {slicesEaten}");


// Collect the bill amount and tip percentage

decimal billAmount = 45.50m;
decimal tipPercent = 18.0m;

// Display the entered values

Console.WriteLine("Bill Details:");
Console.WriteLine($" Bill amount: ${billAmount}");
Console.WriteLine($" Tip percentage: {tipPercent}%");

// Calculate the tip and total

decimal tipAmount = billAmount * (tipPercent /100);
decimal totalAmount = billAmount + tipAmount;

// Display the results

Console.WriteLine($"\nTip amount:   ${tipAmount}");
Console.WriteLine($"Total amount: ${totalAmount}");



// =====Module 3: Add decision logic to your code in C# =====
Console.WriteLine("\n\n=====Module 3: Add decision logic to your code in C# =====\n");
// Roll the dice

Random dice = new Random();

int roll1 = dice.Next(1, 7);
int roll2 = dice.Next(1, 7);
int roll3 = dice.Next(1, 7);
int total = roll1 + roll2 + roll3;

// Display the roll and total

Console.WriteLine($"Dice roll: {roll1} + {roll2} + {roll3} = {total}");

// Award a bonus for doubles or triples

if ((roll1 == roll2) || (roll2 == roll3) || (roll1 == roll3))
{
    if ((roll1 == roll2) && (roll2 == roll3))
    {
        Console.WriteLine("You rolled triples! +6 bonus to total!");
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
    Console.WriteLine("You win a new car!");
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

// Generate a random number of days until expiration

Random random = new Random();
int daysUntilExpiration = random.Next(12);
int discountPercentage = 0;

// Display an expiration message based on the days remaining

if(daysUntilExpiration == 0)
{
    Console.WriteLine("Your subscription has expired.");
}
else if (daysUntilExpiration == 1)
{
    Console.WriteLine("Your subcription expires within a day:");
    discountPercentage = 20;
}
else if (daysUntilExpiration <= 5)
{
    Console.WriteLine($"Your subscription expries in {daysUntilExpiration} days");
    discountPercentage = 10;
}
else if (daysUntilExpiration <= 10)
{
    Console.WriteLine("Your subcriptiopn will expire soon. Renew now!");
}

// Display a discount message if a discount applies

if (discountPercentage > 0)
{
    Console.WriteLine($"Renew now and save {discountPercentage}%.");
}