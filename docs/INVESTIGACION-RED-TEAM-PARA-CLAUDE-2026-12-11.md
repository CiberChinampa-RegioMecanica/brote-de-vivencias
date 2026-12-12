# Investigación: eventos de Claude Code que simulan ataques (2026-12-11)

Pregunta: ¿qué repositorios de GitHub agregan «eventos» (hooks) a Claude Code que simulen ataques de hackeo, para probar una app? Se consultó la documentación oficial de Claude Code con context7 (`/websites/code_claude`: eventos de hooks `PreToolUse`, `PostToolUse`, `SessionStart`, `UserPromptSubmit`, `Stop`, `Notification`; un hook puede bloquear con código de salida 2 o inyectar contexto) y la API pública de búsqueda de GitHub leída con un navegador sin pantalla. Solo se leyeron los README; **no se instaló nada**.

| Repo | Qué hace | Licencia | Para este proyecto |
|---|---|---|---|
| `sentinel-hooks/claude-code-guardrails` | Hook `PreToolUse` que bloquea llamadas peligrosas (`rm -rf /`, `curl \| bash`, `DROP TABLE`, leer llaves SSH). Trae un **arnés de red-team de 113 casos** que dispara eventos reales (JSON por stdin) contra *cualquier* hook y muestra cuáles se cuelan. Sin dependencias (un archivo de Node). | MIT | **El mejor candidato** para probar los hooks propios. No ataca la app: ataca al agente. |
| `StefanMarinkov05/injection-guard` | Plugin contra *prompt injection* (escáner, hooks, forense, pruebas de red-team, un artículo con 11 modelos). | sin licencia declarada | Útil si el agente lee archivos no confiables (por ejemplo, copias o reportes de terceros). Pide Python + Pillow + poppler. Sin licencia = no reutilizable. |
| `ayush585/ButterFence` | Instala hooks de seguridad y corre 44 escenarios de red-team en 11 categorías; puede usar un modelo como adversario. | MIT | Se instala con `pip`: choca con la regla de instalar solo con dnf/flatpak. |
| `ahmdobeidat/pentest-skills` | 14 skills de pentest de caja negra con hooks que mantienen el alcance. | MIT | Es para pentest de **sistemas ajenos con web**; esta app no tiene red. Poco aplicable. |
| `akashrpatil/awesome-offensive-security-skills`, `killvxk/malskills-zh`, `leojaguaribe/pentest-agents-claude` | Colecciones de skills ofensivas para Claude Code. | Apache-2.0 / ninguna / MIT | Mismo problema: pensadas para objetivos de red. Revisar una por una antes de confiar. |
| `ShaftHQ/chaosengine-harness` | Arnés/memoria multiagente con hooks y compuertas de seguridad; no es un simulador de ataques. | MIT | No aplica. |

## Conclusión
- **No existe un paquete que «ataque la app Android con eventos de Claude».** Lo que hay son (a) **guardarraíles** (hooks que protegen al agente) con sus **arneses de red-team**, y (b) **skills de pentest web/red**.
- Para esta app, el ataque útil es local: teléfono robado, app maliciosa, copia manipulada. Eso ya está cubierto por pruebas propias (`RespaldoTests`, `BasesApartadasTests`, intentos de PIN) y por la invitación de `SECURITY.md`.
- **Recomendación:** si quieres hooks de simulación, lo más seguro es clonar *solo* `sentinel-hooks/claude-code-guardrails` (MIT, sin dependencias), **leer su código completo** y correr su arnés contra los hooks de tu `settings.json`. Todo lo demás es código de terceros con mantenimiento mínimo (0 a 27 estrellas): auditarlo antes de ejecutarlo.
