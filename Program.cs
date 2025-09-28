using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace BankApplication
{
    class Bank
    {
        // Bank details
        string bankName = "UNION BANK OF INDIA";
        string branchName = "Hyderabad Main Branch";
        string ifscCode = "UBIN0575208";
        string Founder = "Seth Sitaram Poddar";

        // Support multiple accounts (max 5 customers)
        int[] acc_no = new int[5];
        string[] ename = new string[5];
        double[] bal = new double[5];
        int count = 0;

        // Open Account
        internal void openaccount()
        {
            if (count >= 5)
            {
                Console.WriteLine("❌ Maximum 5 accounts only allowed.");
                return;
            }

            Console.Write("Enter the account number : ");
            acc_no[count] = int.Parse(Console.ReadLine());

            Console.Write("Enter the account holder name : ");
            ename[count] = Console.ReadLine();

            Console.Write("Enter the opening balance : ");
            bal[count] = double.Parse(Console.ReadLine());

            if (bal[count] < 500)
            {
                Console.WriteLine("❌ Minimum balance should be 500 to open an account");
                acc_no[count] = 0;
                return;
            }

            Console.WriteLine("✅ Account created successfully!");
            count++;
        }

        // Deposit
        internal void deposit(double amt)
        {
            Console.Write("Enter your account number: ");
            int no = int.Parse(Console.ReadLine());
            int i = findAccount(no);

            if (i == -1)
            {
                Console.WriteLine("❌ Account not found.");
                return;
            }

            if (amt <= 0)
            {
                Console.WriteLine("❌ Enter a valid amount.");
                return;
            }

            bal[i] += amt;
            Console.WriteLine($"✅ Deposited {amt}. Current balance = {bal[i]}");
        }

        // Withdraw
        internal void withdraw(double amt)
        {
            Console.Write("Enter your account number: ");
            int no = int.Parse(Console.ReadLine());
            int i = findAccount(no);

            if (i == -1)
            {
                Console.WriteLine("❌ Account not found.");
                return;
            }

            double cbal = bal[i] - amt;
            if (cbal < 500)
            {
                Console.WriteLine("❌ Minimum balance should be 500 after withdrawal.");
                return;
            }

            bal[i] -= amt;
            Console.WriteLine($"✅ Withdrawn {amt}. Current balance = {bal[i]}");
        }

        // Transfer
        internal void transferamt(double amt)
        {
            Console.Write("Enter your account number: ");
            int fromAcc = int.Parse(Console.ReadLine());
            int i = findAccount(fromAcc);

            if (i == -1)
            {
                Console.WriteLine("❌ Source account not found.");
                return;
            }

            if (amt > 500)
            {
                Console.WriteLine("❌ Transfer amount should be maximum 500.");
                return;
            }

            if (bal[i] - amt < 500)
            {
                Console.WriteLine("❌ Insufficient balance after transfer.");
                return;
            }

            Console.Write("Enter target account number: ");
            int toAcc = int.Parse(Console.ReadLine());
            int j = findAccount(toAcc);

            if (j == -1)
            {
                Console.WriteLine("❌ Target account not found.");
                return;
            }

            bal[i] -= amt;
            bal[j] += amt;
            Console.WriteLine($"✅ Transferred {amt} from {fromAcc} to {toAcc}. Current balance = {bal[i]}");
        }

        // Display All Accounts
        internal void Display()
        {
            Console.WriteLine("\n====== 🏦 BANK DETAILS ======");
            Console.WriteLine("Bank Name   : " + bankName);
            Console.WriteLine("Branch Name : " + branchName);
            Console.WriteLine("IFSC Code   : " + ifscCode);
            Console.WriteLine("Founder     : " + Founder);
            if (count == 0)
            {
                Console.WriteLine("❌ No accounts available.");
                return;
            }

            Console.WriteLine("\n====== 👤 CUSTOMER ACCOUNTS ======");
            for (int i = 0; i < count; i++)
            {
                if (acc_no[i] != 0)
                {
                    Console.WriteLine($"Account No : {acc_no[i]}");
                    Console.WriteLine($"Name       : {ename[i]}");
                    Console.WriteLine($"Balance    : {bal[i]}");
                    Console.WriteLine("-----------------------------");
                }
            }
        }

        // Check Balance
        internal void checkBalance()
        {
            Console.Write("Enter your account number: ");
            int no = int.Parse(Console.ReadLine());
            int i = findAccount(no);

            if (i == -1)
            {
                Console.WriteLine("❌ Account not found.");
                return;
            }

            Console.WriteLine($"💰 Current Balance for {ename[i]} is {bal[i]}");
        }

        // Close Account
        internal void closeAccount()
        {
            Console.Write("Enter your account number: ");
            int no = int.Parse(Console.ReadLine());
            int i = findAccount(no);

            if (i == -1)
            {
                Console.WriteLine("❌ Account not found.");
                return;
            }

            Console.WriteLine($"⚠️ Account {acc_no[i]} of {ename[i]} closed successfully.");
            acc_no[i] = 0;
            ename[i] = "";
            bal[i] = 0;
        }

        // Update Name
        internal void updateName()
        {
            Console.Write("Enter your account number: ");
            int no = int.Parse(Console.ReadLine());
            int i = findAccount(no);

            if (i == -1)
            {
                Console.WriteLine("❌ Account not found.");
                return;
            }

            Console.Write("Enter new account holder name: ");
            ename[i] = Console.ReadLine();
            Console.WriteLine("✅ Name updated successfully.");
        }

        // Interest Calculation
        internal void calculateInterest()
        {
            Console.Write("Enter your account number: ");
            int no = int.Parse(Console.ReadLine());
            int i = findAccount(no);

            if (i == -1)
            {
                Console.WriteLine("❌ Account not found.");
                return;
            }

            double interest = (bal[i] * 4) / 100; // 4% yearly
            Console.WriteLine($"💹 Interest on account {acc_no[i]} = {interest}");
        }

        // Find Account Utility
        private int findAccount(int no)
        {
            for (int i = 0; i < count; i++)
            {
                if (acc_no[i] == no)
                    return i;
            }
            return -1;
        }

        internal class Calls
        {
            public static void Main(String[] args)
            {
                double amount;
                char reply = 'y';
                Bank b = new Bank();

                do
                {
                    Console.WriteLine("\n===== Welcome to Bank Menu =====");
                    Console.WriteLine("1. Open Account");
                    Console.WriteLine("2. Display All Accounts & Bank Details");
                    Console.WriteLine("3. Deposit");
                    Console.WriteLine("4. Withdraw");
                    Console.WriteLine("5. Transfer");
                    Console.WriteLine("6. Check Balance");
                    Console.WriteLine("7. Close Account");
                    Console.WriteLine("8. Update Name");
                    Console.WriteLine("9. Calculate Interest");

                    Console.Write("Enter your choice : ");
                    string choice = Console.ReadLine();

                    switch (choice)
                    {
                        case "1":
                            b.openaccount();
                            break;
                        case "2":
                            b.Display();
                            break;
                        case "3":
                            Console.Write("Enter the amount to deposit: ");
                            amount = double.Parse(Console.ReadLine());
                            b.deposit(amount);
                            break;
                        case "4":
                            Console.Write("Enter the amount to withdraw: ");
                            amount = double.Parse(Console.ReadLine());
                            b.withdraw(amount);
                            break;
                        case "5":
                            Console.Write("Enter the amount to transfer: ");
                            amount = double.Parse(Console.ReadLine());
                            b.transferamt(amount);
                            break;
                        case "6":
                            b.checkBalance();
                            break;
                        case "7":
                            b.closeAccount();
                            break;
                        case "8":
                            b.updateName();
                            break;
                        case "9":
                            b.calculateInterest();
                            break;
                        default:
                            Console.WriteLine("❌ Invalid choice, please try again.");
                            break;
                    }

                    Console.Write("Do you want to continue [y/n]: ");
                    reply = char.Parse(Console.ReadLine());

                } while (reply == 'y' || reply == 'Y');

                Console.WriteLine("\nFinal Details:");
                b.Display();
            }
        }
    }
}
