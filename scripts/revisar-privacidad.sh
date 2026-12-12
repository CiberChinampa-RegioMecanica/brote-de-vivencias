#!/usr/bin/env bash
# Busca rastros de identidad (nombre, usuario, equipo, IP, correo, claves, rutas) en:
#   1. los archivos del repositorio,   2. TODO el historial de git,   3. el APK (y lo que lleva dentro).
# Sale con 1 si encuentra algo. Correrlo antes de publicar y antes de cada versión.
#
# Tus datos personales NO van en este script ni en el repo: se leen de un archivo local
# (una expresión regular por línea; # comenta). Por defecto: ~/.config/brote-de-vivencias/identidad.txt
# El script añade solo: usuario y equipo de esta máquina, su carpeta personal, sus IP y los números de serie de adb.
#
# Uso: scripts/revisar-privacidad.sh [ruta/al/app-Signed.apk]
set -u
cd "$(git rev-parse --show-toplevel)" || exit 2
REFS="${BROTE_REFS:---all}"   # qué parte del historial revisar (por defecto, todas las ramas); p. ej. BROTE_REFS=limpio
APK="${1:-$(ls src/*/bin/Release/net*-android/publish/*-Signed.apk 2>/dev/null | head -1)}"
LISTA="${BROTE_IDENTIDAD:-$HOME/.config/brote-de-vivencias/identidad.txt}"
TMP="$(mktemp -d)"; trap 'rm -rf "$TMP"' EXIT
fallos=0

esc() { printf '%s' "$1" | sed 's/[][\.*^$+?(){}|/]/\\&/g'; }
{
  [ -f "$LISTA" ] && grep -v '^\s*\(#\|$\)' "$LISTA"
  [ -n "${USER:-}" ] && esc "$USER" && echo
  esc "$(hostname -s 2>/dev/null)" && echo
  esc "$(basename "$HOME")" && echo
  ip -o addr 2>/dev/null | awk '{print $4}' | sed 's#/.*##' | grep -v -E '^(127\.|::1$)' | while read -r a; do esc "$a"; echo; done
  adb devices 2>/dev/null | awk 'NR>1 && $2=="device"{print $1}' | while read -r a; do esc "$a"; echo; done
} | sed '/^$/d' | sort -u > "$TMP/propios"
[ -f "$LISTA" ] || echo "AVISO: no existe $LISTA; solo se buscan los datos de esta máquina y los patrones genéricos."

# Patrones genéricos: rutas personales, IP privadas/IPv6, correos, llaves y enlaces de sesión.
cat > "$TMP/genericos" <<'EOF'
/home/[A-Za-z0-9._-]+/
/Users/[A-Za-z0-9._-]+/
[A-Za-z]:\\Users\\
(^|[^0-9.])(192\.168|10\.[0-9]{1,3}|172\.(1[6-9]|2[0-9]|3[01]))\.[0-9]{1,3}\.[0-9]{1,3}($|[^0-9.])
[Ff][Ee]80:[0-9a-fA-F:]+
[Ff][CcDd][0-9a-fA-F]{2}:[0-9a-fA-F:]{6,}
[A-Za-z0-9._%+-]+@(gmail|hotmail|outlook|yahoo|icloud|proton|protonmail)\.[a-z.]+
claude\.ai/code/session
ghp_[A-Za-z0-9]{20,}
github_pat_[A-Za-z0-9_]{20,}
gh[ousr]_[A-Za-z0-9]{20,}
AKIA[0-9A-Z]{16}
-----BEGIN [A-Z ]*PRIVATE KEY-----
(api[_-]?key|secret|token|password)["']?[ =:]+["'][A-Za-z0-9_\-]{16,}["']
EOF
cat "$TMP/propios" "$TMP/genericos" | grep -v '^\s*$' > "$TMP/todos"
ERE="$(paste -sd'|' "$TMP/todos")"
# En binarios, los números de versión (10.0.0.0) parecen IP de la red 10.x: ahí solo se buscan tus IP reales (arriba) y las otras redes privadas.
ERE_BIN="$(grep -v -F '10\.[0-9]{1,3}' "$TMP/todos" | paste -sd'|')"
# Rutas que vienen dentro de las bibliotecas oficiales (compiladas por Microsoft en su CI), no de aquí.
AJENAS='/Users/runner/|/home/runner/|/home/vsts/'


seccion() { echo; echo "== $1"; }
hallazgo() { fallos=1; echo "   ✗ $1"; }

seccion "1. Archivos del repositorio"
if git grep -I -n -i -E "$ERE" -- . ':!scripts/revisar-privacidad.sh' | cut -c1-200 | head -40 | tee "$TMP/a" | grep -q .; then hallazgo "rastros en archivos:"; cat "$TMP/a"; else echo "   ✓ limpio"; fi

seccion "2. Historial de git (mensajes, autores y cada cambio, todas las ramas)"
git log $REFS --format='%an|%ae|%cn|%ce' | sort -u | grep -v -E '^Brote de Vivencias\|brote-de-vivencias@users\.noreply\.github\.com\|Brote de Vivencias\|brote-de-vivencias@users\.noreply\.github\.com$' > "$TMP/autores"
[ -s "$TMP/autores" ] && { hallazgo "autor/committer que no es la identidad neutral:"; cat "$TMP/autores"; } || echo "   ✓ autores: solo la identidad neutral"
if git log $REFS -p --format='%H %B' -- . ':!scripts/revisar-privacidad.sh' | grep -a -I -n -i -E "$ERE" | cut -c1-200 | head -20 | tee "$TMP/h" | grep -q .; then hallazgo "rastros en el historial:"; cat "$TMP/h"; else echo "   ✓ limpio"; fi

seccion "3. APK"
if [ -z "$APK" ] || [ ! -f "$APK" ]; then echo "   - sin APK (compila primero o pásalo como argumento)"; else
  echo "   $APK"
  mkdir -p "$TMP/apk" && unzip -q -o "$APK" -d "$TMP/apk"
  # a) cadenas de identidad en todo el contenido
  grep -r -a -o -i -E "$ERE_BIN" "$TMP/apk" 2>/dev/null | sed "s#$TMP/apk/##" | grep -v -E "$AJENAS" | sort | uniq -c | sort -rn | head -15 > "$TMP/b"
  [ -s "$TMP/b" ] && { hallazgo "cadenas de identidad dentro del APK:"; cat "$TMP/b"; } || echo "   ✓ sin cadenas de identidad en el contenido"
  # b) los ensamblados .NET van comprimidos en el APK: se miran los que se empaquetan (ya enlazados), en UTF-8 y UTF-16
  malos=0
  for d in $(find src/*/obj/Release -path '*linked*' -name '*.dll' 2>/dev/null | grep -v shrunk); do
    { strings -a -n 5 "$d"; strings -a -n 5 -e l "$d"; } | grep -i -E "$ERE_BIN" | grep -v -E "$AJENAS" | head -3 | sed "s#^#   $(basename "$d"): #" >> "$TMP/c"
  done
  [ -s "$TMP/c" ] && { hallazgo "cadenas de identidad en los ensamblados que se empaquetan:"; head -10 "$TMP/c"; } || echo "   ✓ ensamblados empaquetados sin rutas ni identidad"
  # c) sin símbolos de depuración
  if find "$TMP/apk" -name '*.pdb' -o -name '*.mdb' | grep -q .; then hallazgo "hay archivos de depuración (.pdb/.mdb) en el APK"; else echo "   ✓ sin .pdb/.mdb"; fi
  # d) manifiesto: no depurable, sin internet, sin respaldos
  AAPT="$(ls ~/Android/Sdk/build-tools/*/aapt2 2>/dev/null | sort -V | tail -1)"
  if [ -n "$AAPT" ]; then
    "$AAPT" dump badging "$APK" > "$TMP/badging" 2>/dev/null
    grep -q "application-debuggable" "$TMP/badging" && hallazgo "el APK es DEPURABLE" || echo "   ✓ no es depurable"
    "$AAPT" dump permissions "$APK" 2>/dev/null | grep -q "INTERNET" && hallazgo "pide el permiso de INTERNET" || echo "   ✓ sin permiso de internet"
    "$AAPT" dump xmltree "$APK" AndroidManifest.xml 2>/dev/null | grep -q "allowBackup.*0xffffffff" && hallazgo "allowBackup está activo" || echo "   ✓ allowBackup desactivado"
  else echo "   - aapt2 no encontrado: no se revisó depurable/permisos"; fi
  # e) certificado de firma: no debe llevar un nombre propio
  keytool -printcert -jarfile "$APK" 2>/dev/null | grep -i -E '^\s*(Owner|Propietario)' | sed 's/^/   firma: /'
fi

echo
[ "$fallos" -eq 0 ] && echo "RESULTADO: limpio ✓" || echo "RESULTADO: hay rastros ✗ (revisa arriba)"
exit "$fallos"
