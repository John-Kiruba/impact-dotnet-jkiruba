// Task 3.1 Custom InsufficientFundsException { DeficitAmount } in a withdrawal scenario
//  with try/catch/finally (finally logs the attempt);
//  a method catching FormatException, OverflowException, then general Exception in correct order. 
// ✓ Done when: reordering the catches to put Exception first causes a compile error you can explain.

namespace Program
{
    class InsufficientFundsException : Exception
    {
        public decimal DeficitAmount { get; }
        public InsufficientFundsException(decimal deficit) : base($"Insufficient Funds. Deficit Amount - {deficit:C}")
        {
            DeficitAmount = deficit;
        }
    }

    class BankAccount
    {
        public decimal Balance { get; private set; }


        public BankAccount(decimal initialBalance)
        {
            Balance = initialBalance;
        }

        public void Withdraw(decimal amount)
        {
            if (amount > Balance)
            {
                decimal deficit = amount - Balance;
                throw new InsufficientFundsException(deficit);
            }
            Balance -= amount;
            Console.WriteLine($"Withdrawal successful. New balance: {Balance:C}");
        }
    }

    class Program
    {
        static void ReadNumber()
        {
            try
            {
                Console.Write("Enter a number: ");
                int number = int.Parse(Console.ReadLine()!);

                Console.WriteLine($"You entered {number}");
            }
            catch (FormatException)
            {
                Console.WriteLine("Invalid number format.");
            }
            catch (OverflowException)
            {
                Console.WriteLine("Number is too large or too small.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected error: {ex.Message}");
            }
        }
        static void Main()
        {
            try
            {
                BankAccount ba = new(500);

                ba.Withdraw(550);

            }
            catch (InsufficientFundsException ex)
            {
                Console.WriteLine(ex.Message);
                Console.WriteLine($"Deficit Amount: {ex.DeficitAmount:C}");
            }
            finally
            {
                Console.Write("Withddrawal initialtion logged");
            }

            ReadNumber();
        }
    }
}