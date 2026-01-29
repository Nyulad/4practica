// TypeConverter.cs - преобразование типов из CSV в C#
namespace Creating
{
    public static class TypeConverter
    {
        public static string ConvertType(string csvType)
        {
            // Приводим к нижнему регистру для сравнения
            string lowerType = csvType.ToLower();

            // Преобразуем типы
            if (lowerType == "int")
                return "int";
            else if (lowerType == "real")
                return "double";
            else if (lowerType == "bool")
                return "bool";
            else if (lowerType == "string")
                return "string";
            else
                return "object"; // На случай неизвестного типа
        }
    }
}