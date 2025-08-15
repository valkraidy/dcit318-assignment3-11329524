using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;

namespace Finance_management_system
{
    internal interface ITransactionProcessor
    {
        void Process(Transaction transaction);

    }
}
