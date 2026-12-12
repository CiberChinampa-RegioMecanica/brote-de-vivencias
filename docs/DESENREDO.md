# Desenredo (rama `desenredar`, 2026-11-30)

Pregunta guía: ¿estas piezas deben cambiar juntas? Alcance elegido: desenredo + **Comentarios** + **Pruebas**.
Antes: 245/245 pruebas, compilación Android sin errores. Después: 243/243 (se quitaron 2 pruebas de una función muerta), compilación Android sin errores.

## Arreglos (cada uno arriba de los problemas que resuelve)

- **Un solo enum de mini-juegos** (`Core.MiniJuego`). La escena usa `MiniJuego?` (null = ninguno) y el servicio recibe el mismo valor.
  - `App/Dibujo/Escena.cs` tenía su propio `MiniJuego` (con `Ninguno`) y `Core/GardenService.cs` tenía `MiniJuegoTipo`: había que cambiar los dos a la vez cuando llegaba un juego nuevo, sin que nada lo dijera.
  - `App/Paginas/ArbolPage.cs` (`JuegoCompletado`) traducía uno al otro con un `switch` de cuatro casos (caso especial): ahora es una línea más la regla "plaga y raíces cuentan como tratamiento".
- **La protección de capturas (FLAG_SECURE) se recalcula sola en cada cambio de página** (`App`: `PageAppearing` y `PageDisappearing` → `Pantalla.Actualizar()`).
  - 9 páginas (`LogrosPage`, `PerfilPage`, `SeguridadPage`, `ContrasenaCopiaPage`, `PedirClavePage`, `CerrojoPage`, `BlogPage`, `EntradaPage`, `CrearClavePage`) tenían que acordarse de llamar `Pantalla.Actualizar()` en `OnAppearing`/`OnDisappearing` (convención oculta); una página privada nueva que lo olvidara quedaba capturable.
  - 3 páginas tenían `OnAppearing` u `OnDisappearing` solo para esa llamada.
- **Los colores de fondo y texto de las dos paletas salen de `Core.Paleta`** (`Tema` los lee de ahí y se inicializa con `Usar(false)`).
  - `App/Tema.cs` copiaba la paleta clara dos veces (valores iniciales y `Usar`) y copiaba `Paleta.Papel/Tinta/Musgo/TextoClaro`, que son justo los colores con los que `Fondo.Velo` calcula el contraste WCAG: cambiar uno sin el otro rompía la garantía de legibilidad sin que fallara nada.
  - `Notificaciones.Dibujo` pintaba el fondo con `"#F4EEDF"` escrito a mano.
- **La Línea de la Vida y el 911 viven en `Core/LineasDeAyuda.cs`.**
  - El número estaba en 4 lugares: `MalHabito.cs` (aviso médico), `AyudaPage`, `AjustesPage` y `Telefono` (sin espacios, para marcar). Corregir el número exigía encontrar los 4.
- **`Servicios.HayJardin`** dice si existe la base que la app usaría.
  - `Notificaciones.Revisar` armaba la ruta con `Servicios.NombreBaseDeDatos` por su cuenta (ignoraba el modo acelerado de Debug, que usa otra base).
- **Código muerto fuera.**
  - `CheatDaySchedule.HayDiaNormalEntre` (nadie lo llamaba; traía un `if` especial para huecos de más de 2 días).
  - `GrowthStageCalculator.DiasTranscurridos` (solo lo usaban 3 pruebas; la etapa sale de `DiasDeCrecimiento` desde la Fase 2).
- **`BlogPage.Rango`** ya no envuelve `Preferences` en `try/catch` vacíos: era la única preferencia de la app tratada así (excepción tragada para un solo caso).

## Comentarios

Se quitaron los que solo repetían el código: `// La tabla del estante.`, `// Detalle de un emblema.`, `// Hoja de filtros (se desliza desde abajo).` (`LogrosPage`, lo dice el resumen de la clase), `// Disco interior.` (`Emblema`) y el de `LogrosPage` sobre capturas (ya no aplica: lo hace `App`). El resto explica algo externo (Android, SQLCipher, fundamentos médicos, decisiones del usuario) y se queda.

## Pruebas

- Quitadas: `DiasTranscurridos_UsaDiasFijosNoMesesDeCalendario` y `DiasTranscurridos_FechaFuturaCuentaComoCero` (probaban la función muerta; los 30 días fijos ya los cubre `EtapaParaDias_RespetaUmbrales`).
- Reescrita: `RelojAcelerado_UnMinutoRealEsUnDia` compara fechas (`Hoy`) en vez de usar la función quitada.
- Revisadas y se quedan: las demás prueban comportamiento o requisitos del spec (10 especies, seguros por defecto, tiempos NIAAA).

## Revisado y se queda (no es enredo, o lo pide el sistema)

- `SqliteGardenStore` usa `GardenService.AvisoEtapa` en la migración v1: es la clave guardada en la base; moverla a `Stat` mezclaría avisos con logros.
- `Seguridad.PantallaDebeSerPrivada`: 2 usos y nombra la regla.
- `Naturaleza` repite algunos valores de `Tema`/`Paleta` a propósito: el árbol no cambia con el tema.

## Casos especiales

Quitados (5): el `switch` traductor de mini-juegos, los 2 `catch` vacíos de `BlogPage.Rango`, la ruta fija de la base en `Notificaciones`, el `if` de `HayDiaNormalEntre`.

Quedan (todos los pide algo externo):
- Excepciones atrapadas a propósito: Keystore dañado (`Seguridad.LeerAsync`), base ilegible o con llave vieja (`SqliteGardenStore`, 3), receptores en segundo plano y dibujo del aviso (`Notificaciones`, 3), música (`Musica`, 2), intents sin app (`Telefono`, `Archivos`), contacto ilegible (`Telefono`), widget (`JardineroWidget`), biometría (`Bloqueo`), quitar un árbol que ya no existe (`ArbolPage.Quitar`).
- Esperas: `ArbolPage.Animar` (dura lo que la animación) y `CrearClavePage` (1,2 s para leer "no coinciden").
- Reglas de dominio: plaga + raíces piden los dos juegos; el tiempo previo no se anuncia como etapa; el ancla del modo acelerado no puede estar en el futuro; claves de texto de versiones viejas.
