#define DEBUG_ACCOUNT

using tumakov_13.Attributes;
using tumakov_13.Classes;
using tumakov_13.Enums;

namespace tumakov_13
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Exercise14_1();
            Exercise14_2();
            Homework14_1();
        }

        #region Упражнение 14.1

        public static void Exercise14_1()
        {
            Console.WriteLine("Упражнение 14.1 - Использовать условный атрибут для метода DumpToScreen в классе банковский аккаунт");

            var account = new BankAccount(11123m, AccountType.Deposit);

            account.Holder = "Юлия Николаевна";

            account.DumpToScreen();

            Console.ReadKey();
        }

        #endregion

        #region Упражнение 14.2

        public static void Exercise14_2()
        {
            Console.WriteLine("\nУпражнение 14.2 - Создать пользовательский атрибут в классе рациональных чисел, который хранит в метаданных имя разработчика и дату разработки класса");

            var attributes = Attribute.GetCustomAttributes(typeof(Rational), typeof(DeveloperInfoAttribute));

            foreach (DeveloperInfoAttribute attribute in attributes)
            {
                Console.WriteLine($"Разработчик: {attribute.DeveloperName}, дата разработки класса Rational: {attribute.DevelopmentDate:dd.MM.yyyy}");
            }

            Console.ReadKey();
        }

        #endregion

        #region Домашнее задание 14.1

        public static void Homework14_1()
        {
            Console.WriteLine("\nДомашнее задание 14.1 - Создать пользовательский атрибут в классе зданий, который хранит в метаданных имя разработчика и название организации");

            var attributes = Attribute.GetCustomAttributes(typeof(Building), typeof(BuildingDeveloperAttribute));

            foreach (BuildingDeveloperAttribute attribute in attributes)
            {
                Console.WriteLine($"Разработчик: {attribute.DeveloperName}, название организации разработчика: {attribute.OrganizationName}");
            }

            Console.ReadKey();
        }

        #endregion
    }
}