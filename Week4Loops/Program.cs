

Random rnd = new Random();

int myRandom;

for (int i = 0; i < 3; i++)
{
    myRandom = rnd.Next(1, 11);
    Console.WriteLine($"{i + 1}, {myRandom}");
}

//for (int i = 0; i < 3; i++) // i++ ==> i + i +
//{
//    Console.WriteLine($"{i++}. I will not skip Zoom classes");
//}
