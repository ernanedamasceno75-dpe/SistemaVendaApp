using System;
using System.Globalization;
using System.Collections.Generic;

namespace SistemaVendaApp.Models
{
    class Venda
    {
        public int Id { get; set; }
        public Cliente Cliente { get; set; }
        public List<ItemVenda> Itens { get; set; } = new List<ItemVenda>();
        public DateTime Date { get; set; }

        private static int UltimoIdGerado = 0;

        public Venda()
        {
            UltimoIdGerado++;
            Id = UltimoIdGerado;
        }

        public void AdicionarItem(ItemVenda item) => Itens.Add(item);

        public void RemoverItem(ItemVenda item) => Itens.Remove(item);

        public double CalcularTotal()
        {
            double soma = 0;
            foreach (var it in Itens)
            {
                soma += it.Subtotal();
            }
            return soma;
        }

        public void MostrarResumo()
        {
            Console.WriteLine($"===RESUMO DA VENDA (ID: {Id})===");
            Console.WriteLine($"Cliente: {(Cliente != null ? Cliente.Nome : "_")}");
            Console.WriteLine($"Data: {Date.ToString("g", CultureInfo.CurrentCulture)}");
            Console.WriteLine("Itens comprados:");
            foreach (var it in Itens)
            {
                Console.WriteLine($"{it.Produto.NomeProduto} X {it.Quantidade} -> {it.Subtotal():F2}");
            }
            Console.WriteLine($"TOTAL: {CalcularTotal():F2}");
        }
    }
}