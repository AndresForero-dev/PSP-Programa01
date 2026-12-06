# Pruebas PSP Programa 1: Media Aritmética y Desviación Estándar

## Casos de Prueba

| Caso | Escenario / Cobertura | Procedimiento y Resultado Esperado |
| --- | --- | --- |
| **CP-01** | Tabla 6.1 (`RNF1`, `RF5`, `RF6`, `RF7`) | Elige la opción `3`. Debe salir en el Conjunto 1 media `550,60` y desviación `572,03`, y en el Conjunto 2 media `60,32` y desviación `62,26`. |
| **CP-02** | Teclado con varios números (`RF1`, `RF2`, `RF3`, `RNF2`) | Elige la opción `1`. Ingresa por ejemplo `10,5`, `20.5`, `30`, `40` y escribe `fin` o da Enter vacío. Debe calcular con los datos sin problema. |
| **CP-03** | Archivo de texto (`RF3`, `RF4`) | Elige la opción `2` y escribe la ruta de un `.txt` con números. Debe leerlos y calcular la media y la desviación. |
| **CP-04** | Entrada inválida (`RF9`, `RNF3`) | En teclado ingresa `10`, luego `hola`, luego `20` y termina. Debe indicar que el valor no es válido, no cerrarse ni dañarse, y calcular con `10` y `20`. |
| **CP-05** | Solo 1 número (`RF8`, `RNF3`) | En teclado ingresa solo `50` y termina. Debe indicar que faltan datos (mínimo 2) para la desviación y no fallar. |
| **CP-06** | Cero números (`RF8`, `RNF3`) | En teclado da Enter vacío de una vez. Debe avisar que no hay datos y salir con normalidad. |
| **CP-07** | Archivo inexistente (`RF3`, `RNF3`) | En opción `2` ingresa una ruta falsa. Debe avisar que el archivo no existe y no caerse. |
| **CP-08** | Orden del código y PSP (`RNF4`, `RNF5`, `RNF6`) | Revisar que la lista sirva para otros programas de PSP, que el código se entienda y que quede todo registrado en el proceso. |
