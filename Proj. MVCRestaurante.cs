using System;
using System.Collections.Generic;

class Item
{
    public int Id { get; private set; }
    public string Descricao { get; private set; }
    public double Preco { get; private set; }

    public Item(int id, string descricao, double preco)
    {
        Id = id;
        Descricao = descricao;
        Preco = preco;
    }

    public override string ToString()
    {
        return $"{Id} - {Descricao} (R$ {Preco:F2})";
    }
}

class Pedido
{
    public int Id { get; private set; }
    public string Cliente { get; private set; }
    private List<Item> itens;

    public Pedido(int id, string cliente)
    {
        Id = id;
        Cliente = cliente;
        itens = new List<Item>();
    }

    public bool AdicionarItem(Item item)
    {
        if (itens.Count >= 10) return false;
        itens.Add(item);
        return true;
    }

    public bool RemoverItem(Item item)
    {
        if (itens.Contains(item))
        {
            itens.Remove(item);
            return true;
        }
        return false;
    }

    public double CalcularTotal()
    {
        double total = 0;
        foreach (var i in itens)
            total += i.Preco;
        return total;
    }

    public string DadosDoPedido()
    {
        string dados = $"Pedido {Id} - Cliente: {Cliente}\n";
        foreach (var i in itens)
            dados += $"   {i}\n";
        dados += $"Total: R$ {CalcularTotal():F2}";
        return dados;
    }

    public List<Item> GetItens()
    {
        return itens;
    }
}

class Restaurante
{
    private int proxPedido;
    private List<Pedido> pedidos;

    public Restaurante()
    {
        proxPedido = 1;
        pedidos = new List<Pedido>();
    }

    public bool NovoPedido(Pedido pedido)
    {
        if (pedidos.Count >= 50) return false;
        pedidos.Add(pedido);
        return true;
    }

    public Pedido BuscarPedido(Pedido pedido)
    {
        return pedidos.Find(p => p.Id == pedido.Id);
    }

    public bool CancelarPedido(Pedido pedido)
    {
        if (pedidos.Contains(pedido))
        {
            pedidos.Remove(pedido);
            return true;
        }
        return false;
    }

    public List<Pedido> ListarPedidos()
    {
        return pedidos;
    }

    public double SomaTotal()
    {
        double soma = 0;
        foreach (var p in pedidos)
            soma += p.CalcularTotal();
        return soma;
    }

    public int ProximoId()
    {
        return proxPedido++;
    }
}

class Program
{
    static void Main()
    {
        Restaurante restaurante = new Restaurante();
        int opcao;

        do
        {
            Console.WriteLine("\nMENU:");
            Console.WriteLine("0. Sair");
            Console.WriteLine("1. Criar novo pedido");
            Console.WriteLine("2. Adicionar item ao pedido");
            Console.WriteLine("3. Remover item do pedido");
            Console.WriteLine("4. Consultar pedido");
            Console.WriteLine("5. Cancelar pedido");
            Console.WriteLine("6. Listar todos os pedidos");
            Console.Write("Opção: ");
            opcao = int.Parse(Console.ReadLine());

            switch (opcao)
            {
                case 1:
                    Console.Write("Nome do cliente: ");
                    string cliente = Console.ReadLine();
                    Pedido novo = new Pedido(restaurante.ProximoId(), cliente);
                    if (restaurante.NovoPedido(novo))
                        Console.WriteLine("Pedido criado com sucesso!");
                    else
                        Console.WriteLine("Limite de pedidos atingido.");
                    break;

                case 2:
                    Console.Write("ID do pedido: ");
                    int idPedido = int.Parse(Console.ReadLine());
                    Pedido busca = new Pedido(idPedido, "");
                    var pedido = restaurante.BuscarPedido(busca);
                    if (pedido != null)
                    {
                        Console.Write("ID do item: ");
                        int idItem = int.Parse(Console.ReadLine());
                        Console.Write("Descrição: ");
                        string desc = Console.ReadLine();
                        Console.Write("Preço: ");
                        double preco = double.Parse(Console.ReadLine());

                        if (pedido.AdicionarItem(new Item(idItem, desc, preco)))
                            Console.WriteLine("Item adicionado!");
                        else
                            Console.WriteLine("Não foi possível adicionar (pedido cheio).");
                    }
                    else Console.WriteLine("Pedido não encontrado.");
                    break;

                case 3:
                    Console.Write("ID do pedido: ");
                    idPedido = int.Parse(Console.ReadLine());
                    busca = new Pedido(idPedido, "");
                    pedido = restaurante.BuscarPedido(busca);
                    if (pedido != null)
                    {
                        Console.Write("ID do item a remover: ");
                        int idItem = int.Parse(Console.ReadLine());
                        var item = pedido.GetItens().Find(i => i.Id == idItem);

                        if (item != null && pedido.RemoverItem(item))
                            Console.WriteLine("Item removido.");
                        else
                            Console.WriteLine("Item não encontrado.");
                    }
                    else Console.WriteLine("Pedido não encontrado.");
                    break;

                case 4:
                    Console.Write("ID do pedido: ");
                    idPedido = int.Parse(Console.ReadLine());
                    busca = new Pedido(idPedido, "");
                    pedido = restaurante.BuscarPedido(busca);
                    if (pedido != null)
                        Console.WriteLine(pedido.DadosDoPedido());
                    else
                        Console.WriteLine("Pedido não encontrado.");
                    break;

                case 5:
                    Console.Write("ID do pedido: ");
                    idPedido = int.Parse(Console.ReadLine());
                    busca = new Pedido(idPedido, "");
                    pedido = restaurante.BuscarPedido(busca);
                    if (pedido != null && restaurante.CancelarPedido(pedido))
                        Console.WriteLine("Pedido cancelado.");
                    else
                        Console.WriteLine("Pedido não encontrado.");
                    break;

                case 6:
                    Console.WriteLine("=== Pedidos do dia ===");
                    foreach (var p in restaurante.ListarPedidos())
                        Console.WriteLine($"Pedido {p.Id} - Cliente: {p.Cliente} - Total: R$ {p.CalcularTotal():F2}");
                    Console.WriteLine($"SOMA GERAL: R$ {restaurante.SomaTotal():F2}");
                    break;
            }

        } while (opcao != 0);
    }
}