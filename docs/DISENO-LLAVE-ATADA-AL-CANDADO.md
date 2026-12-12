# Diseño: atar la llave de los datos al candado (contra root)

**Estado:** diseñado, no construido (2026-12-11). **Motivo:** cambia el arranque, los avisos de las 9:00, el widget y las copias; se decidió no meterlo sin pruebas en la versión que ya se usa a diario.

## El problema
Hoy el candado (PIN, patrón, clave o bloqueo del teléfono) es una **compuerta de interfaz**: la app decide si muestra la pantalla. La llave que abre la base (SQLCipher, 32 bytes) vive en el Keystore de Android y la app la obtiene **sin pedir nada**. Con *root* o instrumentación (Frida) se puede llamar al código que la usa, o simular que el candado se abrió, sin conocer el PIN. Tampoco ayuda cambiar el PIN por otro más largo: la compuerta no es lo que protege los datos.

Con el teléfono bloqueado y cifrado por Android, sin root, el riesgo no existe: la llave no sale. El riesgo es **teléfono encendido y ya desbloqueado una vez (después del arranque) en manos de alguien con root**.

## Opciones
**A. Clave larga que deriva la llave (opt-in «Cifrado con mi clave»).**
La llave de la base deja de guardarse entera: se guarda envuelta (AES-GCM) con una clave derivada (PBKDF2-SHA256, 600 000 vueltas) de una clave de **12+ caracteres**, y envuelta otra vez con el código de recuperación. Sin la clave no hay llave, ni con root. Un PIN de 4 a 8 dígitos **no sirve** aquí: se adivina fuera de la app en minutos.
- Cuesta: tras reiniciar el teléfono, nada abre la base hasta que se escribe la clave. Los avisos de las 9:00 y las 20:00 no pueden leer datos y mostrarían solo un texto genérico; el widget usa su copia propia; guardar una copia pide la clave; olvidar clave **y** código de recuperación pierde los datos.

**B. Llave atada a la autenticación del sistema (bloqueo del teléfono).**
Una llave AES del Keystore con `setUserAuthenticationRequired(true)` envuelve la llave de los datos, y se usa con `BiometricPrompt` + `CryptoObject`. El hardware exige huella o PIN reales cada vez. Un hook no puede fabricar eso.
- Cuesta: misma limitación de avisos y reinicio; además cambiar la huella registrada invalida la llave (`KeyPermanentlyInvalidatedException`) y hay que recuperar con el código.

## Recomendación
B para quien usa el bloqueo del teléfono (el predeterminado) y A para quien quiere independencia del teléfono. Un modo «sin avisos con datos» para ambos. Se activa solo a elección, nunca por defecto.

## Trabajo
Core: envoltura/desenvoltura con pruebas (IV único, etiqueta, KDF, recuperación). App: pantalla de desbloqueo previa al jardín, avisos y widget en estado cerrado, migración con `PRAGMA rekey` y copia de respaldo previa, y prueba en el teléfono de: reinicio, huella nueva, olvido de clave, importar/exportar copia. Estimado: varios días con pruebas en el teléfono.
