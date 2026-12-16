"""Notación UML común (Graphviz, en negro): cajas de clase con tres compartimentos, referencias
a clases ya detalladas y estilos de flecha. La usa uml6.py."""
from html import escape

FUENTE = "Liberation Sans"


def clase(nombre, atributos=(), metodos=(), estereotipo=None, abstracta=False):
    filas = []
    titulo = escape(nombre)
    if abstracta:
        titulo = f"<I>{titulo}</I>"
    cabecera = f"<B>{titulo}</B>"
    if estereotipo:
        cabecera = f"<FONT POINT-SIZE='8'>«{escape(estereotipo)}»</FONT><BR/>{cabecera}"
    filas.append(f"<TR><TD ALIGN='CENTER' BALIGN='CENTER'>{cabecera}</TD></TR>")
    texto_atributos = "<BR ALIGN='LEFT'/>".join(escape(a) for a in atributos)
    filas.append(f"<TR><TD ALIGN='LEFT' BALIGN='LEFT'>{texto_atributos}{'<BR ALIGN=\"LEFT\"/>' if atributos else ' '}</TD></TR>")
    texto_metodos = "<BR ALIGN='LEFT'/>".join(escape(m) for m in metodos)
    filas.append(f"<TR><TD ALIGN='LEFT' BALIGN='LEFT'>{texto_metodos}{'<BR ALIGN=\"LEFT\"/>' if metodos else ' '}</TD></TR>")
    return f"<<TABLE BORDER='0' CELLBORDER='1' CELLSPACING='0' CELLPADDING='3'>{''.join(filas)}</TABLE>>"


def nodo(identificador, etiqueta):
    return f'  {identificador} [label={etiqueta}];'


ENCABEZADO = f"""digraph G {{
  graph [rankdir=BT, fontname="{FUENTE}", fontsize=9, nodesep=0.35, ranksep=0.45, splines=ortho, pad=0.1];
  node [shape=plaintext, fontname="{FUENTE}", fontsize=8.5, color=black, fontcolor=black];
  edge [fontname="{FUENTE}", fontsize=8, color=black, fontcolor=black, arrowsize=0.8];
"""

HERENCIA = "[arrowhead=empty]"
REALIZA = "[arrowhead=empty, style=dashed]"
USA = "[arrowhead=vee, style=dashed]"
ASOCIA = "[arrowhead=vee]"


def referencia(nombre, estereotipo=None, abstracta=False):
    """Clase ya detallada en otro diagrama: solo se muestra su nombre."""
    titulo = escape(nombre)
    if abstracta:
        titulo = f"<I>{titulo}</I>"
    cabecera = f"<B>{titulo}</B>"
    if estereotipo:
        cabecera = f"<FONT POINT-SIZE='8'>«{escape(estereotipo)}»</FONT><BR/>{cabecera}"
    return f"<<TABLE BORDER='0' CELLBORDER='1' CELLSPACING='0' CELLPADDING='4'><TR><TD>{cabecera}</TD></TR></TABLE>>"


def grafo(nodos, aristas, extra="", direccion="BT"):
    return (ENCABEZADO.replace("rankdir=BT", f"rankdir={direccion}")
            + "\n".join(nodos + aristas) + "\n" + extra + "}\n")
