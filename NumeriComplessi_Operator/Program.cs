namespace NumeriComplessi_Operator
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Complex c1 = new();
            Complex c2 = new();
            Complex cTot = new();

            c1 = Complex.Parse("5+3i");
            c2 = Complex.Parse("4+5I");
            cTot = c1 + c2;
            Console.WriteLine($"La somma dei numeri complessi è: {cTot.R} {cTot.I}i");

            cTot = c1 - c2;
            Console.WriteLine($"La sottrazione dei numeri complessi è: {cTot.R} {cTot.I}i");

            cTot = c1 * c2;
            Console.WriteLine($"La moltiplicazione dei numeri complessi è: {cTot.R} {cTot.I}i");

            cTot = c1 / c2;

            Console.WriteLine($"La divisione dei numeri complessi è: {cTot.R} {cTot.I}i");

            Console.WriteLine();

            c1 = Complex.Parse("3+7i");
            double c3 = double.Parse("5,3");
            cTot = c1 + c3;
            Console.WriteLine($"La somma del numero complesso e del reale è: {cTot.R} {cTot.I}i");

            cTot = c1 - c3;
            Console.WriteLine($"La sottrazione del numero complesso e del reale è: {cTot.R} {cTot.I}i");

            cTot = c1 * c3;
            Console.WriteLine($"La moltiplicazione del numero complesso e del reale è: {cTot.R} {cTot.I}i");

            cTot = c1 / c3;
            Console.WriteLine($"La divisione del numero complesso e del reale è: {cTot.R} {cTot.I}i");
        }
    }
}
