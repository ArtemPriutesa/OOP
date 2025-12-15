namespace P01_BillsPaymentSystem.Data.Models
{
    using System;

    public class BankAccount
    {
        public int BankAccountId { get; set; }
        public decimal Balance { get; set; } 
        public string BankName { get; set; }
        public string SwiftCode { get; set; }

        public PaymentMethod PaymentMethod { get; set; }

        public void Deposit(decimal amount)
        {
            if (amount > 0) this.Balance += amount;
        }

        public void Withdraw(decimal amount)
        {
            if (this.Balance >= amount && amount > 0)
            {
                this.Balance -= amount;
            }
            else
            {
                throw new InvalidOperationException("Insufficient funds in Bank Account.");
            }
        }
    }
}