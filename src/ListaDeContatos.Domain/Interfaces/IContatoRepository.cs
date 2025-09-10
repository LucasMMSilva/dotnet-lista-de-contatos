using ListaDeContatos.Domain.Entidades;

namespace ListaDeContatos.Domain.Interfaces;
public interface IContatoRepository
{
    void Adicionar(Contato contato);
    void Remover(int id);
    void Atualizar(Contato contato);
    Contato ObterPorId(int id);
    List<Contato> ObterTodos();
    List<Contato> BuscarPorNome(string nome);
}