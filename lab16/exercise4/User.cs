namespace exercise4
{
    public class User
    {
        public string Name { get; }
        public decimal Balance { get; }
        public bool IsBalanceNonPositive
        {
            get { return Balance <= 0; }
        }

        public User(string name, decimal balance)
        {
            Name = name;
            Balance = balance;
        }
    }
}
