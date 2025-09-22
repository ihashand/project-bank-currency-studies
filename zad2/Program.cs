using System;

namespace zad2
{
    class Program
    {
        public static void Main(string[] args)
        {
            Bank bank = new Bank();
            bool result = true;
            int balance = 0;

            Console.WriteLine("Ustal limit debetu: ");
            int debetLimit = int.Parse(Console.ReadLine());

            do
            {
                int operationValue = 0;
                string operationType = bank.MenuOptions(ref balance);
                switch (operationType)
                {
                    case "a":
                        Console.WriteLine("Wprowadź kwotę uznania: ");
                        operationValue = int.Parse(Console.ReadLine());
                        break;

                    case "b":
                        Console.WriteLine("Wprowadź kwotę obciazenia: ");
                        operationValue = int.Parse(Console.ReadLine());
                        break;

                    case "c":
                        Console.WriteLine("Wprowadź kwotę przelewu: ");
                        operationValue = int.Parse(Console.ReadLine());
                        break;

                    case "d":
                        System.Environment.Exit(0);
                        break;

                    default:
                        Console.WriteLine("błędny wybór!");
                        break;
                }
                result = bank.BankOperation(operationValue, operationType, ref debetLimit, ref balance);
            }
            while (result == true);
        }
    }
}
