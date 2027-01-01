# Agility Legends - Reglas de Trabajo

## Referencia
Este proyecto se basa en las especificaciones detalladas en `especificaciones.md`.

## Normas de Trabajo
- **Idioma:** Todos los textos del juego y mensajes de commit deben estar en español.
- **Flujo:** Se trabaja por fases. Al final de cada fase se compila, prueba, hace commit y push.
- **Git:**
  - Seguir el plan de fases para los commits.
  - Usar Git LFS para binarios (imágenes, audio, etc.).
  - Mensajes de commit claros y en español.
- **Arquitectura:**
  - Uso de `ScriptableObject` para definir pistas, perros y guías.
  - Implementar el sistema de input nuevo de Unity.
- **Física:** Simular el eje Z (altura) incluso en vista 2D cenital.

## Guía de Estilo C#
- Seguir las convenciones estándar de Unity (PascalCase para métodos/clases, camelCase para privadas con `_`).
- Documentar lógica compleja de física o reglas de agility.
