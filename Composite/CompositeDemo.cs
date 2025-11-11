using System;
namespace DesignPatternsApp.Composite
{
    public static class CompositeDemo
    {
        public static void Run()
        {
            Console.WriteLine("Демонстрация паттерна компоновщик");
            Console.WriteLine();

            Directory root = new Directory("Корневая папка");
            File file1 = new File("Док1.txt");
            File file2 = new File("Документ2.txt");

            Directory subDir = new Directory("Подпапка");
            File subFile1 = new File("Отчёт.txt");

            root.Add(file1);
            root.Add(file2);
            subDir.Add(subFile1);
            root.Add(subDir);
            root.Display(1);
            Console.WriteLine();
        }
    }
}