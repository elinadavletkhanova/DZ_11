namespace tumakov_12.Classes
{
    public class BankTransaction
    {
        private DateTime _transactionDate;
        private decimal _amount;

        public BankTransaction(decimal amount)
        {
            _transactionDate = DateTime.Now;
            _amount = amount;
        }

        public DateTime TransactionDate
        {
            get { return _transactionDate; }
        }

        public decimal Amount
        {
            get { return _amount; }
        }

        /// <summary>
        /// Выводит всю информацию о транзакции
        /// </summary>
        /// <returns>Строка с информацией о транзакции</returns>
        public string GetInfo()
        {
            return $"Дата: {TransactionDate}, сумма: {Amount} руб.";
        }
    }
}