# DataCore v4.0 — Proyecto Final

## Información del proyecto

- **Institución:** UNITEC
- **Asignatura:** Estructura de Datos
- **Estudiante:** Amanda Araceli Gallardo Huerta
- **Número de cuenta:** 333009961
- **Docente:** Paula Daniela Muñoz Zarate
- **Periodo académico:** Mayo–Agosto 2026

---

## Descripción general

DataCore v4.0 es un proyecto desarrollado en C# para la asignatura de Estructura de Datos. El sistema administra registros mediante una lista simplemente enlazada y permite realizar operaciones de inserción, eliminación, consulta y ordenamiento. También incorpora algoritmos de ordenamiento como Selection Sort y QuickSort, así como una búsqueda binaria indexada para localizar registros por ID. El proyecto integra las funcionalidades desarrolladas durante las diferentes fases en una aplicación de consola.

---

## Tecnologías utilizadas

- C#
- .NET 10.0
- Visual Studio Code
- Git
- GitHub

---

## Requisitos

Para ejecutar el proyecto se requiere:

- .NET SDK 10.0 o compatible con el proyecto.
- Git, si se desea clonar el repositorio desde GitHub.

---

## Ejecución

Desde la carpeta `ProyectoFinal` ejecutar:

```bash
dotnet run
```

Para compilar el proyecto:

```bash
dotnet build
```

---

## Estructura del proyecto

| Archivo | Descripción |
|---|---|
| `Program.cs` | Contiene el flujo principal del programa y el menú de interacción con el usuario. |
| `RegistroDatos.cs` | Define la estructura de los registros utilizados por el sistema. |
| `NodoRegistro.cs` | Representa los nodos utilizados en la lista simplemente enlazada. |
| `TablaDinamica.cs` | Implementa la lista simplemente enlazada y las operaciones de administración de registros. |
| `SelectionSorter.cs` | Implementa el algoritmo Selection Sort. |
| `QuickSorter.cs` | Implementa el algoritmo QuickSort. |
| `MetricasOrdenacion.cs` | Almacena las métricas obtenidas durante los procesos de ordenamiento. |
| `ProyectoFinal.csproj` | Contiene la configuración del proyecto de C#. |
| `TEORIA.md` | Contiene información teórica relacionada con los algoritmos y estructuras utilizadas. |
| `.gitignore` | Excluye archivos y carpetas generados por la compilación o el entorno de desarrollo. |

---

## Funcionalidades implementadas

- [x] Administración de registros mediante una lista simplemente enlazada.
- [x] Inserción de registros al inicio.
- [x] Inserción de registros al final.
- [x] Eliminación de registros mediante ID.
- [x] Conversión de los registros a un arreglo.
- [x] Ordenamiento mediante Selection Sort.
- [x] Ordenamiento mediante QuickSort.
- [x] Conteo de comparaciones e intercambios durante el ordenamiento.
- [x] Medición del tiempo de ejecución.
- [x] Búsqueda binaria indexada por ID.
- [x] Menú de interacción en consola.
- [x] Validación mediante pruebas de ejecución.

---

## Algoritmos y estructuras de datos

### Lista simplemente enlazada

Los registros se administran mediante una lista simplemente enlazada. Cada nodo contiene un registro y una referencia al siguiente nodo.

La estructura permite realizar operaciones de inserción, recorrido y eliminación de registros.

### Selection Sort

Selection Sort se utiliza como uno de los algoritmos de ordenamiento implementados en el proyecto. El algoritmo realiza comparaciones sucesivas para seleccionar el elemento correspondiente y colocarlo en su posición.

### QuickSort

QuickSort utiliza un elemento pivote para dividir el conjunto de datos y ordenar recursivamente las particiones resultantes.

El proyecto también utiliza QuickSort como parte del proceso previo a la búsqueda binaria indexada.

### Búsqueda binaria indexada

La búsqueda binaria obtiene los registros almacenados en la lista como un arreglo, ordena dicho arreglo por ID mediante QuickSort y posteriormente realiza una búsqueda binaria para localizar el registro solicitado.

---

## Métricas de ordenamiento

El proyecto cuenta con una clase destinada al almacenamiento de métricas obtenidas durante los procesos de ordenamiento.

Entre las métricas consideradas se encuentran:

- Número de comparaciones.
- Número de intercambios.
- Tiempo de ejecución en milisegundos.

Estas métricas permiten observar el comportamiento de los algoritmos implementados.

---

## Control de versiones

El desarrollo del proyecto se realizó utilizando Git y GitHub.

Durante el desarrollo se utilizaron ramas de trabajo y Pull Requests para integrar progresivamente las diferentes fases del proyecto.

La versión final se encuentra integrada en la rama:

```text
main
```

La entrega final está identificada mediante el tag:

```text
v4.0
```

---

## Uso de Inteligencia Artificial

Durante el desarrollo del proyecto se utilizó ChatGPT como herramienta de apoyo para:

- Comprender los requisitos de las diferentes fases del proyecto.
- Resolver dudas relacionadas con estructuras de datos y algoritmos.
- Revisar y explicar errores de compilación.
- Apoyar en la depuración del código.
- Orientar sobre el uso de Git y GitHub.
- Revisar la estructura y documentación del proyecto.

El código fue revisado, ejecutado y validado durante el desarrollo para comprobar su funcionamiento.

---

## Referencias y créditos

- Documentación oficial de Microsoft sobre C# y .NET.
- Materiales e instrucciones proporcionados para la asignatura de Estructura de Datos.
- Documentación oficial de Git.
- Documentación oficial de GitHub.
- ChatGPT, utilizado como herramienta de apoyo durante el desarrollo, revisión y depuración del proyecto.

---

## Autor

**Amanda Araceli Gallardo Huerta**

**UNITEC — Mayo–Agosto 2026**