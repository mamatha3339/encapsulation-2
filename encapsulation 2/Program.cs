using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace encapsulation_2
{
    class account
    {
        private double balance;
        public void Deposite(double amount)
        {
            if(amount>0)
            {
                balance += amount;
            }
        }
        public void withdraw(double amount)
        {
            if(amount<=balance)
            {
                balance -= amount;
            }
        }
        public double getbalance()
        {
            return balance;
        }
    }
    internal class Program
    {

        static void Main(string[] args)
        {
            account acc = new account();
            acc.Deposite(5000);
            acc.withdraw(2000);
            Console.WriteLine("balance" + acc.getbalance());

        }
    }
}
