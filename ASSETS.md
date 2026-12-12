# Recursos y licencias

| Recurso | Archivo | Autor | Licencia | Fuente |
|---|---|---|---|---|
| Música "Forest Ambience" | `src/BroteDeVivencias.App/Resources/Raw/bosque.ogg` | TinyWorlds | CC0 (dominio público) | https://opengameart.org/content/forest-ambience |
| Escenas de fondo: bosque, jardín en flor, casa de campo, suburbio al atardecer | `src/BroteDeVivencias.App/Resources/Images/escena_*.png` | Compuestas para el proyecto con piezas de "Background Elements Redux" de Kenney (www.kenney.nl), recoloreadas a la paleta | CC0 1.0 (piezas; texto en `licencias/Kenney-BackgroundElementsRedux-CC0.txt`) | https://opengameart.org/content/background-elements-redux · se regeneran con `scripts/escenas/componer.py` |
| Ícono de la app y logo de la pantalla de inicio (árbol sobre atardecer) | `src/BroteDeVivencias.App/Resources/AppIcon/*.svg`, `Resources/Splash/splash.svg` | Proyecto Brote de Vivencias | PolyForm Noncommercial 1.0.0 | Dibujos vectoriales propios |
| Ícono del widget (jardinero con sombrero de paja y teléfono) | `src/BroteDeVivencias.App/Platforms/Android/Resources/drawable/ic_jardinero.xml` | Proyecto Brote de Vivencias | PolyForm Noncommercial 1.0.0 | Dibujo vectorial propio |
| Fuente Nunito (Regular, Bold) | `src/BroteDeVivencias.App/Resources/Fonts/Nunito-*.ttf` | The Nunito Project Authors | SIL Open Font License 1.1 (texto en `licencias/Nunito-OFL.txt`) | https://github.com/googlefonts/nunito |
| Fuente «Jardin Serif» (títulos): versión modificada de Lora (instancia fija wght=600, con otro nombre porque la OFL reserva «Lora») | `src/BroteDeVivencias.App/Resources/Fonts/JardinSerif-SemiBold.ttf` | The Lora Project Authors | SIL Open Font License 1.1 (texto en `licencias/Lora-OFL.txt`) | https://github.com/cyrealtype/Lora-Cyrillic |
| Íconos Lucide (20 íconos recortados de lucide-static 1.81.0) | `src/BroteDeVivencias.App/Resources/Fonts/Lucide.ttf` | Lucide Contributors | ISC (texto en `licencias/Lucide-ISC.txt`) | https://lucide.dev |
| Logo e ícono: semilla abierta con brote-corazón (textura de tinta y papel) | `scripts/logo/semilla.svg` → `Resources/AppIcon/appiconfg.png`, `Resources/Splash/splash.png`, `fastlane/.../icon.png` (con `scripts/logo/generar.sh`) | Proyecto Brote de Vivencias | PolyForm Noncommercial 1.0.0 | Dibujo propio |
| Título "Brote de Vivencias" de la pantalla de inicio | `src/BroteDeVivencias.App/Platforms/Android/Resources/drawable/marca_titulo.xml` | Proyecto Brote de Vivencias (letras de Lora SemiBold convertidas a trazos) | SIL OFL 1.1 (derivado de Lora) | Generado con hb-shape + fontTools |

Las únicas imágenes de terceros son las piezas CC0 de Kenney (dominio público, hechas a mano). Antes se descartaron fondos "libres" de estilo anime porque eran generados o asistidos por IA con procedencia dudosa.

**Uso de IA generativa (Claude, de Anthropic).** Todo el código, el logo y el ícono (SVG y scripts `scripts/logo/`), los dibujables XML de Android (`ic_jardinero`, `ic_notificacion`, `widget_fondo`, `marca_titulo`), el script que compone las escenas (`scripts/escenas/componer.py`), los textos de la tienda (`fastlane/`) y los textos del blog y de los logros fueron escritos o editados con ayuda de una IA. Su protección por derechos de autor es incierta; la licencia PolyForm solo cubre lo que el autor pueda reclamar. Las capturas (`docs/capturas`, `fastlane/.../phoneScreenshots`) son de la app misma e incluyen las piezas de Kenney y las fuentes de arriba. La música y las piezas de Kenney no usaron IA.

Avisos de terceros completos (SQLCipher, SQLite-net, SQLitePCLRaw, .NET/MAUI, AndroidX, fuentes, íconos): `licencias/AVISOS-DE-TERCEROS.txt`, que también se ve en la app (Ajustes › Acerca de). Se regenera con `scripts/avisos.sh`.
