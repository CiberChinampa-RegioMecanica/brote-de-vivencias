# Auditoría 2026-11-30 (rama `desenredar`)

**Qué hace este repo:** Es una app de Android (.NET MAUI) para dejar malos hábitos. Cada hábito es un árbol que crece con cada día cumplido. Guarda datos de salud (hábitos, adicciones, ánimo, síntomas, notas) en una base cifrada con SQLCipher (SQLite con cifrado). La llave de esa base vive en el Keystore de Android (la caja fuerte del teléfono).
Carga supuesta: una sola persona, en su teléfono, por meses o años. Nada sale del teléfono. Pruebas del núcleo: 243/243 verdes (`seguro dotnet test`).

## Hay que arreglar

1. **Si Android pierde la llave, el jardín se pierde para siempre, y la app no ayuda a prevenirlo** (`src/BroteDeVivencias.App/Servicios.cs:L74-85`, `Paginas/JardinPage.cs:L86-89`, `Core/SqliteGardenStore.cs:L44-59`)
   - **Estado:** ARREGLADO (f0da2c8). Fecha de última copia en Preferences y "Última copia: hace N días" en Seguridad; aviso de jardín ilegible honesto con botón "Recuperar desde una copia"; recordatorio mensual a las 9:00 sin nombrar hábitos.
   - **Qué es:** Al abrir, la app pide la llave a SecureStorage (el almacén seguro de MAUI). Si no hay llave, crea una nueva. Si la base no abre con esa llave, la aparta como `jardin.db3.ilegible-…` y empieza un jardín vacío.
   - **Problema:** Cuando MAUI no puede descifrar una entrada, la borra y devuelve "nada" (así está escrito en el código de MAUI para Android; aquí no lo pude abrir). Con una falla del Keystore, por ejemplo tras una actualización de Android, la llave vieja desaparece y la app escribe otra encima. La base apartada ya no la abre nadie. Encima, el aviso dice "se guardaron aparte", como si se pudieran recuperar, y no menciona la copia cifrada. Tampoco hay nada que recuerde hacer copias. La única salvación es una copia hecha antes, y nada empuja a hacerla.
   - **Arreglo:** Dos cambios chicos. (a) Al guardar una copia, guardar la fecha en Preferences y mostrar "Última copia: hace N días" en Seguridad. (b) Cambiar el aviso de "Tu jardín empezó de cero": que diga la verdad ("esos datos ya no se pueden abrir") y que tenga un botón "Recuperar desde una copia". Si quieres, agrega un recordatorio mensual discreto en el aviso de las 9:00 que no nombre el hábito.
   - **Si no se arregla:** Un día cualquiera, meses de registros de salud desaparecen sin aviso y sin forma de volver.

2. **Una ausencia larga mata semillas una y otra vez y da logros malditos** (`Core/AvanceDiario.cs:L42-67`, `Core/GardenService.cs:L569-589`, `Core/Logros/CatalogoLogros.cs:L182-189`)
   - **Estado:** ARREGLADO (a8dda08). La semilla sin check-in no acumula faltas; las muertes por abandono no cuentan para Tierra Baldía ni Raíces de Ceniza; con pruebas. Plazos: ver "Pendiente del usuario".
   - **Qué es:** Cada día sin check-in (el registro diario) cuenta como falta. A las 14, 21 y 28 faltas cae un strike (castigo) por abandono, y el tercero mata el árbol. Las muertes cuentan para los malditos, que son logros negativos con castigo en los mini-juegos.
   - **Problema:** Después de morir, el conteo vuelve a empezar desde la semilla. Ejemplo: alguien con 3 árboles pasa 12 semanas internado en una clínica, sin teléfono. Cada árbol "muere" en el día 28, otra vez en el 56 y otra vez en el 84, aunque ya era semilla. Las 3 muertes del mismo día dan "Tierra Baldía". Las 3 muertes del mismo hábito en menos de 180 días dan "Raíces de Ceniza". Al volver, la persona encuentra dos malditos y 9 avisos de "volvió a ser semilla". Eso choca con la regla del spec: la app no debe culpar ni humillar (Marlatt), y los malditos son para "eventos graves y raros". Además, los plazos de 7/14/21/28 días y la plaga de 3 días no aparecen en la tabla de Fundamentos, y el CLAUDE.md pide fundamento médico para todo plazo.
   - **Arreglo:** En `AvanceDiario.Avanzar`, no contar faltas para una semilla sin check-in desde que se plantó: `if (habito.DiasDeCrecimiento == 0 && !(estado.FechaUltimoCheckIn >= habito.FechaDeInicioRachaActual)) continue;` antes de `++estado.DiasNormalesSinCheckIn`. Agrega una prueba de 90 días sin entrar: una sola muerte y ningún maldito. Tú decides si las muertes por abandono deben contar para Tierra Baldía, y qué fuente respalda los plazos de abandono.
   - **Si no se arregla:** Justo cuando alguien vuelve de una recaída o de un tratamiento, la app lo recibe con castigos.

3. **"Recuperar desde una copia" esconde el jardín actual y no hay forma de volver** (`Core/Respaldo.cs:L73-85`, `App/Paginas/SeguridadPage.cs:L164-191`)
   - **Estado:** ARREGLADO (f0da2c8). Antes de elegir el archivo se pregunta si guardar primero una copia (llama a `GuardarCopia`); si no se guarda, no se importa.
   - **Qué es:** Al importar una copia, la base actual se renombra a `jardin.db3.antes-de-importar-<fecha>` y la copia toma su lugar.
   - **Problema:** El diálogo dice "tu jardín de ahora se guarda aparte (no se borra)". Pero nada en la app lee ese archivo, y sin root ni ADB el usuario no llega a la carpeta privada de la app. Si elige una copia vieja o equivocada, pierde de vista meses de registros, aunque la app le dijo que estaban a salvo.
   - **Arreglo:** Antes de elegir el archivo, ofrecer "¿Guardar primero una copia de tu jardín actual?" y llamar a la `GuardarCopia()` que ya existe. Son unas 3 líneas y no hace falta código nuevo de restauración.
   - **Si no se arregla:** Un toque equivocado esconde para siempre el jardín actual.

## Conviene arreglar

4. **La protección de capturas cambió y no se probó en un teléfono** (`App/App.cs:L14-16`, `Platforms/Android/Pantalla.cs:L28-44`)
   - **Estado:** PENDIENTE: se probará en el teléfono de pruebas (no se probó en emulador; el emulador se descartó). Sin cambios de código.
   - **Qué es:** FLAG_SECURE es la bandera de Android que impide capturas de pantalla y tapa la vista de "apps recientes". El desenredo quitó la llamada de 9 páginas privadas (blog, entrada, perfil, contraseña de copia, PIN…) y ahora depende solo de los eventos `PageAppearing`/`PageDisappearing` de la app.
   - **Problema:** `docs/DESENREDO.md` solo dice "compilación sin errores". Nada prueba que esos eventos lleguen para páginas modales (`EntradaPage`, `ContrasenaCopiaPage`, `PedirClavePage`) ni cuando la ventana cambia de página raíz (`CerrojoPage`). Si alguno no llega, una entrada del diario puede verse en "apps recientes".
   - **Arreglo:** Antes de unir la rama, probar en el emulador: abrir cada página privada, revisar con `adb -s emulator-5554 shell dumpsys window | grep -i secure` y regresar a una página pública. No hay que cambiar código si pasa.
   - **Si no se arregla:** Puede haber una fuga silenciosa de datos de salud en capturas o miniaturas.

5. **Los botones de crisis del blog dependen de un texto copiado dos veces** (`App/Paginas/BlogPage.cs:L368-404`)
   - **Estado:** ARREGLADO (7df3bd7). Tres `const string` compartidas.
   - **Qué es:** Cuando alguien anota "pensamientos de hacerme daño", sale una hoja con "📞 Línea de la Vida (24 h)", "📞 Llamar al 911" y "🆘 Mis jardineros". `Responder` decide a quién llamar comparando el texto del botón.
   - **Problema:** El mismo texto está escrito en dos lugares. Si alguien cambia una letra o un emoji en la hoja y no en el `switch`, tocar el botón no hace nada, justo en una crisis. No hay prueba que lo detecte. Es el mismo tipo de enredo que el desenredo quitó en otras partes.
   - **Arreglo:** Tres `const string` en `BlogPage` (`OpcionLinea`, `OpcionEmergencia`, `OpcionJardineros`), usadas en las dos hojas y en `Responder`.
   - **Si no se arregla:** Un cambio de texto inocente rompe el botón de ayuda en el peor momento.

6. **Un árbol que vuelve a florecer después de morir no recibe aviso** (`Core/GardenService.cs:L179-181` y `L569-575`)
   - **Estado:** ARREGLADO (8d0d0e1). `RegistrarMuerte` reinicia `avisoEtapa`, con prueba.
   - **Qué es:** `TomarAvisos` avisa "¡Tu cerezo floreció!" cuando la etapa pasa la más alta ya avisada (`avisoEtapa:<id>`).
   - **Problema:** Al morir no se reinicia ese máximo. Un árbol que había llegado a fruta, murió y vuelve a florecer en su día 7 no recibe aviso, porque "flor" es menor que lo avisado antes. Volver a crecer tras una recaída es justo cuando el ánimo importa.
   - **Arreglo:** En `RegistrarMuerte`, una línea: `s.Set($"{AvisoEtapa}:{r.Habito.Id}", 0);`. Agrega una prueba: florece, muere, vuelve a florecer y hay aviso.
   - **Si no se arregla:** El jardín se queda callado justo cuando la persona vuelve a empezar.

**Veredicto:** La base está sana: cifrado bien hecho, candado con PBKDF2 y límite de intentos, migraciones probadas y 243 pruebas verdes. Lo primero son el 1 y el 3 (pérdida de datos), luego el 2 (regla de no culpar), y probar el 4 antes de unir `desenredar`.

**Lean:** -0 líneas, -0 dependencias. No encontré código de sobra; el desenredo ya quitó lo muerto.

**No revisado:** dibujo y animación (`Dibujo/Arbol.cs`, `Escena.cs`, `Pictogramas.cs`, `Graficas.cs`, `Emblema.cs`), `LogrosPage`, `PersonalizacionPage`, los plazos de cada logro de `CatalogoLogros` comparados uno por uno con el spec, los scripts (`publicar-fdroid.sh`, escenas, logo) y la app corriendo en el emulador (no la ejecuté). El comportamiento de SecureStorage de MAUI lo tomé de su código público, no del DLL de este equipo. No busqué fallas conocidas de `SQLitePCLRaw.bundle_e_sqlcipher` 2.1.11; ya está en tus pendientes moverlo a un SQLCipher mantenido.

## Pendiente del usuario

- Los plazos de abandono de 7/14/21/28 días y la plaga de 3 días no tienen fuente médica acreditada en la tabla de Fundamentos. No se cambiaron; necesitan una fuente médica.
- FLAG_SECURE (#4): probar en el teléfono de pruebas cada página privada (blog/entrada, perfil, contraseña de copia, PIN/cerrojo, estante, seguridad, modales y cierre de diálogos) con `dumpsys window | grep -i secure` y captura negra.
