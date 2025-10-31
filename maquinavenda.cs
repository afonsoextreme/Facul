
class Program
{
    static void Main()
    {
        var produtos = new Dictionary<string, (string Nome, double Preco, int Stock)>
        {
            {"1", ("Barra de Chocolate", 1.50, 10)},
            {"2", ("Batata Frita", 1.80, 10)},
            {"3", ("Refrigerante", 2.00, 10)},
            {"11", ("Água 500ml", 1.20, 10)},
            {"12", ("Bolachas", 1.60, 10)},
            {"13", ("Café", 1.00, 10)},
            {"21", ("Chocolate Barato", 0.80, 10)},
            {"22", ("Barra de Cereal", 1.30, 10)}
        };

        double total = 0;
        bool novaCompra = true;

        while (true)
        {
            if (novaCompra)
            {
                total = 0;
                novaCompra = false;
                Console.Clear();
                Console.WriteLine("\t\tMÁQUINA DE VENDAS\t\t\t");
            }

            Console.WriteLine("\nNº\tItem\t\t\t\tPreço (€)");
            Console.WriteLine("------------------------------------------------");

            foreach (var p in produtos)
            {
                string nomeFormatado = p.Value.Nome.PadRight(25);
                Console.WriteLine($"{p.Key}\t{nomeFormatado}\t{p.Value.Preco,6:F2}");
            }

            Console.WriteLine($"\nTotal atual: €{total:F2}");
            Console.Write("Selecione um produto (00–99), F para finalizar, X para cancelar: ");
            string input = Console.ReadLine()?.ToUpper();

            if (input == "X")
            {
                Console.WriteLine("\nCompra cancelada, Introduza um Produto!\n");
                Console.WriteLine("Clique na tela para continuar...");
                Console.ReadKey();
                novaCompra = true;
                continue;
            }

            if (input == "F")
            {
                if (total == 0)
                {
                    Console.WriteLine("\nCesto vazio — não é possível finalizar a compra.\n");
                    continue;
                }

                Console.WriteLine($"\nPagamento processado. Total: €{total:F2}");
                Console.WriteLine("Obrigado pela compra!\n");
                novaCompra = true;
                continue;
            }

            if (produtos.ContainsKey(input))
            {
                var produto = produtos[input];

                if (produto.Stock <= 0)
                {
                    Console.WriteLine("\nSem stock disponível!\n");
                    continue;
                }

                Console.Write("Quantidade desejada: ");
                if (int.TryParse(Console.ReadLine(), out int qtd) && qtd > 0)
                {
                    if (qtd <= produto.Stock)
                    {
                        total += produto.Preco * qtd;
                        produtos[input] = (produto.Nome, produto.Preco, produto.Stock - qtd);
                        Console.WriteLine($"\n{qtd}x {produto.Nome} adicionados ao cesto. Total: €{total:F2}\n");
                    }
                    else
                    {
                        Console.WriteLine("\nQuantidade Indisponivel.\n");
                    }
                }
                else
                {
                    Console.WriteLine("\nQuantidade inválida.\n");
                }
            }
            else
            {
                Console.WriteLine("\nCódigo inválido! Tente novamente.\n");
            }
        }
    }
}