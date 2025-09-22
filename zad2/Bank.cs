using System;

namespace zad2
{
    public partial class Bank
    {
        /// <summary>
        /// Just display info about options in menu.
        /// </summary>
        /// <param name="balance">Balance of our account</param>
        /// <returns></returns>
        public string MenuOptions(ref int balance)
        {
            Console.WriteLine("Stan konta: " + balance);
            Console.WriteLine("Wpisz co chcesz zrobić:");
            Console.WriteLine("a - uznanie na koncie");
            Console.WriteLine("b - potrącenie na koncie");
            Console.WriteLine("c - przelew walutowy");
            Console.WriteLine("d - aby wyjść");
            string a = Console.ReadLine();
            Console.Clear();
            return a;
        }

        /// <summary>
        /// All bank operations in one with veriables
        /// </summary>
        /// <param name="operationValue">Amount adding to account</param>
        /// <param name="operationType">Choice of operation, add, minus or exit</param>
        /// <param name="debetLimit">Set debet limit</param>
        /// <param name="balance">Balance of our account</param>
        /// <returns></returns>
        public bool BankOperation(int operationValue, string operationType, ref int debetLimit, ref int balance)
        {
            switch (operationType)
            {
                case "a":

                    balance += operationValue;
                    break;

                case "b":

                    if (balance >= operationValue)
                    {
                        balance -= operationValue;
                    }
                    else
                    {
                        if (debetLimit == 0)
                        {
                            Console.WriteLine("\r\nError - nie ma możliwości debetu\r\n");
                        }
                        else
                        {
                            if (operationValue > debetLimit)
                            {
                                Console.WriteLine("\r\nError - nie ma możliwości debetu\r\n");
                            }
                            else
                            {
                                balance -= operationValue;
                                debetLimit -= operationValue;
                                DisplayInfo(debetLimit, balance, operationValue);
                            }
                        }
                    }
                    break;

                case "c":

                    Kantor kantor = new Kantor();
                    Console.WriteLine("Podaj rodzaj przelewu: \r\n1 - przelew wychodzący \r\n2 - przelew przychodzący");
                    string transferType = Console.ReadLine();

                    if (transferType == "1")
                    {
                        OutgoingTransfer(operationValue, kantor, ref balance, debetLimit);
                    }
                    else
                    {
                        IncomingTransfer(operationValue, kantor, ref balance);
                    }
                    break;

                case "d":

                    System.Environment.Exit(0);
                    break;

                default:

                    Console.WriteLine("błędny wybór!");
                    break;
            }

            return true;
        }

        private static void OutgoingTransfer(int addAmount, Kantor kantor, ref int balance, int debetLimit)
        {
            Console.WriteLine("Proszę wybrać walute przelewu: \r\nDolar - 1\r\nEuro - 2\r\nFunt - 3\r\n");
            string currencyType = Console.ReadLine();
            if (currencyType == "1")
            {
                int actualDolarCurrency = kantor.getDolar();
                int afterKantorBalance = addAmount / actualDolarCurrency;
                if (balance - addAmount < 0 - debetLimit)
                {
                    Console.WriteLine("\r\nError - nie ma możliwości debetu\r\n");
                }
                else
                {
                    DisplayCurrencyInfo(addAmount, actualDolarCurrency, afterKantorBalance);
                    balance -= addAmount;
                }
            }
            else if (currencyType == "2")
            {
                int actualEuroCurrency = kantor.getEuro();
                int afterKantorBalance = addAmount / actualEuroCurrency;
                if (balance - addAmount < 0 - debetLimit)
                {
                    Console.WriteLine("\r\nError - nie ma możliwości debetu\r\n");
                }
                else
                {
                    DisplayCurrencyInfo(addAmount, actualEuroCurrency, afterKantorBalance);
                    balance -= addAmount;
                }
            }
            else if (currencyType == "3")
            {
                int actualFuntCurrency = kantor.getFunt();
                int afterKantorBalance = addAmount / actualFuntCurrency;
                if (balance - addAmount < 0 - debetLimit)
                {
                    Console.WriteLine("\r\nError - nie ma możliwości debetu\r\n");
                }
                else
                {
                    DisplayCurrencyInfo(addAmount, actualFuntCurrency, afterKantorBalance);
                    balance -= addAmount;
                } 
            }
            else
            {
                Console.WriteLine("\r\nError - nie ma możliwości debetu\r\n");
            }
        }

        private static void IncomingTransfer(int addAmount, Kantor kantor, ref int balance)
        {
            Console.WriteLine("Proszę wybrać walute przelewu: \r\nDolar - 1\r\nEuro - 2\r\nFunt - 3\r\n");
            string currencyType = Console.ReadLine();
            if (currencyType == "1")
            {
                int actualDolarCurrency = kantor.getDolar();
                int afterKantorBalance = addAmount / actualDolarCurrency;
                DisplayCurrencyInfo(addAmount, actualDolarCurrency, afterKantorBalance);
                balance += afterKantorBalance;
            }
            else if (currencyType == "2")
            {
                int actualEuroCurrency = kantor.getEuro();
                int afterKantorBalance = addAmount / actualEuroCurrency;
                DisplayCurrencyInfo(addAmount, actualEuroCurrency, afterKantorBalance);
                balance += addAmount;
            }
            else if (currencyType == "3")
            {
                int actualFuntCurrency = kantor.getFunt();
                int afterKantorBalance = addAmount / actualFuntCurrency;
                DisplayCurrencyInfo(addAmount, actualFuntCurrency, afterKantorBalance);
                balance += addAmount;
            }
            else
            {
                Console.WriteLine("\r\nError - nie ma możliwości debetu\r\n");
            }
        }

        private static void DisplayCurrencyInfo(int addAmount, int actualDolarCurrency, int afterKantorBalance)
        {
            Console.Clear();
            Console.WriteLine("\r\nAktualny kurs: " + actualDolarCurrency +
                "\r\nKwota do przewalutowania: " + addAmount + "\r\nKwota po przewalutowywaniu: " + afterKantorBalance + "\r\n\r\n");
        }

        private void DisplayInfo(int debetLimit, int amount, int b)
        {
            Console.WriteLine("\r\n\r\nLimit debetu: " + debetLimit + " PLN");
            Console.WriteLine("Stan konta: " + amount + " PLN");
            Console.WriteLine("Kwota która miała zostać potrącona: " + b + " PLN\r\n\r\n");
        }
    }
}