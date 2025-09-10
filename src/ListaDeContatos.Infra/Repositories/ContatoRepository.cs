using ListaDeContatos.Domain.Entidades;
using ListaDeContatos.Domain.Interfaces;
using System.Collections.Generic;
using System.Linq;

namespace ListaDeContatos.Infra.Repositories;

public class ContatoRepository : IContatoRepository
{
    private readonly List<Contato> _contatos = new List<Contato>();
    private int _proximoId = 1;

    public void Adicionar(Contato contato)
    {
        contato.Id = _proximoId++;
        _contatos.Add(contato);
    }

    public void Remover(int id)
    {
        var contato = ObterPorId(id);
        if (contato != null)
            _contatos.Remove(contato);
    }

    public void Atualizar(Contato contato)
    {
        var existente = ObterPorId(contato.Id);
        if (existente != null)
        {
            existente.Nome = contato.Nome;
            existente.Email = contato.Email;
            existente.Telefone = contato.Telefone;
        }
    }

    public Contato ObterPorId(int id)
    {
        var contato = _contatos.FirstOrDefault(c => c.Id == id);
        if (contato == null)
            throw new KeyNotFoundException($"Contato com ID {id} não encontrado.");
        return contato;
    }

    public List<Contato> ObterTodos()
    {
        return _contatos.ToList();
    }

    public List<Contato> BuscarPorNome(string nome)
    {
        return _contatos.Where(c => c.Nome.Contains(nome, StringComparison.OrdinalIgnoreCase)).ToList();
    }
}
