using Composite.Component;
using System;
using System.Collections.Generic;
using System.Text;

namespace Composite.Composite
{
    internal class SubMenu : MenuItem
    {
        private readonly List<MenuItem> _items = new();

        public SubMenu(string name) : base(name) { }

        public void Add(MenuItem item)
        {
            _items.Add(item);
        }

        public override void Show(int gap = 0)
        {
            Console.WriteLine($"{new string(' ', gap * 2)}> {Name}");

            foreach (var polozka in _items)
            {
                polozka.Show(gap + 1);
            }
        }
    }
}
