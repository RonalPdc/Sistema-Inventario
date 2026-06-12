# Diagrama Entidad-Relación (Base de Datos)

A continuación se presenta el diagrama Entidad-Relación (ER) del modelo de datos utilizado por el sistema.

```mermaid
erDiagram
    CATEGORIAS {
        int Id PK "IDENTITY"
        nvarchar Nombre "UNIQUE, NOT NULL"
        nvarchar Descripcion "NOT NULL"
        datetime FechaCreacion "NOT NULL"
        datetime FechaModificacion "NULL"
        bit Activo "NOT NULL"
    }

    SUPLIDORES {
        int Id PK "IDENTITY"
        nvarchar NombreEmpresa "UNIQUE, NOT NULL"
        nvarchar NombreContacto "NOT NULL"
        nvarchar Telefono "NOT NULL"
        nvarchar Email "NOT NULL"
        nvarchar SitioWeb "NULL"
        datetime FechaCreacion "NOT NULL"
        datetime FechaModificacion "NULL"
        bit Activo "NOT NULL"
    }

    PRODUCTOS {
        int Id PK "IDENTITY"
        nvarchar Nombre "UNIQUE, NOT NULL"
        decimal PrecioUnitario "NOT NULL"
        int CategoriaId FK "NOT NULL"
        int SuplidorId FK "NOT NULL"
        datetime FechaCreacion "NOT NULL"
        datetime FechaModificacion "NULL"
        bit Activo "NOT NULL"
    }

    FOTOS_CATEGORIAS {
        int Id PK "IDENTITY"
        int CategoriaId FK "NOT NULL"
        nvarchar RutaFoto "NOT NULL"
    }

    CATEGORIAS ||--o{ PRODUCTOS : "tiene"
    SUPLIDORES ||--o{ PRODUCTOS : "provee"
    CATEGORIAS ||--o{ FOTOS_CATEGORIAS : "posee (0 a 5)"
```
