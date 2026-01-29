using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace Creating
{
    public static class CodeGenerator
    {
        public static string GenerateClassCode(string className, List<PropertyInfo> properties)
        {
            StringBuilder code = new StringBuilder();

            // Заголовок файла
            code.AppendLine($"// {className}.cs");
            code.AppendLine($"// Сгенерировано: {DateTime.Now}");
            code.AppendLine();

            // Начало класса
            code.AppendLine($"public class {className}");
            code.AppendLine("{");

            // Свойства
            foreach (var prop in properties)
            {
                string propertyName = StringHelper.CapitalizeFirstLetter(prop.Name);
                string setter = prop.IsReadOnly ? "" : " set;";
                code.AppendLine($"    public {prop.Type} {propertyName} {{ get;{setter} }}");
            }

            code.AppendLine();

            // Конструктор
            code.AppendLine($"    public {className}({GetConstructorParameters(properties)})");
            code.AppendLine("    {");

            foreach (var prop in properties)
            {
                string propertyName = StringHelper.CapitalizeFirstLetter(prop.Name);
                string paramName = StringHelper.ToCamelCase(prop.Name);
                code.AppendLine($"        {propertyName} = {paramName};");
            }

            code.AppendLine("    }");
            code.AppendLine("}");

            return code.ToString();
        }

        private static string GetConstructorParameters(List<PropertyInfo> properties)
        {
            var parameters = new List<string>();

            foreach (var prop in properties)
            {
                string paramName = StringHelper.ToCamelCase(prop.Name);
                parameters.Add($"{prop.Type} {paramName}");
            }

            return string.Join(", ", parameters);
        }
    }
}