using Composite.Component;
using System;
using System.Collections.Generic;
using System.Text;

namespace Composite.Action
{
    internal class ActionMenuItem : MenuItem
    {
        public ActionMenuItem(string name) : base(name) { }

        public override void Show(int gap = 0)
        {
            Console.WriteLine($"{new string(' ', gap * 2)}- {Name}");
        }
    }
}
