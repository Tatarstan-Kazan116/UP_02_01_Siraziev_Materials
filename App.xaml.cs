using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;

namespace Materials
{
    
    public partial class App : Application
    {
        public static DemoMaterialEntities1 Context = new DemoMaterialEntities1();
    }
}

