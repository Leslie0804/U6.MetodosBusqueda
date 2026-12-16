# Unidad 6. Métodos de búsqueda

**Estructura de Datos** · Leslie Sofia Perez Romo · Matrícula I25050555 · Grupo III Informática

Repositorio de la **Tarea 6.2: práctica de programación, implementación y evaluación empírica de búsquedas**.
También contiene, en `docs/`, el documento de la **Tarea 6.1: cuadro comparativo y análisis de complejidad de métodos de búsqueda**.

- Video de la tarea 6.1: [enlace de YouTube pendiente]
- Video de la tarea 6.2: [enlace de YouTube pendiente]

## Descripción

Programa en C# (.NET 10) con los métodos de búsqueda escritos desde cero:

| Técnica | Variante implementada | Prerrequisito |
|---------|-----------------------|---------------|
| Búsqueda secuencial | Genérica, una comparación de igualdad por posición | Ninguno |
| Búsqueda secuencial con corte | Se detiene en el primer elemento mayor que la clave | Datos ordenados |
| Búsqueda binaria | Iterativa, dos comparaciones por iteración, centro calculado sin desbordar `int` | Datos ordenados y acceso directo |
| Tabla hash con encadenamiento | Listas enlazadas por cubeta, inserción al inicio, crece al superar α = 1 | Función de dispersión |
| Tabla hash con sondeo lineal | Direccionamiento abierto con marcas de borrado, crece al superar α = 0.75 | Función de dispersión y α < 1 |

Las dos tablas aceptan dos funciones de dispersión: **división** (`h(k) = k mod m`) y **multiplicación** de Knuth (`A = (√5 − 1)/2`). Al crecer, la capacidad pasa al siguiente número primo mayor o igual a `2m + 1`.

Incluye dos experimentos:

1. **Experimento principal.** Genera N enteros distintos al azar (N = 1 000, 10 000, 100 000 y 1 000 000) con la semilla 25050555. Busca 1 000 claves existentes y 1 000 inexistentes con nueve técnicas y cuenta las **comparaciones** y las **iteraciones** de cada búsqueda. Además, las compara con la fórmula teórica, verifica cada resultado y mide el tiempo por búsqueda y el de preparación.
2. **Experimento de colisiones.** Inserta 10 000 claves aleatorias o múltiplos de 100 en tablas con m = 10 000 (no primo), m = 10 007 (primo) y con el método de la multiplicación.

## Requisitos

- [.NET SDK 10](https://dotnet.microsoft.com/download/dotnet/10.0).
- Visual Studio 2026 con la carga de trabajo "Desarrollo de escritorio de .NET" (opcional, si se usa la terminal).
- Conexión a internet la primera vez, para que NuGet descargue xUnit (solo lo usa el proyecto de pruebas).
- Opcional: Python 3 con `matplotlib` y Graphviz, solo para regenerar las gráficas y los diagramas del reporte.

## Cómo ejecutar

### En Visual Studio 2026

1. Abre `MetodosBusqueda.sln`.
2. En el Explorador de soluciones, haz clic derecho en **Busqueda.Consola** y elige **Establecer como proyecto de inicio**.
3. Para medir tiempos, cambia la configuración de **Debug** a **Release** en la barra superior.
4. Presiona **Ctrl + F5** para iniciar sin depurar.
5. Para las pruebas, abre **Prueba > Explorador de pruebas** y elige **Ejecutar todas las pruebas**. Cada prueba aparece con su ID (CP-01…CP-50).

### Por terminal

```bash
# Compilar toda la solución (debe terminar con 0 advertencias y 0 errores)
dotnet build MetodosBusqueda.sln -c Release

# Menú interactivo
dotnet run --project src/Busqueda.Consola -c Release

# Experimento completo sin menú, con exportación a CSV (unos 16 segundos)
dotnet run --project src/Busqueda.Consola -c Release -- --experimento completo --csv resultados.csv

# Versión rápida del experimento (N = 1 000 y 10 000)
dotnet run --project src/Busqueda.Consola -c Release -- --experimento rapido

# Experimento de colisiones
dotnet run --project src/Busqueda.Consola -c Release -- --colisiones --csv colisiones.csv

# Demostración automática de casos límite
dotnet run --project src/Busqueda.Consola -c Release -- --demo

# Pruebas unitarias
dotnet test
```

### Menú de la consola

```
==============================================================
 Unidad 6. Métodos de búsqueda (Estructura de Datos)
 Leslie Sofia Perez Romo  |  I25050555  |  III Informática
==============================================================
 1. Buscar en una lista con traza paso a paso (secuencial o binaria)
 2. Tabla hash interactiva (insertar, buscar, eliminar y ver colisiones)
 3. Experimento rápido (N = 1 000 y 10 000)
 4. Experimento completo (N = 1 000 a 1 000 000)
 5. Experimento de colisiones (función de dispersión y tamaño de tabla)
 6. Demostración automática de casos límite
 0. Salir
==============================================================
```

Toda la entrada se valida con `TryParse`, así que un dato mal escrito nunca cierra el programa. Los mensajes llevan los prefijos `[OK]`, `[ERROR]` y `[AVISO]`, sin colores ni emojis. Las opciones 1 y 2 muestran la traza de cada iteración y dibujan el arreglo o la tabla con sus índices.

## Estructura del repositorio

```
Unidad6-MetodosBusqueda/
├── MetodosBusqueda.sln
├── src/
│   ├── Busqueda.Core/                  Biblioteca de clases (no usa Console)
│   │   ├── Comun/                      Resultado de búsqueda, observador y validaciones
│   │   ├── Arreglos/                   Secuencial, secuencial con corte, binaria y arreglo ordenado
│   │   ├── Dispersion/                 Funciones de dispersión, números primos y tablas hash
│   │   └── Experimentos/               Generador de claves, estrategias, experimentos y CSV
│   └── Busqueda.Consola/               Aplicación de consola con menú
│       ├── Interfaz/                   Entrada validada, mensajes, vistas y traza
│       └── Opciones/                   Una clase por opción del menú
├── tests/
│   └── Busqueda.Tests/                 50 pruebas xUnit (CP-01 a CP-50)
├── herramientas/                       Gráficas, diagramas UML y pruebas funcionales
└── docs/
    ├── Tarea6.1_CuadroComparativo_Busqueda.pdf
    ├── Tarea6.2_Reporte_EvaluacionBusquedas.pdf
    └── resultados/                     CSV y salidas de los experimentos y de la demostración
```

## Complejidad

| Técnica | Prerrequisito | Mejor caso | Caso promedio | Peor caso | Espacio adicional |
|---------|---------------|-----------|---------------|-----------|-------------------|
| Secuencial | Ninguno | O(1) | O(n): (n + 1)/2 exitosa, n fallida | O(n) | O(1) |
| Secuencial con corte | Datos ordenados, O(n log n) | O(1) | O(n): ≈ n/2 exitosa y fallida | O(n) | O(1) |
| Binaria | Datos ordenados, O(n log n), y acceso directo | O(1) | O(log n) | O(log n): ⌊log₂ n⌋ + 1 iteraciones | O(1) iterativa |
| Hash con encadenamiento | Función de dispersión | O(1) | O(1 + α): 1 + α/2 exitosa, α fallida | O(n) | O(m + n) |
| Hash con sondeo lineal | Función de dispersión y α < 1 | O(1) | ½(1 + 1/(1 − α)) exitosa, ½(1 + 1/(1 − α)²) fallida | O(n) | O(m) |

Donde n es el número de datos, m el número de cubetas y α = n/m el factor de carga.

## Diagramas

### Búsqueda binaria: el rango se reduce a la mitad en cada iteración

```
 Buscar 61 en: [ 4  8 15 17 23 33 42 50 61 70 99 ]
 Índice:          0  1  2  3  4  5  6  7  8  9 10

 Iteración 1: rango [0..10], centro 5 = 33  ->  33 < 61, se descarta la mitad izquierda
 Iteración 2: rango [6..10], centro 8 = 61  ->  encontrada en la posición 8
```

### Encadenamiento: las claves que chocan forman una lista

```
 h(k) = k mod 11;   3, 14, 25 y 36 dejan residuo 3

 [0] -> null
 [3] -> 36 -> 25 -> 14 -> 3 -> null     (se inserta al inicio: O(1))
 [7] -> 18 -> 7 -> null
```

### Sondeo lineal: una casilla borrada no detiene la búsqueda

```
 Casilla:  [3]   [4]        [5]   [6]
 Contenido: 3   (borrada)    25    36      después de eliminar el 14

 Buscar 36: h(36) = 3 -> 3 no es 36 -> 4 borrada, se sigue -> 25 no es 36 -> 36 encontrado
 Si la casilla 4 estuviera vacía, la búsqueda se detendría ahí y no encontraría el 36.
```

## Resultados con N = 1 000 000

| Técnica | Iteraciones, exitosa | Iteraciones, fallida | Tiempo por búsqueda exitosa | Preparación |
|---------|---------------------:|---------------------:|----------------------------:|------------:|
| Secuencial | 508 255.25 | 1 000 000.00 | 1 241 189 ns | 0.56 ms |
| Secuencial con corte | 503 469.20 | 491 824.06 | 1 214 540 ns | 70.14 ms |
| Binaria | 19.01 | 19.96 | 160 ns | 69.00 ms |
| Hash encadenamiento (α = 1.00) | 1.45 | 0.87 | 19 ns | 86.56 ms |
| Hash sondeo lineal (α = 0.75) | 2.34 | 7.56 | 23 ns | 57.22 ms |
| Hash sondeo lineal (α = 0.90) | 5.50 | 42.77 | 32 ns | 160.60 ms |

Los 72 lotes del experimento (9 técnicas × 4 tamaños × 2 tipos de búsqueda) dieron el resultado correcto. Las mediciones se tomaron en un Intel Xeon a 2.30 GHz con Ubuntu 24.04 y .NET 10.0.16, compilando en Release; en otra computadora los tiempos cambian, pero las comparaciones y las iteraciones son las mismas porque la semilla es fija. Los CSV completos están en `docs/resultados/` y el análisis, en el reporte de la Tarea 6.2.

## Pruebas

- **50 pruebas unitarias xUnit (67 casos al expandir las teorías)**. Cubren casos normales, casos límite (arreglo vacío, extremos de `int`, colisiones forzadas, eliminación en medio de una colisión, sondeo circular) y errores. También verifican propiedades de complejidad, por ejemplo que la binaria nunca pase de ⌊log₂ n⌋ + 1 iteraciones con un millón de datos.
- **19 pruebas funcionales de la consola (CF-01 a CF-19)**. Están en `herramientas/pruebas_funcionales6.sh`.

## Herramientas

```bash
# Tablas y gráficas del reporte a partir de los CSV
python3 herramientas/graficas6.py docs/resultados/resultados-busqueda-completo.csv docs/resultados/resultados-colisiones.csv figuras tablas

# Diagramas UML (requiere Graphviz)
python3 herramientas/uml6.py figuras

# Pruebas funcionales (Linux o Git Bash)
bash herramientas/pruebas_funcionales6.sh src/Busqueda.Consola/bin/Release/net10.0/Busqueda.Consola.dll evidencias
```

## Decisiones de diseño (Clean Code)

- **Patrón Estrategia.** `IEstrategiaDeBusqueda` da la misma forma a las nueve técnicas (preparar, buscar y valor teórico), y así el experimento las mide igual.
- **Patrón Observador.** Las búsquedas informan cada iteración sin depender de la consola. El texto solo se construye si hay un observador, así que la traza no agrega tiempo al experimento.
- **El prerrequisito de orden está en los tipos.** `ArregloOrdenado<T>` solo se crea ordenando una copia o validando el orden, y la binaria solo acepta ese tipo.
- **Oráculo independiente.** El generador usa `HashSet<int>` de .NET para garantizar datos distintos; así, un error en la tabla propia no contaminaría también los datos de prueba.
- **Una clase por archivo**, nombres en español, sin números mágicos (todo es una constante con nombre), métodos cortos de una sola responsabilidad y comentarios XML con la complejidad de cada método.
- **Mensajes de error en español**, mediante la clase `Validar`.
