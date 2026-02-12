namespace Sparegrisen
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Indtast det beløb du vil indsætte på din konto: ");
            string moneyStr = Console.ReadLine().ToLower();
            double moneyDbl = Convert.ToDouble(moneyStr);

            Console.WriteLine("Hvilken rente tilbyder din bank?");
            string interestStr = Console.ReadLine();
            double interestrateDbl = (Convert.ToDouble(interestStr))/100;

            Console.WriteLine("Hvor mange år vil du lade pengene stå?");
            string yearsStr = Console.ReadLine().ToLower();
            double yearsDbl = Convert.ToDouble(yearsStr);

            /*double moneyAfter = moneyDbl * Math.Pow((1 + interestrateDbl), yearsDbl);
            Console.WriteLine($"Dit indestående i banken efter {yearsDbl} år vil være: {moneyAfter}");*/

            for(int i=0; i<=yearsDbl; i++)
            {
                double moneyAfter = moneyDbl * Math.Pow((1 + interestrateDbl), i);
                Console.WriteLine($"{moneyAfter}");}


        }
    }
}
