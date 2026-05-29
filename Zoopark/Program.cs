using Zoopark;

class Program
{
    static void Main(string[] args)
    {

        List<animal> animals = new List<animal>();
        animals.Add(new tiger("Тигр", 515));
        animals.Add(new dyatel("Дятел", 5));
        animals.Add(new krokodil("Крокодил", 5));
        animals.Add(new bobr("Бобр", 5));

        Console.WriteLine("\nВы начали кормить животных");
        foreach (var animal in animals) { animal.Eat(); }
        
        Console.WriteLine("\nВы начали выгуливать животных");
        foreach (var animal in animals) { animal.Fear(); }
    }
}