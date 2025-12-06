# SistemaVendaApp – Sistema de Vendas em Consola (C# / JSON)

Este projeto é uma aplicação de consola desenvolvida em C# para gerir uma pequena loja.  
O sistema permite registar **clientes, produtos, vendas e itens de venda**, com persistência de dados em ficheiros **JSON** através da classe `LojaService`.

O utilizador interage por meio de um menu simples, onde pode adicionar, listar e remover clientes e produtos, bem como registar e consultar vendas.

## 🧩 Funcionalidades

- **Gestão de produtos**
  - Adicionar produto
  - Listar produtos
  - Remover produto

- **Gestão de clientes**
  - Adicionar cliente
  - Listar clientes
  - Remover cliente

- **Gestão de vendas**
  - Registar venda (cliente + itens + total)
  - Listar vendas registadas

- **Menu interativo em consola**

  ```csharp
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
      Console.Write("Escolha uma opção: ");
  }
