using SQLite;

namespace GameBacklog.Models;

[Table("Generos")]
public class Genero
{
    [PrimaryKey, AutoIncrement]
    public int IdGenero { get; set; }

    [MaxLength(50)]
    public string Nombre { get; set; } = string.Empty;
}
