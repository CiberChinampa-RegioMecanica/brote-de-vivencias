# Auditoría de seguridad de 27 puntos — 2026-12-11

Herramientas: agente ECC `programativas:security-reviewer` (solo lectura, 27 puntos), Semgrep (p/csharp, security-audit, secrets: 0 hallazgos; 4 archivos con constructores primarios no los lee el parser), gitleaks (historial limpio; `gitleaks dir` marca 32 falsos positivos en `obj/`: archivos generados `.typemap.xml`/`.jlo.xml`, no versionados), `dotnet list package --vulnerable/--deprecated` (limpio). 0 críticos, 0 altos.

## Arreglado en esta pasada
| # | Hallazgo | Arreglo | Prueba |
|---|---|---|---|
| Medio 1 | El fallo de PIN se anotaba después de verificar (PBKDF2 ≈ 1 s): matar la app a media verificación evitaba la espera y el tope de 20 | `Seguridad.ProbarUnoAsync` anota el intento antes y solo una clave correcta lo borra | Capa MAUI: sin prueba automática; comprobado compilando y en teléfono (ver abajo) |
| Medio 2 | Copias con contraseña de poca entropía («contrasena12») | Mínimo 12 caracteres y rechazo de contraseñas comunes con números o símbolos de relleno (`ClaveLocal.EsComun`) | `ProblemaContrasena_*` (329/329) |
| Bajo 1 | Receptor de arranque exportado sin necesidad | `Exported = false` | — |
| Bajo 3 | Avisos legibles en pantalla bloqueada | `SetVisibility(Private)` con versión pública genérica | — |
| Bajo 5 | Logs con la excepción completa | Solo el tipo de excepción | — |

| Bajo 2 | Copia de hasta 200 MB y con tablas de relleno | Tope de 20 MB (`Respaldo.MaximoBytes`, el mismo en `Archivos.cs`) y solo se aceptan las tablas de la app (`SqliteGardenStore.TablasConocidas`). Abrirla en solo lectura no es posible: `ATTACH` hereda las banderas y debe crear la copia preparada | `Preparar_CopiaConTablasAjenas_SeRechaza`, `Preparar_NoModificaElArchivoDeLaCopia`, `UnaCopiaRealCabeEnElLimite` |
| Bajo 4 | Bases apartadas que el usuario no podía borrar | Seguridad › «Datos apartados» › «Borrar datos apartados» (con confirmación): sobrescribe con ceros y borra (`BasesApartadas`) | `BasesApartadasTests` |

## Sigue abierto (anotado, no urgente)
- Aceptado: SQLCipher 4.5.2, widget con nombre y teléfono en claro mientras exista, seguro general apagado por defecto, `Servicios.ExportarCopia` sin candado completo.
- El agente no leyó línea por línea `Bloqueo.cs`, las páginas de PIN/patrón, `MainActivity` ni `GardenService`.

## Segunda lectura (lo que la primera no leyó): `Bloqueo.cs`, páginas de PIN/patrón/clave, `MainActivity`, widget, `GardenService`
0 críticos, 0 altos; no se halló camino que evite el contador de intentos.

Arreglado:
| # | Hallazgo | Arreglo | Prueba |
|---|---|---|---|
| M1 | La gracia de 10 s del candado usaba la hora del teléfono: atrasarla evitaba el cierre de las secciones con llave | `Bloqueo.Ahora` (`SystemClock.ElapsedRealtime`, cuenta el sueño) en `App.cs` y `Bloqueo.UltimoExito` | Capa MAUI: compilación y teléfono |
| B2 | Un diálogo biométrico descartado sin avisar dejaba la verificación colgada | Cancela y devuelve `Cancelado` a los 5 min | idem |
| B4 | `PedirClavePage.Probar` sin `catch`: un fallo del almacén cerraba la app o dejaba «Revisando…» | `catch` con mensaje y entrada limpia (falla cerrado) | idem |
| B6 | `Perfil.Problema` dejaba pasar NaN/infinito en peso y altura | Comparación `!(x >= min && x <= max)` | `PesoYAltura_FueraDeRango_TienenProblema` (NaN, ±∞) |
| B8 | Un mini-juego podía sumar piezas sin tope | `GardenService.MaximoPiezasPorJuego = 50` | `Poda_ConUnaCantidadAbsurda_SeTopa` |
| B9 | La contraseña de la copia quedaba en el campo | Se limpia al continuar | — |
| B3 | Comentario prometía «solo biometría fuerte» también en Android 10 | Comentario corregido; sin probar en Android 10 | — |

Decisiones / aceptado (sin cambio de código):
- **M2, saltos de reloj:** un salto hacia adelante de 8 a 365 días se trata como ausencia real (strikes y posible muerte del árbol); no se puede distinguir de una ausencia de verdad sin un reloj de confianza, y se prefirió no pedir confirmación. Hacia atrás, el check-in se rechaza con el mensaje «el reloj retrocedió». Decisión confirmada y anotada en `DECISIONES.md`.
- **B1:** el candado es una compuerta de interfaz: la llave SQLCipher sale del Keystore sin exigir autenticación por uso (sin `CryptoObject`). Un teléfono con root o instrumentación puede forzar el callback. Aceptado para este modelo de amenaza.
- **B5:** el widget es exportado por necesidad; una app local puede mandarle `APPWIDGET_DISABLED` y borrar el nombre y número guardados del widget (no afecta la base).
- **B7 (resuelto):** al borrar un hábito se borran en la misma transacción los contadores que cuelgan de su id; los de categoría y los logros ganados se conservan a propósito (`EliminarHabito_BorraLasClavesDeEseArbol_…`, `EliminarEstadisticasDe_…`). Antes: `EliminarHabito` borraba la fila del árbol pero deja estadísticas (los logros ganados son permanentes a propósito). Pendiente decidir si «borrar» debe limpiarlas.
- Sin verificar: Android 10 (API 29) y el comportamiento de `AvanceDiario` con el reloj en un dispositivo.
