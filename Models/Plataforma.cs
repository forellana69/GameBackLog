using SQLite;

namespace GameBacklog.Models;

[Table("Plataformas")]
public class Plataforma
{
    [PrimaryKey, AutoIncrement]
    public int IdPlataforma { get; set; }

    [MaxLength(50)]
    public string Nombre { get; set; } = string.Empty;
}
