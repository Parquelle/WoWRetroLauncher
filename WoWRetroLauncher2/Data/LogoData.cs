using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WoWRetroLauncher2
{
    public class LogoData
    {
        public List<Logo> logos { get; set; }
    }

    public class Logo
    {
        public string Name { get; set; }
        public string Path { get; set; }
    }
}
