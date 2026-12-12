<p align="center">
  <img src="docs/capturas/icono.png" width="120" alt="Ícono de Brote de Vivencias: un árbol frutal sobre un atardecer verde y amarillo">
</p>

<h1 align="center">Brote de Vivencias</h1>

<p align="center">
  <b>Deja un mal hábito cuidando un jardín que solo tú puedes ver.</b><br>
  Cada día que cumples, un árbol crece. Sin internet. Sin cuentas. Sin rastreadores.
</p>

<p align="center">
  <a href="#-tu-información-es-tuya">Privacidad</a> ·
  <a href="#-cómo-se-protege">Seguridad</a> ·
  <a href="#-rómpela">Rómpela</a> ·
  <a href="#-licencia">Licencia</a> ·
  <a href="README.en.md">English</a>
</p>

<p align="center">
  <img src="docs/capturas/jardin.png" width="260" alt="Pantalla Tu jardín: tres árboles, uno con flor, uno con plaga y uno con fruta, más una parcela vacía para plantar otro">
</p>

---

## ✨ En una frase

Dejar el alcohol, el cigarro, las apuestas, la pornografía, el azúcar o las pantallas toma **meses, no días**, y una recaída no es un fracaso. **Brote de Vivencias convierte ese camino en un jardín**: cada hábito es un árbol, y tu constancia es lo único que lo hace crecer.

| | |
|---|---|
| 🌱 **Cumples, crece** | Semilla → brote → flor → fruta → al año, **fruta legendaria**. El tiempo real que llevas sin el hábito es el crecimiento del árbol. |
| 🐛 **Tropiezas, se cura** | Una recaída le trae una plaga o raíces podridas, no un castigo. Lo curas con mini-juegos y vuelve a crecer. Solo al tercer tropiezo vuelve a ser semilla. |
| 🕵️ **Nadie sabe cuál es cuál** | Fuera del estante y del blog nunca aparece el hábito, solo la especie del árbol. Si alguien ve tu pantalla, ve un jardín. |
| 🆘 **Ayuda a un toque, sin candado** | 911, tus «jardineros» (personas de confianza) y la Línea de la Vida, siempre a la mano. |

## 📱 Capturas

| | | | |
|:-:|:-:|:-:|:-:|
| <img src="docs/capturas/jardin.png" width="190"> | <img src="docs/capturas/arbol.png" width="190"> | <img src="docs/capturas/plaga.png" width="190"> | <img src="docs/capturas/widget.png" width="190"> |
| Tu jardín | Un árbol de cerca | Curar una plaga | Widget «Llama a tu jardinero» |
| <img src="docs/capturas/personalizacion.png" width="190"> | <img src="docs/capturas/ayuda.png" width="190"> | <img src="docs/capturas/ajustes.png" width="190"> | |
| Personalización | Pedir ayuda | Ajustes | |

*El estante de logros, el blog y los candados no salen aquí a propósito: la app bloquea las capturas de esas pantallas.*

<a id="privacidad"></a>

## 🔒 Tu información es tuya

Lo que escribes aquí (ánimo, ganas, síntomas, peso, hábitos) es **información de salud**, y se trata como tal. Cada promesa dice cómo se cumple y dónde puedes comprobarla.

| Promesa | Cómo se cumple | Compruébalo |
|---|---|---|
| **Nada sale del teléfono** | La versión de publicación **no tiene el permiso de internet**: no puede enviar ni recibir nada. Sin cuentas, servidores, analíticas, anuncios ni rastreadores. | `AndroidManifest.xml` |
| **Todo va cifrado** | Base de datos cifrada con SQLCipher; la llave es aleatoria (32 bytes) y vive en el Keystore de Android. | [`docs/SEGURIDAD.md`](docs/SEGURIDAD.md) |
| **Sin nube** | Copias de seguridad de Android desactivadas (`allowBackup=false`). Si desinstalas, se borra todo. | `AndroidManifest.xml` |
| **Tu PIN no se guarda** | Solo una huella (PBKDF2-SHA256, 600 000 vueltas, con sal). Tras 20 fallos solo vale el código de recuperación. | `Core/Seguridad/` |
| **Tus copias, tu contraseña** | La copia para cambiar de teléfono se cifra con una contraseña de 12+ caracteres que nunca se guarda. Sin ella nadie la abre, ni nosotros. | `Core/Respaldo.cs` |
| **Avisos discretos** | Las notificaciones nunca nombran el hábito; en pantalla bloqueada solo dicen «Tienes un aviso». | `Notificaciones.cs` |
| **Permisos mínimos** | Notificaciones, reprogramar avisos al encender y biometría. Llamadas y mensajes a tus jardineros los confirmas tú en la app del teléfono; los contactos se eligen uno por uno. | [`PRIVACIDAD.md`](PRIVACIDAD.md) |

Versión larga: [`PRIVACIDAD.md`](PRIVACIDAD.md) (también está dentro de la app, en Ajustes › Privacidad).

<a id="seguridad"></a>

## 🛡️ Cómo se protege

- **Candado a tu gusto:** el bloqueo del teléfono, un PIN propio o un patrón propio para el estante de logros, el blog o toda la app. Espera creciente tras 5 fallos; el contador se anota **antes** de verificar, así que matar la app a media verificación no lo evita.
- **Capturas bloqueadas** en las pantallas privadas (`FLAG_SECURE`).
- **Tiempo de gracia a prueba de relojes:** volver a una sección con llave tras más de 10 segundos la vuelve a pedir, y el tiempo se mide con el reloj interno del equipo, no con la hora del teléfono.
- **Las copias se tratan como ajenas:** al recuperar una, se limita a 20 MB, se aceptan solo las tablas de la app, se rechazan triggers y vistas, se revisa la integridad y se valida fila por fila. Si algo no cuadra, no se toca tu jardín.
- **Sin herramientas de depuración** en el APK, firmado con una llave propia que nunca se sube al repositorio.

**Qué se auditó (2026-12-11):** tres pasadas con agentes de seguridad (ECC `security-reviewer`), Semgrep (0 hallazgos), gitleaks sobre todo el historial (sin secretos), dependencias sin vulnerabilidades conocidas y 371 pruebas automáticas. Resultado: **0 críticos, 0 altos**; todo lo medio y lo bajo se arregló o se documentó como límite conocido. Los informes completos están en [`docs/`](docs/) y el resumen en [`docs/SEGURIDAD.md`](docs/SEGURIDAD.md).

**Lo que NO promete** (lo decimos de frente): un teléfono con *root* o con instrumentación (Frida) puede forzar el candado, porque es una compuerta de interfaz y no un secreto criptográfico por uso; SQLCipher 4.5.2 ya no tiene mantenimiento; el widget del jardinero guarda un nombre y un número sin cifrar mientras exista. Cada uno está explicado en [`docs/SEGURIDAD.md`](docs/SEGURIDAD.md#límites-conocidos-decididos-no-ocultos).

<a id="rompela"></a>

## 💥 Rómpela

**Te invitamos a romper Brote de Vivencias.** Una app que guarda datos de salud merece que la ataquen personas que saben hacerlo, y es mejor que lo hagas tú y nos avises a que lo haga alguien más sin avisar.

**Qué nos interesa más** (el modelo de amenaza es un teléfono perdido, robado o prestado, y una app maliciosa instalada en el mismo equipo):
- Entrar al estante, al blog o a Seguridad **sin** el PIN, el patrón o el bloqueo del teléfono.
- Saltarte el contador de intentos o la espera.
- Sacar la llave de la base o leer datos sin descifrar desde otra app del mismo teléfono.
- Hacer que una **copia manipulada** corrompa, sustituya o ejecute algo en tu jardín.
- Ver el **hábito** (no solo la especie) fuera del estante: en notificaciones, widget, recientes, capturas.
- Hacer que la app mande algo a la red.

**Reglas:** prueba solo con tu propio teléfono y tus propios datos. No ataques a terceros ni a la infraestructura de nadie. No publiques el fallo hasta que lo hayamos hablado. Cuenta con nuestro agradecimiento público si lo deseas; **no hay recompensas en dinero**.

**Cómo avisar:** usa *Security › Report a vulnerability* en este repositorio (aviso privado). Si algo no se puede explicar así, abre un *issue* sin detalles técnicos y te contactamos. Detalles, alcance y qué ya sabemos: [`SECURITY.md`](SECURITY.md).

## 🌳 Qué incluye

- **12 hábitos de una lista** (sin escribir nada). Apuestas, pornografía y sustancias solo se dejan por completo; otros admiten días libres. Alcohol y sustancias muestran un aviso médico antes de plantar.
- **Logros en tres niveles** (bronce, plata, oro) con tiempos basados en evidencia (NIAAA, DSM-5, NCI, NHS, FDA y estudios de formación de hábitos): generales, de cada hábito y algunos que solo descubrirás jugando.
- **Mini-juegos con gestos:** regar, podar, quitar bichos, sacar raíces podridas.
- **Blog botánico (bajo llave):** diario y registro de un minuto al día: ánimo, ganas, emociones, detonantes y síntomas, con gráficas de cómo vas. Si lo que anotas suena a urgencia, la app te lo dice.
- **Árbol vivo:** respira al cumplir, se agrieta si tropiezas, y el cielo sigue la hora real (sol, ocaso, estrellas y las fases de la luna).
- **Avisos que anticipan:** «Hoy puede florecer tu manzano», con el dibujo de cómo quedará.
- **Copia cifrada** para pasar tu jardín a otro teléfono, música tranquila de bosque fondos personalizables y **horas de aviso a tu gusto** (o apagados).

## ⬇️ Instalar

**Requisitos:** Android 10 o superior, procesador ARM de 64 bits.

Descarga `BroteDeVivencias-1.4.apk` desde [Releases](../../releases/latest) y comprueba su SHA-256 con el archivo `.sha256` de esa misma página. Para instalarla tienes que permitir «instalar apps desconocidas» a tu navegador o gestor de archivos. La huella SHA-256 del certificado de firma es:

```
69:AF:BD:A4:19:02:F9:0C:47:2E:AF:B5:02:BE:98:BC:71:1F:6F:20:0A:5E:AB:F8:BB:64:BE:55:80:79:94:8F
```

Compruébala con `apksigner verify --print-certs <apk>` antes de instalar.

### Compilar desde el código

Necesitas el SDK de .NET 10 con la carga de trabajo `maui-android`, JDK 21 y el SDK de Android (API 36).

```bash
dotnet test tests/BroteDeVivencias.Core.Tests                       # 371 pruebas de la lógica
dotnet publish src/BroteDeVivencias.App -f net10.0-android -c Release
```

- `src/BroteDeVivencias.Core` — toda la lógica (crecimiento, strikes, logros, cifrado, seguridad), sin interfaz y con pruebas.
- `src/BroteDeVivencias.App` — la app Android (.NET MAUI).
- `docs/` — diseño, fundamentos médicos, decisiones y los informes de auditoría.

## ⚕️ Aviso médico

> **Esta app no sustituye ayuda profesional.** Dejar de golpe el alcohol o ciertos medicamentos después de un uso diario puede ser peligroso: habla con un médico. En México: Línea de la Vida **800 911 2000** (gratis, 24 h). Urgencias: **911**.

<a id="licencia"></a>

## 📜 Licencia

El código se publica bajo la **[PolyForm Noncommercial License 1.0.0](LICENSE)**.

- ✅ **Puedes** usarlo, estudiarlo, modificarlo y compartirlo **gratis** para fines personales, de investigación, educativos o de organizaciones sin fines de lucro, **dando crédito** (el aviso de derechos y la licencia deben acompañar cualquier copia).
- ❌ **No puedes** venderlo, ofrecerlo como servicio de pago ni usarlo con fines comerciales **sin permiso por escrito** de los autores.
- ℹ️ Es **código disponible, no código abierto**: la licencia no es una licencia aprobada por la OSI porque restringe el uso comercial.
- © 2026 los autores de Brote de Vivencias (La CiberChinampa Regia). El aviso completo está en [`LICENSE`](LICENSE).
- 📦 **Terceros:** SQLCipher, SQLite, la fuente Lora (renombrada por la OFL), iconos Lucide, ilustraciones y la música de bosque (CC0) conservan sus propias licencias. Están en [`licencias/AVISOS-DE-TERCEROS.txt`](licencias/AVISOS-DE-TERCEROS.txt), en [`ASSETS.md`](ASSETS.md) y dentro de la app (Ajustes › Acerca de).
- 🤖 Parte del código, el logo y los textos se hicieron con ayuda de IA (Claude, de Anthropic).

---

<p align="center">
  Un proyecto de <b>La CiberChinampa Regia</b> · Hecho con cariño, sin pedirte nada a cambio.<br>
  <sub>Brote de Vivencias es un apoyo personal: no diagnostica ni trata. Si lo necesitas, busca a un profesional.</sub>
</p>
