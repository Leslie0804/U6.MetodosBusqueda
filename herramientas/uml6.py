"""Diagramas UML de la Unidad 6 (métodos de búsqueda), en negro, divididos para que se lean a tamaño real.

Uso: python3 uml6.py <carpeta_salida>
"""
import subprocess
import sys
from pathlib import Path

from notacion_uml import ASOCIA, HERENCIA, REALIZA, USA, clase, grafo, nodo, referencia


def busquedas_en_arreglos():
    nodos = [
        nodo("Secuencial", clase("BusquedaSecuencial<T>", (), (
            "+ Buscar(T[], T) : ResultadoDeBusqueda", "+ Buscar(T[], T, observador)"))),
        nodo("ConCorte", clase("BusquedaSecuencialOrdenada<T>", (), (
            "+ Buscar(ArregloOrdenado<T>, T)", "+ Buscar(ArregloOrdenado<T>, T, observador)"))),
        nodo("Binaria", clase("BusquedaBinaria<T>", (), (
            "+ Buscar(ArregloOrdenado<T>, T)", "+ Buscar(ArregloOrdenado<T>, T, observador)"))),
        nodo("Ordenado", clase("ArregloOrdenado<T>", ("- _datos : T[]",), (
            "+ Longitud : int", "+ this[int] : T", "+ OrdenarCopia(datos) {estático}",
            "+ DesdeDatosOrdenados(datos) {estático}", "+ ACopia() : T[]"), "T : IComparable<T>")),
        nodo("Resultado", clase("ResultadoDeBusqueda", ("+ Encontrado : bool", "+ Posicion : int", "+ Comparaciones : long", "+ Iteraciones : long"), (), "record struct")),
        nodo("IObs", clase("IObservadorDeBusqueda", (), ("+ AlIterar(int, string)",), "interfaz")),
    ]
    aristas = [
        f"  ConCorte -> Ordenado {USA};", f"  Binaria -> Ordenado {USA};",
        f"  Secuencial -> Resultado {USA};", f"  ConCorte -> Resultado {USA};", f"  Binaria -> Resultado {USA};",
        f"  Secuencial -> IObs {USA};", f"  ConCorte -> IObs {USA};", f"  Binaria -> IObs {USA};",
    ]
    extra = "  { rank=same; Secuencial; ConCorte; Binaria; }\n  { rank=same; Ordenado; Resultado; IObs; }\n"
    return grafo(nodos, aristas, extra, "LR").replace("splines=ortho", "splines=ortho, ordering=out")


def tablas_hash():
    nodos = [
        nodo("ITabla", clase("ITablaHash<TClave, TValor>", (), (
            "+ Cantidad : int", "+ Capacidad : int", "+ FactorDeCarga : double",
            "+ Insertar(TClave, TValor)", "+ Buscar(TClave) : ResultadoDeBusqueda",
            "+ IntentarObtener(TClave, out TValor) : bool", "+ Eliminar(TClave) : bool",
            "+ CalcularEstadisticas() : EstadisticasDeTabla"), "interfaz")),
        nodo("Encadenada", clase("TablaHashEncadenada<TClave, TValor>", ("- _cubetas : Nodo?[]", "- _factorDeCargaMaximo"), (
            "- BuscarNodo(Nodo?, TClave)", "- Redimensionar()"))),
        nodo("Sondeo", clase("TablaHashSondeoLineal<TClave, TValor>", ("- _casillas : Casilla[]", "- _borradas : int"), (
            "- BuscarCasillaParaInsertar(TClave)", "- Redimensionar()"))),
        nodo("Nodo", clase("Nodo", ("+ Clave : TClave", "+ Valor : TValor", "+ Siguiente : Nodo?"), (), "clase anidada")),
        nodo("Casilla", clase("Casilla", ("+ Clave : TClave", "+ Valor : TValor", "+ Estado : EstadoDeCasilla"), (), "record struct anidado")),
    ]
    aristas = [
        "  ITabla -> Encadenada [dir=back, arrowtail=empty, style=dashed];",
        "  ITabla -> Sondeo [dir=back, arrowtail=empty, style=dashed];",
        "  Encadenada -> Nodo [arrowtail=diamond, dir=back, arrowhead=none];",
        "  Sondeo -> Casilla [arrowtail=diamond, dir=back, arrowhead=none];",
    ]
    return grafo(nodos, aristas, "", "TB")


def dispersion():
    nodos = [
        nodo("ITabla", referencia("ITablaHash<TClave, TValor>", "interfaz")),
        nodo("Estadisticas", clase("EstadisticasDeTabla", ("+ Cantidad : int", "+ Capacidad : int", "+ CubetasOcupadas : int", "+ Colisiones : int", "+ LongitudMaxima : int"), (), "record struct")),
        nodo("IFun", clase("IFuncionDeDispersion<TClave>", (), ("+ Nombre : string", "+ Calcular(TClave, int) : int"), "interfaz")),
        nodo("Primos", clase("NumerosPrimos", (), ("+ EsPrimo(int) : bool", "+ SiguientePrimo(int) : int"), "estática")),
        nodo("Division", clase("DispersionPorDivision<TClave>", (), ("+ Calcular(k, m) = k mod m",))),
        nodo("Multiplicacion", clase("DispersionPorMultiplicacion<TClave>", ("+ ConstanteDeKnuth = (√5 - 1) / 2",), ("+ Calcular(k, m) = ⌊m · frac(k·A)⌋",))),
    ]
    aristas = [
        f"  ITabla -> Estadisticas {USA};",
        f"  ITabla -> IFun {ASOCIA};", f"  ITabla -> Primos {USA};",
        "  IFun -> Division [dir=back, arrowtail=empty, style=dashed];",
        "  IFun -> Multiplicacion [dir=back, arrowtail=empty, style=dashed];",
    ]
    extra = "  { rank=same; ITabla; Estadisticas; }\n  { rank=same; IFun; Primos; }\n"
    return grafo(nodos, aristas, extra, "TB")


def experimentos():
    nodos = [
        nodo("Experimento", clase("Experimento", ("- _configuracion", "- _crearEstrategias"), (
            "+ Ejecutar(avance) : IReadOnlyList<...>", "- Calentar(generador)", "- MedirLote(...)"))),
        nodo("Config", clase("ConfiguracionDelExperimento", ("+ Tamanos", "+ BusquedasExitosas : int", "+ BusquedasFallidas : int", "+ Semilla : int"), (), "record")),
        nodo("Generador", clase("GeneradorDeClaves", ("- _semilla : int",), ("+ Generar(n, exitosas, fallidas)",))),
        nodo("IEst", clase("IEstrategiaDeBusqueda", (), (
            "+ Preparar(int[])", "+ Buscar(int) : ResultadoDeBusqueda", "+ IteracionesTeoricas(n, exitosa)"), "interfaz")),
        nodo("Resultado", clase("ResultadoDeExperimento", ("+ Tecnica", "+ Tamano", "+ IteracionesPromedio", "+ IteracionesTeoricas", "+ TiempoPromedioNs", "+ TodasCorrectas"), (), "record")),
    ]
    aristas = [
        f"  Experimento -> Config {ASOCIA};", f"  Experimento -> Generador {USA};",
        f"  Experimento -> IEst {USA};", f"  Experimento -> Resultado {USA};",
    ]
    return grafo(nodos, aristas, "", "LR").replace("splines=ortho", "splines=ortho, ordering=out")


def estrategias():
    nodos = [
        nodo("Catalogo", clase("CatalogoDeEstrategias", (), ("+ Crear() : 9 estrategias",), "estática")),
        nodo("IEst", referencia("IEstrategiaDeBusqueda", "interfaz")),
        nodo("Sec", clase("EstrategiaSecuencial", ("- _datos : int[]",), ())),
        nodo("Corte", clase("EstrategiaSecuencialOrdenada", ("- _datos : ArregloOrdenado<int>",), ())),
        nodo("Bin", clase("EstrategiaBinaria", ("- _datos : ArregloOrdenado<int>",), ())),
        nodo("Hash", clase("EstrategiaHash", ("- _usaEncadenamiento : bool", "- _factorDeCargaObjetivo : double", "- _tabla : ITablaHash<int, int>?"), ())),
    ]
    aristas = [
        f"  Catalogo -> IEst {USA};",
        "  IEst -> Sec [dir=back, arrowtail=empty, style=dashed];",
        "  IEst -> Corte [dir=back, arrowtail=empty, style=dashed];",
        "  IEst -> Bin [dir=back, arrowtail=empty, style=dashed];",
        "  IEst -> Hash [dir=back, arrowtail=empty, style=dashed];",
    ]
    return grafo(nodos, aristas, "", "LR").replace("splines=ortho", "splines=ortho, ordering=out")


def colisiones_y_exportacion():
    nodos = [
        nodo("Colisiones", clase("ExperimentoDeColisiones", ("+ CantidadDeClaves = 10 000", "+ PasoDelPatron = 100", "+ CapacidadNoPrima = 10 000"), ("+ Ejecutar() : IReadOnlyList<...>",))),
        nodo("ResCol", clase("ResultadoDeColisiones", ("+ Claves : string", "+ Dispersion : string", "+ Capacidad : int", "+ CapacidadEsPrima : bool", "+ Estadisticas", "+ IteracionesExitosaPromedio", "+ IteracionesFallidaPromedio"), (), "record")),
        nodo("Tabla", referencia("TablaHashEncadenada<int, int>")),
        nodo("Csv", clase("ExportadorCsv", (), ("+ ConvertirBusquedas(resultados)", "+ ConvertirColisiones(resultados)", "+ Guardar(contenido, ruta)"), "estática")),
        nodo("ResExp", referencia("ResultadoDeExperimento", "record")),
    ]
    aristas = [
        f"  Colisiones -> Tabla {USA};", f"  Colisiones -> ResCol {USA};",
        f"  Csv -> ResCol {USA};", f"  Csv -> ResExp {USA};",
    ]
    return grafo(nodos, aristas, "  { rank=same; Colisiones; Csv; }\n", "TB")


def consola():
    nodos = [
        nodo("App", clase("AplicacionDeConsola", ("- _contexto : ContextoDeConsola",), ("+ Ejecutar(string[]) : int",))),
        nodo("Menu", clase("MenuPrincipal", ("- _opciones : IReadOnlyList<...>",), ("+ Ejecutar()",))),
        nodo("Args", clase("ModoPorArgumentos", (), ("+ Ejecutar(string[]) : int",))),
        nodo("IOp", clase("IOpcionDeMenu", (), ("+ Titulo : string", "+ Ejecutar()"), "interfaz")),
        nodo("Ops", clase("Opciones concretas", (
            "OpcionBuscarEnLista", "OpcionTablaHashInteractiva", "OpcionExperimento (rápido y completo)",
            "OpcionColisiones", "OpcionDemostracionAutomatica"), ())),
        nodo("Apoyo", clase("Clases de apoyo", (
            "EntradaDeUsuario (TryParse)", "VistaDeArreglo y VistaDeTablaHash (Mostrar)",
            "ObservadorEnConsola (traza)", "EjecutorDeExperimento, EjecutorDeColisiones"), ())),
    ]
    aristas = [
        f"  App -> Menu {ASOCIA};", f"  App -> Args {ASOCIA};", f"  Menu -> IOp {ASOCIA};",
        "  IOp -> Ops [dir=back, arrowtail=empty, style=dashed];", f"  Ops -> Apoyo {USA};", f"  Args -> Apoyo {USA};",
    ]
    return grafo(nodos, aristas, "  { rank=same; Menu; Args; }\n", "TB")


def generar(carpeta):
    carpeta.mkdir(parents=True, exist_ok=True)
    diagramas = {
        "b6-uml-arreglos": busquedas_en_arreglos(),
        "b6-uml-tablas": tablas_hash(),
        "b6-uml-dispersion": dispersion(),
        "b6-uml-experimento": experimentos(),
        "b6-uml-estrategias": estrategias(),
        "b6-uml-colisiones": colisiones_y_exportacion(),
        "b6-uml-consola": consola(),
    }
    for nombre, fuente in diagramas.items():
        ruta_dot = carpeta / f"{nombre}.dot"
        ruta_dot.write_text(fuente, encoding="utf-8")
        subprocess.run(["dot", "-Tpdf", str(ruta_dot), "-o", str(carpeta / f"{nombre}.pdf")], check=True)
        subprocess.run(["dot", "-Tpng", "-Gdpi=110", str(ruta_dot), "-o", str(carpeta / f"{nombre}.png")], check=True)
    print("Diagramas generados en", carpeta)


if __name__ == "__main__":
    generar(Path(sys.argv[1]))
