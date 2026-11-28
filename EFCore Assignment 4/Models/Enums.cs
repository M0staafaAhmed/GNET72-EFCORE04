using System;
using System.Collections.Generic;
using System.Text;

namespace EFCore_Assignment_4.Models
{
    internal enum AccountType
    {
        Savings = 1,
        Current,
        FixedDeposit
    }

    internal enum TransactionType
    {
        Deposit = 1,
        Withdrawal,
        Transfer
    }

    internal enum CustomerType
    {
        Individual = 1,
        Business
    }

    internal enum OwnershipType
    {
        Primary = 1,
        Joint
    }

    internal enum AccountStatus
    {
        Active = 1,
        Inactive,
        Closed
    }
}
