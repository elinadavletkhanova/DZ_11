namespace tumakov_13.Attributes
{
    /// <summary>
    /// Пользовательский атрибут для хранения информации о разработчике и об организации
    /// </summary>
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
    public class BuildingDeveloperAttribute : Attribute
    {
        public string DeveloperName { get; }
        public string OrganizationName { get; }

        public BuildingDeveloperAttribute(string developerName, string organizationName)
        {
            if (string.IsNullOrWhiteSpace(developerName) || string.IsNullOrWhiteSpace(organizationName))
            {
                throw new ArgumentException("Имя/название не может быть пустым");
            }

            DeveloperName = developerName;
            OrganizationName = organizationName;
        }
    }
}