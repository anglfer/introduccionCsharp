using System;
using System.Collections.Generic;
using System.Text;

namespace introduccionCsharp.Models
{


    /*
     
     clases (nombre)
     atributos o variables
     metodos o funciones

     */
    class practica2
    { 
        String Nombre;
        private int edad;
        protected string carrera;


        public void ingresarDatos()
        {
            Console.WriteLine("ingresa tu nombre : ");
            Nombre = Console.ReadLine();
            Console.WriteLine("ingresa tu EDAD : ");
            edad = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("ingresa tu CARRERA : ");
            carrera = Console.ReadLine();
        }
    }
}
