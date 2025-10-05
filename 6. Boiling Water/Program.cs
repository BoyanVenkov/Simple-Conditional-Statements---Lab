//"The water is boiling" if the number > 100

// "The water is not hot enough" in all other cases

int temp = int.Parse(Console.ReadLine());

if (temp > 100)
{
    Console.WriteLine("The water is boiling");
}
else
{
    Console.WriteLine("The water is not hot enough");
}