using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace funciones_personalizadas
{
    internal class Program
    {
        static void sumar()
        {
            Console.WriteLine("Ingrese el primer numero");
            var a = int.Parse(Console.ReadLine());
            Console.WriteLine("Ingrese el segundo numero");
            var b = int.Parse(Console.ReadLine());
            var suma = a + b;
            Console.WriteLine($"La suma de {a}+{b} es: {suma}");
        }
        static void bienvenida(string curso = "Fundamentos de algoritmos-6414")
        {
            Console.WriteLine($"Bienvenido al curso {curso}");
        }
        static int restar(int a, int b) {
            return a - b;
        }
        static int multiplicar(ref int a)
        {
            return a * 7;
        }
        static int potencia(out int resultado, int b)
        {
            return resultado = b * b;
        }
        static int y, z;
        static string nombre = "Gustavo";
        static void saludar()
        {
            Console.WriteLine($"Hola, {nombre}");
        }
        static void menu()
        {
            int op;
            do
            {
                Console.WriteLine("--Menu de Funciones personalizadas--");
                Console.WriteLine("1.Metodo sin retorno y sin parametros");
                Console.WriteLine("2.Metodo sin retorno con argumentos");
                Console.WriteLine("3.Metodo con retorno y con parametros fijos");
                Console.WriteLine("4.Metodo con retorno, con parametros ref");
                Console.WriteLine("5.Metodo con retorno, con parametros con out devuelve varios parametros");
                Console.WriteLine("6.Metodo usando variable globes");
                Console.WriteLine("0.Salir");
                Console.WriteLine("Seleccione una opcion: ");
                op = int.Parse(Console.ReadLine());
                Console.Clear();

                switch (op)
                {
                    case 1: sumar();  break;
                    case 2: bienvenida();  break;
                    case 3:
                        var resta = restar(3, 2);
                        Console.WriteLine($"La resta es: {resta}");
                        Console.WriteLine($"La resta es : {restar(4, 3)}");
                        break;
                    case 4:
                        int a = 7;
                        multiplicar(ref a);
                        Console.WriteLine($"El valor de a es {a}");
                        Console.WriteLine($"El valor de a es: {multiplicar(ref a)}"); 
                        break;
                    case 5:
                        int valor;
                        var resultado = potencia(out valor, 4);
                        Console.WriteLine($"{resultado}");
                        break;
                    case 6: saludar(); break;
                    case 0: Console.WriteLine("Ha terminado su sesion vuelva pronto");
                        break;
                    default: Console.WriteLine("Seleccione una opcion correcta");
                        break;
                }
                Console.ReadKey();
                Console.Clear();
            } while (op != 0);
        }
        static void Main(string[] args)
        {
            menu(); 
        }
    }
}
