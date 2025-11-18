using System;
using System.Diagnostics.CodeAnalysis;

namespace Raspored
{
    [ExcludeFromCodeCoverage]
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Raspored raspored = new Raspored();
            UserInterface ui = new UserInterface(raspored);
            ui.Pokreni();
        }
    }
}
