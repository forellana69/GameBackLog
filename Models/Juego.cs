using SQLite;

namespace GameBacklog.Models;

[Table("Juegos")]
public class Juego
{
    public const string Pendiente = "Pendiente";
    public const string Jugando = "Jugando";
    public const string Terminado = "Terminado";
    public const string Abandonado = "Abandonado";

    public static readonly string[] Estados = { Pendiente, Jugando, Terminado, Abandonado };

    [PrimaryKey, AutoIncrement]
    public int IdJuego { get; set; }

    [MaxLength(100)]
    public string Nombre { get; set; } = string.Empty;

    [MaxLength(20)]
    public string Estado { get; set; } = Pendiente;

    // Claves foráneas
    public int IdPlataforma { get; set; }
    public int IdGenero { get; set; }

    [Ignore]
    public string NombrePlataforma { get; set; } = string.Empty;

    [Ignore]
    public string NombreGenero { get; set; } = string.Empty;
}
