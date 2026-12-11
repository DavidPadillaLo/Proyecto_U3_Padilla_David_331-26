using System;

namespace CS8
{
    class Program
    {
        static void Main(string[] args)
        {
            // Sesion 26: Funciones recursivas
            // Ejemplo funcion recursiva; Potencia
            int Funcion(int a, int b)
            {
                if (b == 0)
                {
                    return 1;
                }
                else
                {
                    return a*Funcion(a, b-1);
                }
            }
            Console.WriteLine($"Devolucion: {Funcion(3, 4)}");
            
            // Sesion 27
            // Ejemplo 2:
            int m = 8;
            int FuncionR(int m, int i)
            {
                if (i == 0) // Caso Base
                {
                    return 1;
                }
                else // Caso Recursivo
                {
                    if (m % i == 0)
                    {
                        return 1 + FuncionR(m, i - 1);
                    }
                    else
                    {
                        return 0 + FuncionR(m, i - 1);
                    }
                }
            }

            Console.WriteLine($"Devolucion: {FuncionR(m, m)}");

            /*
            Invocaciones         Devoluciones            Evaluaciones
            FuncionR(8, 8)       1 + FuncionR(8, 7)       1 + (4) = 5
            FuncionR(8, 7)       0 + FuncionR(8, 6)       0 + (4) = 4
            FuncionR(8, 6)       0 + FuncionR(8, 5)       0 + (4) = 4
            FuncionR(8, 5)       1 + FuncionR(8, 4)       0 + (4) = 5
            FuncionR(8, 4)       1 + FuncionR(8, 3)       1 + (3) = 4
            FuncionR(8, 3)       0 + FuncionR(8, 2)       0 + (3) = 3
            FuncionR(8, 2)       1 + FuncionR(8, 1)       1 + (2) = 3
            FuncionR(8, 1)       1 + FuncionR(8, 0)       1 + 1 = 2
            FuncionR(8, 0)       1          
            */


            // Ejemplo 2:
            int a = 8, b = 9;
            int FuncionK(int a, int b)
            {
                if (a == 0 && b == 0)
                {
                    return 0;
                }
                else
                {
                    if(a == 0)
                    {
                        return a + FuncionK(a - 1, b);
                    }
                    else
                    {
                        return b + FuncionK(a, b - 1);
                    }
                }
            }

            Console.WriteLine($"Devolucion: {FuncionK(a,b)}");

            // Proyecto: 
            int NumeroPerfecto(int n, int p)
            {
                if ((n-1 == 1))
                {
                    return -1;
                }
                else
                {
                    if (p % (n-1) == 0)
                    {
                        return (n-1) + NumeroPerfecto(n-1, p);
                    }
                    else
                    {
                        return (n-n) + NumeroPerfecto(n-1, p);
                    }
                }
            }

            Console.WriteLine($"Devolucion: {NumeroPerfecto(28,28)}");
            /*
            Invocaciones        Devoluciones        Evaluaciones
            NP(28,28)           0 + NP(27,28)       24
            NP(27,28)           0 + NP(26,28)       24
            NP(26,28)           0 + NP(25,28)       24
            NP(25,28)           0 + NP(24,28)       24
            NP(24,28)           0 + NP(23,28)       24
            NP(23,28)           0 + NP(22,28)       24
            NP(22,28)           0 + NP(21,28)       24
            NP(21,28)           0 + NP(20,28)       24
            NP(20,28)           0 + NP(19,28)       24
            NP(19,28)           0 + NP(18,28)       24
            NP(18,28)           0 + NP(17,28)       24
            NP(17,28)           0 + NP(16,28)       24
            NP(16,28)           0 + NP(15,28)       24
            NP(15,28)           14 + NP(14,28)      24 
            NP(14,28)           0 + NP(13,28)       10
            NP(13,28)           0 + NP(12,28)       10
            NP(12,28)           0 + NP(11,28)       10
            NP(11,28)           0 + NP(10,28)       10
            NP(10,28)           0 + NP(9,28)        10
            NP(9,28)            0 + NP(8,28)        10     
            NP(8,28)            7 + NP(7,28)        10
            NP(7,28)            0 + NP(6,28)        3
            NP(6,28)            0 + NP(5,28)        3
            NP(5,28)            4 + NP(4,28)        3
            NP(4,28)            0 + NP(3,28)        -1
            NP(3,28)            2 + NP(2,28)        -1
            NP(2,28)            -1
            */
        }
    }
}