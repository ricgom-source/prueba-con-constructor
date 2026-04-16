using System;
using System.Collections.Generic;
using System.Linq;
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

                    if(value.Length >=3)

                    {
                        numserie = value;

                    }

                    else
                    {

                        Console.WriteLine("El nombre debe tener al menos 4 caracteres");

                    }
                
                
                }
            }










        }



        static void Main(string[] args)
        {
        }
    }
}
