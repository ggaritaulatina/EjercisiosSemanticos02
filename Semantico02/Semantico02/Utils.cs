using System;

namespace Semantico02
{
    internal class Utils
    {
        public void _fibonacci(int _limite)
        {
            int _acum1 = 0, _acum2 = 1;
            for (int x = 1; x <= _limite; x++)
            {
                int _temporal = _acum1;
                _acum1 = _acum2;
                _acum2 = _temporal + _acum2;

                Console.Write(_temporal.ToString() + ((_acum1 <= _limite) ? ", " : ""));

                if (_acum1 > _limite) {
                    break;
                }
            }
        }

        public bool _esPrimo(int _numero)
        {
            return _numero % 2 != 0;
        }

        public bool _esPalindromo(string _texto)
        {
            _texto = _texto.Replace(" ", "").ToLower();
            char[] array = _texto.ToCharArray();
            Array.Reverse(array);
            return _texto == new string(array);
        }

        public int _sumaPares(int _limite)
        {
            int _suma = 0;
            for (int x = 0; x <= _limite; x++)
            {
                if (x % 2 == 0)
                {
                    _suma += x;
                }
            }
            return _suma;
        }

        public void _tablasDeMultiplicar()
        {
            for (int x = 1; x <= 10; x++)
            {
                for (int y = 1; y <= 10; y++)
                {
                    Console.WriteLine(x.ToString() + " * " + y.ToString() + " = " + (x * y).ToString());
                }
                Console.WriteLine();
            }
        }

        public int _conteoVocales(string _texto) {
            string _vocales = "aeiou";
            int conteo = 0;
            foreach(char letra in _texto.ToCharArray())
            {
                if (_vocales.Contains(letra)){
                    conteo++;
                }
            }
            return conteo;
        }
    }
}
