using System;
using System.Collections.Generic;
using System.Text;

namespace CSharpDaily20261218
{
    public class PirateShip
    {
        public string Name { get; set; }
        public string Capitain { get; set; }
        public int NumberOfCannons { get; set; }
        public PirateShip(string name, string capitain)
        {
            Name = name;
            Capitain = capitain;
        }
    }
}
