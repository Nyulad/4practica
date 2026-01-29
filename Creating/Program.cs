using System;
using System.IO;
using System.Collections.Generic;
using Creating; 


Console.WriteLine("Генератор классов из CSV");
Console.Write("Введите путь к CSV файлу: ");
string filePath = Console.ReadLine();

if (!File.Exists(filePath))
{
    Console.WriteLine("Ошибка: файл не найден!");
    Console.ReadKey();
    return;
}

try
{
    // Получить имя класса
    string className = Path.GetFileNameWithoutExtension(filePath);
    Console.WriteLine($"Имя класса: {className}");

    // Прочитать CSV файл
    List<PropertyInfo> properties = CsvParser.ParseCsvFile(filePath);
    Console.WriteLine($"Найдено свойств: {properties.Count}");

    // Сгенерировать код класса 
    string classCode = CodeGenerator.GenerateClassCode(className, properties); 

    // Сохранить в файл
    string outputFile = $"{className}.cs";
    File.WriteAllText(outputFile, classCode);

    Console.WriteLine($" Файл создан: {outputFile}");
}
catch (Exception ex)
{
    Console.WriteLine($"Ошибка: {ex.Message}");
}

Console.WriteLine("Нажмите любую клавишу для выхода...");
Console.ReadKey();

string currentDir = Directory.GetCurrentDirectory();
Console.WriteLine($" Открываю папку: {currentDir}");
System.Diagnostics.Process.Start("explorer.exe", currentDir);