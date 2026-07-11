using System;
using System.Windows.Forms;

namespace InventoryFull
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            InventoryFull.Form1 gameForm = new InventoryFull.Form1();

            Application.Run(gameForm);
        }
    }
}