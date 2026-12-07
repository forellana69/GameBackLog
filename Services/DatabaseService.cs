using SQLite;
using GameBacklog.Models;

namespace GameBacklog.Services;

public class DatabaseService
{
    private SQLiteAsyncConnection _db = null!;
    private Task? _inicializacion;

    private const string SqlCrearJuegos = @"
        CREATE TABLE IF NOT EXISTS Juegos (
            IdJuego INTEGER PRIMARY KEY AUTOINCREMENT NOT NULL,
            Nombre TEXT NOT NULL,
            Estado TEXT NOT NULL,
            IdPlataforma INTEGER NOT NULL,
            IdGenero INTEGER NOT NULL,
            FOREIGN KEY (IdPlataforma) REFERENCES Plataformas (IdPlataforma) ON DELETE RESTRICT,
            FOREIGN KEY (IdGenero) REFERENCES Generos (IdGenero) ON DELETE RESTRICT
        )";

    private const string SqlCrearSesiones = @"
        CREATE TABLE IF NOT EXISTS SesionesJuego (
            IdSesion INTEGER PRIMARY KEY AUTOINCREMENT NOT NULL,
            IdJuego INTEGER NOT NULL,
            Fecha TEXT NOT NULL,
            Comentario TEXT NOT NULL,
            FOREIGN KEY (IdJuego) REFERENCES Juegos (IdJuego) ON DELETE CASCADE
        )";


    public async Task InicializarAsync()
    {
        _inicializacion ??= CrearBaseDeDatosAsync();
        try
        {
            await _inicializacion;
        }
        catch
        {
            _inicializacion = null;
            throw;
        }
    }

    private async Task CrearBaseDeDatosAsync()
    {
        string dbPath = Path.Combine(FileSystem.AppDataDirectory, "gamebacklog.db3");

        var opciones = new SQLiteConnectionString(dbPath, storeDateTimeAsTicks: false);
        _db = new SQLiteAsyncConnection(opciones);

        await _db.ExecuteAsync("PRAGMA foreign_keys = ON");

        await _db.CreateTableAsync<Plataforma>();
        await _db.CreateTableAsync<Genero>();
        await _db.ExecuteAsync(SqlCrearJuegos);
        await _db.ExecuteAsync(SqlCrearSesiones);

        await CargarDatosInicialesAsync();
    }

    private async Task CargarDatosInicialesAsync()
    {
        if (await _db.Table<Plataforma>().CountAsync() > 0)
        {
            return;
        }

        var pc = new Plataforma { Nombre = "PC" };
        var ps5 = new Plataforma { Nombre = "PlayStation 5" };
        var xbox = new Plataforma { Nombre = "Xbox Series X" };
        await _db.InsertAllAsync(new[] { pc, ps5, xbox });

        var rpg = new Genero { Nombre = "RPG" };
        var accion = new Genero { Nombre = "Acción" };
        var mundoAbierto = new Genero { Nombre = "Mundo abierto" };
        await _db.InsertAllAsync(new[] { rpg, accion, mundoAbierto });

        var clair = new Juego { Nombre = "Clair Obscur: Expedition 33", Estado = Juego.Terminado, IdPlataforma = pc.IdPlataforma, IdGenero = rpg.IdGenero };
        var gta = new Juego { Nombre = "GTA 6", Estado = Juego.Pendiente, IdPlataforma = ps5.IdPlataforma, IdGenero = mundoAbierto.IdGenero };
        var mgs = new Juego { Nombre = "Metal Gear Solid 5", Estado = Juego.Abandonado, IdPlataforma = xbox.IdPlataforma, IdGenero = accion.IdGenero };
        var rdr = new Juego { Nombre = "Red Dead Redemption 2", Estado = Juego.Pendiente, IdPlataforma = pc.IdPlataforma, IdGenero = mundoAbierto.IdGenero };
        await _db.InsertAllAsync(new[] { clair, gta, mgs, rdr });

        await _db.InsertAllAsync(new[]
        {
            new SesionJuego { IdJuego = clair.IdJuego, Fecha = new DateTime(2026, 10, 12), Comentario = "Excelente historia y combate por turnos muy dinámico." },
            new SesionJuego { IdJuego = clair.IdJuego, Fecha = new DateTime(2026, 10, 25), Comentario = "Terminé el juego. El final fue muy emotivo." },
            new SesionJuego { IdJuego = mgs.IdJuego, Fecha = new DateTime(2026, 9, 3), Comentario = "Las misiones se volvieron repetitivas, lo abandoné." }
        });
    }

    public async Task<List<Plataforma>> ObtenerPlataformasAsync()
    {
        await InicializarAsync();
        return await _db.Table<Plataforma>().OrderBy(p => p.Nombre).ToListAsync();
    }

    public async Task<List<Genero>> ObtenerGenerosAsync()
    {
        await InicializarAsync();
        return await _db.Table<Genero>().OrderBy(g => g.Nombre).ToListAsync();
    }

    public async Task EliminarPlataformaAsync(Plataforma plataforma)
    {
        await InicializarAsync();
        int usos = await _db.Table<Juego>().Where(j => j.IdPlataforma == plataforma.IdPlataforma).CountAsync();

        if (usos > 0)
        {
            throw new InvalidOperationException("No se puede eliminar la plataforma porque tiene videojuegos asociados.");
        }

        await _db.DeleteAsync(plataforma);
    }

    public async Task EliminarGeneroAsync(Genero genero)
    {
        await InicializarAsync();
        int usos = await _db.Table<Juego>().Where(j => j.IdGenero == genero.IdGenero).CountAsync();

        if (usos > 0)
        {
            throw new InvalidOperationException("No se puede eliminar el género porque tiene videojuegos asociados.");
        }

        await _db.DeleteAsync(genero);
    }

    public async Task<List<Juego>> ObtenerJuegosAsync()
    {
        await InicializarAsync();
        var juegos = await _db.Table<Juego>().OrderBy(j => j.Nombre).ToListAsync();
        var plataformas = await _db.Table<Plataforma>().ToListAsync();
        var generos = await _db.Table<Genero>().ToListAsync();

        foreach (var juego in juegos)
        {
            juego.NombrePlataforma = plataformas.FirstOrDefault(p => p.IdPlataforma == juego.IdPlataforma)?.Nombre ?? string.Empty;
            juego.NombreGenero = generos.FirstOrDefault(g => g.IdGenero == juego.IdGenero)?.Nombre ?? string.Empty;
        }

        return juegos;
    }

    public async Task<Juego?> ObtenerJuegoAsync(int idJuego)
    {
        var juegos = await ObtenerJuegosAsync();
        return juegos.FirstOrDefault(j => j.IdJuego == idJuego);
    }

    public async Task GuardarJuegoAsync(Juego juego)
    {
        await InicializarAsync();

        if (await _db.Table<Plataforma>().Where(p => p.IdPlataforma == juego.IdPlataforma).CountAsync() == 0)
        {
            throw new InvalidOperationException("La plataforma seleccionada no existe.");
        }

        if (await _db.Table<Genero>().Where(g => g.IdGenero == juego.IdGenero).CountAsync() == 0)
        {
            throw new InvalidOperationException("El género seleccionado no existe.");
        }

        if (juego.IdJuego != 0)
        {
            await _db.UpdateAsync(juego);
        }
        else
        {
            await _db.InsertAsync(juego);
        }
    }

    public async Task EliminarJuegoAsync(Juego juego)
    {
        await InicializarAsync();
        await _db.RunInTransactionAsync(conexion =>
        {
            conexion.Table<SesionJuego>().Delete(s => s.IdJuego == juego.IdJuego);
            conexion.Delete(juego);
        });
    }

    public async Task<List<SesionJuego>> ObtenerSesionesAsync(int idJuego)
    {
        await InicializarAsync();
        return await _db.Table<SesionJuego>()
                        .Where(s => s.IdJuego == idJuego)
                        .OrderByDescending(s => s.Fecha)
                        .ToListAsync();
    }

    public async Task GuardarSesionAsync(SesionJuego sesion)
    {
        await InicializarAsync();

        if (await _db.Table<Juego>().Where(j => j.IdJuego == sesion.IdJuego).CountAsync() == 0)
        {
            throw new InvalidOperationException("El videojuego de la sesión no existe.");
        }

        if (sesion.IdSesion != 0)
        {
            await _db.UpdateAsync(sesion);
        }
        else
        {
            await _db.InsertAsync(sesion);
        }
    }

    public async Task EliminarSesionAsync(SesionJuego sesion)
    {
        await InicializarAsync();
        await _db.DeleteAsync(sesion);
    }
}
