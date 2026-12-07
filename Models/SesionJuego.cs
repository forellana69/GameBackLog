using SQLite;

namespace GameBacklog.Models;

[Table("SesionesJuego")]
public class SesionJuego
{
    [PrimaryKey, AutoIncrement]
    public int IdSesion { get; set; }

    public int IdJuego { get; set; }

    public DateTime Fecha { get; set; } = DateTime.Today;

    [MaxLength(300)]
    public string Comentario { get; set; } = string.Empty;
}
