# Revisión de estilo y experiencia — 2026-12-11

**Alcance honesto:** esta revisión se hizo **leyendo código y midiendo colores**, sin capturas ni recorrido en el teléfono (la instalación en el teléfono de pruebas fue denegada por el sistema de permisos; ver el informe final). Todo lo que requiere ver la pantalla queda como **no probado**.

## Medido (con prueba que se puede repetir)

Contraste WCAG 2.x del texto sobre fondo y panel, en las dos paletas (`PaletasContrasteTests`, 16 parejas):

| Pareja | Antes | Ahora |
|---|---|---|
| Papel: tinta, tinta tenue, verde hoja, ocre sobre fondo y panel | 4,91 – 10,32 | igual (cumple AA) |
| Noche: texto claro, tenue, miel sobre fondo y panel | 5,14 – 11,16 | igual (cumple AA) |
| **Noche: verde «hoja» sobre panel** | **4,42 (fallaba AA)** | **5,28** (`#9CC264`) |

Cambio: el verde de texto de la paleta noche pasa de `#8DB255` a `#9CC264`. El árbol y la escena siguen usando `Naturaleza` (colores originales).

Las escenas de fondo ya tienen velo mínimo 0,72 (`Fondo.VeloMinimoEscena`) y `Fondo.Velo` calcula el necesario para el texto.

## Leído en el código

- Botones: `Tema.Boton` tiene `MinimumHeightRequest = 48` → objetivo táctil ≥ 48 dp. El botón de logros del jardín mide 60×56. Los elementos de menos de 48 que quedan son decorativos (leyenda de gráficas 14×14, muestras, rayas).
- Ayuda de TalkBack: hay `SemanticProperties` en las pantallas principales (jardín, árbol, logros, blog, ajustes, selectores, claves). **No se recorrió con TalkBack**: no probado.
- Texto escalable: no se desactiva `FontAutoScalingEnabled` en ningún lado, así que sigue la escala del sistema. Con letra al 200 % se probó en el emulador en v1.3; **no repetido** en el teléfono.
- Movimiento reducido: docs/REGLAS-DE-DISENO.md dice que la escena omite animaciones si Android las tiene quitadas; **no repetido** esta vez.
- Tono: textos en segunda persona, sin culpa («Lo rompí» + «Pedir ayuda»), sin caras en el árbol (el ánimo va en una calcomanía), sin lenguaje infantil.

## Hallazgos y preguntas (sin cambiar, por gusto o riesgo)

1. **Bordes de las parcelas y de las rejillas** (`Linea`): contraste 1,4–1,8:1 contra el fondo. WCAG 1.4.11 pide 3:1 solo para el borde que **identifica** un control (campos de texto, botones sin relleno). Si algún campo se reconoce solo por ese borde, conviene oscurecerlo. **Pregunta:** ¿oscurecer `Linea` o dejar el borde sutil del cuaderno?
2. **«Terapia» y descargo:** el descargo «no sustituye ayuda profesional» está en Acerca de y en los avisos de alcohol/sustancias. **Verificar** en el teléfono si también aparece en la bienvenida; si no, agregarlo (acción legal 4).
3. **Fuente Lora:** el nombre reservado de la OFL pide renombrar la instancia. **Pregunta de marca:** ¿renombrarla a «JardinTitulo»?
4. **Fuentes médicas dentro de la app:** hoy solo en los docs. **Pregunta:** ¿una pantalla «De dónde salen los tiempos»?
5. **Estado vacío y de error:** los errores genéricos de acciones (`Guardia`) dicen «Algo salió mal. Intenta de nuevo.»; los de la importación de copias dicen qué falló. No probados en pantalla.

## No probado (necesita el teléfono)

Capturas reales, contraste visual sobre las escenas con el velo, tamaño de letra grande, TalkBack, orientación horizontal, modo oscuro del sistema, primer uso completo, rendimiento y batería.
