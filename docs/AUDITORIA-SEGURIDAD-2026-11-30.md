# Auditoría de seguridad total — 2026-11-30 (rama `seguridad`)

**Qué se revisó:** la app Android Brote de Vivencias (.NET MAUI). No tiene servidor, no tiene cuentas y no usa internet. Guarda datos de salud en una base cifrada con SQLCipher. La llave de esa base vive en el Keystore de Android. Tiene un candado (PIN, patrón o el bloqueo del teléfono) y copias cifradas con contraseña.
Se revisaron el código, el manifiesto del APK Release ya compilado, las dependencias, el `.gitignore` y **todo el historial de git** (el repo es público).

**Resumen:** 0 graves, 3 medios, 6 bajos. Se arreglaron 5 (2 medios y 3 bajos). El resto queda como pendiente del usuario o como riesgo aceptado, con su razón.
Pruebas: 267/267 del núcleo en verde (`seguro dotnet test`). El build Release de Android compila limpio.

## Hallazgos

| # | Gravedad | Hallazgo | Estado |
|---|---|---|---|
| M1 | Medio | La contraseña de la copia aceptaba `aaaaaaaaaa` o `1234567890`. Una copia robada se puede atacar sin límite de intentos. | ARREGLADO (a053e06) |
| M2 | Medio | Al recuperar una copia, la app confiaba en el archivo. Una copia armada a mano podía traer triggers o vistas, o venir dañada, y se metía tal cual. | ARREGLADO (a053e06) |
| M3 | Medio | El SQLCipher incluido (`SQLitePCLRaw.bundle_e_sqlcipher` 2.1.11) trae SQLCipher 4.5.2 sobre SQLite 3.39.2, de 2022. Ya no tiene mantenimiento (SQLitePCLRaw 3.x quitó SQLCipher). NuGet no marca avisos, pero SQLite arregló fallas de memoria después (por ejemplo CVE-2025-6965 y CVE-2025-29088). | PENDIENTE (cambio grande; M2 reduce el riesgo) |
| B1 | Bajo | El teclado (Gboard y otros) podía aprender palabras del diario, del perfil y de las claves, y guardarlas fuera de la base cifrada. | ARREGLADO (01dc3b7) |
| B2 | Bajo | Los intentos fallidos de PIN se borraban al entrar bien. El dueño nunca se enteraba de que alguien intentó entrar. | ARREGLADO (d11f9ab) |
| B3 | Bajo | El `.gitignore` no cubría llaves, contraseñas, APK ni bases. Hoy no hay nada filtrado, pero un `git add .` descuidado podía subir algo. | ARREGLADO (b754f2e) |
| B4 | Bajo | La copia se guarda como `jardin-AAAA-MM-DD.jardin`. El nombre dice qué app la hizo, aunque el contenido va cifrado. | PENDIENTE (decisión del usuario) |
| B5 | Bajo | En Android 10 y 11, otra app podría poner una capa invisible sobre la pantalla del PIN propio (tapjacking). Android 12 y más nuevos bloquean eso solos. | RIESGO ACEPTADO (el teléfono de pruebas tiene Android 12 o más) |
| B6 | Bajo | Si el teléfono no tiene bloqueo y no hay PIN propio, el blog y los logros se abren con un aviso. | RIESGO ACEPTADO (diseño: sin bloqueo, quien tiene el teléfono ya tiene todo) |

## Los 27 puntos

| # | Punto | ¿Aplica? | Qué se encontró | Arreglo | Commit | Prueba que lo cubre |
|---|---|---|---|---|---|---|
| 1 | Autenticación | Sí → PIN, patrón o biometría | PBKDF2-SHA256 con 600 000 iteraciones y sal de 16 bytes. Biometría solo fuerte (clase 3) o la credencial del teléfono. Si no se puede leer el candado, no deja entrar. Está bien. Sin bloqueo del teléfono el blog abre (B6). | — | — | `SeguridadTests` (clave, PIN, patrón) |
| 2 | Esconder llaves API | Sí → secretos en el código o en el repo | No hay llaves API (no hay red). La llave de la base se crea al azar en el teléfono (SecureStorage/Keystore). La firma (`jardin.keystore`, `clave.txt`) y la llave del índice F-Droid (`keystore.p12`, `config.yml`) viven FUERA del repo, en carpetas `drwx------` con archivos `-rw-------`. Nada de eso está rastreado ni aparece en el historial. | `.gitignore` reforzado (B3) | b754f2e | revisión manual de `git ls-files` e historial |
| 3 | Base de datos | Sí → SQLCipher | Base cifrada con una llave de 32 bytes al azar (`x'…'`). La llave está en el Keystore. Una base sin cifrar se cifra al abrirla. Una base ilegible se aparta y nunca se borra. Está bien. Motor viejo: M3. | — | — | `SqliteGardenStoreTests` (cifrado, apartar) |
| 4 | HTTPS | No aplica | El APK Release **no pide INTERNET** (comprobado con `aapt` en el APK firmado). Sin red no hace falta `usesCleartextTraffic` ni `networkSecurityConfig`. Debug sí agrega INTERNET por el depurador, pero no se reparte. | — | — | `aapt dump badging` del APK |
| 5 | Hash de contraseñas | Sí → PIN y copias | PIN, patrón y clave: PBKDF2-SHA256, 600 000 iteraciones, sal de 16 bytes y comparación en tiempo constante. Código de recuperación: unos 80 bits de azar con 10 000 iteraciones. Copias: SQLCipher 4 (PBKDF2-SHA512, 256 000 iteraciones). Ahí la contraseña débil era el problema (M1). | Rechaza contraseñas con un solo carácter repetido o en secuencia, también con dígitos que dan la vuelta (`0987654321`) | a053e06 | `RespaldoTests.ContrasenaDebil_NoExporta` |
| 6 | Validar formularios del lado del servidor | Sí → validar en Core | No hay servidor. El "servidor" es Core: `GardenService` valida perfil, jardineros y diario (largos, rangos, teléfono, correo) aunque la UI falle. Los hábitos salen de una lista, nunca se escriben. Está bien. | — | — | `PerfilTests`, `DiarioTests` |
| 7 | XSS | No aplica | No hay WebView ni HTML. Toda la UI es C# nativo. | — | — | — |
| 8 | Registrar actividad sospechosa | Sí → intentos fallidos de PIN | Había un contador con espera creciente, pero el dueño nunca veía los fallos (B2). | Al entrar bien: "Hubo N intentos fallidos antes de este. Si no fuiste tú, alguien intentó entrar." | d11f9ab | `SeguridadTests.Intentos_AvisoAlDueno` |
| 9 | Rutas de admin | Sí → componentes exportados | Exportados: `MainActivity` (lanzador, sin deep links ni datos de intents), `JardineroWidget` (obligatorio para widgets; no devuelve datos), `ReprogramarAvisoReceiver` (BOOT_COMPLETED es una acción protegida: otra app no la puede mandar) y `ProfileInstallReceiver` (pide el permiso DUMP). Provider y receptores de MAUI: `exported=false`. Todos los PendingIntent son `Immutable`. Está bien. | — | — | `aapt dump xmltree` del APK |
| 10 | SQL parametrizado | Sí | Todo por sqlite-net (parámetros). Lo único interpolado son números (`user_version`) y la llave, que se valida como hexadecimal. `ATTACH … KEY ?` usa parámetros. Está bien. | — | — | `SqliteGardenStoreTests` |
| 11 | Variables de entorno | No aplica | La app no lee variables de entorno. El script `publicar-fdroid.sh` solo usa rutas (`FDROID_DIR`, `ANDROID_HOME`), no secretos. Las contraseñas de firma se pasan como `file:` (nunca escritas en el comando). | — | — | — |
| 12 | Límite de intentos | Sí → PIN | 5 intentos libres, luego espera de 30 s que se duplica hasta 1 h. Atrasar el reloj no da más de 1 h. A los 20 fallos solo vale el código de recuperación (adelantar el reloj no sirve para probar los 10 000 PIN). Los intentos van en fila (`SemaphoreSlim`). Está bien. | — | — | `SeguridadTests.Intentos_*` |
| 13 | CORS | No aplica | No hay servidor ni navegador. | — | — | — |
| 14 | Headers de seguridad | No aplica | No hay respuestas HTTP. Lo más parecido es FLAG_SECURE, que impide capturas (ver "Probar en el teléfono de pruebas"). | — | — | — |
| 15 | Cookies de sesión | No aplica | No hay sesiones ni cookies. La "sesión" es la gracia de 10 s al volver de segundo plano (`App.Gracia`). | — | — | — |
| 16 | CSRF | No aplica | No hay formularios web ni peticiones entre sitios. | — | — | — |
| 17 | Links de reset que expiran | Casi no aplica | No hay correo ni links. Lo más parecido es el código de recuperación: es de un solo uso (al usarlo hay que crear un candado nuevo y sale otro código) y tiene el mismo límite de intentos. | — | — | `SeguridadTests` (código) |
| 18 | Subidas de archivos (tipo y tamaño) | Sí → recuperar una copia | Ya había un límite de 200 MB al copiar el archivo. Un SQLite sin cifrar o basura no abre. Faltaba tratar la copia como ajena (M2). | `trusted_schema=OFF`, `cell_size_check=ON`, `quick_check`; rechaza triggers y vistas | a053e06 | `RespaldoTests.CopiaConTriggerOVista_SeRechaza`, `BaseEnClaro_NoSeAceptaComoCopia`, `ArchivoQueNoEsRespaldo_Lanza` |
| 19 | Precios en el servidor | No aplica | No hay compras ni precios. | — | — | — |
| 20 | Debug en producción | Sí | El APK Release no es `debuggable` y no pide INTERNET. `allowBackup=false`, `fullBackupContent=false` y `dataExtractionRules` excluye todo, en nube y de teléfono a teléfono. El modo acelerado y la galería solo existen en Debug. Los logs (`Log.Warn`) solo llevan textos de excepciones, nunca datos de salud, y otras apps no pueden leer logcat. Está bien. | — | — | `aapt` del APK |
| 21 | Dependencias vulnerables | Sí | `dotnet list package --vulnerable --include-transitive`: ninguna en Core, App ni pruebas. Pero el SQLCipher nativo es viejo y sin mantenimiento (M3). | Mitigado por M2. Cambio de motor pendiente | — | — |
| 22 | Paquetes que sobran | Sí | Nada sobra. `sqlite-net-sqlcipher` y `bundle_e_sqlcipher` se usan (el segundo fija la versión más nueva). `Logging.Debug` solo entra en Debug. Hay actualizaciones menores: MAUI 10.0.130 (usas 10.0.110, viene con el workload) y Logging.Debug 10.0.15. No traen avisos de seguridad. | — | — | — |
| 23 | Archivos expuestos | Sí | Rastreados: código, recursos, docs, licencias y scripts. Ninguna llave, base, APK ni `.env`. El `.gitignore` no cubría esos tipos (B3). | `.gitignore` reforzado | b754f2e | `git ls-files -i -c --exclude-standard` vacío |
| 24 | Historial de git | Sí | Se buscó en `git log -p --all` (todas las ramas): nombres de archivos de llaves (`keystore`, `jks`, `p12`, `pem`, `.env`, `clave.txt`, `config.yml`, `apk`, `db3`), patrones de llaves (`AKIA…`, `ghp_`, `github_pat_`, `sk-`, `AIza…`, `PRIVATE KEY`), `password/storepass/keypass` y bloques base64 largos. **No hay secretos.** Lo único fue `AndroidSigningStorePass=file:<ruta>` (ed086e7, `CLAUDE.md`), que es una referencia a un archivo, no la contraseña. Tampoco hay rutas `/home/`, correos personales ni el nombre del equipo; el único autor es `jardinero@users.noreply.github.com`. | — | — | — |
| 25 | Revocar llaves filtradas | No hace falta | No se filtró ninguna llave. Ver "Pendiente del usuario". | — | — | — |
| 26 | Revisión completa (ojo de atacante) | Sí | Ver la sección siguiente. | B1, B2 | 01dc3b7, d11f9ab | — |
| 27 | Probar y reportar | Sí | 267/267 pruebas del núcleo. El build Release de Android compila desde cero. Este informe. | — | este commit | `seguro dotnet test` |

## Revisión con ojo de atacante (punto 26)

**1. Alguien con tu teléfono desbloqueado en la mano.**
- El jardín se ve, pero solo con especies de árboles, nunca hábitos (diseño). El blog y los logros piden el bloqueo del teléfono o tu PIN propio. Perfil y Seguridad siempre piden verificación. Al volver tras más de 10 s fuera, se cierran solos.
- No puede adivinar un PIN propio: 5 intentos y luego esperas; a los 20 solo vale el código de recuperación. Ahora además te enteras de sus intentos (B2).
- No puede sacar la base con `adb backup` ni `run-as`: la app no es `debuggable` y no permite respaldos.
- Sí puede ver: los jardineros en "Pedir ayuda" (es a propósito, sin candado, para una crisis) y el primer jardinero en el widget, si lo pusiste.
- Si el teléfono no tiene bloqueo y no pusiste PIN propio, el blog se abre (B6).

**2. Otra app maliciosa en el mismo teléfono.**
- No puede leer la base (carpeta privada y cifrada) ni la llave (Keystore).
- No tiene componentes abiertos que la dejen pedir datos: no hay providers exportados, los receptores exportados no devuelven nada y no hay deep links.
- No puede leer logcat ni respaldos.
- Los mensajes a jardineros salen por ACTION_SENDTO con un texto discreto que no dice el hábito ni el nombre de la app; tú eliges la app que lo manda.
- Ya no puede aprender lo que escribes si es el teclado (B1), salvo un teclado que tú instalaste y que lo registre a propósito: eso queda fuera del alcance de cualquier app.
- Tapjacking sobre el PIN propio: solo en Android 10 y 11 (B5).

**3. Alguien que roba una copia (`.jardin`).**
- Todo el archivo va cifrado; nada se lee en claro (prueba `ElArchivo_EstaCifrado`).
- Para abrirlo tiene que adivinar la contraseña sin límite de intentos, pero cada intento cuesta 256 000 rondas de PBKDF2-SHA512. Con 10 caracteres como mínimo y sin repeticiones ni secuencias (M1), una frase corta aguanta. Una contraseña de diccionario sigue siendo débil: no hay medidor de fuerza.
- El nombre del archivo dice "jardin" (B4).

**4. Alguien que te manda una copia trampa** (y te dice su contraseña).
- Ahora se rechaza si trae triggers o vistas, o si está dañada (M2). Aun así, la abre un SQLite de 2022 (M3).

## Pendiente del usuario

- **Punto 25 (revocar llaves):** no hay nada que revocar. No se filtró ninguna llave, contraseña ni keystore en el repo ni en su historial. Sí conviene **respaldar fuera de la PC** una carpeta fuera del repositorio (firma de la app) y `~/.local/share/brote-de-vivencias-fdroid/trabajo/` (llave del índice F-Droid). Sin ellas no puedes publicar actualizaciones que se instalen encima.
- **M3 — cambiar a un SQLCipher con mantenimiento** (por ejemplo, el oficial de Zetetic para Android). Es un cambio grande: otra biblioteca, migración y pruebas en el teléfono. Mientras tanto, solo importa copias que hayas hecho tú.
- **B4 — nombre del archivo de copia:** decide si quieres un nombre neutro (por ejemplo `copia-AAAA-MM-DD.bin`). Hoy puedes renombrarlo a mano y se importa igual.
- **Actualizar MAUI a 10.0.130** (`dotnet workload update`) en una sesión aparte. No es urgente: no trae avisos de seguridad.
- **Ojo con el cambio de PIN:** los PIN que dan la vuelta, como `8901` o `1098`, ahora cuentan como secuencia y no se pueden crear. Los PIN ya guardados siguen valiendo.

## Probar en el teléfono de pruebas

1. **FLAG_SECURE** (pendiente de la auditoría anterior): abre cada página privada (blog y entrada, perfil, contraseña de copia, PIN y cerrojo, estante, seguridad) y comprueba que la captura sale negra y que "apps recientes" no muestra el contenido.
2. **Teclado sin aprender (B1):** escribe una palabra rara en el diario, guarda y luego escríbela en otra app. Gboard no debe sugerirla. Revisa también que el PIN, la clave y la contraseña de copia sigan funcionando igual.
3. **Aviso de intentos fallidos (B2):** pon mal el PIN 2 veces y luego bien. Debe salir "Hubo 2 intentos fallidos antes de este…" una sola vez.
4. **Copia:** guarda una copia con una contraseña tipo `1234567890` (debe negarse) y luego con una frase. Recupérala: debe funcionar igual que antes.
5. Antes de instalar: `rm -rf src/*/bin src/*/obj`, `dotnet publish -c Release` desde cero, firmar con la llave de publicación y revisar `adb logcat -b crash` al abrir.

## No revisado

- La app corriendo (no hay emulador ni teléfono en esta sesión).
- El código nativo de SQLCipher por dentro.
