//Liskov Substitution



namespace SOLID_Fundamentals
{
    public abstract class Account
    {
        public decimal Balance { get; protected set; }

        public virtual void Deposit(decimal amount)
        {
            Balance += amount;
        }

        public abstract void Withdraw(decimal amount);

        public virtual decimal CalculateInterest()
        {
            return Balance * 0.01m;
        }
    }

    public interface IMinimalBalanceAccount
    {
        decimal MinimumBalance { get; }
    }

    public interface IOverdraftAccount
    {
        decimal OverdraftLimit { get; }
    }

    public interface IMaturityAccount
    {
        DateTime MaturityDate { get; }
        bool CanWithdraw();
    }

    public class SavingsAccount : Account, IMinimalBalanceAccount
    {
        public decimal MinimumBalance { get; } = 100m;

        public override void Withdraw(decimal amount)
        {
            if (Balance - amount < MinimumBalance)
            {
                throw new InvalidOperationException("Cannot go below minimum balance");
            }
            Balance -= amount;
        }
    }

    public class CheckingAccount : Account, IOverdraftAccount
    {
        public decimal OverdraftLimit { get; } = 500m;

        public override void Withdraw(decimal amount)
        {
            if (Balance - amount < -OverdraftLimit)
            {
                throw new InvalidOperationException("Overdraft limit exceeded");
            }
            Balance -= amount;
        }
    }

    public class FixedDepositAccount : Account, IMaturityAccount
    {
        public DateTime MaturityDate { get; }

        public FixedDepositAccount(DateTime maturityDate)
        {
            MaturityDate = maturityDate;
        }

        public bool CanWithdraw()
        {
            return DateTime.Now >= MaturityDate;
        }

        public override void Withdraw(decimal amount)
        {
            if (!CanWithdraw())
            {
                throw new InvalidOperationException("Cannot withdraw before maturity date");
            }

            if (amount > Balance)
            {
                throw new InvalidOperationException("Insufficient funds");
            }

            Balance -= amount;
        }

        public override decimal CalculateInterest()
        {
            return Balance * 0.05m;
        }
    }

    public class Bank
    {
        public void ProcessWithdrawal(Account account, decimal amount)
        {
            try
            {
                account.Withdraw(amount);
                Console.WriteLine($"Successfully withdrew {amount}");
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"Withdrawal failed: {ex.Message}");
            }
        }

        public void Transfer(Account from, Account to, decimal amount)
        {
            if (from is FixedDepositAccount fixedFrom && !fixedFrom.CanWithdraw())
            {
                throw new InvalidOperationException("Cannot transfer from fixed deposit account before maturity date");
            }

            from.Withdraw(amount);
            to.Deposit(amount);
        }
    }
}