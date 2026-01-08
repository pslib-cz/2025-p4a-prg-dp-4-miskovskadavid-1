using System;
using System.Collections.Generic;
using System.Text;

namespace Composite.Component
{
    internal abstract class MenuItem
    {
        protected string Name;

        protected MenuItem(string name)
        {
            Name = name;
        }

        public abstract void Show(int gap = 0);
    }
}
