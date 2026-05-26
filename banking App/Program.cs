using System;
using System.Collections.Generic;


// 57
class BankAccount
{
    // 6
    public string AccountHolder { get; set; }

    // 7
    public string AccountNumber { get; set; }

    // 65
    private decimal balance;

    // 67
    private List<string> transactions = new List<string>();

    // Constructor
    public BankAccount(string holder, string number, decimal openingBalance)
    {
        // 60
        AccountHolder = holder;
        AccountNumber = number;
        balance = openingBalance;
    }

    // Get Balance Method
    public decimal GetBalance()
    {
        return balance;
    }

    // 62
    public void Deposit(decimal amount)
    {
        // 36
        if (amount > 0)
        {
            // 37
            balance += amount;

            // 68
            transactions.Add("Deposited Rs." + amount.ToString("F2"));

            Console.WriteLine("Deposit Successful!");

            // 38
            Console.WriteLine("Updated Balance : Rs." + balance.ToString("F2"));
        }
        else
        {
            // 39
            Console.WriteLine("Invalid Deposit Amount!");
        }
    }

    // 63
    
    public bool Withdraw(decimal amount)
    {
        // 41
        if (amount > 0)
        {
            // 42
            if (amount <= balance)
            {
                // 43
                balance -= amount;

                // 69
                transactions.Add("Withdrawn Rs." + amount.ToString("F2"));

                return true;
            }
        }

        // 64
        return false;
    }

    // 53
    public void DisplayAccountDetails()
    {
        Console.WriteLine("====================================");

        // 19

        // 10
        // 20
        Console.WriteLine("Account Holder : " + AccountHolder);

        // 11
        Console.WriteLine("Account Number : " + AccountNumber);

        // 12

        // 21
        Console.WriteLine("Balance        : Rs." + balance.ToString("F2"));

        Console.WriteLine("====================================");
    }

    // 70
    public void ShowTransactions()
    {
        Console.WriteLine("====================================");
        Console.WriteLine("      TRANSACTION HISTORY");
        Console.WriteLine("====================================");

        // 71
        if (transactions.Count == 0)
        {
            Console.WriteLine("No transactions yet.");
        }
        else
        {
            foreach (string item in transactions)
            {
                Console.WriteLine(item);
            }
        }

        Console.WriteLine("====================================");
    }
}

class Program
{
    static void Main(string[] args)
    {
        // 5
        string bankName = "ABC BANK";

        // 1
        Console.WriteLine(bankName);

        // 3
        Console.WriteLine("====================================");

        // 2
        Console.WriteLine("Welcome To ABC Banking System");

        Console.WriteLine("====================================");
        // 4
     
        // 13
        Console.Write("Enter Your Name : ");

        // 14
     
        // 15
        string userName = Console.ReadLine();

        // 16
        Console.WriteLine("Welcome " + userName);

        // 17
        Console.Write("Enter Opening Balance : ");

        // 18

        decimal openingBalance = Convert.ToDecimal(Console.ReadLine());

        // 59

        // 60
        BankAccount account = new BankAccount(
            userName,
            "ACC1001",
            openingBalance
        );

        int choice = 0;
        // 46. Keep showing menu until Exit
        // 47. Loop to repeat menu
       
        while (choice != 6)
        {
            // 50
            Console.Clear();

            // 51
            ShowWelcome(bankName);

            // 52
            ShowMenu();

            // 25
            Console.Write("Choose Option : ");

            // 26
            choice = Convert.ToInt32(Console.ReadLine());

            // 22
            Console.Clear();

            // 27. Show message based on selected option
            // 33
            switch (choice)
            {
                // 28
                case 1:
                    // 61
                    account.DisplayAccountDetails();
                    break;
                // 29
                case 2:
                    Console.WriteLine("Current Balance : Rs." +
                        account.GetBalance().ToString("F2"));
                    break;
                // 30
                    DepositMoney(account);
                    break;
                // 31
                case 4:
                    // 55
                    WithdrawMoney(account);
                    break;

                case 5:
                    account.ShowTransactions();
                    break;

                // 48
                case 6:
                    Console.WriteLine("Thank You For Using ABC BANK!");
                    break;

                // 32
                default:
                    Console.WriteLine("Invalid Choice!");
                    break;
            }

            // 49
            if (choice != 6)
            {
                Console.WriteLine();
                Console.WriteLine("Press Any Key To Continue...");
                Console.ReadKey();
            }
        }
    }
    // 51
    static void ShowWelcome(string bankName)
    {
        Console.WriteLine("====================================");
        Console.WriteLine(bankName);
        Console.WriteLine("====================================");
        Console.WriteLine("Welcome To ABC Banking System");
        Console.WriteLine("====================================");
    }
    // 52
    static void ShowMenu()
    {
        // 23. Banking app menu options

        // 24
        Console.WriteLine("1. View Account Details");
        Console.WriteLine("2. Check Balance");
        Console.WriteLine("3. Deposit Money");
        Console.WriteLine("4. Withdraw Money");
        Console.WriteLine("5. Transaction History");
        Console.WriteLine("6. Exit");
        Console.WriteLine("====================================");
    }
    // 54
    static void DepositMoney(BankAccount account)
    {
        // 34
        Console.Write("Enter Deposit Amount : ");

        // 35
        decimal amount = Convert.ToDecimal(Console.ReadLine());

        // 66
        account.Deposit(amount);
    }
    // 55
    static void WithdrawMoney(BankAccount account)
    {
        // 40
        Console.Write("Enter Withdrawal Amount : ");

        decimal amount = Convert.ToDecimal(Console.ReadLine());

        // 66
        bool success = account.Withdraw(amount);

        if (success)
        {
            // 44
            Console.WriteLine("Withdrawal Successful!");
            Console.WriteLine("Remaining Balance : Rs." +
                account.GetBalance().ToString("F2"));
        }
        else
        {
            // 45
            Console.WriteLine("Insufficient Balance or Invalid Amount!");
        }
    }
}
