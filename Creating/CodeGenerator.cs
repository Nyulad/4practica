// CodeGenerator.cs - генератор кода C# класса
using System;
using System.Collections.Generic;
using System.Text;

namespace Creating
{
    public static class CodeGenerator
    {
        // Генерирует полный код класса
        public static string GenerateClassCode(string className, List<PropertyInfo> properties)
        {
            StringBuilder code = new StringBuilder();

            // Заголовок файла с комментарием
            code.AppendLine($"// {className}.cs");
            code.AppendLine($"// Автоматически сгенерировано {DateTime.Now}");
            code.AppendLine($"// Источник: {properties.Count} свойств из CSV");
            code.AppendLine();

            // Начало объявления класса
            code.AppendLine($"public class {className}");
            code.AppendLine("{");

            // Свойства класса
            foreach (PropertyInfo prop in properties)
            {
                string propertyName = StringHelper.CapitalizeFirstLetter(prop.Name);
                string setter = prop.IsReadOnly ? "" : " set;";
                code.AppendLine($"public {prop.Type} {propertyName} {{ get;{setter} }}");
            }

            code.AppendLine();

            // Конструктор
            code.AppendLine($"public {className}({GetConstructorParameters(properties)})");
            code.AppendLine("{");

            // Инициализация свойств в конструкторе
            foreach (PropertyInfo prop in properties)
            {
                string propertyName = StringHelper.CapitalizeFirstLetter(prop.Name);
                string paramName = StringHelper.ToCamelCase(prop.Name);
                code.AppendLine($"{propertyName} = {paramName};");
            }

            code.AppendLine("}");
            code.AppendLine("}");

            return code.ToString();
        }

        // Создаёт строку с параметрами конструктора
        private static string GetConstructorParameters(List<PropertyInfo> properties)
        {
            List<string> parameters = new List<string>();

            foreach (PropertyInfo prop in properties)
            {
                string paramName = StringHelper.ToCamelCase(prop.Name);
                parameters.Add($"{prop.Type} {paramName}");
            }

            // Объединяем параметры через запятую
            return string.Join(", ", parameters);
        }
    }
}