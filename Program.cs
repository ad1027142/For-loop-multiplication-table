// Make a variable for if running
using System.Formats.Asn1;
int o = 1;
int column = 0;
// While within the right row
for (int i = 1; i <= 12; i++)
{       // While within the right column
        while (column <= 11)
        {
            column++;
            o = i * column;
            // If single or double or trible digit, changes spacing
            if (o >= 100)
        {
            Console.Write($"|{o}|");
        }
        else if (100 > o && o >= 10)
        {
            Console.Write($"| {o}|");
        }
        else if (10 > o)
        {
            Console.Write($"| {o} |");
        }
        }
        // Make new line
        Console.WriteLine();
        Console.WriteLine("------------------------------------------------------------");
        column = 0;
    }