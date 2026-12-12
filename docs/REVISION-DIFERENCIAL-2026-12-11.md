# Revisión diferencial — 2026-12-11

**Objetivo pedido:** `main..auditoria`. **Hallazgo previo:** ese rango está vacío (`auditoria` no tiene commits propios; `main`, `auditoria` y `refactor/desenredar` apuntan a `33c28df`). Todo el trabajo está **sin commit** en el árbol de trabajo de `refactor/desenredar`. Se revisó `git diff main` (38 archivos, +263/−218).
**Estrategia:** MEDIO (38 archivos) → FOCUSED: archivos de riesgo ALTO completos, MEDIO por diff, BAJO por muestreo. Historial: `git log -S` sobre lo eliminado.

## Clasificación
| Riesgo | Archivos | Qué cambió |
|---|---|---|
| ALTO | `Servicios.cs`, `SqliteGardenStore.cs` | `lock` en getter/Importar/Exportar y `_turno` en `EnTransaccion`/`ExportarA` |
| ALTO | `AvanceDiario.cs` | tope 365 días; regla única de "semilla sin tocar" (decide si un árbol sufre strikes) |
| ALTO | `Seguridad.cs`, `ClaveLocal.cs` | solo firmas y una constante; misma lógica |
| MEDIO | `GardenService.cs`, `Respaldo.cs`, `Notificaciones.cs` | claves de aviso y "una vez al día" en helpers; `MoverBase`; bloque suelto |
| BAJO | Páginas, Dibujo, Tema, pruebas, comentarios | alias y código muerto; 39 líneas de comentario |

## Lo que se comprobó
- **Código de seguridad eliminado:** solo `QuitarClaveAsync`, `TieneClaveAsync` (públicos) y `UsarBloqueoDelTelefonoAsync` pasaron a privados/síncronos. Vienen de commits de funcionalidad (`136e3b8`, `af2d88b`), no de arreglos. Todos los llamadores en `main` (`CrearClavePage`, `Seguridad`) quedaron actualizados; la compilación Android lo confirma. El cuerpo de `QuitarClave` conserva borrar hash y código de recuperación, reiniciar fallos y apagar la doble verificación.
- **Formato de claves de estadísticas:** `ClaveAviso(aviso, Guid)` produce `"aviso:<guid>"` igual que antes; la migración v1→v2 usa `Guid.Parse(f.Id)` y da el mismo texto. Las bases existentes siguen leyendo sus avisos.
- **`MarcarDia`/`PrimeraVezEnElDia`:** mismo orden lógico que el código anterior (se lee el día previo antes de escribir el nuevo).
- **Radio de impacto:** `GardenService` lo usa toda la UI; `AvanceDiario.Avanzar` corre en cada lectura (`Sincronizar`). Las 271 pruebas del Core cubren ambos.

## Hallazgos
1. **BAJO — `Dispose` del store no toma `_turno`** (`SqliteGardenStore.cs`, `Servicios.ImportarCopia`). Si una importación en segundo plano cierra la conexión mientras el receptor de avisos está dentro de una transacción, esa transacción falla (se revierte; sin pérdida; el receptor ya atrapa el error). Arreglo: `lock (_turno)` en `Dispose`. No aplicado: sin prueba que lo reproduzca de forma estable.
2. **BAJO — Tope de 365 días perdona un reloj adelantado** (`AvanceDiario.cs`). Si el reloj salta más de 365 días, `UltimoDiaEvaluado` queda en el futuro y, al corregir la hora, no se evalúan faltas hasta que la fecha real lo alcance. Efecto: protección contra abandono suspendida en esa ventana; no hay riesgo de pérdida. Una ausencia real de más de un año también se perdona (decisión tuya pendiente de confirmar, ver DECISIONES.md).
3. **BAJO — `ExportarCopia` usa el store fuera del lock** (`Servicios.cs`): si una importación lo cierra a mitad, la exportación falla con error y no corrompe nada.
4. **INFO — Sin pruebas automáticas de la capa App:** los `lock` de `Servicios` y todo el cambio visual solo se verifican en dispositivo.
5. **INFO — Cobertura reducida a propósito:** se quitó `CrearHabito_MasDeDiez_Lanza` (inalcanzable por separado de la regla de especie repetida).

**Sin hallazgos ALTOS ni CRÍTICOS.** Nada de validación, autenticación ni criptografía fue eliminado o debilitado.

## Límites
No se ejecutó análisis adversarial con agente (no hay cambios ALTOS en lógica de autenticación o cripto). Comportamiento en dispositivo: ver SEGURIDAD.md › Pruebas.
