# Auditoría de dependencias (cadena de suministro) — 2026-12-11

**Cómo se hizo:** el auditor `supply-chain-risk-auditor` solo entiende npm, PyPI y Go, así que no corrió sobre este proyecto (NuGet). Se repitieron a mano sus criterios con la API pública de NuGet: dueños del paquete, verificación, fecha de publicación, desuso, vulnerabilidades conocidas y repositorio. Lo medido va como dato; lo demás es juicio.

## Resultado
`dotnet list package --vulnerable --include-transitive`: **0 vulnerables**. Ningún paquete directo está abandonado ni sin dueño.

| Paquete (usado) | Dueños | Última / usada | Desuso en NuGet | Nota |
|---|---|---|---|---|
| sqlite-net-sqlcipher 1.9.172 | 1 (praeclarum), sin verificar | 1.10.196-beta (mar 2025) / mar 2024 | no | Un solo mantenedor, sin sello de verificación. Sin cambios hace 20 meses; la última versión es beta. |
| SQLitePCLRaw.bundle_e_sqlcipher 2.1.11 (y `lib`) | ericsink + organización, verificados | 2.1.11 (mar 2025) / igual | **sí: «Legacy»** | NuGet lo marca obsoleto y apunta a la guía de opciones de cifrado de SQLitePCLRaw. Es la línea que trae SQLCipher 4.5.2. |
| SQLitePCLRaw.core / provider 2.1.11 | ericsink + org, verificados | core 3.0.5 existe | no | Mantenido; la línea 3.x ya salió. |
| Microsoft.Maui.Controls 10.0.110 | Microsoft, verificado | 11.0.20 (dic 2026) | no | Cambio mayor pendiente. |
| xunit 2.9.3 (solo pruebas) | xunit, verificado | 2.9.3 | **sí** (solo seguridad; pasó a `xunit.v3`) | No va en el APK. |
| coverlet.collector 6.0.4, Test.Sdk 17.14.1, xunit.runner 3.1.4 (solo pruebas) | verificados | hay versiones nuevas | no | No van en el APK. |

## Lo que importa
1. **El riesgo real es el cifrado de la base** (ya aceptado en `SEGURIDAD.md`): la línea SQLitePCLRaw 2.1.x con SQLCipher 4.5.2 está marcada «Legacy» y `sqlite-net-sqlcipher` tiene un solo mantenedor. No hay vulnerabilidad conocida; el riesgo es que dejen de llegar parches. Acción: vigilar y, cuando exista una ruta estable (SQLitePCLRaw 3.x con SQLCipher, o `Microsoft.Data.Sqlite` + SQLCipher), migrar con copia previa. La guía enlazada por NuGet describe las opciones.
2. Las dependencias de pruebas no llegan al APK; su desuso (xunit v2) no afecta a los usuarios.
3. Sin permiso de internet en el APK, ningún paquete puede enviar datos hacia fuera aunque se comprometiera.

## No medido
Descargas por versión, historial de cambios de dueño y el contenido de los binarios nativos de SQLCipher.
