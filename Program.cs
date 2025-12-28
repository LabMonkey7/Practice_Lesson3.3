using System.Collections;

int membership = 0;
int choice = 0;
decimal withdrawAmount = 0m;
decimal fee = 0m;
decimal balance = 5000m;
decimal deposit = 0m;

do
{
    Console.WriteLine("Welcome to the ATM. Please select an option");
    Console.WriteLine("1. Withdraw");
    Console.WriteLine("2. Deposit");
    Console.WriteLine("3. Upgrade account");
    Console.WriteLine("4. Check balance");
    Console.WriteLine("5. Exit");
    choice = int.Parse(Console.ReadLine());

    switch (choice)
    {
        case 1: // This is for withdrawing
            Console.WriteLine("Are you a Standard or Premium member?");
            Console.WriteLine("1: Standard");
            Console.WriteLine("2: Premium");
            membership = int.Parse(Console.ReadLine());
            
            Console.WriteLine("Enter the amount you want to withdraw");
            withdrawAmount = decimal.Parse(Console.ReadLine());

            //Calculating the withdraw fee
            if (membership == 1)
            {
                if (withdrawAmount <= 500)
                {
                    fee = 2;
                }
                else
                {
                    fee = withdrawAmount * 0.2m;
                }
            }
            else if (membership == 2)
            {
                if (withdrawAmount <= 1000)
                {
                    fee = 1;
                }
                else
                {
                    fee = withdrawAmount * 0.1m;
                }
            }
            if (withdrawAmount + fee <= balance)
            {
                balance = balance - withdrawAmount - fee;
                Console.WriteLine($"You have withdrawn {withdrawAmount}. Your withdraw fee was {fee} and your new current balance is {balance}");
            }
            else
            {
                Console.WriteLine("You have insufficient funds. That is sad.");
            }
            break;
    
        case 2: //This is for making a deposit
            Console.WriteLine("Enter the amount you want to deposit");
            deposit = decimal.Parse(Console.ReadLine());
            balance = balance + deposit;
            Console.WriteLine($"Your new current balance is {balance}");
            break;
    
        case 3: //This is for upgrading your account
            Console.WriteLine("Would you like to upgrade your account? (Yes/No)");
            if (Console.ReadLine() == "Yes")
            {
                membership = 2;
                Console.WriteLine("Thank you for upgrading to Premium");
            }
            break;
    
        case 4: //This is for checking your balance
            Console.WriteLine($"Your balance is {balance}");
            break;
    
        case 5:
            Console.WriteLine("Thank you for banking with us, Goodbye.");
            break;
        
    }
    
}while (choice !=5);
