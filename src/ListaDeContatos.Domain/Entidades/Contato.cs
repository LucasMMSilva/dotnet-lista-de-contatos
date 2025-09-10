namespace ListaDeContatos.Domain.Entidades;

public class Contato
{
    public int Id { get; set; }
    public string Nome { get; set; }
    public string Telefone { get; set; }
    public string Email { get; set; }

    public void Validar()
    {
        if (string.IsNullOrWhiteSpace(Nome))
            throw new ArgumentException("O nome do contato é obrigatório.");
        if (string.IsNullOrWhiteSpace(Telefone))
            throw new ArgumentException("O telefone do contato é obrigatório.");
        if (string.IsNullOrWhiteSpace(Email) || !Email.Contains("@"))
            throw new ArgumentException("O email do contato é inválido.");
    }
}
