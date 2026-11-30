# Gastos al Día - Aplicación de Control de Gastos

## Descripción
Aplicación de escritorio (Windows Forms) para registrar, consultar, editar y eliminar gastos personales. Desarrollada en **arquitectura por capas** con **Entity Framework Core + SQLite**, siguiendo principios de **encapsulamiento**, **validaciones** y **inversión de dependencias** mediante interfaz de repositorio.

---

## Integrantes

| Integrante | Responsabilidad |
|------------|-----------------|
| **Miguel Angel Garcia** | Capa Modelos (`GastosAlDia.Modelos`) + Capa Datos (`GastosAlDia.Datos`): Entidades `Gasto`, `CategoriaGasto`, interfaz `IRepositorioGastos`, validaciones de dominio, `GastosAlDiaContext` (EF Core), `RepositorioEf`, migración y *seed* de categorías |
| **Esteban Ramirez Verdugo** | Capa Servicios (`GastosAlDia.Servicios`): `ServicioGastos` con lógica de negocio y **3 reportes LINQ** |
| **David Velasquez Alarcon** | Capa Escritorio (`GastosAlDia`): Windows Forms (`FormPrincipal`, `FormGasto`), validaciones UI con `ErrorProvider`, documentación y README |

---

## Arquitectura en Capas

```
┌─────────────────────┐
│  GastosAlDia        │  ← David Velasquez Alarcon (Windows Forms UI)
│  (Escritorio)       │
└─────────┬───────────┘
          │ usa
┌─────────▼───────────┐
│  GastosAlDia.Servicios │  ← Esteban Ramirez Verdugo (Lógica + Reportes LINQ)
│  ServicioGastos     │
└─────────┬───────────┘
          │ usa (interfaz)
┌─────────▼───────────┐
│  GastosAlDia.Datos  │  ← Miguel Angel Garcia (EF Core + SQLite)
│  RepositorioEf      │
│  GastosAlDiaContext │
└─────────┬───────────┘
          │ usa
┌─────────▼───────────┐
│  GastosAlDia.Modelos│  ← Miguel Angel Garcia (Entidades + Interfaz)
│  Gasto, CategoriaGasto│
│  IRepositorioGastos │
└─────────────────────┘
```

---

## Tecnologías
- **.NET 9 / 10** (Windows Forms)
- **Entity Framework Core 9** + **SQLite** (`Microsoft.EntityFrameworkCore.Sqlite`)
- **Arquitectura por capas** con inversión de dependencias (`IRepositorioGastos`)
- **Validaciones** en dominio (excepciones `ArgumentException`) y UI (`ErrorProvider`)

---

## Base de Datos - Tablas

### `CategoriaGasto`
| Columna | Tipo | Descripción |
|---------|------|-------------|
| `Id` | `INTEGER` PK | Identificador único (autoincremental) |
| `Nombre` | `TEXT NOT NULL` | Nombre de la categoría (ej. "Alimentación", "Transporte") |

**Datos de ejemplo (seed automático):**
- Alimentación
- Transporte
- Entretenimiento
- Salud
- Otros

### `Gasto`
| Columna | Tipo | Descripción |
|---------|------|-------------|
| `Id` | `INTEGER` PK | Identificador único |
| `Descripcion` | `TEXT NOT NULL` | Descripción del gasto |
| `Monto` | `REAL NOT NULL` | Importe (> 0) |
| `Fecha` | `TEXT NOT NULL` | Fecha del gasto (≤ hoy) |
| `CategoriaGastoId` | `INTEGER FK` | Referencia a `CategoriaGasto.Id` |

**Relación:** `CategoriaGasto 1 ──< N Gasto`

---

## Funcionalidades

| Función | Dónde | Validación |
|---------|-------|------------|
| **Registrar gasto** | `FormGasto` (nuevo) | Descripción obligatoria, Monto > 0, Fecha ≤ hoy, Categoría obligatoria |
| **Consultar gastos** | `FormPrincipal` (DataGridView) | Lista ordenada por fecha descendente |
| **Editar gasto** | `FormGasto` (carga existente) | Mismas validaciones que registrar |
| **Eliminar gasto** | `FormPrincipal` | Confirmación antes de borrar |
| **Reporte: Gastos de hoy** | Panel derecho (`lblHoy`) | LINQ: `Where(g => g.Fecha.Date == DateTime.Today)` |
| **Reporte: Total por categoría** | Panel derecho (`lstCategorias`) | LINQ: `GroupBy` + `Select` + `OrderByDescending` |
| **Reporte: Total mes actual** | Panel derecho (`lblTotalMes`) | LINQ: `Where` mes/año actual + `Sum` |

> **La aplicación nunca se cierra por un dato inválido:** todas las operaciones están envueltas en `try/catch` y la UI usa `ErrorProvider` para mostrar errores sin cerrar el formulario.

---

## Cómo Ejecutar

### Requisitos
- [.NET SDK 9.0+](https://dotnet.microsoft.com/download) (o 10.0 para el proyecto Escritorio)
- Windows (para Windows Forms)

### Pasos
```bash
# 1. Clonar el repositorio
git clone <url-del-repo>
cd GastosAlDia

# 2. Restaurar dependencias y compilar
dotnet build

# 3. Ejecutar la aplicación
dotnet run --project GastosAlDia/GastosAlDia.csproj
```

Al abrir por primera vez, se crea automáticamente `gastosaldia.db` con las 5 categorías de ejemplo.

---

## Captura de Pantalla

![Ventana principal](boceto_pantalla_app.png)

*Ventana principal: lista de gastos (izquierda) y panel de resumen con 3 reportes (derecha).*

---

## Estructura del Proyecto

```
GastosAlDia.sln
├── GastosAlDia/                 # David Velasquez Alarcon - Capa Escritorio (WinForms)
│   ├── FormPrincipal.cs         # Ventana principal + DataGridView + Reportes
│   ├── FormGasto.cs             # Formulario registrar/editar + ErrorProvider
│   ├── Program.cs               # Entry point
│   └── GastosAlDia.csproj
├── GastosAlDia.Modelos/         # Miguel Angel Garcia - Capa Modelos
│   ├── Gasto.cs                 # Entidad con validaciones en constructor/setters
│   ├── CategoriaGasto.cs        # Entidad categoría
│   ├── IRepositorioGastos.cs    # Interfaz repositorio (inversión de dependencias)
│   └── GastosAlDia.Modelos.csproj
├── GastosAlDia.Datos/           # Miguel Angel Garcia - Capa Datos (EF Core)
│   ├── GastosAlDiaContext.cs    # DbContext SQLite
│   ├── RepositorioEf.cs         # Implementación IRepositorioGastos + seed
│   └── GastosAlDia.Datos.csproj
├── GastosAlDia.Servicios/       # Esteban Ramirez Verdugo - Capa Servicios
│   ├── ServicioGastos.cs        # Lógica negocio + 3 Reportes LINQ
│   └── GastosAlDia.Servicios.csproj
├── README.md                    # Este archivo
├── .gitignore
├── Directory.Build.props
└── Documentación/
    ├── 01_Requerimientos_GastosAlDia.docx
    ├── 02_Cronograma_GastosAlDia.xlsx
    ├── 03_GastosAlDia.fprg
    ├── 04_Codigo_Flowgorithm_CSharp.cs
    ├── 05_Afiche_GastosAlDia.pptx
    └── captura_diagrama_flowgorithm.png
```

---

## Commits Representativos

```text
b225b95 Modelos y Datos - GastosAlDia
36eea8c Gastos al día - Servicios
fa7cb1d Ventas_Y_Documentacion_Gastos_Al_Dia
68f6060 Merge con Miguel
de0e13f mergesito
30dc53f Merge final, proyecto completo
45d6080 Version terminada, con interfaces, y arreglos a bugs que se presentaron
```

---

## Licencia
Proyecto académico - Control de gastos personales.