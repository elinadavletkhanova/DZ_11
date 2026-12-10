namespace tumakov_12.Classes
{
    public class CollectionOfBuildings
    {
        private Building[] _buildings = new Building[10];
        private int _count = 0;
        
        /// <summary>
        /// Добавляет здание в массив со зданиями, максимум 10 зданий
        /// </summary>
        /// <param name="building">Здание для добавления в массив</param>
        /// <exception cref="InvalidOperationException"></exception>
        public void AddBuilding(Building building)
        {
            if (_count >= _buildings.Length)
            {
                throw new InvalidOperationException("Нельзя добавить новое здание, массив заполнен");
            }

            _buildings[_count] = building;
            _count++;
        }

        /// <summary>
        /// Индексатор, возвращает здание по его уникальному номеру
        /// </summary>
        /// <param name="buildingNumber">Уникальный номер здания</param>
        /// <returns>Здание с указанным уникальным номером</returns>
        /// <exception cref="ArgumentException"></exception>
        public Building this[int buildingNumber]
        {
            get
            {
                foreach (var building in _buildings)
                {
                    if (building is not null && building.BuildingNumber == buildingNumber)
                    {
                        return building;
                    }
                }

                throw new ArgumentException($"Здание под номером №{buildingNumber} не найдено");
            }
        }
    }
}