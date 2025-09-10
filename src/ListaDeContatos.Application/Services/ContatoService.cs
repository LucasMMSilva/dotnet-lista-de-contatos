using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ListaDeContatos.Domain.Entidades;
using ListaDeContatos.Domain.Interfaces;

namespace ListaDeContatos.Application.Services
{
    public class ContatoService
    {
        private readonly IContatoRepository _repositorio;

        public ContatoService(IContatoRepository repositorio)
        {
            _repositorio = repositorio;
        }

        public void AdicionarContato(Contato contato)
        {
            contato.Validar();
            _repositorio.Adicionar(contato);
        }

        public void RemoverContato(int id)
        {
            _repositorio.Remover(id);
        }

        public void AtualizarContato(Contato contato)
        {
            contato.Validar();
            _repositorio.Atualizar(contato);
        }

        public Contato ObterContato(int id)
        {
            return _repositorio.ObterPorId(id);
        }

        public List<Contato> ListarContatos()
        {
            return _repositorio.ObterTodos();
        }

        public List<Contato> BuscarContatosPorNome(string nome)
        {
            return _repositorio.BuscarPorNome(nome);
        }
    }
}