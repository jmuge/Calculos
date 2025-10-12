using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Calculos
{
    /// <summary>
    /// Implementa operações aritméticas
    /// </summary>
    internal static class Aritmetica
    {
        /// <summary>
        /// Operação soma.
        /// </summary>
        /// <returns>Retorna a soma de dois inteiros.</returns>
        public static int Somar(int x, int y)
        {
            return x + y;
        }

        /// <summary>
        /// Operação subtrair.
        /// </summary>
        /// <returns>Retorna a diferença entre dois inteiros.</returns>
        public static int Subtrair(int x, int y)
        {
            return x - y;
        }
        
        /// <summary>
        /// Operação de multiplicação
        /// </summary>
        /// <returns>Retorna o produto de dois inteiros</returns>
        public static int Multiplicar(int x, int y)
        {
            return x * y;
        }
    }
}
