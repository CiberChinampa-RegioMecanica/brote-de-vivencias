# Reglas de diseño (confirmadas)

Extraídas de la bitácora de desarrollo. Los demás documentos remiten aquí.

## Reglas de diseño confirmadas (Fase 2, 2026-11-19)

Spec completo: `docs/superpowers/specs/2026-11-19-jardin-secreto-logros-design.md`. Plan: `docs/superpowers/plans/2026-11-19-jardin-secreto-logros.md`.
**Todo tiempo/umbral debe tener fundamento médico** (tabla "Fundamentos" del spec: NIAAA, DSM-5, NCI/NHS, FDA, Lally 2010, Marlatt).

**Discreción:** fuera del estante nunca se muestra el hábito, solo la especie del árbol (jardín, árbol, notificaciones, diálogos). Notificación de logro: siempre "🏆 ¡Desbloqueaste un logro!" / "Abre tu jardín para verlo."

**Hábitos:** se eligen de `CatalogoHabitos` (alfabético, "Otros" al final); nunca se escriben. Solo abstinencia: Apuestas, Pornografía, Sustancias. El resto elige modo. Alcohol y Sustancias muestran aviso médico (Línea de la Vida 800 911 2000). Un árbol por hábito (salvo Otros) y una especie por árbol (10 especies en `EspeciesDeArbol`). Cuestionario opcional: grupo/terapia (habilita registro de asistencia). El "tiempo previo" se quitó en v1.4 (no se puede comprobar sin internet); el núcleo lo conserva para árboles viejos.

**Crecimiento:** `Habit.DiasDeCrecimiento` (no calendario). +1 por check-in Cumplido o día libre (si el último día normal tuvo check-in), solo si el árbol no está en cuidado. Sin check-in se pausa.

**Strikes declarados** (se acumulan, no tienen que ser seguidos): 1.º plaga 3 días; 2.º plaga + raíces = 8 días (si la plaga sigue activa: fin de plaga + 5); 3.º muerte (semilla, todo a 0).
**Abandono** (contador aparte, mismo efecto): días normales sin check-in; 7 → mini-evento (caracol/rama seca/tierra reseca, se resuelve en segundos); 14/21/28 → strike de abandono 1/2/3. `AvanceDiario.Avanzar` es idempotente y debe correr antes de cualquier check-in (GardenService lo hace en `Sincronizar`).
**Borrón** opcional a los 90 días sin ningún strike (remisión temprana DSM-5); borra ambos contadores.

**Logros** (`CatalogoLogros`, 1-3 estrellas): Generales (visibles siempre), Hábito (≥10 por hábito, visibles al plantar ese hábito; "días libres" solo si se moderó), Ocultos de mini-juegos (inexistentes hasta ganarse, ★≈3 semanas, ★★★≈3 meses), Malditos (debuff en mini-juegos hasta su redención) y Legendarios (Fénix, redenciones, 5 años). Estadísticas en tabla `Estadisticas`; niveles en `NivelesLogro`. Estante (LogrosPage) tras `BiometricPrompt` (huella/PIN/patrón del teléfono).

**Notificaciones** (`Notificaciones.cs`): 9:00 (días libres, etapas, emergencias, plagas por abandono, logros) y 20:00 (recordatorio rotativo si falta check-in).

**Estilo visual:** vectorial/plano, degradados cálidos, "lo-fi"; nada de pixel art.

**Relojes (auditoría 2026-12-11):** la lógica del jardín recibe `TimeProvider`; `DateTime.Now` directo solo vale en lo que es del momento y no cambia datos: el cielo del árbol y su escena (`Arbol.Cielo`, `Escena.Ahora`, `ArbolPage`: sol/luna/estrellas según la hora real, nunca modo acelerado) y la hora de los avisos (`Notificaciones`). `DateTime.UtcNow` se usa para tiempos de espera de seguridad (`App.Gracia`, `Bloqueo.UltimoExito`) y nombres de archivos apartados.
**Teléfonos:** el del perfil exige 7–15 dígitos (número normal); un jardinero acepta 3–15 porque puede ser un número corto de emergencia (911, 060). `Jardinero.MinimoDigitos` lo documenta y la importación de una copia revisa las mismas reglas.


## Notas de implementación
**Relojes (auditoría 2026-12-11):** la lógica del jardín recibe `TimeProvider`; `DateTime.Now` directo solo vale en lo que es del momento y no cambia datos: el cielo del árbol y su escena (`Arbol.Cielo`, `Escena.Ahora`, `ArbolPage`: sol/luna/estrellas según la hora real, nunca modo acelerado) y la hora de los avisos (`Notificaciones`). `DateTime.UtcNow` se usa para tiempos de espera de seguridad (`App.Gracia`, `Bloqueo.UltimoExito`) y nombres de archivos apartados.
Decisión tomada: umbrales largos en **días fijos**, no meses de calendario: 1 mes = 30 días, 6 meses = 180, 1 año = 365. Toda la lógica recibe un `TimeProvider` inyectado (nunca `DateTime.Now` directo).
