using tumakov_12.Classes;
using tumakov_12.Enums;

namespace tumakov_12
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Exercise13();
            Homework13();
        }

        #region Упражнения 13.1, 13.2

        public static void Exercise13()
        {
            Console.WriteLine("Упражнения 13.1 и 13.2 - Заменить методы для заполнения и чтения полей банковского счета на свойства, добавить индексатор");

            var firstAccount = new BankAccount(777m, AccountType.Deposit);

            firstAccount.Holder = "Иван Иванов";

            Console.WriteLine($"Номер аккаунта: {firstAccount.AccountNumber}");
            Console.WriteLine($"Тип счёта: {firstAccount.AccountType}");
            Console.WriteLine($"Держатель счета: {firstAccount.Holder}\n");

            firstAccount.DepositMoney(449m);
            firstAccount.WithdrawMoney(100m);

            var firstTrans = firstAccount[0];
            Console.WriteLine($"\nДата первой транзакции по индексу и ее сумма: {firstTrans.TransactionDate}, {firstTrans.Amount} руб.");

            var secondTrans = firstAccount[1];
            Console.WriteLine($"\nДата второй транзакции по индексу и ее сумма: {secondTrans.TransactionDate}, {secondTrans.Amount} руб.");

            Console.ReadKey();
        }

        #endregion

        #region Домашние задания 13.1, 13.2

        public static void Homework13()
        {
            Console.WriteLine($"\nДомашние задания 13.1, 13.2 - Заменить методы для заполнения и чтения полей здания на свойства, добавить индексатор");

            var building = new Building(22.1, 5, 52, 4);
            var newBuilding = new Building(27.3, 13, 78, 5);
            var collection = new CollectionOfBuildings();

            Console.WriteLine($"Здание №{building.BuildingNumber}: высота - {building.Height} м, этажей - {building.Floors}, квартир - {building.Apartments}, подъездов - {building.Entrances}");

            building.Apartments = 60;
            building.Entrances = 6;

            Console.WriteLine($"\nЗдание №{building.BuildingNumber} после изменений: высота - {building.Height} м, этажей - {building.Floors}, квартир - {building.Apartments}, подъездов - {building.Entrances}\n");

            collection.AddBuilding(building);
            collection.AddBuilding(newBuilding);

            var foundedBuilding = collection[building.BuildingNumber];
            foundedBuilding.Print();

            var foundedNewBuilding = collection[2];
            foundedNewBuilding.Print();

            Console.ReadKey();
        }

        #endregion
    }
}