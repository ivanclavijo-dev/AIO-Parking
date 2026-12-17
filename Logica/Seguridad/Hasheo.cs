using System;

namespace Logica.Seguridad
{
    public class Hasheo
    {
        //El metodo de hasheo que se usara sera SHA256 que nos devuelve valores fijos de 64 caracteres
        public string hashearContrasenia(string contrasenia)
        {
            //Se usa la libreria de System.Security.Cryptography para el hasheo y se convierten
            //byte que te da el hash a un string
            byte[] hash = System.Security.Cryptography.SHA256.Create().ComputeHash(System.Text.Encoding.UTF8.GetBytes(contrasenia));
            return BitConverter.ToString(hash).Replace("-", "");
        }
    }
}
