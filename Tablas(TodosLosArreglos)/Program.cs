using System;

namespace EmplosArreglsColecciones
{
    class Program

    {
        static void Main(string[] args)
        {

            Console.WriteLine("Ejemplo de arreglos y colecciones");
            Console.WriteLine(new string('-', 70));

            //TODO arreglo de tamaño fijo unidimensional
            int[] numeros = new int[5];


            //TODO inicialización directa

            int[] otros = { 1, 2, 3, 4 };

            Console.WriteLine("Arreglo Unidimensional, llenar y recorrer");

            for (int i = 0; i < numeros.Length; i++)
            {
                //numeros[0], numeros[1]
                numeros[i] = i + 1; 
            }
            Console.WriteLine("contenido de numeros: ");
            for (int i = 0; i < numeros.Length; i++)
            {
                Console.WriteLine($"numeros[{i}] = {numeros[i]}");
            
            }

            Console.WriteLine("Contenido de otros");

            foreach (var n in otros)
            {
                Console.WriteLine(n);
            }

            Console.WriteLine();


            //TODO arreglos multidimensionales


            int[,] matriz = new int[3,3];

          Console.WriteLine("Arreglo multidimensional 3x3");

         for (int fila = 0; fila < matriz.GetLength(0); fila++)
            {
           for (int columna = 0; columna < matriz.GetLength(1); columna++)
                { 
                  
                    
           matriz[fila, columna] = fila * matriz.GetLength(1) + columna + 1;
                
                }
            
            }

            //TODO mostrar matriz en formato de tabla

            for (int fila = 0; fila < matriz.GetLength(0); fila++)
            {

                for (int columna = 0; columna < matriz.GetLength(1); columna++)
                {

                    Console.Write($"{matriz[fila, columna],3}");
                
                }
                    
              //Console.ReadKey();

                Console.WriteLine();


            }


        }




    }
}