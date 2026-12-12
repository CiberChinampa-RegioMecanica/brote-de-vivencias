# Decisiones

Registro corto. Las reglas de diseño de la app viven en `docs/REGLAS-DE-DISENO.md`; aquí van las decisiones de ingeniería y su estado. **Propuesta** = la tomé yo y falta tu visto bueno.

## Tomadas por el usuario
- Sin correo, cuentas ni internet; claves y copias solo locales (2026-11-19).
- Solo se une a `main` con tu visto bueno (2026-12-11). Nada de esta rama está unido.
- Se instala en el teléfono de pruebas solo con tu permiso: la app de ahí está firmada con la llave de publicación; una compilación de prueba no se instala encima (haría falta desinstalar y se perderían los datos).

## Propuestas de esta rama (`refactor/desenredar`, 2026-12-11)
1. **Perdón de huecos mayores a 365 días** (`AvanceDiario.MaxDiasPorRevision`). Un reloj mal puesto no debe matar árboles. Costo: una ausencia real de más de un año tampoco castiga; si el reloj salta y vuelve, no se evalúa hasta que la fecha real alcance. Alternativa: pedir confirmación en pantalla. *Propuesta.*
2. **Una semilla sin check-in no crece por su día libre** y no acumula faltas (`EsSemillaSinTocar`, un solo predicado). Cambia el comportamiento solo para semillas moderables nunca tocadas. *Propuesta.*
3. **`lock` en `Servicios` y `SqliteGardenStore`** en vez del `shortcut:` anterior. Cierra la carrera al importar/exportar copias. *Propuesta.*
4. **Pruebas:** `InMemoryGardenStore` se movió a `tests/`; se quitaron 3 pruebas redundantes (`PorDefecto_EsPapel_YNoNecesitaVelo`, `CrearHabito_MasDeDiez_Lanza`, `CheatDay_EnDiaNormal_Lanza`) y se reescribieron 7 que dependían de números mágicos. *Propuesta.*
5. **No se tocó** lo que decide privacidad (`IPrivada`/`IConLlave`, `FLAG_SECURE`, globales de ausencia) ni los cambios grandes de UI (kit de componentes, página base, registro por enum). Razón: sin emulador ni revisión visual no se garantiza que se vea y proteja igual. Plan en `REFACTOR-DESENREDAR-2026-12-11.md`. *Propuesta.*
6. **Emulador:** se instaló el emulador y la imagen API 36 en `~/Android/Sdk` (≈5 GB) y el AVD `Jardin_API36`, porque el SDK no los traía. Se pueden borrar sin afectar el proyecto.

## Resueltas el 2026-12-11 (rama `auditoria`, siguiendo `INSTRUCCIONES-JARDIN.md`)
- El contador de intentos **falla cerrado**. Hecho con prueba.
- Los avisos **no se gastan** si POST_NOTIFICATIONS está negado. Hecho.
- `DateTime.Now` del cielo y de la hora de avisos es **a propósito**; escrito en `docs/REGLAS-DE-DISENO.md` («Relojes»).
- Teléfonos **7–15** (perfil) frente a **3–15** (jardinero: números cortos como 911): escrito en `docs/REGLAS-DE-DISENO.md` y en `Jardinero.MinimoDigitos`.
- **No** se borra la migración v1→v2.
- SQLCipher 4.5.2: **no se cambia** (no hay actualización gratuita y segura; detalle en `SEGURIDAD.md`).
- Los commits van en `auditoria`; `refactor/desenredar` se borró (estaba contenida). Nada se unió a `main`, nada se subió.

## Decisiones del usuario (2026-12-11, segunda pasada)
- **Teléfono de pruebas:** autorizó borrar la app e instalar la nueva; hecho (versión 5 / 1.4, firma de publicación). El teléfono es de pruebas y se puede aprovechar a fondo.
- **Diario:** se pueden rellenar días pasados. Cada edición guarda la versión anterior (esquema **v5**, tabla `DiarioHistorial`); la pantalla de entrada ofrece «Versiones anteriores» y «Usar esta nota». Borrar un día borra también su historial (privacidad).
- **Créditos y citas** (Ajustes): 30 fuentes de instituciones de salud y revistas con revisión de pares (`Core/Creditos/Fuentes.cs`, sin blogs ni noticias). Regla permanente. Textos médicos con cifras sin respaldo se corrigieron (alcohol, nicotina, sustancias, apuestas, sal).
- **Emulador:** permitido; al terminar, desinstalar la app y apagar solo los procesos que se arrancaron. Bases nuevas hasta que el proyecto termine.

## Pendientes de decidir (necesitan al usuario)
1. **Refactor grande de UI y de privacidad** (kit de componentes, página base, `FLAG_SECURE` central, registro por enum): sigue sin hacerse; ahora hay teléfono para verificarlo.
2. **Fuente Lora:** renombrar la instancia (OFL, nombre reservado). Riesgo práctico bajo.
3. **Nombre:** Brote de Vivencias (La CiberChinampa Regia), elegido el 2026-12-11. Cambió el nombre visible, el `ApplicationId` y los namespaces.
4. **Logros entre árboles** (`Corona`, `Regreso`, `Replantes`, `Ceniza`): ¿globales a propósito o por árbol?
5. **Borde `Linea` (1,4–1,8:1):** el texto cumple AA; solo los bordes finos quedan por debajo de 3:1.
6. **Aviso «no sustituye ayuda profesional»** en la pantalla de bienvenida, y `PRIVACIDAD.md`.
7. **Fuentes por completar:** OMS «cuándo pedir ayuda» y StatPearls «Etapas del cambio»; reverificar en navegador los enlaces «Parcial».
8. **Memoria:** 210 MB PSS en el teléfono (78 MB nativa); revisar.
9. **Emulador de `~/Android/Sdk`:** ¿se borra?

## Verificado en el teléfono de pruebas (2026-12-11)
Pasó: instalación limpia; PIN propio y código de recuperación; plantar, check-in; panel de créditos y apertura de enlaces en Chrome; diario con historial de versiones; `FLAG_SECURE` (captura imposible en el diario); re-bloqueo tras 14 s; aviso de intentos fallidos; copia cifrada (contraseña `1234567890` rechazada, frase aceptada, contraseña errónea rechazada); recuperación conserva árbol, diario e historial; letra al 200 %; horizontal; sin cierres.
No probado: notificaciones con permiso denegado, widget, TalkBack, modo oscuro, batería, mini-juegos, teclado sin aprendizaje.

## Saltos de reloj (2026-12-11)
Un salto del reloj hacia adelante de 8 a 365 días se trata como una ausencia real: suma faltas, aplica strikes de abandono y puede matar el árbol; más de 365 días se perdona entero (`AvanceDiario.MaxDiasPorRevision`). No se puede distinguir de una ausencia verdadera sin un reloj de confianza y se prefirió no pedir confirmación. Hacia atrás, el check-in se rechaza con «el reloj retrocedió». Los tiempos de gracia del candado, en cambio, usan el reloj monotónico del equipo (`Bloqueo.Ahora`) y no se pueden saltar atrasando la hora. Decisión confirmada el 2026-12-11: se queda así.

## Borrar un hábito (2026-12-11)
`EliminarHabito` borra el árbol y, en la misma transacción, los contadores que cuelgan de su id (`muertesA:`, `olvidado:`, `ceniza:`, `muerteH:`, avisos). Los contadores por categoría y los logros ya ganados se conservan: son trofeos del usuario y algunos logros dependen de ellos. Si el usuario quiere olvidar también los trofeos, hace falta una opción aparte («Borrar todo mi jardín»), que no existe todavía.

## Avisos a elección y candado contra root (2026-12-11)
- Las horas de los avisos (novedades y recordatorio) se eligen en Personalización, o se apagan. Por defecto 9:00 y 20:00. Los avisos siguen sin nombrar el hábito.
- **Root:** el candado sigue siendo una compuerta de interfaz. La app lo dice en Seguridad y el arreglo de fondo (atar la llave de los datos al candado) quedó diseñado en `DISENO-LLAVE-ATADA-AL-CANDADO.md`, sin construir: cambia el arranque, los avisos y las copias, y no se quiso meter sin pruebas en la versión que ya se usa. Se activaría solo a elección.
