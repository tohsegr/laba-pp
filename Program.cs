using System;

namespace CreditCalculatorLab
{
    public struct CreditCalculation
    {
        public double Amount;
        public double Rate;
        public int TermMonths;
        public string Type;
        public double MonthlyPayment;
        public double Overpayment;

        public CreditCalculation(double amount, double rate, int months, string type, double payment, double overpay)
        {
            Amount = amount;
            Rate = rate;
            TermMonths = months;
            Type = type;
            MonthlyPayment = payment;
            Overpayment = overpay;
        }

        public void Print()
        {
            Console.WriteLine($"Сумма: {Amount} \n Срок: {TermMonths} мес. \n Ставка: {Rate}% \n Переплата: {Overpayment} \n {Type}");
        }
    }

    class Program
    {
        private static CreditCalculation[] history = new CreditCalculation[12];
        private static int historyCount = 0;

        static void CalculateNewCredit()
        {
            Console.WriteLine("Расчет кредита");
            double amount = GetValidDouble("Введите сумму кредита: ", 1000, 100000000);
            double rate = GetValidDouble("Введите ставку (в %): ", 0.1, 100);
            int years = (int)GetValidDouble("Введите срок (лет): ", 1, 100);
            int months = years * 12;

            Console.Write("Вы пенсионер? (да/нет): ");
            if (Console.ReadLine() == "да")
            {
                rate -= 0.5;
                Console.WriteLine($"Ваша ставка: {rate}%");
            }

            Console.WriteLine("Введите тип платежа: (1 - аннуитетный, 2 - дифференцированный)");
            string typeChoice = Console.ReadLine().Trim();
            double payment = 0;
            double totalSum = 0;
            string typeName = "";

            if (typeChoice == "1")
            {
                typeName = "Аннуитетный";
                payment = CalculateAnnuityPayment(amount, rate, months);
                totalSum = payment * months;
            }
            else
            {
                typeName = "Дифференцированный";
                payment = CalculateDiffPaymentFirst(amount, rate, months);
                totalSum = CalculateDiffTotalSum(amount, rate, months);
            }
            double overpayment = CalculateOverpayment(totalSum, amount);
            Console.WriteLine($"\nЕжемесячный платеж: {payment} руб.");
            Console.WriteLine($"Общая переплата: {overpayment} руб.");

            var record = new CreditCalculation(amount, rate, months, typeName, payment, overpayment);
            AddToHistory(record);
            Console.WriteLine("\n сохранено, можете продолжать:)");
            Console.ReadLine();
        }
        static double CalculateAnnuityPayment(double amount, double rate, int months)
        {
            double monthlyRate = rate / 100 / 12;
            return amount * (monthlyRate * Math.Pow(1 + monthlyRate, months)) / (Math.Pow(1 + monthlyRate, months) - 1);
        }

        static double CalculateDiffPaymentFirst(double amount, double rate, int months)
        {
            double mainDebtPart = amount / months;
            double percentPart = amount * (rate / 100 / 12);
            return mainDebtPart + percentPart;
        }
        static double CalculateDiffTotalSum(double amount, double rate, int months)
        {
            double total = 0;
            double debt = amount;
            double mainDebtPart = amount / months;
            double monthlyRate = rate / 100 / 12;

            for (int i = 0; i < months; i++)
            {
                double percentPart = debt * monthlyRate;
                total += (mainDebtPart + percentPart);
                debt -= mainDebtPart;
            }
            return total;
        }

        static double CalculateOverpayment(double totalPayment, double creditAmount)
        {
            return totalPayment - creditAmount;
        }
        static void AddToHistory(CreditCalculation newItem)
        {
            if (historyCount < 12)
            {
                history[historyCount] = newItem;
                historyCount++;
            }
            else
            {
                for (int i = 0; i < 11; i++)
                {
                    history[i] = history[i + 1];
                }
                history[11] = newItem;
            }
        }

        static void History()
        {
            Console.WriteLine("История расчётов");
            if (historyCount == 0)
            {
                Console.WriteLine("Здесь ничего нет:(");
            }
            else
            {
                for (int i = 0; i < historyCount; i++)
                {
                    Console.Write($"{i + 1} ");
                    history[i].Print();
                }
            }
            Console.WriteLine("Модете продолжать:)");
            Console.ReadLine();
        }

        static void Analyze()
        {
            Console.WriteLine("Анализ");
            if (historyCount == 0)
            {
                Console.WriteLine("Нет данных для анализа");
                Console.ReadLine();
                return;
            }
            double maxOverpay = double.MinValue;
            double minOverpay = double.MaxValue;
            double totalRate = 0;

            // List<int> arr = new List<int>();
            // arr.Average();


            for (int i = 0; i < historyCount; i++)
            {
                if (history[i].Overpayment > maxOverpay) maxOverpay = history[i].Overpayment;
                if (history[i].Overpayment < minOverpay) minOverpay = history[i].Overpayment;
                totalRate += history[i].Rate;
            }

            Console.WriteLine($"Средняя ставка: {(totalRate / historyCount)} %");
            Console.WriteLine($"Максимальная переплата: {maxOverpay}");
            Console.WriteLine($"Минимальная переплата: {minOverpay}");

            if (historyCount >= 2)
            {
                double diff = history[historyCount - 1].Rate - history[historyCount - 2].Rate;
                Console.WriteLine($"Изменение ставки (последний vs предпоследний): {diff} %");
            }
            Console.ReadLine();
        }

        static void SearchHistory()
        {
            Console.WriteLine("Поиск");
            Console.WriteLine("Введите сумму кредита для поиска: ");
            if (double.TryParse(Console.ReadLine(), out double targetSum))
            {
                bool found = false;
                for (int i = 0; i < historyCount; i++)
                {
                    if (Math.Abs(history[i].Amount - targetSum) < 1e-10)
                    {
                        history[i].Print();
                        found = true;
                    }
                }
                if (!found) Console.WriteLine("Ничего не найдено");
            }
            else
            {
                Console.WriteLine("Ошибка, попробуйте снова:(");
            }
            Console.ReadLine();
        }
        static double GetValidDouble(string message, double min, double max)
        {
            double value;
            while (true)
            {
                Console.Write(message);
                if (double.TryParse(Console.ReadLine(), out value) && value >= min && value <= max)
                {
                    return value;
                }
                Console.WriteLine($"Ошибка! Введите число от {min} до {max}.");
            }
        }

        // private static void SaveMurr (double amount, double rate, int termMonths, string type, double monthlyRate, double overpayment)
        // {
        //     if(historyCount >= 12
        // public double Amount;
        // // public double Rate;
        // // public int TermMonths;
        // // public string Type;
        // // public double MonthlyPayment;
        // // public double Overpayment;


        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("Кредитный калькулятор");
                Console.WriteLine("1 - рассчитать новый кредит");
                Console.WriteLine("2 - история расчётов");
                Console.WriteLine("3 - анализ кредитной истории");
                Console.WriteLine("4 - поиск в истории");
                Console.WriteLine("5 - выйти");
                Console.WriteLine("Выберите действие: ");

                string choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        CalculateNewCredit();
                        break;
                    case "2":
                        History();
                        break;
                    case "3":
                        Analyze();
                        break;
                    case "4":
                        SearchHistory();
                        break;
                    case "5":
                        return;
                    default:
                        Console.WriteLine("Ошибка, попробуйте еще раз:(");
                        Console.ReadLine();
                        break;
                        //изучить листы, добавить при поиске не только сумму, но и срок, вынести в отдельный метод проверку на ввод вывод, чтобы пробелы скипплись при  выборе диф и аннуит кредитов, трай кетч 
                }
            }
        }
    }
}