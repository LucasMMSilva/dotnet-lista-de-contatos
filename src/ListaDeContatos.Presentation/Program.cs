using ListaDeContatos.Application.Services;
using ListaDeContatos.Domain.Entidades;
using ListaDeContatos.Infra.Repositories;
using System;

namespace ListaDeContatos.Presentation
{
    class Program
    {
        static void Main(string[] args)
        {
            var repositorio = new ContatoRepository();
            var service = new ContatoService(repositorio);

            while (true)
            {
                Console.WriteLine("=== Lista de Contatos ===");
                Console.WriteLine("1 - Listar contatos");
                Console.WriteLine("2 - Adicionar contato");
                Console.WriteLine("3 - Remover contato");
                Console.WriteLine("4 - Buscar contato por nome");
                Console.WriteLine("5 - Sair");
                Console.Write("Escolha uma opção: ");

                var opcao = Console.ReadLine();
                Console.WriteLine();

                switch (opcao)
                {
                    case "1":
                        var contatos = service.ListarContatos();
                        if (contatos.Count == 0) Console.WriteLine("Nenhum contato encontrado.");
                        foreach (var c in contatos)
                            Console.WriteLine($"{c.Id} - {c.Nome} | {c.Telefone} | {c.Email}");
                        break;

                    case "2":
                        Console.Write("Nome: ");
                        var nome = Console.ReadLine();
                        Console.Write("Telefone: ");
                        var telefone = Console.ReadLine();
                        Console.Write("Email: ");
                        var email = Console.ReadLine();

                        var novoContato = new Contato { Nome = nome, Telefone = telefone, Email = email };
                        service.AdicionarContato(novoContato);
                        Console.WriteLine("Contato adicionado!");
                        break;

                    case "3":
                        Console.Write("ID do contato a remover: ");
                        if (int.TryParse(Console.ReadLine(), out int idRemover))
                        {
                            service.RemoverContato(idRemover);
                            Console.WriteLine("Contato removido!");
                        }
                        else Console.WriteLine("ID inválido.");
                        break;

                    case "4":
                        Console.Write("Nome para buscar: ");
                        var nomeBusca = Console.ReadLine();
                        var resultados = service.BuscarContatosPorNome(nomeBusca);
                        foreach (var c in resultados)
                            Console.WriteLine($"{c.Id} - {c.Nome} | {c.Telefone} | {c.Email}");
                        if (resultados.Count == 0) Console.WriteLine("Nenhum contato encontrado.");
                        break;

                    case "5":
                        return;

                    default:
                        Console.WriteLine("Opção inválida!");
                        break;
                }

                Console.WriteLine();
            }
        }
    }
}
