using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Reflection;

namespace Creating
{
    public static class CsvParser
    {
        public static List<PropertyInfo> ParseCsvFile(string filePath)
        {
            var properties = new List<PropertyInfo>();

            string[] lines = File.ReadAllLines(filePath);

            for (int i = 1; i < lines.Length; i++) // Пропускаем заголовок
            {
                string line = lines[i].Trim();
                if (string.IsNullOrEmpty(line))
                    continue;

                string[] parts = line.Split(';');
                if (parts.Length < 3)
                    continue;

                string name = parts[0].Trim();
                string type = parts[1].Trim();
                string access = parts[2].Trim();

                if (string.IsNullOrEmpty(name) ||
                    string.IsNullOrEmpty(type) ||
                    string.IsNullOrEmpty(access))
                    continue;

                properties.Add(new PropertyInfo
                {
                    Name = name,
                    Type = TypeConverter.ConvertType(type),
                    Access = access,
                    IsReadOnly = access == "RO"
                });
            }

            return properties;
        }
    }
}