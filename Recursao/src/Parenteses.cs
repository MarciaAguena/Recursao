using System;
namespace Recursao
{
    public class Parenteses
    {
        public static bool verifica(string expressao)
        {
            if (expressao.Length == 0)
            {
                return true;
            }

            return verifica_rec(expressao, 0);
        }

        private static bool verifica_rec(string expressao, int contador)
        {
            // Caso base: chegou ao final da string
            if (expressao.Length == 0)
            {
                return (contador == 0);
            }
            char primeiro = expressao[0];
            string restante = expressao.Substring(1);
            if (primeiro == '(')
            {
                return verifica_rec(restante, contador + 1);
            }
            else if (primeiro == ')')
            {
                if (contador == 0)
                {
                    return false; // Fecha sem abrir
                }
                return verifica_rec(restante, contador - 1);
            }
            else
            {
                return verifica_rec(restante, contador); // Ignora outros caracteres
            }
        }
    }
}