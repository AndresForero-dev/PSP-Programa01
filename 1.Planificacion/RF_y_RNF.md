# Requisitos Funcionales y No Funcionales del Programa 1: Media Aritmética y Desviación Estándar Muestral (PSP0)

- **Autor:** Andrés Felipe Forero Florido
- **Institución:** SENA — Ficha 3171695
- **Instructor:** Néstor Montaño
- **Fecha:** 17 de noviembre de 2026

## Descripción del Problema

En el marco del Proceso Personal de Software (PSP, por sus siglas en inglés), el primer ejercicio de programación plantea un problema sencillo: un ingeniero dispone de un conjunto de números reales, como los tamaños estimados de proxies en líneas de código (LOC) o las horas de desarrollo de sus programas anteriores, y necesita conocer su media aritmética y su desviación estándar muestral para analizar su propio trabajo (Humphrey, 2005).

Este documento presenta los requisitos que se derivan de ese problema. Los requisitos describen lo que necesita quien tiene el problema, no la forma en que se resuelve; las decisiones de diseño e implementación se abordan en la fase siguiente del proceso.

## Requisitos Funcionales

### Tabla 1. Requisitos Funcionales del Programa 1

| ID | Requisito |
| --- | --- |
| **RF1** | El usuario debe poder ingresar un conjunto de números reales. |
| **RF2** | El usuario debe poder ingresar cualquier cantidad de datos (`n`), sin fijarla de antemano. |
| **RF3** | El usuario debe poder ingresar los datos desde el teclado o desde un archivo. |
| **RF4** | El sistema debe conservar los datos ingresados durante todo el cálculo. |
| **RF5** | El sistema debe calcular la media aritmética de los datos: `x̄ = (Σ xᵢ) / n`. |
| **RF6** | El sistema debe calcular la desviación estándar muestral: `σ = √[Σ(xᵢ − x̄)² / (n − 1)]`. |
| **RF7** | El sistema debe mostrar al usuario la media y la desviación estándar. |
| **RF8** | El sistema debe avisar cuando no hay datos suficientes para calcular la desviación estándar (menos de 2 datos). |
| **RF9** | El sistema debe rechazar valores que no sean números reales e indicar el error. |

> **Nota:** `RF` = requisito funcional. Elaboración propia a partir del enunciado del Programa 1 (Humphrey, 2005).

## Requisitos No Funcionales

### Tabla 2. Requisitos No Funcionales del Programa 1

| ID | Requisito |
| --- | --- |
| **RNF1** | **Exactitud.** Los resultados deben coincidir con los esperados de la tabla 6.1 del enunciado. Conjunto 1: media `550,60` y desviación estándar `572,03`. Conjunto 2: media `60,32` y desviación estándar `62,26`. |
| **RNF2** | **Usabilidad.** El usuario debe entender qué datos ingresar y cómo indicar que terminó, mediante mensajes claros. |
| **RNF3** | **Robustez.** Una entrada inválida no debe hacer que el programa falle ni que se pierdan los datos ya ingresados. |
| **RNF4** | **Reutilización.** El almacenamiento de datos debe poder reutilizarse en los programas siguientes (programas 2 y 3). |
| **RNF5** | **Legibilidad.** El código debe seguir un estándar de codificación. |
| **RNF6** | **Trazabilidad del proceso.** El desarrollo debe seguir el guion PSP0, con registro de tiempo y de defectos. |

> **Nota:** `RNF` = requisito no funcional. Elaboración propia a partir del enunciado del Programa 1 y del guion PSP0 (Humphrey, 2005).

## Restricciones del Enunciado

Además de los requisitos anteriores, el enunciado impone restricciones que no provienen del problema del usuario sino del curso, y que se consideran en la fase de diseño:

1. Almacenar los datos en una lista enlazada, propia o de la biblioteca estándar, según indique el instructor.
2. Probar el programa con los dos conjuntos de datos de la tabla 6.1 y comparar con los resultados esperados.
3. Desarrollar el programa en el lenguaje **C#**.
4. Entregar el código, el Resumen del Plan, el registro de tiempo, el registro de defectos y los resultados de las pruebas.

## Referencias

- Humphrey, W. S. (2005). *PSP: A self-improvement process for software engineers*. Addison-Wesley.
