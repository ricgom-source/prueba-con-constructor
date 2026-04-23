using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.ComTypes;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace prueba_con_constructor
{
    internal class Program
    {
        class Cuenta

        {
            private string contraseña;

            public string Contraseña

            {

                get

                {
                    return contraseña;

                }


                set

                {

                    if (value.Length >= 3)

                    {
                        contraseña = value;

                    }

                    else
                    {

                        Console.WriteLine("La contraseña debe tener al menos 3 caracteres");

                    }


                }
            }

            private string nombreusuario;

            public string Nombreusuario

            {
                get

                {

                    return nombreusuario;

                }

                set

                {
                    if (value.Length >= 3)


                    {
                        nombreusuario = value;

                    }

                    else

                    {

                        Console.WriteLine("El nombre debe tener al menos 3 carácteres");

                    }

                }


            }


            public Cuenta (string contraseña, string nombreusuario)

            {
                this.Contraseña = contraseña;

                this.Nombreusuario = nombreusuario;

            }

            public string obtenerDatos()

            {
                return "Nombre de Usuario:" + nombreusuario + Environment.NewLine +

                       "Constraseña: " + contraseña + Environment.NewLine +

                       "-------------------------------------" + Environment.NewLine;

            }

            public void GuardarEnArchivo(string ruta)

            {

                File.AppendAllText(ruta, obtenerDatos());

            }





        }



            static void Main(string[] args)

            {

            string ruta = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "Usuario.txt");

            string opcion;

            do

            {
                Console.Write("Ingrese el nombre de usuario: ");

                string nombreusuario = Console.ReadLine();

                Console.WriteLine();

                Console.Write("Ingrese la contraseña que usará: ");

                string contraseña = Console.ReadLine();

                Console.WriteLine();

                Cuenta c = new Cuenta(nombreusuario, contraseña);

                c.GuardarEnArchivo(ruta);

                Console.WriteLine();

                Console.WriteLine("Archivo guardado en: ");

                Console.WriteLine(ruta);

                Console.WriteLine();

                Console.WriteLine("¿Desea registrar otro usuario? (si/no)");

                opcion = Console.ReadLine().ToLower();

                Console.WriteLine();

            }
            while (opcion == "si");

            



            }
        }
    }

