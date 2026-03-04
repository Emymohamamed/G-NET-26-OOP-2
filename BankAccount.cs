using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace session2oop
{
    internal class BankAccount
    {
        private int _accountNumber;
        private string _name;
        private decimal _balance;
        #region getter setter
        public void setBalance(decimal balance)
        {
            if (balance < 0)
            {

                Console.WriteLine("Balance cannot be negative.");
                return;
            }


            this._balance = balance;
        }
        public decimal getBalance()
        {
            return this._balance;
        }
        #endregion
        public string Name
        {
            get
            {

                return _name;

            }
            set
            {if (string.IsNullOrWhiteSpace(value)|| value.Length<5)
                {
                    Console.WriteLine("Name cannot be empty.");
                    return;
                }
                _name = value;


            }
        }
    }
}
