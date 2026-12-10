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
            NP(28,28)           27 + NP(27,28)      356
            NP(27,28)           26 + NP(26,28)      329
            NP(26,28)           25 + NP(25,28)      303
            NP(25,28)           24 + NP(24,28)      278
            NP(24,28)           23 + NP(23,28)      254
            NP(23,28)           22 + NP(22,28)      231
            NP(22,28)           21 + NP(21,28)      209
            NP(21,28)           20 + NP(20,28)      188
            NP(20,28)           19 + NP(19,28)      168
            NP(19,28)           18 + NP(18,28)      149
            NP(18,28)           17 + NP(17,28)      131
            NP(17,28)           16 + NP(16,28)      114
            NP(16,28)           15 + NP(15,28)      98
            NP(15,28)           0 + NP(14,28)       83
            NP(14,28)           13 + NP(13,28)      83
            NP(13,28)           12 + NP(12,28)      70
            NP(12,28)           11 + NP(11,28)      58
            NP(11,28)           10 + NP(10,28)      47
            NP(10,28)           9 + NP(9,28)        37
            NP(9,28)            8 + NP(8,28)        28
            NP(8,28)            7 + NP(7,28)        20
            NP(8,28)            0 + NP(7,28)        13
            NP(7,28)            6 + NP(6,28)        13
            NP(6,28)            5 + NP(5,28)        7
            NP(5,28)            0 + NP(4,28)        2
            NP(4,28)            3 + NP(3,28)        2
            NP(3,28)            0 + NP(2,28)        -1
            NP(2,28)            -1
            */
        }
    }
}