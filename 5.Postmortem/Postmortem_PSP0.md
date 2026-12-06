# Postmortem PSP0 - Programa 1

- **Autor:** Andrés Felipe Forero Florido
- **Institución:** SENA — Ficha 3171695
- **Instructor:** Néstor Montaño
- **Fecha:** 20/11/2026

## 1. Tiempo por Fase (minutos)

| Fase | Plan (min) | Real (min) | % Real |
| --- | ---: | ---: | ---: |
| Planeación | 30 | 53 | 26% |
| Diseño | 50 | 29 | 14% |
| Codificación | 60 | 78 | 39% |
| Compilación | 25 | 7 | 4% |
| Pruebas | 30 | 25 | 12% |
| Postmortem | 20 | 9 | 5% |
| **Total** | **215** *(300 c/cont.)* | **201** | **100%** |

> **Nota:** El tiempo real de Codificación (78 min) incluye 72 min de código y 6 min de revisión de código; Postmortem toma los 9 min registrados en curso en el cronómetro.

## 2. Resumen de Defectos

| Fase | Defectos Inyectados | Defectos Eliminados |
| --- | ---: | ---: |
| Planeación | 0 | 0 |
| Diseño | 0 | 0 |
| Codificación | 3 | 0 |
| Compilación | 0 | 3 |
| Pruebas | 0 | 0 |
| **Total** | **3** | **3** |

## 3. Tamaño del Programa (LOC)

- **LOC Planeadas:** 150 *(estimación inicial base)*
- **LOC Reales:** 165 *(líneas totales del programa en C#)*

## 4. Propuesta de Mejora del Proceso (PIP)

- **Problema encontrado:** Mis defectos en parte se basan en falta de disciplina, concentración y control de mis tiempos para no perder tanto.
- **Propuesta de mejora:** Trabajar en mi disciplina, no desconcentrarme tanto, enfocarme más en lo que esté haciendo y tener en cuenta el manejo de mi tiempo para los próximos proyectos.
- **Notas / Aprendizajes:** Aplicar PSP0 permitió medir cuánto tiempo real toma cada fase (201 min en total frente a 215 min base planeados) y detectar en compilación los 3 errores de compatibilidad con C# 7.3 antes de pasar a pruebas, logrando que todos los casos de prueba pasaran sin fallas.
