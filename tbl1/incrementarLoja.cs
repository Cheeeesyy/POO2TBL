using System;
using System.Collections.Generic;
using System.Linq;

namespace IncrementalLoja
{
    public class Produto
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public decimal Preco { get; set; }

        public Produto(int id, string nome, decimal preco)
        {
            Id = id;
            Nome = nome;
            Preco = preco;
        }
    }

    public class Carrinho
    {
        public List<Produto> Produtos { get; set; }

        public Carrinho()
        {
            Produtos = new List<Produto>();
        }

        public void AdicionarProduto(Produto produto)
        {
            if (produto != null)
            {
                Produtos.Add(produto);
            }
        }

        public decimal CalcularTotal()
        {
            return Produtos.Sum(p => p.Preco);
        }

        public void ExibirCarrinho()
        {
            Console.WriteLine("=== CARRINHO ===");

            if (Produtos.Count == 0)
            {
                Console.WriteLine("Carrinho vazio.");
            }
            else
            {
                foreach (var produto in Produtos)
                {
                    Console.WriteLine($"- {produto.Nome} | R$ {produto.Preco:F2}");
                }
            }

            Console.WriteLine($"Total do carrinho: R$ {CalcularTotal():F2}");
            Console.WriteLine("================");
        }
    }

    public class Pagamento
    {
        public string TipoPagamento { get; set; }

        public Pagamento(string tipoPagamento)
        {
            TipoPagamento = tipoPagamento;
        }

        public void ProcessarPagamento(decimal valor)
        {
            Console.WriteLine();
            Console.WriteLine("=== PAGAMENTO ===");
            Console.WriteLine($"Tipo: {TipoPagamento}");
            Console.WriteLine($"Valor processado: R$ {valor:F2}");
            Console.WriteLine("Pagamento processado com sucesso!");
            Console.WriteLine("=================");
        }
    }

    public class Program
    {
        public static void Main(string[] args)
        {
            // INCREMENTO 1: Carrinho e total
            Carrinho carrinho = new Carrinho();

            carrinho.AdicionarProduto(new Produto(1, "Camiseta", 59.90m));
            carrinho.AdicionarProduto(new Produto(2, "Calça", 129.90m));

            Console.WriteLine("INCREMENTO 1 - Carrinho");
            carrinho.ExibirCarrinho();

            // INCREMENTO 2: Pagamento integrado ao total do carrinho
            Pagamento pagamento = new Pagamento("PIX");

            Console.WriteLine();
            Console.WriteLine("INCREMENTO 2 - Pagamento");
            pagamento.ProcessarPagamento(carrinho.CalcularTotal());

            Console.WriteLine();
            Console.WriteLine("Pressione qualquer tecla para finalizar...");
            Console.ReadKey();
        }
    }
}