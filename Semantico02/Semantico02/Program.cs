namespace Semantico02
{
    internal class Program
    {
        public static Utils utilidades = new Utils();

        static void Main(string[] args)
        {
            Console.WriteLine("FIBONACCI - Digite el limite: ");
            int numero1 = int.Parse(Console.ReadLine()!);
            utilidades._fibonacci(numero1);

            Console.WriteLine();

            Console.WriteLine("NUMERO PRIMO - Digite el numero: ");
            int numero2 = int.Parse(Console.ReadLine()!);
            if (utilidades._esPrimo(numero2))
            {
                Console.WriteLine("El numero es primo");
            }
            else
            {
                Console.WriteLine("El numero no es primo");
            }

            Console.WriteLine();

            Console.WriteLine("PALINDROMO - Digite el texto: ");
            string texto1 = Console.ReadLine()!;
            if (utilidades._esPalindromo(texto1))
            {
                Console.WriteLine("El texto es palindromo");
            }
            else
            {
                Console.WriteLine("El texto no es palindromo");
            }

            Console.WriteLine();

            Console.WriteLine("SUMA DE PARES - Digite el numero: ");
            int numero3 = int.Parse(Console.ReadLine()!);
            int suma = utilidades._sumaPares(numero3);
            Console.WriteLine("La suma de los pares es: " + suma.ToString());

            Console.WriteLine();

            Console.WriteLine("TABLAS DE MULTIPLICAR HASTA 10");
            utilidades._tablasDeMultiplicar();

            Console.WriteLine();

            Console.WriteLine("CONTEO DE VOCALES - Digite el texto: ");
            string texto2 = Console.ReadLine()!;
            int conteo = utilidades._conteoVocales(texto2);
            Console.WriteLine("El texto tiene: " + conteo.ToString() + (conteo > 1 ? " vocales." : " vocal."));
        }
    }
}
