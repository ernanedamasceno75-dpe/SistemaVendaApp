using System;
using System.Globalization;
using SistemaVendaApp.Models;
using SistemaVendaApp.Services;

namespace SistemaVendaApp
{
    class Program
    {
        static void Main()
        {
            LojaService loja = new LojaService();
            bool executando = true;

            while (executando)
            {
                MostrarMenu();
                string opcao = Console.ReadLine();
                Console.WriteLine();

                switch (opcao)
                {
                    case "1": AdicionarProduto(loja); break;
                    case "2": loja.ListarProdutos(); break;
                    case "3": RemoverProduto(loja); break;
                    case "4": AdicionarCliente(loja); break;
                    case "5": loja.ListarClientes(); break;
                    case "6": RemoverCliente(loja); break;
                    case "7": RegistrarVenda(loja); break;
                    case "8": loja.ListarVendas(); break;
                    case "0": 
                        executando = false;
                        Console.WriteLine("Encerrando o sistema..."); 
                        break;
                    default: 
                        Console.WriteLine("Opção Inválida!"); 
                        break;
                }

                Console.WriteLine();
            }
        }

        static void MostrarMenu()
        {
            Console.WriteLine("=== TABELA DE OPÇÕES ===");
            Console.WriteLine("1 - Adicionar Produto");
            Console.WriteLine("2 - Listar Produtos");
            Console.WriteLine("3 - Remover Produto");
            Console.WriteLine("4 - Adicionar Cliente");
            Console.WriteLine("5 - Listar Clientes");
            Console.WriteLine("6 - Remover Cliente");
            Console.WriteLine("7 - Registrar Venda");
            Console.WriteLine("8 - Listar Vendas");
            Console.WriteLine("0 - Sair");
            Console.WriteLine("Escolha uma opção: ");
        }

        static void AdicionarProduto(LojaService loja)
        {
            Console.Write("Nome do produto: ");
            string nome = Console.ReadLine() ?? string.Empty;
            double preco = LerDouble("Preço (ex: 12.34): ");
            int qtd = LerInt("Quantidade: ");

            Produto produto = new Produto(nome, preco, qtd);
            loja.AdicionarProduto(produto);
        }

        static void RemoverProduto(LojaService loja)
        {
            int id = LerInt("Id do produto a remover: ");
            loja.RemoverProduto(id);
        }

        static void AdicionarCliente(LojaService loja)
        {
            Console.Write("Nome do cliente: ");
            string nome = Console.ReadLine() ?? string.Empty;
            Console.WriteLine("Contato (telefone/email): ");
            string contato = Console.ReadLine() ?? string.Empty;

            Cliente cliente = new Cliente(nome, contato);
            loja.AdicionarCliente(cliente);
        }

        static void RemoverCliente(LojaService loja)
        {
            int id = LerInt("ID do cliente a remover: ");
            loja.RemoverCliente(id);
        }

        static void RegistrarVenda(LojaService loja)
        {
            int idCliente = LerInt("ID do Cliente: ");
            var cliente = loja.ListaClientes.Find(c => c.Id == idCliente);
            if (cliente == null)
            {
                Console.WriteLine("Produto não encontrado!");
                return;
            }
            

            Venda venda = new Venda {Cliente = cliente, Date = DateTime.Now };

            int qtdItens = LerInt("Quantos itens nesta venda? ");
            for (int i = 1; i <= qtdItens; i++)
            {
                int idProduto = LerInt($"ID do produto {i}: ");
                var produto = loja.ListaProdutos.Find(p => p.Id == idProduto);
                if (produto == null) 
                { 
                    Console.WriteLine("Produto não encontrado!"); 
                    continue;
                }

                int quantidade = LerInt("Quantidade: ");
                if (quantidade <= 0)
                {
                    Console.WriteLine("Quantidade inválida!");
                    continue;
                }

                ItemVenda item = new ItemVenda(produto, quantidade);
                venda.AdicionarItem(item);
            }

            loja.RegistrarVenda(venda);
            venda.MostrarResumo();
        }

        static int LerInt(string mensagem)
        {
            int valor;
            while (true)
            {
                Console.Write(mensagem);
                string entrada = Console.ReadLine();
                if (int.TryParse(entrada, out valor) && valor >= 0) break;
                Console.WriteLine("Entrada inválida! Digite um número inteiro positivo.");
            }
            return valor;
        }

        static double LerDouble(string mensagem)
        {
            double valor;
            while (true)
            {
                Console.Write(mensagem);
                string entrada = Console.ReadLine();

                if (double.TryParse(entrada, NumberStyles.Float, CultureInfo.InvariantCulture, out valor) && valor >= 0) break;

                if (double.TryParse(entrada, NumberStyles.Float, CultureInfo.CurrentCulture, out valor) && valor >= 0) break;

                Console.WriteLine("Entrada inválida! Digite um número válido (ex: 12.34 ou 12,34).");
            }
            return valor;
        }
    }
}
