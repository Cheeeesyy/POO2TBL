using System;
using System.Collections.Generic;
using System.Linq;

namespace CascataPedidos
{
    public class Cliente
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string Email { get; set; }

        public Cliente(int id, string nome, string email)
        {
            Id = id;
            Nome = nome;
            Email = email;
        }
    }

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

    public class Pedido
    {
        public int Numero { get; set; }
        public Cliente Cliente { get; set; }
        public List<Produto> Produtos { get; set; }
        public DateTime Data { get; set; }

        public Pedido(int numero, Cliente cliente)
        {
            Numero = numero;
            Cliente = cliente;
            Produtos = new List<Produto>();
            Data = DateTime.Now;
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

        public void ExibirResumo()
        {
            Console.WriteLine("===== RESUMO DO PEDIDO =====");
            Console.WriteLine($"Pedido Nº: {Numero}");
            Console.WriteLine($"Data: {Data:dd/MM/yyyy HH:mm}");
            Console.WriteLine($"Cliente: {Cliente.Nome} | Email: {Cliente.Email}");
            Console.WriteLine();

            Console.WriteLine("Produtos:");
            foreach (var produto in Produtos)
            {
                Console.WriteLine($"- {produto.Nome} | R$ {produto.Preco:F2}");
            }

            Console.WriteLine();
            Console.WriteLine($"TOTAL: R$ {CalcularTotal():F2}");
            Console.WriteLine("============================");
        }
    }

    public class Program
    {
        public static void Main(string[] args)
        {
            // Teste mínimo solicitado pela atividade:
            // 1 cliente, 2 produtos, 1 pedido, associação e exibição do resumo.

            Cliente cliente = new Cliente(1, "Maria Silva", "maria@email.com");

            Produto produto1 = new Produto(1, "Teclado", 120.00m);
            Produto produto2 = new Produto(2, "Mouse", 80.00m);

            Pedido pedido = new Pedido(1001, cliente);
            pedido.AdicionarProduto(produto1);
            pedido.AdicionarProduto(produto2);

            pedido.ExibirResumo();

            Console.WriteLine();
            Console.WriteLine("Pressione qualquer tecla para finalizar...");
            Console.ReadKey();
        }
    }
}