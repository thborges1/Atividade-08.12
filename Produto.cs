using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Aula_08._12
{
    public class Produto
    {
        public string Nome { get; set; }

        public double Preco { get; set; }

        public int Quantidade { get; set; }

        public Produto(string nome, double preco, int quantidade)
        {
            Nome = nome;
            Preco = preco;
            Quantidade = quantidade;
        }

        public double ValorTotal(int qntd)
        {
            return Preco * qntd;
        }

        public string MostrarProduto()
        {
            return $"Produto: {Nome} \nPreço: {Preco}  \nQuantidade: {Quantidade}";
        }

        public void RemoverDoEstoque(int qntd)
        {
            Quantidade -= qntd;
        }
    }

}