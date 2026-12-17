using System;
using System.Drawing;
using System.Drawing.Text;
using System.Runtime.InteropServices;

namespace AIO_Parking.GUI
{
    public class Fuentes
    {
        [DllImport("gdi32.dll")]
        private static extern IntPtr AddFontMemResourceEx(IntPtr pFileView, uint cjSize, IntPtr pvResrved, [In] ref uint pNumFonts);

        // Metodo que carga las fuentes en memoria para su uso
        public FontFamily CargarFuente(byte[] fuente)  // Cambiado a public
        {
            FontFamily fuenteNueva;

            //Asignar memoria y copiar bytes
            IntPtr data = Marshal.AllocCoTaskMem(fuente.Length);
            Marshal.Copy(fuente, 0, data, fuente.Length);

            uint cFonts = 0;
            AddFontMemResourceEx(data, (uint)fuente.Length, IntPtr.Zero, ref cFonts);

            PrivateFontCollection fontCollection = new PrivateFontCollection();

            //Pasar fuente a PrivateFontCollection
            fontCollection.AddMemoryFont(data, fuente.Length);

            //Liberar memoria
            Marshal.FreeCoTaskMem(data);

            fuenteNueva = fontCollection.Families[0];

            return fuenteNueva;
        }
    }
}

