
class Program
{
    static void Main()
    {
        string cup1 = "кофе";
        string cup2 = "чай";

        Console.WriteLine("До перестановки:");
        Console.WriteLine($"В первой чашке: {cup1}");
        Console.WriteLine($"Во второй чашке: {cup2}");

        
        string temp = cup1;
        cup1 = cup2;
        cup2 = temp;

        Console.WriteLine("\nПосле перестановки:");
        Console.WriteLine($"В первой чашке: {cup1}");
        Console.WriteLine($"Во второй чашке: {cup2}");

        Console.ReadLine();


    }
}