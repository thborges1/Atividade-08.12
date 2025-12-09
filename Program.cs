
using Aula_08._12;

bool continuar = true;
int cont = 0;
int qntd = 0;
Produto produtoSelecionado = null;

Caixa valorCaixa = new Caixa();

List<Produto> lista = new List<Produto>();

while (continuar)
{
    Console.WriteLine("\n  ///// Loja /////");
    Console.WriteLine("1 - Cadastrar seu Produto");
    Console.WriteLine("2 - Gerenciar Estoque");
    Console.WriteLine("3 - Gerenciar Caixa");
    Console.WriteLine("4 - Comprar!");
    Console.WriteLine("5 - Finalizar o Dia");
    Console.WriteLine("6 - Sair");

    int opcao = int.Parse(Console.ReadLine()!);
    switch (opcao)
    {
        case 1:
            Console.WriteLine("\n1 - Cadastrar Produto \n2 - Excluir Produto");
            int opcao2 = int.Parse(Console.ReadLine()!);
            switch (opcao2)
            {
                case 1:
                    Console.WriteLine("Digite o Nome do produto: ");
                    string nomeDoProduto = Console.ReadLine()!;

                    Console.WriteLine("Digite Preço do produto: ");
                    double precoDoProduto = double.Parse(Console.ReadLine()!);

                    Console.WriteLine("Digite o Quantidade do produto: ");
                    int qtdDoProduto = int.Parse(Console.ReadLine()!);

                    Produto novoProduto = new Produto(nomeDoProduto, precoDoProduto, qtdDoProduto);

                    lista.Add(novoProduto);

                    break;
                case 2:
                    Console.WriteLine("Escolha o número da fruta que deseja remover:");

                    for (int i = 0; i < lista.Count; i++)
                    {
                        Console.WriteLine($"{i} - {lista[i].Nome} | Preço: {lista[i].Preco} | Qtd: {lista[i].Quantidade}");
                    }

                    int indice1 = int.Parse(Console.ReadLine()!);

                    if (indice1 >= 0 && indice1 < lista.Count)
                    {
                        lista.RemoveAt(indice1);
                        Console.WriteLine("Fruta removida com sucesso!");
                    }
                    else
                    {
                        Console.WriteLine("Índice inválido!");
                    }

                    break;
                    default:
                    Console.WriteLine("Digite Um Numero Valido!");
                    break;
            }

            break;
        case 2:
            foreach (var produtos in lista)
            {
                Console.WriteLine("\n" + produtos.MostrarProduto() + "\n");
            }

            break;
        case 3:
            Console.WriteLine("Digite com Quanto voce iniciou o Dia");
            valorCaixa.ValorCaixa = double.Parse(Console.ReadLine()!);

            break;
        case 4:
            Console.WriteLine("Escolha um produto Para Comprar: ");

            foreach (var produto in lista)
            {
                Console.WriteLine($"{cont} - {produto.Nome} (Estoque: {produto.Quantidade})");
                cont++;
            }
            cont = 0;
            Console.Write("Número do produto: ");
            int indice2 = int.Parse(Console.ReadLine()!);

            produtoSelecionado = lista[indice2];

            Console.Write("Quantidade desejada: ");
            qntd = int.Parse(Console.ReadLine()!);
            foreach (var produto in lista)
            {

                if (qntd > produto.Quantidade)
                {
                    Console.WriteLine("Nao Tem essa Quantidade no Estoque");
                }
                else if (qntd < produto.Quantidade)
                {
                    produtoSelecionado.RemoverDoEstoque(qntd);

                }
                double total = produtoSelecionado.ValorTotal(qntd);

                Console.WriteLine($"\nO Valor Total dessa compra foi: R$ {total:F2}\n");
                valorCaixa.valorTotalCaixa(total);
            }

            break;
        case 5:
            Console.WriteLine("Dia Finalizado! \nProdutos Em Estoque!\n");
            foreach (var frutas in lista)
            {
                Console.WriteLine("\n" + frutas.MostrarProduto() + "\n");
            }
            Console.WriteLine("Valor Total Ganho:");
            Console.WriteLine($"{valorCaixa.ValorCaixa}");

            break;
        case 6:
            Console.WriteLine("Saindo...");
            continuar = false;
            break;
        default:
            Console.WriteLine("Digite um numero Valido!");
            break;
    }
}
