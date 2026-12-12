# Seguridad

Resumen corto. El detalle de los 27 puntos está en [AUDITORIA-SEGURIDAD-2026-11-30.md](AUDITORIA-SEGURIDAD-2026-11-30.md).

## Cómo se protege la app

- **Sin internet:** la versión Release no pide el permiso INTERNET. Nada sale del teléfono.
- **Base cifrada:** SQLCipher con una llave al azar de 32 bytes guardada en el Keystore de Android.
- **Candado:** PIN, patrón o el bloqueo del teléfono. PIN y patrón se guardan solo como hash (PBKDF2-SHA256, 600 000 vueltas). Tras 5 fallos hay espera; tras 20 solo vale el código de recuperación. El fallo se anota **antes** de verificar: matar la app a media verificación no evita la espera.
- **Sin respaldos de Android:** `allowBackup=false` y reglas que excluyen todo (nube y de teléfono a teléfono).
- **Copias propias:** cifradas con una contraseña de 12 caracteres o más (se rechazan las comunes con números de relleno) que nunca se guarda. Tope de 20 MB y solo las tablas de la app. Al recuperar, la copia se trata como ajena (sin triggers ni vistas, revisión de integridad).
- **Capturas:** las pantallas privadas usan FLAG_SECURE.
- **Gracia del candado con reloj monotónico:** los 10 s para volver a una sección con llave se miden con el reloj interno del equipo, no con la hora del teléfono (atrasarla no salta el candado).
- **Avisos privados:** en pantalla bloqueada solo dicen «Tienes un aviso»; el receptor de arranque no está exportado.
- **Firma:** la llave de publicación vive fuera del repo (una carpeta fuera del repositorio, carpeta `drwx------`, archivos `-rw-------`). Nunca se sube.

## Auditoría 2026-12-04 (rama `seguridad-auditoria-2026-12-04`)

- **Historial de git:** `gitleaks git --redact` en todas las ramas (71 commits): sin secretos. El respaldo `respaldo-jardin-pre-polyform-2026-11-23` (50 commits y sus archivos) también salió limpio.
- **Dependencias:** `dotnet list package --vulnerable --include-transitive` sin avisos en Core, App y pruebas. Sigue pendiente cambiar el SQLCipher viejo (4.5.2, sin mantenimiento).
- **Arreglado — widget del jardinero (bajo):** su receptor tiene que estar exportado, así que cualquier app podía mandarle un "actualízate" falso. Con eso, aunque no hubiera ningún widget puesto, la app guardaba una copia sin cifrar del nombre y número del primer jardinero. Ahora el widget solo usa los widgets que de verdad existen; si no hay ninguno, no guarda nada.
- **Sin cambios:** permisos (solo notificaciones, arranque y biometría), componentes exportados, logs (solo textos de errores, sin datos de salud), Release no depurable, R8 y recorte completo.

## Revisión 2026-12-11 (rama `refactor/desenredar`, sin unir a `main`)

Detalle: [AUDITORIA-ECC-2026-12-11.md](AUDITORIA-ECC-2026-12-11.md) y [REVISION-DIFERENCIAL-2026-12-11.md](REVISION-DIFERENCIAL-2026-12-11.md).

- **Herramientas:** security-reviewer, code-reviewer, Semgrep (151 reglas, 0 hallazgos; 4 archivos no analizables por el parser), insecure-defaults (1 hallazgo bajo, ya aceptado: B6), gitleaks (72 commits, sin fugas), `dotnet list package --vulnerable` (sin avisos). El auditor de cadena de suministro no soporta NuGet.
- **Resultado:** 0 críticos, 0 altos. 4 medios y varios bajos, **sin arreglar** (listados abajo).
- **Cambios con efecto de seguridad:** `lock` en `Servicios` y `SqliteGardenStore` (importar/exportar copias ya no pueden reabrir la base vieja ni correr dentro de la transacción de otro hilo); `Seguridad.QuitarClave`, `TieneClave` y `UsarBloqueoDelTelefono` ahora son privados/síncronos (misma lógica); tope de 365 días en el avance diario (un reloj mal puesto ya no mata árboles).
- **Probado en emulador (API 36, APK Release x86_64):** abrir sin cierres, plantar, check-in, discreción (el jardín solo muestra la especie), aviso de logro, notificación de las 20:00 sin nombrar el hábito, verificación con el bloqueo del teléfono, crear PIN propio con código de recuperación, PIN incorrecto → aviso de intentos fallidos al entrar bien, volver al bloqueo del teléfono, reinicio con datos intactos.
- **NO probado:** guardar y recuperar una copia (selector de archivos del sistema), widget del jardinero, contactos y llamadas, patrón propio, huella real, notificaciones de las 9:00 con florecimiento, modo horizontal y fuente al 200 %, tapjacking, teléfono de pruebas.

## Segunda pasada 2026-12-11 (rama `auditoria`)

Arreglado, cada cosa con una prueba (301 pruebas Core, todas verdes):
- **El contador de intentos falla cerrado** (`Intentos.Fallidos`): un almacén seguro ilegible o un valor corrupto cuenta como el tope (solo código de recuperación), no como 0.
- **Una copia importada se valida fila por fila** (`Respaldo.Validar`): ids, jardineros (nombre, teléfono, máximo 5), perfil, diario, calendario de días libres y fechas verosímiles. Si algo no cuadra, se borra la copia preparada y no se toca la base actual. Un archivo inexistente ya no se crea vacío.
- **Los manejadores `async void`** (cosechar, juego, quitar, plantar, agregar jardinero) pasan por `Guardia.Correr`: ninguna excepción de base de datos o del almacén seguro cierra la app.
- **Sin permiso de notificaciones no se gastan los avisos**: `Notificaciones.Revisar` sale antes de tomarlos; se muestran dentro de la app.
- **Autocompletado de Android desactivado** en todos los campos de texto.
- **`scripts/publicar-fdroid.sh`** compara la huella de firma del APK con la de publicación y no sale con éxito cuando no hay nada que subir.
- **`.gitignore`** cubre las bases apartadas, importadas y `config.yml`.
- **Contraste**: el verde de texto del modo noche pasa AA (4,42 → 5,28); una prueba mide las 16 parejas de las dos paletas.
- **Avisos de terceros** dentro de la app (SQLCipher exige verlos). Ver `AUDITORIA-LEGAL-2026-12-11.md`.

Revisado sin hallazgos críticos ni altos: `GardenService`, `Respaldo`, `Arbol`, `Emblema` (línea por línea, los 4 que Semgrep no pudo leer) y los barridos de Semgrep, gitleaks, insecure-defaults y dependencias (ver `AUDITORIA-ECC-2026-12-11.md`).

### SQLCipher 4.5.2 / SQLite 3.39.2 (decisión: no se cambia hoy)
`SQLitePCLRaw.bundle_e_sqlcipher` 2.1.11 es la **última versión gratuita**: desde SQLitePCLRaw 3.0 el autor dejó de distribuir builds con cifrado sin costo y los bundles `e_sqlcipher` y `e_sqlite3mc` están **deprecados** (wiki de SQLitePCLRaw, enero 2026). Zetetic aclara que esos paquetes públicos nunca fueron suyos ni los soporta. Las salidas reales son (a) compilar SQLCipher Community desde el código fuente para Android e integrarlo, o (b) comprar el paquete oficial de Zetetic / SQLite3MC. Ambas son un cambio grande con riesgo de perder acceso a bases existentes si falla; hacerlo exige una prueba de abrir una base real vieja en el teléfono. Mientras tanto no hay CVE conocido en `dotnet list package --vulnerable`, la app no tiene internet ni superficie remota, y el riesgo es de mantenimiento a largo plazo.

## Auditoría de 27 puntos y lecturas finales 2026-12-11 (rama `main`, 371 pruebas)

Detalle: [AUDITORIA-27-PUNTOS-2026-12-11.md](AUDITORIA-27-PUNTOS-2026-12-11.md). Dos pasadas del `security-reviewer` (la segunda sobre lo que la primera no leyó: `Bloqueo.cs`, PIN/patrón/clave, `MainActivity`, widget, `GardenService`), Semgrep (0 hallazgos), gitleaks (sin fugas), `dotnet list package --vulnerable` (sin avisos). 0 críticos, 0 altos.

Arreglado con prueba cuando es posible: contador de intentos antes de verificar; contraseña de la copia de 12+ y sin comunes; tope de 20 MB y solo tablas conocidas al recuperar; avisos privados; receptor de arranque no exportado; gracia del candado con reloj monotónico; verificación biométrica que no se queda colgada; pantalla de PIN que no se cierra si falla el almacén; peso/altura sin NaN; tope de piezas por juego; borrar un hábito borra sus contadores; botón «Borrar datos apartados».

Sin herramientas de depuración en el APK: se quitaron la galería de etapas, el modo acelerado, los avisos de prueba y el id `.debug`.

### Límites conocidos (decididos, no ocultos)
- **El candado es una compuerta de interfaz** (B1): la llave SQLCipher sale del Keystore sin exigir autenticación por uso. En un teléfono con root o con instrumentación (Frida) se puede forzar. Con el teléfono bloqueado y cifrado, la llave no sale. La app lo dice en Seguridad. Diseño del arreglo de fondo: [DISENO-LLAVE-ATADA-AL-CANDADO.md](DISENO-LLAVE-ATADA-AL-CANDADO.md).
- **Saltos de reloj:** un salto hacia adelante de 8 a 365 días cuenta como ausencia real; hacia atrás, el check-in se rechaza.
- **Widget** exportado por necesidad. Probado en el teléfono: sus acciones (`APPWIDGET_UPDATE`, `APPWIDGET_DISABLED`) son difusiones protegidas del sistema y otra app no puede mandárselas (`SecurityException`); una acción inventada se ignora. Guarda un nombre y un número sin cifrar mientras exista.
- **SQLCipher 4.5.2** sin mantenimiento (ver abajo).
- **Android 10:** el diálogo biométrico usa `SetDeviceCredentialAllowed`; no se probó que excluya la cara 2D.

## Pendiente

- Reemplazar SQLCipher 4.5.2 (ver arriba): decisión del usuario.
- Nombre neutro para el archivo de copia (decisión del usuario).
- **Probar en el teléfono de pruebas** (no se pudo en esta pasada: instalación denegada): widget del jardinero, copia y restauración con el selector de archivos, PIN y patrón propios, huella, notificaciones con permiso negado, rotación, letra grande, TalkBack. Ver `DECISIONES.md`.
- Gracia de 3 min del selector (`App.SalidaAlSelector`) deja abierta una sección con llave: decisión de diseño documentada.
- Logros que mezclan árboles (`Corona`, `Regreso`, `Replantes`, `Ceniza` con «Otros»): hoy son globales a propósito según el texto del catálogo; confirmar con el usuario.
- Diario: `Dia` sin límite inferior permite rellenar 66 días para el logro «Cuaderno de raíces»: confirmar si se permite escribir días pasados.

## Pruebas dinámicas en el teléfono (2026-12-11, Android real, APK de publicación)
Desde `adb` (equivale a otra app con permisos mínimos), sin huella:
- **No depurable:** `run-as` responde «package not debuggable»; `/data/data/...` niega el acceso; sin `ALLOW_BACKUP`.
- **Componentes:** solo la actividad principal y el widget son accesibles desde fuera. El receptor de avisos y el de arranque rechazan llamadas externas (`Permission Denial`).
- **Widget:** las difusiones falsas `APPWIDGET_UPDATE` y `APPWIDGET_DISABLED` las rechaza el sistema; una acción propia inventada y ids falsos o con texto SQL no hacen nada.
- **Actividad principal con datos hostiles** (`file://`, `content://` con `..`, `javascript:`, extras con SQL y enteros enormes, `SEND` con un hash, `GET_CONTENT` de imagen): ninguno abre nada ni cierra la app.
- **Robustez:** letra al 200 %, horizontal y 600 eventos aleatorios (`monkey`): sin cierres.
- **Avisos a elección:** apagar y encender cada aviso en Personalización cancela y reprograma su alarma (verificado con `dumpsys alarm`).
No probado (necesita huella): guardar y recuperar una copia, «Datos apartados», el diálogo biométrico, FLAG_SECURE en pantallas con llave. CodeQL no está instalado (no hay paquete en dnf); Semgrep cubre el análisis estático. El auditor de cadena de suministro solo entiende npm, PyPI y Go: para NuGet se usó `dotnet list package` (sin vulnerables ni en desuso; solo `Microsoft.Maui.Controls` 10.0.110 → 11.0.20, cambio mayor aplazado).

## CodeQL (2026-12-11)
No se usa. Los términos de GitHub limitan el CLI a código con licencia de código abierto aprobada por la OSI o a investigación académica, y lo prohíben en repos privados y en integración continua sin Advanced Security de pago. Este proyecto es privado y su licencia (PolyForm Noncommercial) no es de código abierto. El análisis estático lo cubre Semgrep (0 hallazgos), `insecure-defaults` y las revisiones manuales. Dependencias: ver [AUDITORIA-DEPENDENCIAS-2026-12-11.md](AUDITORIA-DEPENDENCIAS-2026-12-11.md).
