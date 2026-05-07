using System;
using System.Collections.Generic;
using System.Text;

namespace introduccionCsharp.Models
{
    internal class practica1
    {
        static void Main(String[] args) {

            practica2 p2 = new practica2();

            p2.ingresarDatos();
            p2.MostrarDatos();



            // int, string, bool, double, char
            int cal1= 0;
            int cal2, cal3, resultado;
            String dato1, dato2;
            Console.WriteLine("ingresa primera calificacion: ");
            dato1 = Console.ReadLine();
            cal1 = Convert.ToInt32(dato1);

            Console.WriteLine("ingresa segunda calificacion: ");
            dato2 = Console.ReadLine();
            cal2 = Convert.ToInt32(dato2);
            int suma = cal1 + cal2;
            Console.WriteLine("la suma de las calificaciones es "+ suma);


            if (cal1 > cal2)
            {

                Console.WriteLine("la nota mayor es: " + cal1);
            }
            else {
                Console.WriteLine("lanota menor es : " + cal2);
            }


            // while

            int x;
            x = 1;
            while (x <= 100) { 
                Console.Write(x);
            Console.Write(" - ");
                x++;
            }

            int y = 1;

            do
            {
                Console.Write(y);
                Console.Write(" - ");
                y++;
            } while (y <= 100);

            int f;
            for (f = 1; f <= 100; f++) { 
            
                Console.Write(f);
                Console.Write(" - ");
                f++;

            }


        }
    }
}
