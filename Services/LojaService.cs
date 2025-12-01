using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text.Json;
using SistemaVendaApp.Models;

namespace SistemaVendaApp.Services
{

    class LojaService
    {
        private static readonly string DataFolder = Path.Combine(AppContext.BaseDirectory, "data");
        private static readonly string ArquivoProdutos = Path.Combine(DataFolder, "produtos.json");
        private static readonly string ArquivoClientes = Path.Combine(DataFolder, "clientes.json");
        private static readonly string ArquivoVendas = Path.Combine(DataFolder, "vendas.json");

        public List<Produto> ListaProdutos { get; set; } = new List<Produto>();
        public List<Cliente> ListaClientes { get; set; } = new List<Cliente>();
        public List<Venda> ListaVendas { get; set; } = new List<Venda>();

        public LojaService()
        {
            Directory.CreateDirectory(DataFolder);
            CarregarDados();
        }

        public void AdicionarProduto(Produto produto)
        {
            if (ListaProdutos.Exists(p => p.Id == produto.Id))
            {
                Console.WriteLine($"Produto '{produto.NomeProduto}' já cadastrado (Id {produto.Id}.");
                return;
            }
            ListaProdutos.Add(produto);
            Console.WriteLine($"Produto '{produto.NomeProduto}' adicionado.");
            SalvarProdutos();
        }

        public void RemoverProduto(int id)
        {
            var produto = ListaProdutos.Find(p => p.Id == id);
            if (produto != null)
            {
                ListaProdutos.Remove(produto);
                Console.WriteLine($"Produto '{produto.NomeProduto}' removido.");
                SalvarProdutos();
            }
            else
            {
                Console.WriteLine("Produto nao encontrado");
            }
        }

        public void AdicionarCliente(Cliente cliente)
        {
            if (ListaClientes.Exists(c => c.Id == cliente.Id))
            {
                Console.WriteLine($"Cliente '{cliente.Nome}' já cadastrado (Id {cliente.Id}).");
                return;
            }
            ListaClientes.Add(cliente);
            Console.WriteLine($"Cliente '{cliente.Nome}' adicionado. ID: {cliente.Id}");
            SalvarClientes();
        }

        public void RemoverCliente(int id)
        {
            var cliente = ListaClientes.Find(c => c.Id == id);
            if (cliente != null)
            {
                ListaClientes.Remove(cliente);
                Console.WriteLine($"Cliente '{cliente.Nome}' removido.");
                SalvarClientes();
            }
            else 
            {
                Console.WriteLine($"Cliente '{cliente.Nome}' nao encontrado.");
            }    
        }

        public void RegistrarVenda(Venda venda)
        {
            foreach (var item in venda.Itens)
            {
                if (item.Quantidade > item.Produto.Quantidade)
                {
                    Console.WriteLine($"Estoque insuficiente para {item.Produto.NomeProduto}. Venda não registrada.");
                    return;
                }
            }

            foreach (var item in venda.Itens)
                item.Produto.Quantidade -= item.Quantidade;

            ListaVendas.Add(venda);
            Console.WriteLine("Venda registrada com sucesso!");
            SalvarVendas();
            SalvarProdutos();
        }

        public void ListarProdutos()
        {
            Console.WriteLine("=== LISTA DE PRODUTOS ===");
            if (ListaProdutos.Count == 0)
            {
              Console.WriteLine("Nenhum produto cadastrado.");  
            }
            foreach (var p in ListaProdutos)
            {
                Console.WriteLine(p.MostrarProduto());
            }
        }

        public void ListarClientes()
        {
            Console.WriteLine("=== LISTA DE CLIENTES ===");
            if (ListaClientes.Count == 0)
            {
                Console.WriteLine("Nenhum cliente cadastrado.");
            } 
            foreach (var c in ListaClientes)
            {
                Console.WriteLine(c.MostrarCliente());
            }
        }

        public void ListarVendas()
        {
            Console.WriteLine("=== LISTAR VENDAS ===");
            if (ListaVendas.Count == 0)
            {
                Console.WriteLine("Nenhuma venda cadastrada.");
            }
            foreach (var v in ListaVendas)
            {
                Console.WriteLine($"Venda {v.Id}: {(v.Cliente != null ? v.Cliente.Nome : "-")} - {v.Date} - {v.CalcularTotal():F2}");
            }
        }

        private void SalvarProdutos() =>
            File.WriteAllText(ArquivoProdutos,
                JsonSerializer.Serialize(ListaProdutos, new JsonSerializerOptions { WriteIndented = true }));

        private void SalvarClientes() =>
            File.WriteAllText(ArquivoClientes,
                JsonSerializer.Serialize(ListaClientes, new JsonSerializerOptions { WriteIndented = true }));

        private void SalvarVendas() =>
            File.WriteAllText(ArquivoVendas,
                JsonSerializer.Serialize(ListaVendas, new JsonSerializerOptions { WriteIndented = true }));

        private void CarregarDados()
        {
            if (File.Exists(ArquivoProdutos))
                ListaProdutos = JsonSerializer.Deserialize<List<Produto>>(File.ReadAllText(ArquivoProdutos)) ?? new List<Produto>();

            if (File.Exists(ArquivoClientes))
                ListaClientes = JsonSerializer.Deserialize<List<Cliente>>(File.ReadAllText(ArquivoClientes)) ?? new List<Cliente>();

            if (File.Exists(ArquivoVendas))
                ListaVendas = JsonSerializer.Deserialize<List<Venda>>(File.ReadAllText(ArquivoVendas)) ?? new List<Venda>();
        }
    }
}

