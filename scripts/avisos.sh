#!/usr/bin/env bash
# Arma licencias/AVISOS-DE-TERCEROS.txt (el que se muestra en Acerca de y viaja dentro del APK).
# Los textos largos viven en licencias/*.txt; aquí solo se unen. Volver a correr al cambiar una dependencia.
set -euo pipefail
cd "$(dirname "$0")/../licencias"
sep() { printf '\n\n==================================================================\n%s\n==================================================================\n\n' "$1"; }
{
cat <<'T'
BROTE DE VIVENCIAS — AVISOS DE TERCEROS

Brote de Vivencias es de código disponible bajo PolyForm Noncommercial 1.0.0 (no es "código abierto" en el
sentido de la OSI). Esa licencia cubre solo el código propio. Lo siguiente es de terceros y conserva su
licencia; estos avisos se reproducen porque sus licencias lo exigen.

Componentes (todas las licencias permiten redistribuir en binario conservando el aviso):
  - SQLCipher Community Edition 4.5.2 (sobre SQLite 3.39.2) — Zetetic LLC, BSD-3
  - SQLite — dominio público. This product includes software developed by the SQLite Project.
  - SQLite-net (sqlite-net-sqlcipher) — Krueger Systems, Inc., MIT
  - SQLitePCLRaw — Eric Sink / SourceGear, Apache-2.0. This product includes software developed by Eric Sink.
  - .NET, Mono y .NET MAUI — Microsoft y .NET Foundation, MIT
  - AndroidX, Material Components, Glide, Kotlin, Gson, Tink — Google, JetBrains y otros, Apache-2.0
    (Glide también BSD-2 y MIT). Android: This product includes software developed by the Android Open Source Project.
  - Fuentes Nunito y Lora (SIL OFL 1.1); íconos Lucide (ISC) y Feather (MIT)
  - Escenas de fondo: piezas de Kenney (CC0, sin obligación de crédito, se agradecen)
  - Música "Forest Ambience" de TinyWorlds (CC0), vía OpenGameArt

Parte de las imágenes, el logo, los íconos vectoriales y los textos se crearon con ayuda de una IA generativa
(Claude, de Anthropic); su protección por derechos de autor es incierta.
Esto no es asesoría legal.
T
sep "SQLCipher Community Edition — Zetetic LLC"
cat SQLCIPHER-BSD.txt
sep "SQLite-net — Krueger Systems, Inc. (MIT)"
cat SQLITE-NET-MIT.txt
sep ".NET, Mono y .NET MAUI — Microsoft / .NET Foundation (MIT)"
cat MICROSOFT-MIT.txt
sep "Nunito — SIL Open Font License 1.1"
cat Nunito-OFL.txt
sep "Lora — SIL Open Font License 1.1"
echo "La fuente «Jardin Serif» de esta app es una versión modificada de Lora (instancia fija de peso 600)."
echo "Por el nombre reservado, no se distribuye con el nombre «Lora»."
echo
cat Lora-OFL.txt
sep "Lucide y Feather — ISC y MIT"
cat Lucide-ISC.txt
sep "Kenney"
cat Kenney-BackgroundElementsRedux-CC0.txt
sep "Apache License 2.0 (SQLitePCLRaw, AndroidX, Material, Glide, Kotlin, Gson, Tink)"
cat APACHE-2.0.txt
} > AVISOS-DE-TERCEROS.txt
