namespace ATM_Banking_System
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] accNumbers = new int[5];
            string[] names = new string[5];
            string[] pins = new string[5];
            double[] balances = new double[5];

            int count = 0;
            int current = -1;

            while (true)
            {
                if (current == -1)
                {
                    Console.WriteLine("\n1- Create Account");
                    Console.WriteLine("2- Login");
                    Console.WriteLine("3- Exit");
                }
                else
                {
                    Console.WriteLine("\n1- Check Balance");
                    Console.WriteLine("2- Deposit");
                    Console.WriteLine("3- Withdraw");
                    Console.WriteLine("4- Logout");
                }

                int choice = int.Parse(Console.ReadLine());

                if (choice == 1 && current == -1)
                {
                    Random r = new Random();

                    accNumbers[count] = r.Next(1000, 9999);

                    Console.Write("Enter name: ");
                    names[count] = Console.ReadLine();

                    Console.Write("Enter PIN: ");
                    pins[count] = Console.ReadLine();

                    balances[count] = 0;

                    Console.WriteLine("Account created: " + accNumbers[count]);

                    count++;
                }

                else if (choice == 2 && current == -1)
                {
                    Console.Write("Enter account number: ");
                    int num = int.Parse(Console.ReadLine());

                    Console.Write("Enter PIN: ");
                    string pin = Console.ReadLine();

                    for (int i = 0; i < count; i++)
                    {
                        if (accNumbers[i] == num && pins[i] == pin)
                        {
                            current = i;
                            Console.WriteLine("Login success");
                        }
                    }
                }

                else if (choice == 1 && current != -1)
                {
                    Console.WriteLine("Balance: " + balances[current]);
                }

                else if (choice == 2 && current != -1)
                {
                    Console.Write("Amount: ");
                    double amount = double.Parse(Console.ReadLine());

                    balances[current] += amount;
                }

                else if (choice == 3 && current != -1)
                {
                    Console.Write("Amount: ");
                    double amount = double.Parse(Console.ReadLine());

                    if (amount <= balances[current])
                    {
                        balances[current] -= amount;
                    }
                    else
                    {
                        Console.WriteLine("Not enough money");
                    }
                }

                else if (choice == 4 && current != -1)
                {
                    current = -1;
                }

                else if (choice == 3 && current == -1)
                {
                    break;
                }
            }
        }
    }
}
