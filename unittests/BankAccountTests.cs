using tumakov_13.Classes;
using tumakov_13.Enums;

namespace UnitTests
{
    public class BankAccountTests
    {
        [Fact]
        public void DepositMoney_ValidAmount_IncreasesBalance()
        {
            //Arrange (подготовка)
            var account = new BankAccount(100m, AccountType.Current);

            //Act (действие)
            account.DepositMoney(50m);

            //Assert (проверка)
            Assert.Equal(150m, account.Balance);
        }

        [Fact]
        public void DepositMoney_ZeroAmount_ThrowsArgumentException()
        {
            //Arrange
            var account = new BankAccount(100m, AccountType.Current);

            //Act and Assert
            Assert.Throws<ArgumentException>(() => account.DepositMoney(0));
        }

        [Fact]
        public void DepositMoney_NegativeAmount_ThrowsArgumentException()
        {
            //Arrange
            var account = new BankAccount(100m, AccountType.Current);

            //Act and Assert
            Assert.Throws<ArgumentException>(() => account.DepositMoney(-50m));
        }

        [Fact]
        public void WithdrawMoney_ValidAmount_DecreasesBalance()
        {
            //Arrange
            var account = new BankAccount(100m, AccountType.Current);

            //Act
            account.WithdrawMoney(40m);

            //Assert
            Assert.Equal(60m, account.Balance);
        }

        [Fact]
        public void WithdrawMoney_ZeroAmount_ThrowsArgumentException()
        {
            //Arrange
            var account = new BankAccount(100m, AccountType.Current);

            //Act and Assert
            Assert.Throws<ArgumentException>(() => account.WithdrawMoney(0m));
        }

        [Fact]
        public void WithdrawMoney_NegativeAmount_ThrowsArgumentException()
        {
            //Arrange
            var account = new BankAccount(100m, AccountType.Current);

            //Act and Assert
            Assert.Throws<ArgumentException>(() => account.WithdrawMoney(-40m));
        }

        [Fact]
        public void WithdrawMoney_MoreThanBalance_ThrowsInvalidOperationException()
        {
            //Arrange
            var account = new BankAccount(50m, AccountType.Current);

            //Act and Assert
            Assert.Throws<InvalidOperationException>(() => account.WithdrawMoney(100m));
        }

        [Fact]
        public void TransferMoney_ValidAmount_TransfersBetweenAccounts()
        {
            //Arrange
            var first = new BankAccount(200m, AccountType.Current);
            var second = new BankAccount(40m, AccountType.Current);

            //Act
            second.TransferMoney(first, 80m);

            //Assert
            Assert.Equal(120m, first.Balance);
            Assert.Equal(120m, second.Balance);
        }

        [Fact]
        public void TransferMoney_MoreThanBalance_ThrowsInvalidOperationException()
        {
            //Arrange
            var first = new BankAccount(50m, AccountType.Current);
            var second = new BankAccount(70m, AccountType.Current);

            //Act and Assert
            Assert.Throws<InvalidOperationException>(() => second.TransferMoney(first, 100m));
        }

        [Fact]
        public void TransferMoney_ZeroAmount_ThrowsArgumentException()
        {
            //Arrange
            var first = new BankAccount(200m, AccountType.Current);
            var second = new BankAccount(40m, AccountType.Current);

            //Act and Assert
            Assert.Throws<ArgumentException>(() => second.TransferMoney(first, 0m));
        }

        [Fact]
        public void TransferMoney_NegativeAmount_ThrowsArgumentException()
        {
            //Arrange
            var first = new BankAccount(200m, AccountType.Current);
            var second = new BankAccount(40m, AccountType.Current);

            //Act and Assert
            Assert.Throws<ArgumentException>(() => second.TransferMoney(first, -20m));
        }

        [Fact]
        public void NextNumber_CalledTwice_ReturnsNumbers()
        {
            //Act
            var first = BankAccount.NextNumber();
            var second = BankAccount.NextNumber();

            //Assert
            Assert.Equal(first + 1, second);
        }

        [Fact]
        public void TransactionsCount_CorrectOperation_ReturnsCorrectCount()
        {
            //Arrange
            var account = new BankAccount(100m, AccountType.Current);

            account.DepositMoney(40m);
            account.WithdrawMoney(50m);

            //Act
            var count = account.TransactionsCount();

            //Assert
            Assert.Equal(2, count);
        }

        [Fact]
        public void Dispose_CorrectOperation_SavesTransactionsToFilesAndClearQueue()
        {
            //Arrange
            var account = new BankAccount(100m, AccountType.Current);

            account.DepositMoney(50m);
            account.WithdrawMoney(70m);

            //Act
            account.Dispose();

            //Assert
            var path = Path.Combine("..", "..", "Files", $"Transactions_{account.AccountNumber}.txt");
            Assert.True(File.Exists(path));
            Assert.Equal(0, account.TransactionsCount());
        }
    }
}