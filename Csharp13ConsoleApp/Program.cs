// See https://aka.ms/new-console-template for more information
using Csharp13ConsoleApp;

Console.WriteLine("1.Params collections");

//PrintNumbersLegacy(1, 2, 3, 4, 5);
//var numbersList = new List<int> { 6, 7, 8 };
//PrintNumbersLegacy(numbersList.ToArray());
//static void PrintNumbersLegacy(params int[] numbers)
//{
//    Console.WriteLine("C# 12 (Array): " + string.Join(", ", numbers));
//}


PrintCollectionModern(new List<string> { "Apple", "Banana", "Orange" });
PrintCollectionModern("Cat", "Dog", "Fish");


// New in C# 13: params with a collection type
static void PrintCollectionModern<T>(params ICollection<T> items)
{
    Console.WriteLine($"C# 13 (Collection Type): {string.Join(", ", items)}");
}

Console.WriteLine(" 2. New lock type and semantics");

var resource = new MyResource();

for (int i = 0; i < 5; i++)
{
    new Thread(resource.UseResourceModern).Start();
}


Console.WriteLine("3. Implicit index access in object initializers");

//var timerLegacy = new CountdownTimer();
//timerLegacy.Buffer[timerLegacy.Buffer.Length - 1] = 0;
//timerLegacy.Buffer[timerLegacy.Buffer.Length - 2] = 1;

// C# 13: Using implicit index access in object initializers

var timerModern = new CountdownTimer
{
    Buffer = {
    [^1] = 0, // Last element
    [^2] = 1 , // Second to last element
    [^3] = 2,
    [^4] = 3,
    [^5] = 4,
    [^6] = 5,
    [^7] = 6,
    [^8] = 7,
    [^9] = 8,
    [^10] = 9
    }
};

Console.WriteLine("C# 13 Buffer (Last element using ^1): " + timerModern.Buffer[^1]);

Console.WriteLine("4. New escape sequence - \\e");

// C# 12 and earlier: Using \u001B or \x1B for ESCAPE character
//char escapeCharLegacy1 = '\u001B';
//char escapeCharLegacy2 = '\x1B';
//Console.WriteLine($"C# 12: ESCAPE (Unicode): {escapeCharLegacy1}");
//Console.WriteLine($"C# 12: ESCAPE (Hex): {escapeCharLegacy2}");

//Console.WriteLine($"C# 12: \u001B[31mRed Text\u001B[0m"); // Red text

// C# 13: Using the new \e escape sequence
char escapeCharModern = '\e'; //
Console.WriteLine($"C# 13: ESCAPE (New \\e): {escapeCharModern}");

Console.WriteLine($"C# 13: \e[31mRed Text with \\e\e[0m"); // Red text


