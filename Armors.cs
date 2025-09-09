using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace MinecraftArmorsShop
{ 
public class Armors
{
        public string Name;
        public string Material;
        public string Helmet;
        public string Chestplate;
        public string Leggings;
        public string Boots;

        public  Armors(string name, string material, string helmet, string chestplate, string leggings, string boots)
    {
        Name = name;
        Material = material;
        Helmet = helmet;
        Chestplate = chestplate;
        Leggings = leggings;
        Boots = boots;
    }
}

}