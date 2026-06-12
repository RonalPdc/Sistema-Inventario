# Diagrama de Clases (Arquitectura del Sistema)

A continuación se presenta el diagrama de clases en formato Mermaid que ilustra la arquitectura de N capas del sistema.

```mermaid
classDiagram
    %% Capa de Entidades
    namespace Entidades {
        class Categoria {
            +int Id
            +string Nombre
            +string Descripcion
            +DateTime FechaCreacion
            +DateTime? FechaModificacion
            +bool Activo
        }
        class Suplidor {
            +int Id
            +string NombreEmpresa
            +string NombreContacto
            +string Telefono
            +string Email
            +string SitioWeb
            +DateTime FechaCreacion
            +DateTime? FechaModificacion
            +bool Activo
        }
        class Producto {
            +int Id
            +string Nombre
            +decimal PrecioUnitario
            +int CategoriaId
            +int SuplidorId
            +DateTime FechaCreacion
            +DateTime? FechaModificacion
            +bool Activo
        }
        class FotoCategoria {
            +int Id
            +int CategoriaId
            +string RutaFoto
        }
    }

    %% Capa de Acceso a Datos
    namespace AccesoDatos {
        class IRepositorio_T_ {
            <<interface>>
            +Agregar(T entidad)
            +Actualizar(T entidad)
            +Eliminar(int id)
            +ObtenerPorId(int id) T
            +ObtenerTodos() List~T~
        }
        class CategoriaRepositorio {
            +Restaurar(int id)
            +ObtenerEliminadas() List~Categoria~
            +TieneProductosActivos(int categoriaId) bool
        }
        class SuplidorRepositorio {
            +TieneProductosActivos(int suplidorId) bool
            +Restaurar(int id)
            +ObtenerEliminados() List~Suplidor~
        }
        class ProductoRepositorio {
            +Restaurar(int id)
            +ObtenerEliminados() List~Producto~
        }
        class ConexionSingleton {
            -static ConexionSingleton instancia
            -string cadenaConexion
            +static ConexionSingleton Instancia
            +ObtenerConexion() SqlConnection
        }
        class Logger {
            -static string rutaArchivo
            +static RegistrarError(Exception ex)
        }
    }

    %% Capa de Lógica de Negocio
    namespace LogicaNegocio {
        class CategoriaServicio {
            -CategoriaRepositorio repositorio
            +Agregar(Categoria c) ResultadoOperacion~Categoria~
            +Actualizar(Categoria c)
            +Eliminar(int id)
            +ObtenerTodas() List~Categoria~
            +ObtenerPorId(int id) Categoria
            +ObtenerEliminadas() List~Categoria~
            +Restaurar(int id)
        }
        class SuplidorServicio {
            -SuplidorRepositorio repositorio
            +Agregar(Suplidor s) ResultadoOperacion
            +Actualizar(Suplidor s)
            +Eliminar(int id)
            +ObtenerTodos() List~Suplidor~
            +ObtenerPorId(int id) Suplidor
            +ObtenerEliminados() List~Suplidor~
            +Restaurar(int id)
        }
        class ProductoServicio {
            -ProductoRepositorio repositorio
            +Agregar(Producto p) ResultadoOperacion
            +Actualizar(Producto p)
            +Eliminar(int id)
            +ObtenerTodos() List~Producto~
            +ObtenerPorId(int id) Producto
            +ObtenerEliminados() List~Producto~
            +Restaurar(int id)
        }
        class ReporteServicio {
            -ProductoRepositorio productoRepositorio
            -CategoriaRepositorio categoriaRepositorio
            -SuplidorRepositorio suplidorRepositorio
            +ProductosPorCategoria() List~CategoriaConteoDTO~
            +Top5Suplidores() List~SuplidorConteoDTO~
            +ProductosPorPrecio(decimal min, decimal max, int catId) List~Producto~
            +BuscarProductos(string texto) List~Producto~
            +PromedioPreciosPorCategoria() List~PromedioCategoriaDTO~
        }
        class ResultadoOperacion {
            +bool Exitoso
            +string Mensaje
        }
        class ResultadoOperacion_T_ {
            +T Datos
        }
    }

    %% Relaciones de Herencia e Implementación
    IRepositorio_T_ <|.. CategoriaRepositorio : implements
    IRepositorio_T_ <|.. SuplidorRepositorio : implements
    IRepositorio_T_ <|.. ProductoRepositorio : implements
    ResultadoOperacion <|-- ResultadoOperacion_T_ : inherits

    %% Dependencias de Repositorios a Conexión y Logger
    CategoriaRepositorio ..> ConexionSingleton : uses
    SuplidorRepositorio ..> ConexionSingleton : uses
    ProductoRepositorio ..> ConexionSingleton : uses
    CategoriaRepositorio ..> Logger : logs
    SuplidorRepositorio ..> Logger : logs
    ProductoRepositorio ..> Logger : logs

    %% Dependencias de Servicios a Repositorios
    CategoriaServicio --> CategoriaRepositorio : references
    SuplidorServicio --> SuplidorRepositorio : references
    ProductoServicio --> ProductoRepositorio : references
    ReporteServicio --> ProductoRepositorio : references
    ReporteServicio --> CategoriaRepositorio : references
    ReporteServicio --> SuplidorRepositorio : references

    %% Relaciones de Entidades
    Producto --> Categoria : belongs to
    Producto --> Suplidor : belongs to
    FotoCategoria --> Categoria : belongs to
```
