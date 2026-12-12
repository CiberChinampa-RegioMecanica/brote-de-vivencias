# Auditoría ponytail y cierre de la ECC — 2026-12-11 (rama `auditoria`)

Pruebas del Core: 322/322 (318 de partida + 3 nuevas + la migración del otro agente). Compilación Android Debug: correcta. gitleaks: 101 commits, sin fugas.

## Arreglado (cada uno con prueba que fallaba antes)
1. `Dispose` del almacén toma `_turno`: cerrar la base ya no rompe una transacción ni una exportación en curso (`Dispose_EsperaLaTransaccionEnCurso`). Cubre también el hallazgo 3 de la revisión diferencial (`ExportarCopia` fuera del candado).
2. `Respaldo.Instalar`: si no puede poner la copia, devuelve la base apartada a su sitio; antes la app abría una base vacía (`Instalar_SiNoPuedePonerLaCopia_DevuelveLaBaseActual`).
3. Migración de claves por árbol (cambio sin guardar de la otra sesión, ahora aquí): solo reparte cuando hay un único árbol de esa categoría; con varios (Otros) no adivina cuál murió (`MigracionDeClaves_ConVariosArboles…`). La prueba original fallaba por una marca puesta antes de simular la base vieja; corregida.
4. `async void` sin red (ECC medio 3): `App.OnResume`, `BlogPage`, `SeguridadPage` y `CerrojoPage` pasan por `Guardia.Correr`. Un fallo de SQLite o SecureStorage al volver ya no cierra la app. Sin prueba automática (capa MAUI); falta probarlo en el teléfono de pruebas.

## Ya resuelto antes (comprobado en el código)
ECC medio 1 (`EsSemillaSinTocar` antes del día libre) y medio 2 (`Revisar` sale si las notificaciones están apagadas, sin gastar avisos).

## Sigue abierto
- Reloj adelantado >365 días perdona la ausencia (decisión tuya, `DECISIONES.md`).
- SQLCipher 4.5.2 (decidido en `SEGURIDAD.md`); `Sincronizar` en cada lectura.
- Los «Bajos» del informe ECC.
- Un fallo de `Guardia` muestra un mensaje genérico: no hay prueba de pantalla.

## Prueba en el teléfono de pruebas (2026-12-11, 18:00-18:15)
Compilación Debug de `auditoria` con id `org.brotedevivencias.app.debug` (no toca la app real), instalada con `adb install -r`, teléfono desbloqueado por el usuario.
- **Volver tras 13 s en segundo plano** (el camino de `App.OnResume` con `Guardia`): sin cierres, mismo proceso, cuatro veces: desde el jardín, desde la petición de huella del Blog, desde Ajustes y **con Seguridad (sección con llave) abierta**; en este último caso la app vuelve a Ajustes, como debe. `logcat -b crash`: sin cierres de la app.
- **No probado:** guardar y recuperar una copia (hacía falta la huella del usuario para entrar a Seguridad y no llegó), Blog abierto y `CerrojoPage` (seguro general apagado). Cubiertos solo por pruebas automáticas (`Instalar_SiNoPuedePonerLaCopia…`, `Dispose_EsperaLaTransaccionEnCurso`).
- Nota: el teléfono gira a horizontal solo; los gestos de la prueba hubo que ajustarlos.
