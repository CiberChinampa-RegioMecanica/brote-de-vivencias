# Pendientes y mantenimiento

Lista viva para revisar con calma. Última revisión: 2026-12-11. Tachar al resolver, con fecha.

## Revisión periódica (cada 3 meses y antes de publicar)
- [ ] `dotnet list src/BroteDeVivencias.App package --vulnerable --include-transitive` (debe seguir en 0).
- [ ] Revisar en NuGet si los paquetes de abajo siguen con dueño activo, sin desuso nuevo y con versión reciente.
- [ ] Correr `scripts/revisar-privacidad.sh` sobre el APK nuevo, Semgrep y gitleaks.
- [ ] Revisar que Android no haya cambiado reglas de alarmas, widgets o difusiones que usa la app.

## Dependencias en riesgo de quedar obsoletas (LEGACY)
Detalle completo en [AUDITORIA-DEPENDENCIAS-2026-12-11.md](AUDITORIA-DEPENDENCIAS-2026-12-11.md).

| Paquete | Por qué vigilarlo | Qué hacer cuando toque |
|---|---|---|
| `SQLitePCLRaw.bundle_e_sqlcipher` / `lib.e_sqlcipher` 2.1.11 | Marcados **«Legacy»** en NuGet. Traen SQLCipher 4.5.2. Sin vulnerabilidad conocida; el riesgo es que no lleguen más parches. | Migrar a la ruta estable que exista (SQLitePCLRaw 3.x con SQLCipher, o `Microsoft.Data.Sqlite` + SQLCipher). Exportar copia antes; probar importar la copia vieja. Varios días. |
| `sqlite-net-sqlcipher` 1.9.172 | Un solo mantenedor, sin sello de verificación, sin cambios hace ~20 meses; la última es beta. | Vigilar. Si se abandona, valorar usar SQLitePCLRaw directo. |
| `Microsoft.Maui.Controls` 10.0.110 | Hay 11.0.20 (cambio mayor). | Actualizar con una rama aparte; probar en el teléfono. |
| `xunit` 2.9.3 (solo pruebas) | En desuso, pasó a `xunit.v3`; no va en el APK. | Migrar las pruebas cuando convenga. |
| `coverlet.collector`, `Microsoft.NET.Test.Sdk`, `xunit.runner.visualstudio` (solo pruebas) | Hay versiones nuevas; no van en el APK. | Subir con la migración de xunit. |

## Seguridad: límites conocidos
- [ ] **Candado y root:** hoy es una compuerta de interfaz. Diseño del arreglo de fondo en [DISENO-LLAVE-ATADA-AL-CANDADO.md](DISENO-LLAVE-ATADA-AL-CANDADO.md); sin construir, varios días de trabajo.
- [ ] **Widget:** guarda un nombre y un número sin cifrar mientras exista.
- [ ] **Saltos de reloj** hacia adelante de 8 a 365 días cuentan como ausencia real (decisión en `DECISIONES.md`).
- [ ] **CodeQL:** no se usa; su licencia solo permite código abierto (OSI) o investigación. Reconsiderar si el repo pasa a una licencia OSI y a público. Detalle en `SEGURIDAD.md`.
- [ ] **Auditor de cadena de suministro:** no entiende NuGet (solo npm, PyPI, Go). Repetir la revisión a mano, o añadirle un lector de `.csproj`.

## Pruebas pendientes en el teléfono (necesitan huella)
- [ ] Guardar y recuperar una copia.
- [ ] Botón «Datos apartados» (aparece solo si hay archivos apartados).
- [ ] Diálogo biométrico al volver a una sección con llave, y que se cancele solo a los 5 minutos.
- [ ] Catch de `PedirClavePage.Probar` y FLAG_SECURE en pantallas con llave.

## Antes de hacerlo público
- [ ] Crear un repo **nuevo** con solo el commit limpio (GitHub puede conservar los commits viejos por su hash).
- [ ] Borrar la rama remota `limpio` (redundante).
- [ ] Reporte privado de vulnerabilidades: se activa solo al ser público; hasta entonces `SECURITY.md` usa un issue sin detalles.
- [ ] Confirmar la frase de «buena fe» de `SECURITY.md`.
- [ ] Recapturar `inicio.png`: la pantalla de bienvenida bloquea las capturas; hacerlo con una versión de pruebas.
- [x] Revisar `docs/` y `CLAUDE.md` (2026-12-11: `CLAUDE.md` reducido; la bitácora larga salió del repo).

## Ideas de personalización (descartadas por ahora)
- Nombre del hábito o imágenes propias: fuera a propósito, por discreción y seguridad.
