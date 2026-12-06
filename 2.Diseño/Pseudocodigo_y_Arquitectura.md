# Pseudocódigo y Arquitectura (PSP0 - Programa 1)

## Arquitecturas y Diagramas

### 1. Arquitectura en Capas

![Arquitectura en Capas](imagenes/arquitectura_capas.png)

### 2. Diagrama de Clases

![Diagrama de Clases](imagenes/diagrama_clases.png)

### 3. Diagrama de Flujo

![Diagrama de Flujo](imagenes/diagrama_flujo.png)

### 4. Interfaz de Consola

![Interfaz de Consola](imagenes/interfaz_consola.png)

---

## Pseudocódigo

### Media Aritmética

```text
FUNCIÓN Media(lista) → real
  // 1. Validar la precondición
  si lista.Cantidad = 0:
    error "No hay datos para calcular la media"
    terminar

  // 2. Inicializar
  suma   = 0
  actual = lista.Cabeza

  // 3. Recorrer la lista acumulando
  mientras actual no es nulo:
    suma   = suma + actual.Valor
    actual = actual.Siguiente

  // 4. Calcular y devolver
  devolver suma / lista.Cantidad
FIN
```

### Desviación Estándar

```text
FUNCIÓN DesviacionEstandar(lista) → real
  // 1. Validar la precondición (evita dividir entre 0)
  si lista.Cantidad < 2:
    error "Se necesitan al menos 2 datos para la desviación estándar"
    terminar

  // 2. Obtener la media
  m = Media(lista)

  // 3. Inicializar
  acum   = 0
  actual = lista.Cabeza

  // 4. Recorrer acumulando los cuadrados de las desviaciones
  mientras actual no es nulo:
    dif    = actual.Valor - m
    acum   = acum + dif * dif
    actual = actual.Siguiente

  // 5. Varianza muestral (n - 1) y raíz
  varianza = acum / (lista.Cantidad - 1)
  devolver raíz_cuadrada(varianza)
FIN
```

### Programa Principal

```text
PROCEDIMIENTO Principal
  lista = nueva ListaEnlazada
  leer, validar y agregar los datos a la lista

  si lista.Cantidad = 0:
    mostrar "No hay datos"; terminar

  mostrar "n = ", lista.Cantidad
  mostrar "Media = ", Media(lista)

  si lista.Cantidad < 2:
    mostrar "No se puede calcular la desviación (mínimo 2 datos)"
  sino:
    mostrar "Desviación estándar = ", DesviacionEstandar(lista)
FIN
```
