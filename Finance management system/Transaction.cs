using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Finance_management_system
{
    public record Transaction(int Id, DateTime Date, decimal Amount, string Category);
}
