using System;
using System.Reflection.Metadata.Ecma335;
namespace CS8
{
    class Program
    {
        static void Main(string[] args)
        {
            // Sesión 25: Introducción a la recursividad 26/11/2026
            // Inicialización
            int producto = 1;
            int i = 4;
            while (i >= 1)
            {
                producto *= i;
                i -= 1;
            }
            Console.WriteLine($"Factorial: {producto}");
            // Recursividad: Cualidad de recursivo.
            // Recursivo: [Algo] que se contiene a si mismo un número indefinido de veces.
            // Función recursiva: Función unicamente que se contiene a si misma.
            // Sintaxis de Función recursiva
            /*
            tipo_de_dato_devuelto identificador_de_la_función(parámetros)
            {
                caso_base
                caso_recursivo
            }
            */
            int Factorial(int n)
            {
                if(n == 0)
                {
                    return 1;
                }
                else
                {
                    return n * Factorial(n - 1);
                }
            }
            Console.WriteLine($"Factorial: {Factorial(5)}");
            /*
                Invocaciones | Devoluciones     | Sustituciones
                Factorial(5)   n * Factorial(4)   5 * 24 = 120
                Factorial(4)   n * Factorial(3)   4 * 6 = 24
                Factorial(3)   n * Factorial(2)   3 * 2 = 6
                Factorial(2)   n * Factorial(1)   2 * 1 = 2
                Factorial(1)   n * Factorial(0)   1 * 1 = 1
                Factorial(0)   1
            */
            // Sesión 26: Funciones recursivas
            int m = 8;
            // Definición
            int FunciónR(int m, int i)
            {
                // Bloque de instrucciones
                if (i == 1) // Caso base
                {
                    return 1;
                }
                else // Caso recursivo
                {
                    if (m % 1 == 0)
                    {
                        return 1 + FunciónR(m, i - 1);
                    }
                    else
                    {
                        return 0 + FunciónR(m, i - 1);
                    }
                }
            }
            /*
            Invocaciones        Devoluciones              Evaluaciones
            FuncionR(8, 8)      1 + FuncionR(8, 7)        3 + 1 = 4
            FuncionR(8, 7)      0 + FuncionR(8, 6)        0 + 3 = 3
            FuncionR(8, 6)      0 + FuncionR(8, 5)        0 + 3 = 2
            FuncionR(8, 5)      0 + FuncionR(8, 4)        0 + 3 = 2
            FuncionR(8, 4)      1 + FuncionR(8, 3)        1 + 2 = 3
            FuncionR(8, 3)      0 + FuncionR(8, 2)        0 + 2 = 2
            FuncionR(8, 2)      1 + FuncionR(8, 1)        1 + 1 = 2
            FuncionR(8, 1)      1                         1  
            */
            //Sesion 27: Invocaciones, devoluciones y evaluaciones
            int a = 8, b = 9;
            int FuncionS(int a, int b)
            {
                if (a == 0 && b == 0) // Caso base
                {
                    return 0;
                }
                else // Caso recursivo
                {
                    if (a > 0)
                    {
                        return a + FuncionS(a - 1,b);
                    }
                    else
                    {
                        return b + FuncionS(a, b - 1);
                    }
                }
            }
            Console.WriteLine($"Devolucion: {FuncionS(a,b)}");
            /*
            Invocaciones        Devoluciones                 Evaluaciones
            FuncionS(8, 9)      a(8) + FuncionS(8 - 1, 9)    8 + 73 = 81
            FuncionS(7, 9)      a(7) + FuncionS(7 - 1, 9)    7 + 66 = 73
            FuncionS(6, 9)      a(6) + FuncionS(6 - 1, 9)    6 + 60 = 66
            FuncionS(5, 9)      a(5) + FuncionS(5 - 1, 9)    5 + 55 = 60
            FuncionS(4, 9)      a(4) + FuncionS(4 - 1, 9)    4 + 51 = 55
            FuncionS(3, 9)      a(3) + FuncionS(3 - 1, 9)    3 + 48 = 51
            FuncionS(2, 9)      a(2) + FuncionS(2 - 1, 9)    2 + 46 = 48
            FuncionS(1, 9)      a(1) + FuncionS(1 - 1, 9)    1 + 45 = 46
            FuncionS(0, 9)      b(9) + FuncionS(0, 9 - 1)    9 + 36 = 45
            FuncionS(0, 8)      b(8) + FuncionS(0, 8 - 1)    8 + 28 = 36
            FuncionS(0, 7)      b(7) + FuncionS(0, 7 - 1)    7 + 21 = 28
            FuncionS(0, 6)      b(6) + FuncionS(0, 6 - 1)    6 + 15 = 21
            FuncionS(0, 5)      b(5) + FuncionS(0, 5 - 1)    5 + 10 = 15
            FuncionS(0, 4)      b(4) + FuncionS(0, 4 - 1)    4 + 6  = 10
            FuncionS(0, 3)      b(3) + FuncionS(0, 3 - 1)    3 + 3  = 6
            FuncionS(0, 2)      b(2) + FuncionS(0, 2 - 1)    2 + 1  = 3
            FuncionS(0, 1)      b(1) + FuncionS(0, 1 - 1)    1 + 0  = 1
            FuncionS(0, 0)      0                            0
            */
            // Sesión 28: Número Perfecto
            // Invocación e impresión
            Console.WriteLine($"Devolución: {FunciónR(m, m)}");
            int NúmeroPerfecto(int n, int p)
            {
                if(n - 1 == 1)
                {
                    return n - 1;
                }
                else
                {
                    if(p % (n - 1) == 0)
                    {
                        return (n - 1) + NúmeroPerfecto(n - 1, p);
                    }
                    else
                    {
                        return (n - n) + NúmeroPerfecto(n - 1, p);
                    }
                }
            }
            Console.WriteLine($"Número perfecto: {NúmeroPerfecto(28, 28)}");
            /*
            Manlio Bojórquez Rodríguez  331-02
            Invocaciones                Devoluciones                            Evaluaciones
            NúmeroPerfecto(28, 28)      (28 - 28) + NúmeroPerfecto(27, 28)      28 - 28 + 28 = 28
            NúmeroPerfecto(27, 28)      (27 - 27) + NúmeroPerfecto(26, 28)      27 - 27 + 28 = 28
            NúmeroPerfecto(26, 28)      (26 - 26) + NúmeroPerfecto(25, 28)      26 - 26 + 28 = 28
            NúmeroPerfecto(25, 28)      (25 - 25) + NúmeroPerfecto(24, 28)      25 - 25 + 28 = 28
            NúmeroPerfecto(24, 28)      (24 - 24) + NúmeroPerfecto(23, 28)      24 - 24 + 28 = 28
            NúmeroPerfecto(23, 28)      (23 - 23) + NúmeroPerfecto(22, 28)      23 - 23 + 28 = 28
            NúmeroPerfecto(22, 28)      (22 - 22) + NúmeroPerfecto(21, 28)      22 - 22 + 28 = 28
            NúmeroPerfecto(21, 28)      (21 - 21) + NúmeroPerfecto(20, 28)      21 - 21 + 28 = 28
            NúmeroPerfecto(20, 28)      (20 - 20) + NúmeroPerfecto(19, 28)      20 - 20 + 28 = 28
            NúmeroPerfecto(19, 28)      (19 - 19) + NúmeroPerfecto(18, 28)      19 - 19 + 28 = 28
            NúmeroPerfecto(18, 28)      (18 - 18) + NúmeroPerfecto(17, 28)      18 - 18 + 28 = 28
            NúmeroPerfecto(17, 28)      (17 - 17) + NúmeroPerfecto(16, 28)      17 - 17 + 28 = 28
            NúmeroPerfecto(16, 28)      (16 - 16) + NúmeroPerfecto(15, 28)      16 - 16 + 28 = 28
            NúmeroPerfecto(15, 28)      (15 - 1) + NúmeroPerfecto(14, 28)       15 - 1 + 14 = 28
            NúmeroPerfecto(14, 28)      (14 - 14) + NúmeroPerfecto(13, 28)      14 - 14 + 14 = 14
            NúmeroPerfecto(13, 28)      (13 - 13) + NúmeroPerfecto(12, 28)      13 - 13 + 14 = 14
            NúmeroPerfecto(12, 28)      (12 - 12) + NúmeroPerfecto(11, 28)      12 - 12 + 14 = 14
            NúmeroPerfecto(11, 28)      (11 - 11) + NúmeroPerfecto(10, 28)      11 - 11 + 14 = 14
            NúmeroPerfecto(10, 28)      (10 - 10) + NúmeroPerfecto(9, 28)       10 - 10 + 14 = 14
            NúmeroPerfecto(9, 28)       (9 - 9) + NúmeroPerfecto(8, 28)         9 - 9 + 14 = 14
            NúmeroPerfecto(8, 28)       (8 - 1) + NúmeroPerfecto(7, 28)         8 - 1 + 7 = 14
            NúmeroPerfecto(7, 28)       (7 - 7) + NúmeroPerfecto(6, 28)         7 - 7 + 7 = 7
            NúmeroPerfecto(6, 28)       (6 - 6) + NúmeroPerfecto(5, 28)         6 - 6 + 7 = 7
            NúmeroPerfecto(5, 28)       (5 - 1) + NúmeroPerfecto(4, 28)         5 - 1 + 3 = 7
            NúmeroPerfecto(4, 28)       (4 - 4) + NúmeroPerfecto(3, 28)         4 - 4 + 3 = 3
            NúmeroPerfecto(3, 28)       (3 - 1) + NúmeroPerfecto(2, 28)         3 - 1 + 1 = 3
            NúmeroPerfecto(2, 28)       2 - 1                                   2 - 1 = 1
            */
        }
    }
}