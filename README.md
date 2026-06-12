# Sistema de Gestión de Inventario (Categorías, Suplidores y Productos)

Este proyecto es una aplicación de escritorio desarrollada en C# y Windows Forms que permite gestionar Categorías, Suplidores y Productos de forma robusta, siguiendo los lineamientos académicos del pliego de condiciones de **ISW-124 Programación Avanzada**.

---

## 🚀 Características Clave y Requisitos Cumplidos

1. **Arquitectura por Capas Estricta (N-Layers)**:
   - **`SistemaInventario.Entidades`**: Define los modelos de datos compartidos (`Categoria`, `Suplidor`, `Producto`, `FotoCategoria`).
   - **`SistemaInventario.AccesoDatos`**: Contiene la lógica de conexión con SQL Server (ADO.NET) a través del patrón Repositorio. Totalmente desacoplada de la interfaz gráfica.
   - **`SistemaInventario.LogicaNegocio`**: Contiene las reglas del negocio, validaciones y reportes.
   - **`SistemaInventario.Presentacion`**: Interfaz de usuario construida en Windows Forms. Solo interactúa con la lógica de negocio a través de servicios, sin referencias al ensamblado de acceso a datos.

2. **Desacoplamiento Total (DAL y UI)**:
   - Se removió la referencia directa a `SistemaInventario.AccesoDatos` desde la capa de Presentación (`UI`).
   - Los servicios en la lógica de negocio (`CategoriaServicio`, `SuplidorServicio`, `ProductoServicio`, `ReporteServicio`) proveen constructores vacíos que autogestionan la instanciación de sus repositorios, logrando un desacoplamiento limpio ideal para contextos académicos sin inyección de dependencias pesada.

3. **Genérico Propio Implementado**:
   - Se diseñó la clase genérica `ResultadoOperacion<T> : ResultadoOperacion` en `SistemaInventario.LogicaNegocio.Utility`, la cual encapsula el estado de éxito, mensajes y el retorno del objeto resultante (`Datos`) para la creación de categorías.

4. **Consultas LINQ No-Triviales**:
   - Métodos complejos implementados en `ReporteServicio.cs` para el análisis de datos (agrupación de productos por categoría, promedios de precios, top suplidores, filtros avanzados por categoría y rango de precios con LINQ to Objects).

5. **Validación de Fotos en la Capa de Negocio**:
   - Validación robusta implementada en `CategoriaValidacion.cs` antes del registro que restringe el tamaño de las imágenes asociadas a un máximo de **2 MB** y solo acepta formatos válidos (`.jpg`, `.jpeg`, `.png`).

6. **Robustez y Registro de Errores (Logging)**:
   - Todas las llamadas críticas a base de datos en los repositorios de ADO.NET cuentan con manejo de excepciones `SqlException`. Los fallos se escriben automáticamente en el archivo físico `errores.log` y se propagan limpiamente.

---

## 📂 Estructura del Repositorio

- **`/src`**: Código fuente estructurado de la solución (.NET Framework 4.8 / MSBuild).
- **`/database`**: Scripts SQL de definición de datos (`schema.sql`) y carga inicial de datos (`datos.sql`).
- **`/docs`**: Diagrama de Clases y Diagrama Entidad-Relación en formato Markdown utilizando sintaxis Mermaid.
- **`/build`**: Compilado final de la aplicación en configuración *Release*.

---

## 🛠️ Instrucciones de Configuración e Inicio

### 1. Requisitos Previos
- **Microsoft SQL Server** instalado localmente o en red.
- **Visual Studio 2022** o el SDK de **.NET Framework 4.8** instalado.

### 2. Configurar la Base de Datos
1. Abra su herramienta de gestión (como *SQL Server Management Studio*).
2. Cree una nueva base de datos llamada `SistemaInventarioDb` o similar.
3. Ejecute el script DDL de creación de tablas ubicado en:
   `[Repositorio]/database/schema.sql`
4. Ejecute el script DML de carga de datos iniciales en:
   `[Repositorio]/database/datos.sql`
5. Ajuste la cadena de conexión en el archivo `App.config` del proyecto de Presentación o en su clase de conexión de datos según los parámetros de su instancia de SQL Server.

### 3. Compilación y Ejecución
- **Para ejecutar directamente desde los binarios compilados**:
  Abra la carpeta `/build` y ejecute `SistemaInventario.Presentacion.exe`.
- **Para compilar desde la consola**:
  ```bash
  dotnet build -c Release
  ```
  Esto actualizará el contenido del directorio de salida.

---

## 📊 Diagramas de Diseño y Arquitectura
- **UML Class Diagram**: Consulte [docs/diagrama_clases.md](file:///c:/Users/Ronal/source/repos/InventorySystem/docs/diagrama_clases.md).
- **Database ERD Diagram**: Consulte [docs/diagrama_er.md](file:///c:/Users/Ronal/source/repos/InventorySystem/docs/diagrama_er.md).
