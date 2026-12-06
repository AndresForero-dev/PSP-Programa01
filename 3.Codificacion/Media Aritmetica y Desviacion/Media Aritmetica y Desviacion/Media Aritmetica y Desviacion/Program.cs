using System;
using System.IO;
using System.Globalization;

namespace ProgramaEstadisticaPSP
{
    // 1. Nodo individual: Guarda un número y la referencia al siguiente elemento.
    public class ElementoLista
    {
        public double Valor { get; set; }
        public ElementoLista Siguiente { get; set; }

        public ElementoLista(double valor)
        {
            Valor = valor;
            Siguiente = null;
        }
    }

    // 2. Lista Enlazada: Almacena dinámicamente los números sin usar colecciones predefinidas.
    public class MiListaNumerica
    {
        private ElementoLista _cabeza;
        private ElementoLista _cola;
        public int TotalElementos { get; private set; }

        // Agrega un nuevo valor al final de la lista.
        public void Adicionar(double valor)
        {
            var nuevo = new ElementoLista(valor);
            if (_cabeza == null)
            {
                _cabeza = nuevo;
                _cola = nuevo;
            }
            else
            {
                _cola.Siguiente = nuevo;
                _cola = nuevo;
            }
            TotalElementos++;
        }

        // Convierte la lista enlazada en un arreglo para recorrer los datos más fácil en los cálculos.
        public double[] AArreglo()
        {
            double[] arr = new double[TotalElementos];
            ElementoLista actual = _cabeza;
            int i = 0;
            while (actual != null)
            {
                arr[i++] = actual.Valor;
                actual = actual.Siguiente;
            }
            return arr;
        }
    }

    // 3. Motor Estadístico: Contiene las fórmulas de media y desviación estándar muestral.
    public static class MotorEstadistico
    {
        public static double ObtenerMedia(MiListaNumerica lista)
        {
            double[] datos = lista.AArreglo();
            double acumulado = 0;

            foreach (double num in datos) acumulado += num;
            return acumulado / datos.Length;
        }

        public static double ObtenerDesviacion(MiListaNumerica lista)
        {
            double[] datos = lista.AArreglo();
            double media = ObtenerMedia(lista);
            double sumaCuadrados = 0;

            foreach (double num in datos)
            {
                double diferencia = num - media;
                sumaCuadrados += diferencia * diferencia;
            }

            // Se divide entre (n - 1) porque es desviación estándar muestral.
            double varianza = sumaCuadrados / (datos.Length - 1);
            return Math.Sqrt(varianza);
        }
    }

    // 4. CONSOLA: Maneja el menú, las entradas de datos y la salida de resultados.
    class Principal
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== PROGRAMA ESTADÍSTICO - PSP ===");
            Console.WriteLine("1. Ingresar por teclado");
            Console.WriteLine("2. Cargar desde archivo");
            Console.WriteLine("3) Ejecutar pruebas de la Tabla 6.1");
            Console.Write("Elige una Opción: ");

            string seleccion = Console.ReadLine();
            MiListaNumerica data = new MiListaNumerica();

            if (seleccion == "1")
            {
                data = CapturarDesdeConsola();
                DesplegarAnalisis("Entrada por teclado", data);
            }
            else if (seleccion == "2")
            {
                Console.Write("Ruta del archivo: ");
                data = CapturarDesdeDisco(Console.ReadLine() ?? string.Empty);
                DesplegarAnalisis("Archivo de texto", data);
            }
            else if (seleccion == "3")
            {
                // Ejecuta directamente los conjuntos de datos de prueba del PSP.
                EjecutarPruebasTabla61();
            }
            else
            {
                Console.WriteLine("Opción no válida.");
            }

            Console.WriteLine("\nPresione cualquier tecla para salir...");
            Console.ReadKey();
        }

        // Lee números por consola hasta recibir una línea vacía o la palabra "fin".
        private static MiListaNumerica CapturarDesdeConsola()
        {
            var lista = new MiListaNumerica();
            while (true)
            {
                Console.Write($">> Valor #{lista.TotalElementos + 1}: ");
                string input = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(input) || input.Trim().ToLower() == "fin") break;

                if (ConvertirTextoANumero(input, out double resultado))
                {
                    lista.Adicionar(resultado);
                }
                else
                {
                    Console.WriteLine(" -> Valor no válido.");
                }
            }
            return lista;
        }

        // Lee los números línea por línea desde un archivo en disco.
        private static MiListaNumerica CapturarDesdeDisco(string rutaArchivo)
        {
            var lista = new MiListaNumerica();
            if (!File.Exists(rutaArchivo))
            {
                Console.WriteLine("Error: El archivo no existe.");
                return lista;
            }

            foreach (string linea in File.ReadAllLines(rutaArchivo))
            {
                if (!string.IsNullOrWhiteSpace(linea) && ConvertirTextoANumero(linea.Trim(), out double resultado))
                {
                    lista.Adicionar(resultado);
                }
            }
            return lista;
        }

        // Carga los arreglos de prueba de la Tabla 6.1 en dos listas y calcula sus resultados.
        private static void EjecutarPruebasTabla61()
        {
            double[] columna1 = { 160, 591, 114, 229, 230, 270, 128, 1657, 624, 1503 };
            double[] columna2 = { 15.0, 69.9, 6.5, 22.4, 28.4, 65.9, 19.4, 198.7, 38.8, 138.2 };

            var lista1 = new MiListaNumerica();
            foreach (var n in columna1) lista1.Adicionar(n);

            var lista2 = new MiListaNumerica();
            foreach (var n in columna2) lista2.Adicionar(n);

            DesplegarAnalisis("Tabla 6.1 - Columna 1 (Tamaño Proxy)", lista1);
            DesplegarAnalisis("Tabla 6.1 - Columna 2 (Horas Desarrollo)", lista2);
        }

        // Acepta tanto punto como coma decimal y convierte el texto a double de forma segura.
        private static bool ConvertirTextoANumero(string texto, out double valorConvertido)
        {
            string textoLimpio = texto.Replace(',', '.');
            return double.TryParse(textoLimpio, NumberStyles.Float, CultureInfo.InvariantCulture, out valorConvertido);
        }

        // Muestra en Consola la cantidad de datos, la media y la desviación estándar si hay al menos 2 valores.
        private static void DesplegarAnalisis(string titulo, MiListaNumerica lista)
        {
            Console.WriteLine($"\n--- {titulo} ---");

            if (lista.TotalElementos == 0)
            {
                Console.WriteLine("No hay datos para calcular.");
                return;
            }

            Console.WriteLine($"Total de elementos (n): {lista.TotalElementos}");

            if (lista.TotalElementos < 2)
            {
                Console.WriteLine("Aviso: Se requieren al menos 2 datos para calcular la desviación.");
                return;
            }

            double promedio = MotorEstadistico.ObtenerMedia(lista);
            double desviacion = MotorEstadistico.ObtenerDesviacion(lista);

            NumberFormatInfo formato = new NumberFormatInfo { NumberDecimalSeparator = "," };
            Console.WriteLine($"Media Aritmética    : {promedio.ToString("F2", formato)}");
            Console.WriteLine($"Desviación Estándar : {desviacion.ToString("F2", formato)}");
        }
    }
}