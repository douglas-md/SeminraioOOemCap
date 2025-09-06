using System;

public class ReservaSala
{
    public int SalaId { get; }
    public string Solicitante { get; }
    public DateTime Inicio { get; }
    public DateTime Termino { get; }

    public ReservaSala(int salaId, string solicitante, DateTime inicio, DateTime termino)
    {
        if (string.IsNullOrWhiteSpace(solicitante))
        {
            throw new ArgumentException("O nome do solicitante não pode ser nulo ou vazio.", nameof(solicitante));
        }

        if (inicio <= DateTime.Now)
        {
            throw new ArgumentException("A data de início da reserva deve ser no futuro.", nameof(inicio));
        }

        if (termino <= inicio)
        {
            throw new ArgumentException("A data de término deve ser posterior à data de início.", nameof(termino));
        }

        if (termino.Subtract(inicio).TotalMinutes <= 0)
        {
            throw new ArgumentException("A reserva deve ter uma duração válida.", nameof(termino));
        }

        this.SalaId = salaId;
        this.Solicitante = solicitante;
        this.Inicio = inicio;
        this.Termino = termino;
    }
}