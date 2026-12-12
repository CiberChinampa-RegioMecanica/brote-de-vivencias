# Brote de Vivencias

App Android (.NET MAUI) para dejar malos hábitos: cada hábito es un árbol que crece con el tiempo. Todo es local: sin internet, sin cuentas, base SQLite cifrada con SQLCipher. Licencia PolyForm Noncommercial 1.0.0 (ver `LICENSE`).

## Estructura
- `src/BroteDeVivencias.Core`: lógica pura sin interfaz (jardín, check-ins, logros, respaldo, candados).
- `src/BroteDeVivencias.App`: MAUI (páginas, dibujo del jardín, avisos, widget). Solo Android.
- `tests/BroteDeVivencias.Core.Tests`: xUnit. Correr: `dotnet test tests/BroteDeVivencias.Core.Tests`.
- Documentación: `docs/DECISIONES.md` (por qué), `docs/SEGURIDAD.md` (modelo de amenaza y límites), `docs/PENDIENTES-Y-MANTENIMIENTO.md`.

## Reglas que no se rompen
- **Discreción:** fuera del estante nunca se muestra el hábito, solo la especie del árbol (jardín, avisos, widget).
- **Privacidad:** sin permiso de internet, sin telemetría, sin respaldos en la nube. Nada que identifique a quien lo usa.
- **Fundamento médico:** todo tiempo o umbral cita su fuente (tabla en `docs/superpowers/specs/`).
- **Seguridad:** todo lo que escribe el usuario entra a la base por parámetros; las copias importadas se validan antes de tocar la base (`Respaldo.Preparar`).
- **Relojes:** la lógica recibe `TimeProvider`; `DateTime.Now` solo en la capa de la app.
- Cada cambio de lógica lleva una prueba que falle antes del arreglo; actualizar `DECISIONES.md` y `SEGURIDAD.md` al cambiar algo relevante.

## Compilar
APK de publicación firmado con tu propia llave (nunca dentro del repositorio):
`dotnet publish src/BroteDeVivencias.App -f net10.0-android -c Release -p:AndroidKeyStore=true -p:AndroidSigningKeyStore=<ruta>/tu.keystore -p:AndroidSigningKeyAlias=<alias> -p:AndroidSigningStorePass=file:<ruta>/clave.txt -p:AndroidSigningKeyPass=file:<ruta>/clave.txt`
Borra antes `src/*/bin src/*/obj`. Revisa el resultado con `scripts/revisar-privacidad.sh <apk>`.
