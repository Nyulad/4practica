// PropertyInfo.cs - класс для хранения информации о свойстве
namespace Creating
{
    public class PropertyInfo
    {
        // Имя свойства (например: "Id", "Name")
        public string Name { get; set; }

        // Тип в C# (например: "int", "string")
        public string Type { get; set; }

        // Уровень доступа ("RO" или "RW")
        public string Access { get; set; }

        // Только для чтения (true если Access == "RO")
        public bool IsReadOnly { get; set; }
    }
}