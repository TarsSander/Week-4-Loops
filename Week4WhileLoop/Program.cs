

Random rnd= new Random();
int cpuRandom = rnd.Next(1, 5);

bool loopActive = true;

int numberOfTries = 0;

while (numberOfTries < 3)
{
    Console.WriteLine("Try to guess the number");
    int userGuess = Convert.ToInt32(Console.ReadLine());
    numberOfTries++;
    if(userGuess == cpuRandom)
    {
        Console.WriteLine("You won!");
        loopActive = false;

    }


}
Console.WriteLine($"Number of tries: {numberOfTries}");
Console.WriteLine("Have a nice day!");