# GameBacklog

Aplicación móvil para organizar la lista de videojuegos pendientes. Permite registrar videojuegos, clasificarlos por plataforma y género, cambiar su estado (Pendiente, Jugando, Terminado, Abandonado) y anotar sesiones de juego con fecha y comentario. Los datos se guardan en una base SQLite local.

## Tecnologías utilizadas

- C# con .NET MAUI (.NET 10)
- Patrón MVVM (`INotifyPropertyChanged`, `ObservableCollection`, `ICommand` / `Command`, Data Binding).
- SQLite local con el paquete NuGet `sqlite-net-pcl`.
- Dependencias nativa de .NET MAUI.

## Estructura de carpetas

```
GameBacklog/
├── App.xaml / App.xaml.cs
├── AppShell.xaml / .xaml.cs
├── MauiProgram.cs
├── Models/
│   ├── Plataforma.cs
│   ├── Genero.cs
│   ├── Juego.cs
│   └── SesionJuego.cs
├── Views/
│   ├── DashboardPage.xaml / .cs
│   ├── BibliotecaPage.xaml / .cs
│   ├── JuegoFormPage.xaml / .cs
│   └── DetalleJuegoPage.xaml / .cs
├── ViewModels/
│   ├── BaseViewModel.cs
│   ├── DashboardViewModel.cs
│   ├── BibliotecaViewModel.cs
│   ├── JuegoFormViewModel.cs
│   └── DetalleJuegoViewModel.cs
└── Services/
    └── DatabaseService.cs
```

## Diagrama Entidad-Relación

```
DIAGRAMA MER
    PLATAFORMAS 1--N JUEGOS : "tiene"
    GENEROS 1--N JUEGOS : "clasifica"
    JUEGOS 1--N SESIONESJUEGO : "registra"

    PLATAFORMAS {
        INTEGER IdPlataforma PK
        TEXT Nombre
    }
    GENEROS {
        INTEGER IdGenero PK
        TEXT Nombre
    }
    JUEGOS {
        INTEGER IdJuego PK
        TEXT Nombre
        TEXT Estado
        INTEGER IdPlataforma FK
        INTEGER IdGenero FK
    }
    SESIONESJUEGO {
        INTEGER IdSesion PK
        INTEGER IdJuego FK
        TEXT Fecha
        TEXT Comentario
    }
```

## Base de datos SQLite

- Motor: SQLite local mediante `sqlite-net-pcl`. No requiere servidor ni credenciales.
- Archivo: `gamebacklog.db3`
- Ubicación: `Path.Combine(FileSystem.AppDataDirectory, "gamebacklog.db3")`, es decir, la carpeta privada de datos de la aplicación en el dispositivo o emulador.
- Las fechas de las sesiones se guardan como texto (`TEXT`).
- Los datos se mantienen al cerrar y volver a abrir la aplicación. Se pierden si se desinstala la aplicación o se borran los datos.

## Inicialización de las tablas

La inicialización la hace `DatabaseService.InicializarAsync()`, que se ejecuta la primera vez que cualquier página consulta datos. Si varias páginas lo llaman a la vez, todas esperan la misma inicialización. Los pasos son:

1. Crea la conexión `SQLiteAsyncConnection` en la ruta indicada arriba y activa las claves foráneas.
2. Crea las tablas `Plataformas` y `Generos` con `CreateTableAsync`.
3. Crea las tablas `Juegos` y `SesionesJuego` con `CREATE TABLE IF NOT EXISTS` (con sus claves foráneas).
4. Carga los datos iniciales solo si la tabla `Plataformas` está vacía, por lo que no se duplican en los siguientes arranques. Aunque se borren los juegos los datos no se vuelven a duplicar.

## Datos semilla iniciales

**Plataformas**

| IdPlataforma | Nombre |
|---|---|
| 1 | PC |
| 2 | PlayStation 5 |
| 3 | Xbox Series X |

**Generos**

| IdGenero | Nombre |
|---|---|
| 1 | RPG |
| 2 | Acción |
| 3 | Mundo abierto |

**Juegos**

| IdJuego | Nombre | Estado | Plataforma | Género |
|---|---|---|---|---|
| 1 | Clair Obscur: Expedition 33 | Terminado | PC | RPG |
| 2 | GTA 6 | Pendiente | PlayStation 5 | Mundo abierto |
| 3 | Metal Gear Solid 5 | Abandonado | Xbox Series X | Acción |
| 4 | Red Dead Redemption 2 | Pendiente | PC | Mundo abierto |

**SesionesJuego**

| IdSesion | Videojuego | Fecha | Comentario |
|---|---|---|---|
| 1 | Clair Obscur: Expedition 33 | 2026-10-12 | Excelente historia y combate por turnos muy dinámico. |
| 2 | Clair Obscur: Expedition 33 | 2026-10-25 | Terminé el juego. El final fue muy emotivo. |
| 3 | Metal Gear Solid 5 | 2026-09-03 | Las misiones se volvieron repetitivas, lo abandoné. |

El código que inserta estos datos está en `DatabaseService.CargarDatosInicialesAsync()`.

## Instrucciones para ejecutar el proyecto

Requisitos: Visual Studio con la extensión de .NET MAUI y .NET 10 SDK.

1. Abrir el proyecto en Visual Studio (Asegurarse de abrir desde el archivo `.csproj`).
2. Configurar el emulador o dispositivo físico (Android o iOS).

*En el primer arranque se crea la base de datos y se cargan los datos iniciales. No hace falta ninguna configuración adicional.*
