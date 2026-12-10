namespace tumakov_13.Attributes
{
    /// <summary>
    /// Пользовательский атрибут для хранения информации о разработчике и о дате создания класса
    /// </summary>
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
    public class DeveloperInfoAttribute : Attribute
    {
        public string DeveloperName { get; }
        public DateTime DevelopmentDate { get; }

        public DeveloperInfoAttribute(string developerName, string developmentDate)
        {
            if (string.IsNullOrWhiteSpace(developerName))
            {
                throw new ArgumentException("Имя разработчика не может быть пустым");
            }

            if (!DateTime.TryParse(developmentDate, out var date))
            {
                throw new ArgumentException("Введен неккоректный формат даты");
            }

            DeveloperName = developerName;
            DevelopmentDate = date;
        }
    }
}