using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Diagnostics.Contracts;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Numerics;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;

namespace Fluid_Sim_0._5
{
    public class Preview
    {
        // size = main sim size / 2.25
        private List<PreviewObject> objects = new List<PreviewObject>();
        public Preview()
        {

        }


    }



    public class PreviewObject
    {
    }

    public class PreviewCircle : PreviewObject
    {
    }
    public class PreviewBox : PreviewObject
    {
    }
}