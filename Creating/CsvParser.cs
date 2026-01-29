// CsvParser.cs - чтение и разбор CSV файлов
using System.Collections.Generic;
using System.IO;

namespace Creating
{
    public static class CsvParser
    {
        public static List<PropertyInfo> ParseCsvFile(string filePath)
        {
            List<PropertyInfo> properties = new List<PropertyInfo>();

            // Читаем все строки из файла
            string[] allLines = File.ReadAllLines(filePath);

            // Пропускаем первую строку (заголовок: #Name;Type;Access;)
            for (int i = 1; i < allLines.Length; i++)
            {
                string line = allLines[i].Trim();

                // Пропускаем пустые строки
                if (string.IsNullOrEmpty(line))
                    continue;

                // Разделяем строку по точке с запятой
                string[] parts = line.Split(';');

                // Проверяем, что есть все 3 части
                if (parts.Length < 3)
                    continue;

                // Извлекаем данные
                string name = parts[0].Trim();
                string csvType = parts[1].Trim();
                string access = parts[2].Trim();

                // Пропускаем, если какие-то данные пустые
                if (string.IsNullOrEmpty(name) ||
                    string.IsNullOrEmpty(csvType) ||
                    string.IsNullOrEmpty(access))
                    continue;

                // Создаём объект PropertyInfo
                PropertyInfo prop = new PropertyInfo();
                prop.Name = name;
                prop.Type = TypeConverter.ConvertType(csvType); // Преобразуем тип
                prop.Access = access;
                prop.IsReadOnly = (access == "RO"); // RO = только чтение

                // Добавляем в список
                properties.Add(prop);
            }

            return properties;
        }
    }
}