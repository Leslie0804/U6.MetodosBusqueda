"""Gráficas en blanco y negro y tablas LaTeX del experimento de búsqueda (Unidad 6).

Uso: python3 graficas6.py <resultados-busqueda.csv> <resultados-colisiones.csv> <carpeta_figuras> <carpeta_tablas>
"""
import csv
import sys
from pathlib import Path

import matplotlib

matplotlib.use("Agg")
import matplotlib.pyplot as plt  # noqa: E402
from matplotlib.ticker import FuncFormatter  # noqa: E402

plt.rcParams.update({
    "font.family": "Liberation Sans", "font.size": 9, "axes.linewidth": 0.6,
    "grid.color": "black", "grid.linewidth": 0.3, "grid.alpha": 0.35,
    "legend.edgecolor": "black", "legend.fancybox": False, "savefig.dpi": 300,
})

TAMANOS = [1_000, 10_000, 100_000, 1_000_000]
TECNICAS = [
    "Secuencial", "Secuencial con corte", "Binaria",
    "Hash encadenamiento (α = 0.50)", "Hash encadenamiento (α = 1.00)", "Hash encadenamiento (α = 2.00)",
    "Hash sondeo lineal (α = 0.50)", "Hash sondeo lineal (α = 0.75)", "Hash sondeo lineal (α = 0.90)",
]
PRINCIPALES = {
    "Secuencial": dict(linestyle="-", marker="o", markerfacecolor="black"),
    "Secuencial con corte": dict(linestyle="--", marker="s", markerfacecolor="white"),
    "Binaria": dict(linestyle="-.", marker="^", markerfacecolor="black"),
    "Hash encadenamiento (α = 1.00)": dict(linestyle=":", marker="D", markerfacecolor="white"),
    "Hash sondeo lineal (α = 0.75)": dict(linestyle="-", marker="x", markerfacecolor="black"),
}


def leer(ruta):
    with open(ruta, encoding="utf-8-sig") as archivo:
        return list(csv.DictReader(archivo))


def fila(datos, tecnica, tamano, tipo):
    return next(r for r in datos if r["tecnica"] == tecnica and int(r["tamano"]) == tamano and r["tipo"] == tipo)


def miles(valor, decimales=0):
    return f"{valor:,.{decimales}f}".replace(",", "\\,")


def formato_eje(valor, _):
    return f"{int(valor):,}".replace(",", " ")


def grafica_contra_n(datos, tipo, campo, etiqueta, salida):
    figura, ejes = plt.subplots(figsize=(6.3, 3.6))
    for tecnica, estilo in PRINCIPALES.items():
        valores = [max(float(fila(datos, tecnica, n, tipo)[campo]), 0.1) for n in TAMANOS]
        ejes.plot(TAMANOS, valores, color="black", linewidth=1.0, markersize=5, markeredgecolor="black",
                  label=tecnica, **estilo)
    ejes.set_xscale("log")
    ejes.set_yscale("log")
    ejes.set_xticks(TAMANOS)
    ejes.xaxis.set_major_formatter(FuncFormatter(formato_eje))
    ejes.set_xlabel("Número de datos (N), escala logarítmica")
    ejes.set_ylabel(etiqueta)
    ejes.grid(True, which="major")
    ejes.legend(loc="center left", bbox_to_anchor=(1.01, 0.5), fontsize=8)
    figura.tight_layout()
    figura.savefig(salida)
    plt.close(figura)


def grafica_factor_de_carga(datos, encadenamiento, salida):
    figura, ejes = plt.subplots(figsize=(6.0, 3.4))
    if encadenamiento:
        alfas = [a / 100 for a in range(5, 221, 5)]
        exitosa = [1 + a / 2 for a in alfas]
        fallida = alfas
        tecnicas = ["Hash encadenamiento (α = 0.50)", "Hash encadenamiento (α = 1.00)", "Hash encadenamiento (α = 2.00)"]
    else:
        alfas = [a / 100 for a in range(5, 93, 1)]
        exitosa = [0.5 * (1 + 1 / (1 - a)) for a in alfas]
        fallida = [0.5 * (1 + 1 / (1 - a) ** 2) for a in alfas]
        tecnicas = ["Hash sondeo lineal (α = 0.50)", "Hash sondeo lineal (α = 0.75)", "Hash sondeo lineal (α = 0.90)"]
    ejes.plot(alfas, exitosa, color="black", linestyle="-", linewidth=1.0, label="Teoría, búsqueda exitosa")
    ejes.plot(alfas, fallida, color="black", linestyle="--", linewidth=1.0, label="Teoría, búsqueda fallida")
    medidos_a = [float(fila(datos, t, 1_000_000, "exitosa")["factor_de_carga"]) for t in tecnicas]
    medidos_e = [float(fila(datos, t, 1_000_000, "exitosa")["iteraciones_promedio"]) for t in tecnicas]
    medidos_f = [float(fila(datos, t, 1_000_000, "fallida")["iteraciones_promedio"]) for t in tecnicas]
    ejes.plot(medidos_a, medidos_e, linestyle="none", marker="o", markersize=6, color="black", label="Medido (N = 1 000 000), exitosa")
    ejes.plot(medidos_a, medidos_f, linestyle="none", marker="s", markersize=6, markerfacecolor="white", markeredgecolor="black", label="Medido (N = 1 000 000), fallida")
    ejes.set_xlabel("Factor de carga α = n / m")
    ejes.set_ylabel("Iteraciones por búsqueda")
    ejes.grid(True)
    ejes.legend(loc="upper left", fontsize=8)
    figura.tight_layout()
    figura.savefig(salida)
    plt.close(figura)


def tabla_iteraciones(datos, tipo):
    lineas = []
    for tecnica in TECNICAS:
        celdas = [miles(float(fila(datos, tecnica, n, tipo)["iteraciones_promedio"]), 2) for n in TAMANOS]
        lineas.append(f"{tecnica} & " + " & ".join(celdas) + r" \\ \hline")
    return "\n".join(lineas)


def tabla_teoria(datos, tipo):
    """Con N = 1 000 000: comparaciones, iteraciones, valor teórico, diferencia y máximo."""
    lineas = []
    for tecnica in TECNICAS:
        r = fila(datos, tecnica, 1_000_000, tipo)
        medido = float(r["iteraciones_promedio"])
        teorico = float(r["iteraciones_teoricas"])
        diferencia = (medido - teorico) / teorico * 100
        signo = "+" if diferencia >= 0.05 else ("$-$" if diferencia <= -0.05 else "")
        celdas = [miles(float(r["comparaciones_promedio"]), 2), miles(medido, 2), miles(teorico, 2),
                  f"{signo}{abs(diferencia):.1f}\\,\\%", miles(int(r["iteraciones_maximas"]))]
        lineas.append(f"{tecnica} & " + " & ".join(celdas) + r" \\ \hline")
    return "\n".join(lineas)


def tabla_tiempo(datos):
    lineas = []
    for tecnica in TECNICAS:
        celdas = [miles(float(fila(datos, tecnica, n, "exitosa")["tiempo_promedio_ns"]), 1) for n in TAMANOS]
        celdas.append(miles(float(fila(datos, tecnica, 1_000_000, "exitosa")["preparacion_ms"]), 2))
        lineas.append(f"{tecnica} & " + " & ".join(celdas) + r" \\ \hline")
    return "\n".join(lineas)


def tabla_colisiones(colisiones):
    lineas = []
    for r in colisiones:
        dispersion = r["dispersion"].replace("(k mod m)", "").replace("(Knuth)", "").strip()
        celdas = [r["claves"], dispersion, miles(int(r["capacidad"])), "Sí" if r["capacidad_prima"] == "si" else "No",
                  miles(int(r["cubetas_ocupadas"])), miles(int(r["colisiones"])), r["cadena_maxima"],
                  miles(float(r["iteraciones_exitosa"]), 2), miles(float(r["iteraciones_fallida"]), 2)]
        lineas.append(" & ".join(celdas) + r" \\ \hline")
    return "\n".join(lineas)


def main():
    datos = leer(sys.argv[1])
    colisiones = leer(sys.argv[2])
    figuras = Path(sys.argv[3])
    tablas = Path(sys.argv[4])
    figuras.mkdir(parents=True, exist_ok=True)
    tablas.mkdir(parents=True, exist_ok=True)
    grafica_contra_n(datos, "exitosa", "iteraciones_promedio", "Iteraciones por búsqueda (escala log.)", figuras / "b6-iteraciones-exitosa.pdf")
    grafica_contra_n(datos, "fallida", "iteraciones_promedio", "Iteraciones por búsqueda (escala log.)", figuras / "b6-iteraciones-fallida.pdf")
    grafica_contra_n(datos, "exitosa", "tiempo_promedio_ns", "Tiempo por búsqueda en ns (escala log.)", figuras / "b6-tiempo-exitosa.pdf")
    grafica_factor_de_carga(datos, True, figuras / "b6-alfa-encadenamiento.pdf")
    grafica_factor_de_carga(datos, False, figuras / "b6-alfa-sondeo.pdf")
    (tablas / "b6-iteraciones-exitosa.tex").write_text(tabla_iteraciones(datos, "exitosa"), encoding="utf-8")
    (tablas / "b6-iteraciones-fallida.tex").write_text(tabla_iteraciones(datos, "fallida"), encoding="utf-8")
    (tablas / "b6-teoria-exitosa.tex").write_text(tabla_teoria(datos, "exitosa"), encoding="utf-8")
    (tablas / "b6-teoria-fallida.tex").write_text(tabla_teoria(datos, "fallida"), encoding="utf-8")
    (tablas / "b6-tiempo.tex").write_text(tabla_tiempo(datos), encoding="utf-8")
    (tablas / "b6-colisiones.tex").write_text(tabla_colisiones(colisiones), encoding="utf-8")
    print("Listo")


if __name__ == "__main__":
    main()
