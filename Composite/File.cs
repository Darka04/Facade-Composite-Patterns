using System;
namespace DesignPatternsApp.Composite
{
    public class File : FileSystemComponent
    {
        public File(string name) : base(name) { }
        public override void Display(int depth)
        { Console.WriteLine(new string('-', depth) + " Файл: " + _name);
        }
    }
}