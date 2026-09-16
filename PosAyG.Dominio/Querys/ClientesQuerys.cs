namespace PosAyG.Dominio.Querys;

public class ClientesQuerys
{
    public Guid Id { get; set; }
    public string Nombre { get; set; }
    public string Telefono { get; set; }
    public decimal LimiteCredito { get; set; }
    public decimal SaldoDeuda { get; set; }
    public int Puntos { get; set; }
    public DateTime CreadoEn { get; set; }
    public bool Estado { get; set; }
}
