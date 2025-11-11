using System;
using System.Collections.Generic;
namespace DesignPatternsApp.Composite
{
    public class Directory : FileSystemComponent
    { private List<FileSystemComponent> _children = new List<FileSystemComponent>();
        public Directory(string name) : base(name) { }

        public override void Add(FileSystemComponent component)
        {
            _children.Add(component);
        }
        public override void Remove(FileSystemComponent component)
        {
            _children.Remove(component);
        }
        public override void Display(int depth)
        {
            Console.WriteLine(new string('-', depth) + " Директория: " + _name);
            foreach (var component in _children)
            { component.Display(depth + 2);
            }
        }
    }
}