#!/usr/bin/env bash
# Ejecuta la consola de búsqueda con entradas preparadas y verifica la salida y el código de salida.
# Uso: pruebas_funcionales6.sh <ruta a Busqueda.Consola.dll> <carpeta de evidencias>
DLL="$1"
EVIDENCIAS="$2"
mkdir -p "$EVIDENCIAS"
PASARON=0
FALLARON=0

caso() {
  local id="$1" entrada="$2" esperado="$3" codigo_esperado="$4"; shift 4
  local salida="$EVIDENCIAS/$id.txt"
  printf "%b" "$entrada" | dotnet "$DLL" "$@" > "$salida" 2>&1
  local codigo=$?
  if grep -qF -- "$esperado" "$salida" && [ "$codigo" = "$codigo_esperado" ]; then
    echo "PASA  $id (código $codigo)"; PASARON=$((PASARON+1))
  else
    echo "FALLA $id (código $codigo, se buscaba: $esperado)"; FALLARON=$((FALLARON+1))
  fi
}

caso CF-01 "abc\n0\n" '[ERROR] "abc" no es válido. Escribe un número entero entre 0 y 6.' 0
caso CF-02 "7\n0\n" '[ERROR] "7" no es válido. Escribe un número entero entre 0 y 6.' 0
caso CF-03 "1\n3\n9 2 7 4 1 8\n7\n\n0\n" 'La clave 7 está en la posición 3. Comparaciones: 5, iteraciones: 3.' 0
caso CF-04 "1\n1\n5 3 8\n10\n\n0\n" 'La clave 10 no está en los datos. Comparaciones: 3' 0
caso CF-05 "1\n1\n5 3\nxyz\n5\n\n0\n" '[ERROR] "xyz" no es válido.' 0
caso CF-06 "1\n2\n1 3 5 7 9\n4\n\n0\n" '5 es mayor que 4; se corta la búsqueda' 0
caso CF-07 "2\n1\n1\n11\n1\n3 14 25 36\n2\n25\n0\n\n0\n" '36 -> 25 -> 14 -> 3 -> null' 0
caso CF-08 "2\n2\n1\n11\n1\n3 14 3\n2\n14\n0\n\n0\n" '[ERROR] La clave 3 ya existe en la tabla.' 0
caso CF-09 "2\n1\n1\n10\n0\n\n0\n" '[AVISO] 10 no es primo' 0
caso CF-10 "2\n1\n1\n11\n3\n99\n0\n\n0\n" '[ERROR] La clave 99 no está en la tabla' 0
caso CF-11 "2\n2\n1\n3\n1\n1 2 3 4 5\n0\n\n0\n" '[AVISO] El factor de carga superó su máximo' 0
caso CF-12 "2\n1\n1\n11\n1\n3 14 25\n5\n0\n\n0\n" 'Colisiones (claves fuera de una cubeta propia): 2' 0
caso CF-13 "3\ns\ns\n$EVIDENCIAS/cf13-rapido.csv\n\n0\n" '[OK] 36 de 36 lotes de búsqueda dieron el resultado esperado.' 0
caso CF-14 "5\nn\n\n0\n" '[OK] Experimento de colisiones terminado.' 0
caso CF-15 "6\n\n0\n" '[OK] Verificaciones correctas: 23 de 23.' 0
caso CF-16 "1\n" '[AVISO] La entrada se cerró; el programa termina.' 0
caso CF-17 "" 'Uso:' 1 --xyz
caso CF-18 "" 'Tipo de experimento desconocido: "lento".' 1 --experimento lento
caso CF-19 "0\n" 'Programa terminado. Hasta luego.' 0

echo "Pruebas funcionales: $PASARON pasaron, $FALLARON fallaron."
