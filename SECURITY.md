# Seguridad: cómo reportar y qué romper

Brote de Vivencias guarda **datos de salud** de personas que están dejando un hábito. Por eso queremos que la ataques. [English](SECURITY.en.md)

## Cómo avisar

1. En este repositorio: **Security › Report a vulnerability** (aviso privado, solo lo vemos los mantenedores).
2. Si eso no está disponible, abre un *issue* que diga solo «Tengo un reporte de seguridad» y **sin detalles técnicos**; te contestaremos por ahí para pasar a un canal privado.

Incluye: versión de la app y de Android, pasos para reproducirlo, qué lograste (leer, saltar el candado, modificar) y, si puedes, una prueba mínima. **No pongas datos reales de nadie.**

## Alcance

**Dentro:** el código de este repositorio y el APK que se compile de él.

**El modelo de amenaza** es un teléfono perdido, robado o prestado, alguien que mira tu pantalla, y una app maliciosa instalada en el mismo equipo. Nos interesa:

- Entrar al estante, al blog, a Perfil o a Seguridad sin el PIN, el patrón o el bloqueo del teléfono.
- Saltarse el contador de intentos o la espera (20 fallos = solo código de recuperación).
- Leer la base o su llave desde otra app, desde `adb` sin root, o desde una copia.
- Un archivo de **copia manipulado** que corrompa, sustituya la base o ejecute algo (se limita a 20 MB, solo tablas de la app, sin triggers ni vistas, validación fila por fila).
- Mostrar el **hábito** (no solo la especie del árbol) en notificaciones, widget, recientes o capturas.
- Que la app abra una conexión de red (no tiene permiso de internet).
- Fallos de componentes exportados: widget del jardinero, receptores, `MainActivity`.

**Fuera:** ataques que requieran *root*, Frida o un teléfono ya comprometido **para saltar el candado** (ya lo declaramos: es una compuerta de interfaz, ver abajo); denegación de servicio que solo afecta a tu propia instancia; ingeniería social; fallos de Android, de SQLCipher o de .NET que no podamos corregir aquí (repórtalos a sus autores; avísanos si nos afectan).

## Lo que ya sabemos (no hace falta reportarlo)

Están explicados en [`docs/SEGURIDAD.md`](docs/SEGURIDAD.md):
- El candado es una compuerta de interfaz: con *root* o instrumentación se puede forzar.
- SQLCipher 4.5.2 ya no tiene mantenimiento (no hay reemplazo gratuito compatible hoy).
- El widget guarda un nombre y un número sin cifrar mientras exista (otra app no puede mandarle acciones: son difusiones protegidas del sistema).
- Un salto del reloj del teléfono de 8 a 365 días cuenta como ausencia y puede matar un árbol.
- No se probó que en Android 10 el diálogo biométrico excluya la cara 2D.

## Reglas

- Prueba **solo en tu propio teléfono y con tus propios datos**. No ataques a terceros.
- No publiques el hallazgo hasta que lo hayamos hablado y exista corrección o plazo acordado.
- No hay recompensas en dinero. Si quieres, te mencionamos en las notas de la versión que lo corrija.
- Actuando de buena fe y dentro de estas reglas, no tomaremos acciones contra ti por tu investigación.

## Qué ya se probó

Tres pasadas con agentes de seguridad (ECC), Semgrep, gitleaks sobre todo el historial, revisión de dependencias y 371 pruebas automáticas. Informes: [`docs/AUDITORIA-27-PUNTOS-2026-12-11.md`](docs/AUDITORIA-27-PUNTOS-2026-12-11.md) y los demás de [`docs/`](docs/). Si encuentras algo que esas pasadas no vieron, justo para eso estás aquí.
