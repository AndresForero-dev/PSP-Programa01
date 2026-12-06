# PSP-Programa01 — Media Aritmética y Desviación Estándar (PSP0)

Programa desarrollado en **C#** siguiendo el proceso **PSP0** (*Personal Software Process*) para calcular la **media aritmética** y la **desviación estándar muestral** de un conjunto de números reales usando una **lista enlazada propia** (`MiListaNumerica`).

- **Autor:** Andrés Felipe Forero Florido
- **Institución:** SENA — Ficha 3171695
- **Instructor:** Néstor Montaño

---

## Documentación y Entregables (Lectura directa en GitHub)

| Fase PSP0 | Documento legible (Markdown) | Archivo original (Word / Código) |
| --- | --- | --- |
| **1. Planificación** | [Requisitos Funcionales y No Funcionales](1.Planificacion/RF_y_RNF.md) | [RF Y RNF_Programa1_APA7.docx](1.Planificacion/RF%20Y%20RNF_Programa1_APA7.docx) |
| **1. Planificación** | [Estimación de Tiempo](1.Planificacion/Estimacion_Tiempo.md) | [Estimacion_Programa1_APA7.docx](1.Planificacion/Estimacion_Programa1_APA7.docx) |
| **2. Diseño** | [Pseudocódigo, Arquitectura y Diagramas](2.Diseño/Pseudocodigo_y_Arquitectura.md) | [Pseudocodigo y Arquitectura.docx](2.Diseño/Pseudocodigo%20y%20Arquitectura.docx) |
| **3. Codificación** | [Código fuente principal en C#](3.Codificacion/Media_Aritmetica_y_Desviacion.cs) | [Solución Visual Studio (`Program.cs`)](3.Codificacion/Media%20Aritmetica%20y%20Desviacion/Media%20Aritmetica%20y%20Desviacion/Media%20Aritmetica%20y%20Desviacion/Program.cs) |
| **4. Pruebas** | [Casos de Prueba PSP](4.Pruebas/Casos_de_Prueba.md) | [Pruebas PSP Programa 1.docx](4.Pruebas/Pruebas%20PSP%20Programa%201_%20Media%20Aritmética%20y%20Desviación%20Estándar.docx) |
| **5. Postmortem** | [Resumen Postmortem PSP0 y PIP](5.Postmortem/Postmortem_PSP0.md) | [Postmortem_PSP0.docx](5.Postmortem/Postmortem_PSP0.docx) |

---

## Estructura del Repositorio

```text
PROGRAMA.01/
├── 1.Planificacion/
│   ├── Estimacion_Tiempo.md
│   ├── Estimacion_Programa1_APA7.docx
│   ├── RF_y_RNF.md
│   └── RF Y RNF_Programa1_APA7.docx
├── 2.Diseño/
│   ├── imagenes/
│   │   ├── arquitectura_capas.png
│   │   ├── diagrama_clases.png
│   │   ├── diagrama_flujo.png
│   │   └── interfaz_consola.png
│   ├── Pseudocodigo_y_Arquitectura.md
│   └── Pseudocodigo y Arquitectura.docx
├── 3.Codificacion/
│   ├── Media_Aritmetica_y_Desviacion.cs
│   └── Media Aritmetica y Desviacion/
├── 4.Pruebas/
│   ├── Casos_de_Prueba.md
│   └── Pruebas PSP Programa 1_ Media Aritmética y Desviación Estándar.docx
├── 5.Postmortem/
│   ├── Postmortem_PSP0.md
│   └── Postmortem_PSP0.docx
└── README.md
```

---

## Funcionalidades del Programa

1. **Ingresar datos por teclado:** permite capturar cualquier cantidad de números reales (con `.` o `,` decimal) hasta escribir `fin` o presionar Enter vacío.
2. **Cargar desde archivo:** lee números reales línea por línea desde un archivo `.txt`.
3. **Ejecutar pruebas de la Tabla 6.1 (PSP):**
   - **Columna 1 (Tamaño Proxy):** Media = `550,60` | Desviación Estándar = `572,03`
   - **Columna 2 (Horas Desarrollo):** Media = `60,32` | Desviación Estándar = `62,26`
