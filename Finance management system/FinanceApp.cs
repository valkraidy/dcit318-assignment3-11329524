using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Finance_management_system
{
    public class FinanceApp
    {
        private readonly List<Transaction> _transactions = new();

        public void Run()
        {
            Console.WriteLine("\n==== QUESTION 1: FinanceApp ====");
            var acct = new SavingsAccount(accountNumber: "SA-001", initialBalance: 1000m);

            var t1 = new Transaction(1, DateTime.Today, 120m, "Groceries");
            var t2 = new Transaction(2, DateTime.Today, 300m, "Utilities");
            var t3 = new Transaction(3, DateTime.Today, 700m, "Entertainment");

            ITransactionProcessor p1 = new MobileMoneyProcessor();
            ITransactionProcessor p2 = new BankTransferProcessor();
            ITransactionProcessor p3 = new CryptoWalletProcessor();

            p1.Process(t1);
            p2.Process(t2);
            p3.Process(t3);

            acct.ApplyTransaction(t1);
            acct.ApplyTransaction(t2);
            acct.ApplyTransaction(t3); // may hit insufficient funds depending on balance

            _transactions.AddRange(new[] { t1, t2, t3 });

            Console.WriteLine("Transactions stored: " + _transactions.Count);
        }
    }
}
