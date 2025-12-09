using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Aula_08._12
{
    public class Caixa
    {
        public double ValorCaixa { get; set; }

        public double valorTotalCaixa(double total)
        {
            return ValorCaixa += total;
        }
        
    }
}