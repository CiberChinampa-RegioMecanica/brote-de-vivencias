# Refactor "desenredar" — 2026-12-11 (rama `refactor/desenredar`, desde `auditoria`; sin unir a `main`)

Pregunta guía: ¿deben estas piezas cambiar juntas? Se listaron problemas con 4 agentes de solo lectura (páginas, seguridad/plataforma, Dibujo/Core secundario, pruebas) y con lectura directa del Core. Con Comentarios y Pruebas incluidos.
Verificación: 271/271 pruebas del Core; `dotnet build -f net10.0-android` sin errores. NO se probó en emulador ni teléfono.

## Hecho (cada fix arriba de los problemas que resuelve)
- Una sola regla para "semilla sin tocar" (`AvanceDiario.EsSemillaSinTocar`). Resuelve: día libre de una semilla moderable crecía sin check-in y luego acumulaba faltas (bug; prueba que falló antes).
- Helpers `ClaveAviso`, `Estadisticas.PrimeraVezEnElDia` y `MarcarDia` en `GardenService`. Resuelve: claves de aviso armadas a mano en 12 sitios (más una en la migración) y el patrón "una vez al día / racha de días seguidos" copiado 7 veces.
- Constantes con nombre para los hitos de días (`DiasAnio`, `DiasSeisMeses`, `DiasTresMeses`, `DiasCincoAnios`, `VentanaTierraBaldia`) ligadas a `CheckInProcessor` en vez de literales 365/180/90/1825/14.
- `SqliteGardenStore.MoverBase` (db + -wal/-shm/-journal) usado por `AbrirOApartar` y `Respaldo.Instalar`; `ClaveLocal.EsperaMaximaSegundos` (3600 estaba en dos sitios con dos formas).
- `lock` en `Servicios` (getter, `ImportarCopia`, `ExportarCopia`) y en `SqliteGardenStore` (`EnTransaccion`, `ExportarA`): cierra la ventana en que la UI/receptor/widget reabrían la base vieja o corrían dentro de la transacción de otro hilo (prueba que falló antes).
- Tope de 365 días en `AvanceDiario` (un reloj mal puesto ya no mata árboles).
- Sobrante: `InMemoryGardenStore` movido a las pruebas; `Telefono.Emergencias`, `ColoresGrafica.Eje`, `Arbol.CieloDia`, `Arbol.Cielo(c, r)`, `Tema.TierraOscura/Corteza/HojaOscura`, `Emblema.Estrella` (duplicado de `Pictogramas.Estrella`), `Seguridad.QuitarClaveAsync`/`UsarBloqueoDelTelefonoAsync` (falsamente asíncronos), 2 copias de mayúscula inicial, bloque suelto y condición doble en `Notificaciones.Revisar`, `var g` sin uso en `Escena.Arrastrar`, asignación pisada en `PersonalizacionPage.Seccion`. Tema usa `Naturaleza` en vez de repetir sus hex.
- Comentarios que solo repetían el código: 39 líneas (incluye separadores `// ---- ... ----`). Se conservaron los que explican algo externo, los `shortcut:` y las fuentes médicas.
- Pruebas: quitadas 3 (`PorDefecto_EsPapel_YNoNecesitaVelo`, `CrearHabito_MasDeDiez_Lanza` —inalcanzable sin 11 especies—, `CheatDay_EnDiaNormal_Lanza` —duplicada—); reescritas 7 (umbrales del catálogo, texto de logro, versión de esquema, clave `Stat`, orden alfabético, y mi prueba de hilos ya sin `Sleep` ni esperas infinitas); nuevas 4 (borde exacto del perdón, reloj que retrocede, tratamiento sin necesidad, tiempo previo inválido).

## NO hecho (con la razón)
Seguridad/privacidad, sin emulador no se toca (las capturas salen negras; hay que revisar con `uiautomator dump`):
- Fusionar `IPrivada`/`IConLlave`; `Ausencia` única en vez de `_selector`/`UltimoExito`/`Gracia`; `Pantalla.Actualizar` realmente automático; `MainActivity` poniendo FLAG_SECURE a mano; `Selector` común para Telefono/Archivos.

Grandes, sin verificación visual posible aquí:
- Kit de UI (`Tema.Ayuda/Subtitulo/BotonSecundario/Fila2/Renglon/Campo/Bloque`): ~100 copias; `PaginaBase` (fondo, `Apariencia.Aplicar`, privacidad; faltan decidir 3 pantallas sin fondo); `Accion`/`Guardia` única para las 7+8 banderas de re-entrada y el criterio de errores; un solo mecanismo de cambio de día; `EstadoVisible` en `VistaArbol` (hoy Jardín y Árbol ordenan distinto plaga/día libre/raíces); `Ajustes` tipado para Preferences/SecureStorage; `Textos.Privacidad`; `TipoCandado.Palabra()`.
- Registro por valor de enum (MalHabito 7 sitios, GrowthStage 8, Especies, EscenaFondo, id de logro → `Icono`) con una prueba que recorra el enum; `Dificultad` calculada de `Debuffs`/`Rescate` en `Escena`; `EstadoArbol` como record; geometría compartida de gráficas; `GrowthStageCalculator` → reloj + `Habit.Etapa`; `SqliteGardenStore.Abrir` para que `Respaldo` no conozca internos; `Fondo` con velo cacheado.
- Posible error visual (sin comprobar): `ColoresGrafica` mide contra la parcela oscura pero mezcla `Tema.*`, que cambia con la paleta de papel.

Necesitan una decisión tuya:
- Borrar la migración v1→v2 (`MigrarA2`, `LogroViejo`, columnas v1, `DesdeNombreLibre`): solo si confirmas que el teléfono está en esquema ≥ 2.
- `Notificaciones.Revisar` gasta los avisos aunque POST_NOTIFICATIONS esté negado.
- `Seguridad.LeerAsync` traga la excepción de un Keystore dañado y el contador de fallos vuelve a 0 (fail-open del límite de intentos).
- `DateTime.Now` directo en el cielo (a propósito: usa la hora del teléfono): escribir la excepción en CLAUDE.md o inyectar el reloj.
- Reglas de teléfono distintas en `Perfil` (7–15 dígitos) y `Jardinero.Nuevo` (3–15, para permitir 911): falta escribir el porqué.

## Paso 5 (repetir hasta no quedar nada)
No se hizo una segunda pasada de subagentes sobre el resultado. Casos especiales que siguen: el patrón `Task.Delay` por animación en `ArbolPage`, partículas por `char` en `Escena`, `Vel` reusada como origen.
