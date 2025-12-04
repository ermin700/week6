Random random = new Random();
string? playAgain = "y";

System.Console.WriteLine("Welcome to Guess the Number!");

while (playAgain?.ToLower() == "y")
{
    int numberToGuess = random.Next(1, 21);

    int[] pastGuesses = new int[5]; // Array to store up to 5 guesses
    int guess = 0;
    int attempt = 0;

    System.Console.WriteLine("I am thinking of a number between 1 and 20.");

    while (guess != numberToGuess && attempt < pastGuesses.Length)
    {
        System.Console.Write("Enter your guess: ");
        string? input = System.Console.ReadLine();

        if (string.IsNullOrEmpty(input))
        {
            System.Console.WriteLine("Please enter a number.");
            continue;
        }

        guess = int.Parse(input);
        pastGuesses[attempt] = guess; // store guess in array
        attempt++;

        string result = CheckGuess(guess, numberToGuess); // call method
        System.Console.WriteLine(result);
    }

    System.Console.WriteLine("Your guesses were:");
    foreach (int g in pastGuesses)
    {
        if (g != 0) // ignore empty entries
            System.Console.Write(g + " ");
    }
    System.Console.WriteLine();

    System.Console.Write("Do you want to play again? (y/n): ");
    playAgain = System.Console.ReadLine();
}

System.Console.WriteLine("Thanks for playing!");

// Method that accepts a guess and target, returns a string message
string CheckGuess(int guess, int target)
{
    if (guess > target)
    {
        return "Too high!";
    }
    else if (guess < target)
    {
        return "Too low!";
    }
    else
    {
        return "Correct! You guessed the number!";
    }
}
