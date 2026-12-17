using AIO_Parking.GUI;
using System;
using System.Windows.Forms;

namespace AIO_Parking
{
    public static class Program
    {
        static PantallaCarga pc;
        /// <summary>
        /// Punto de entrada principal para la aplicación.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            pc = new PantallaCarga();
            Application.Run(pc);

        }

        public static PantallaCarga Pc { get { return pc; } }

    }
}
