using Tiny_Compiler;
using System;
using System.Windows.Forms;

namespace Tiny_Compiler
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1()); // Launch the GUI
        }
    }
}