using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoFinal
{
    public class Insumo
    {
        public string Id { get; set; }
        public string Nombre { get; set; }
        public int CantidadInicial { get; set; }
        public int StockActual { get; set; }

        public Insumo(string id, string nombre, int cantInicial, int stockActual)
        {
            Id = id;
            Nombre = nombre;
            CantidadInicial = cantInicial;
            StockActual = stockActual;
        }
    }

    public class Venta
    {
        public int IdVenta { get; set; }
        public string Combo { get; set; }
        public string Adicional { get; set; }
        public int Cantidad { get; set; }
        public double TotalPagar { get; set; }

        public Venta(int idVenta, string combo, string adicional, int cantidad, double totalPagar)
        {
            IdVenta = idVenta;
            Combo = combo;
            Adicional = adicional;
            Cantidad = cantidad;
            TotalPagar = totalPagar;
        }
    }

    public static class InsumoLogica
    {

        public static void BuscarPorId(List<Insumo> listaInsumos)
        {
            Console.WriteLine("=================================================");
            Console.WriteLine("              Buscar Insumo por ID               ");
            Console.WriteLine("=================================================");
            Console.Write("Ingrese el código ID del insumo: ");
            string criterioId = Console.ReadLine().Trim();

            Insumo insumo = listaInsumos.Find(i => i.Id == criterioId);
            if (insumo != null)
            {
                Console.WriteLine($"-");
                Console.WriteLine($" ID: {insumo.Id} | Insumo: {insumo.Nombre}");
                Console.WriteLine($" Cantidad Inicial: {insumo.CantidadInicial} | Stock Actual: {insumo.StockActual}");
            }
            else
            {
                Console.WriteLine("\nCódigo de insumo no encontrado.");
            }
            Console.WriteLine("");
        }

        public static void OrdenarPorStockBurbuja(List<Insumo> listaInsumos)
        {
            Console.WriteLine("==================================================");
            Console.WriteLine("        Ordenando el Inventario por Stock           ");
            Console.WriteLine("==================================================");

            int n = listaInsumos.Count;
            for (int i = 0; i < n - 1; i++)
            {
                for (int j = 0; j < n - i - 1; j++)
                {
                    if (listaInsumos[j].StockActual > listaInsumos[j + 1].StockActual)
                    {
                        Insumo temporal = listaInsumos[j];
                        listaInsumos[j] = listaInsumos[j + 1];
                        listaInsumos[j + 1] = temporal;
                    }
                }
            }

            Console.WriteLine(" ¡Inventario ordenado de Menor a Mayor Stock con éxito!\n");
            Console.WriteLine(" ID  | Insumo                       | Stock Actual");
            Console.WriteLine("--------------------------------------------------");
            foreach (Insumo insumo in listaInsumos)
            {
                string alerta = (insumo.StockActual <= 10) ? " ⚠️ ¡STOCK CRÍTICO!" : "";
                Console.WriteLine($" {insumo.Id}  | {insumo.Nombre,-28} | {insumo.StockActual}{alerta}");
            }
            Console.WriteLine("==================================================");
        }
    }

    public static class VentaLogica
    {
        private static int contadorVentas = 1;

        public static void RegistrarVenta(List<Insumo> listaInsumos, List<Venta> listaVentas)
        {
            Console.WriteLine("==================================================");
            Console.WriteLine("              Registrar nueva venta ;)              ");
            Console.WriteLine("==================================================");
            Console.WriteLine(" 1. Combo Familiar (1 Pollo + Papas + Salsas)   - S/. 65.00");
            Console.WriteLine(" 2. Combo Grande   (1/2 Pollo + Papas + Salsas) - S/. 35.00");
            Console.WriteLine(" 3. Combo Personal (1/4 Pollo + Papas + Salsas) - S/. 15.00");
            Console.WriteLine("--------------------------------------------------");
            Console.Write("Seleccione el combo a vender (1, 2 o 3): ");
            string opcionCombo = Console.ReadLine();

            if (opcionCombo != "1" && opcionCombo != "2" && opcionCombo != "3")
            {
                Console.WriteLine("\n⚠️ Opción de combo no válida.");
                return;
            }


            string nombreCombo = "";
            double precioUnitario = 0, polloNec = 0, papasNec = 0, salsasNec = 0;
            string nombreAdicional = "Ninguno";
            double precioAdicional = 0, papasAdicionales = 0;

            switch (opcionCombo)
            {
                case "1":
                    nombreCombo = "Combo Familiar"; precioUnitario = 65.00;
                    polloNec = 1.0; papasNec = 2.0; salsasNec = 1.0;
                    break;
                case "2":
                    nombreCombo = "Combo Grande"; precioUnitario = 35.00;
                    polloNec = 0.5; papasNec = 1.0; salsasNec = 0.5;
                    break;
                case "3":
                    nombreCombo = "Combo Personal"; precioUnitario = 15.00;
                    polloNec = 0.25; papasNec = 0.5; salsasNec = 0.2;
                    break;
            }

            Console.Write("\n¿Desea agregar algún adicional al pedido? (S/N): ");
            if (Console.ReadLine().Trim().ToUpper() == "S")
            {
                Console.WriteLine("\n 1. Gaseosa 1.5L               - S/. 10.00");
                Console.WriteLine(" 2. Porción de Papas Extra     - S/. 8.00");
                Console.WriteLine(" 3. Porción de Tequeños x6     - S/. 12.00");
                Console.Write("Seleccione el adicional (1-3): ");
                string opcAd = Console.ReadLine();
                if (opcAd == "1") { nombreAdicional = "Gaseosa 1.5L"; precioAdicional = 10.00; }
                else if (opcAd == "2") { nombreAdicional = "Papas Extra"; precioAdicional = 8.00; papasAdicionales = 1.0; }
                else if (opcAd == "3") { nombreAdicional = "Tequeños x6"; precioAdicional = 12.00; }
            }

            double totalPapas = papasNec + papasAdicionales;
            Insumo p = listaInsumos.Find(i => i.Id == "01");
            Insumo pa = listaInsumos.Find(i => i.Id == "02");
            Insumo s = listaInsumos.Find(i => i.Id == "03");

            if (p == null || pa == null || s == null)
            {
                Console.WriteLine("\n❌ Base de datos de insumos no disponible.");
                return;
            }

            if (p.StockActual < polloNec || pa.StockActual < totalPapas || s.StockActual < salsasNec)
            {
                Console.WriteLine("\n❌ ¡VENTA RECHAZADA! Stock insuficiente en cocina.");
                return;
            }

            p.StockActual -= (int)Math.Ceiling(polloNec);
            pa.StockActual -= (int)Math.Ceiling(totalPapas);
            s.StockActual -= (int)Math.Ceiling(salsasNec);

            int cantidad = 1;
            double totalPagar = (precioUnitario * cantidad) + precioAdicional;
            listaVentas.Add(new Venta(contadorVentas, nombreCombo, nombreAdicional, cantidad, totalPagar));

            Console.WriteLine($"\n✅ ¡Venta registrada! Boleta N°: {contadorVentas} | Total: S/. {totalPagar:F2}");
            contadorVentas++;
        }

        public static void MostrarHistorial(List<Venta> listaVentas)
        {
            Console.WriteLine("==================================================");
            Console.WriteLine("          Historial de Ventas       ");
            Console.WriteLine("==================================================");

            if (listaVentas.Count == 0)
            {
                Console.WriteLine("\n   Aún no se han registrado ventas.");
                return;
            }

            double acumulado = 0;
            foreach (Venta v in listaVentas)
            {
                Console.WriteLine($" Boleta N° {v.IdVenta} | {v.Combo} x{v.Cantidad} | Adicional: {v.Adicional} | Total: S/. {v.TotalPagar:F2}");
                acumulado += v.TotalPagar;
            }
            Console.WriteLine("--------------------------------------------------");
            Console.WriteLine($" CAJA TOTAL ACUMULADA: S/. {acumulado:F2}");
            Console.WriteLine("==================================================");
        }
    }

    public static class PersistenciaLogica
    {
        private static string rutaLectura = "inventario_inicial.txt";
        private static string rutaEscritura = "reporte_diario.txt";

        public static void CargarInventario(List<Insumo> listaInsumos)
        {
            listaInsumos.Clear();
            try
            {
                if (!File.Exists(rutaLectura))
                {
                    using (StreamWriter sw = new StreamWriter(rutaLectura))
                    {
                        sw.WriteLine("01,Pollo a la Brasa (Unidades),50,50");
                        sw.WriteLine("02,Papas Cortadas (Kilos),100,100");
                        sw.WriteLine("03,Salsas de la Casa (Litros),30,30");
                    }
                }

                using (StreamReader sr = new StreamReader(rutaLectura))
                {
                    string linea;
                    while ((linea = sr.ReadLine()) != null)
                    {
                        if (string.IsNullOrWhiteSpace(linea)) continue;
                        string[] datos = linea.Split(',');
                        if (datos.Length == 4)
                        {
                            listaInsumos.Add(new Insumo(datos[0].Trim(), datos[1].Trim(), int.Parse(datos[2].Trim()), int.Parse(datos[3].Trim())));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($" Error al cargar archivo: {ex.Message}");
            }
        }

        public static bool GuardarReporte(List<Insumo> listaInsumos)
        {
            try
            {
                using (StreamWriter sw = new StreamWriter(rutaEscritura))
                {
                    sw.WriteLine("==================================================");
                    sw.WriteLine("    Reporte del Inventario  ");
                    sw.WriteLine($"    Fecha y Hora de Cierre: {DateTime.Now}       ");
                    sw.WriteLine("==================================================");
                    foreach (Insumo insumo in listaInsumos)
                    {
                        sw.WriteLine($" {insumo.Id}  | {insumo.Nombre,-28} | {insumo.StockActual} und/kg/L");
                    }
                    sw.WriteLine("==================================================");
                }
                return true;
            }
            catch { return false; }
        }
    }

    public class Program
    {
        static List<Insumo> listaInsumos = new List<Insumo>();
        static List<Venta> listaVentas = new List<Venta>();

        static void Main(string[] args)
        {
            PersistenciaLogica.CargarInventario(listaInsumos);

            int opcion = 0;
            do
            {
                Console.Clear();
                Console.WriteLine("==================================================");
                Console.WriteLine("                  Menú Principal");
                Console.WriteLine("==================================================");
                Console.WriteLine("");
                Console.WriteLine(" 1. Registrar Venta (Combos + Adicionales)");
                Console.WriteLine(" 2. Buscar Insumo por ID");
                Console.WriteLine(" 3. Ordenar Inventario por Stock");
                Console.WriteLine(" 4. Mostrar Historial de Ventas");
                Console.WriteLine(" 5. Guardar Reporte Diario y Salir");
                Console.WriteLine("==================================================");
                Console.Write(" Seleccione una opción (1-5): ");

                if (int.TryParse(Console.ReadLine(), out opcion))
                {
                    Console.Clear();
                    switch (opcion)
                    {
                        case 1:
                            VentaLogica.RegistrarVenta(listaInsumos, listaVentas);
                            break;
                        case 2:
                            InsumoLogica.BuscarPorId(listaInsumos);
                            break;
                        case 3:
                            InsumoLogica.OrdenarPorStockBurbuja(listaInsumos);
                            break;
                        case 4:
                            VentaLogica.MostrarHistorial(listaVentas);
                            break;
                        case 5:
                            Console.WriteLine("Guardando datos en el sistema...");
                            if (PersistenciaLogica.GuardarReporte(listaInsumos))
                            {
                                Console.WriteLine("\nReporte guardado con éxito en 'reporte_diario.txt'.");
                                Console.WriteLine("Saliendo del sistema...");
                            }
                            break;
                        default:
                            Console.WriteLine("Opción no válida.");
                            break;
                    }
                }
                else
                {
                    Console.WriteLine("Ingrese un número válido.");
                }

                if (opcion != 6)
                {
                    Console.WriteLine("\nPresione Enter para regresar al menú principal...");
                    Console.ReadLine();
                }

            } while (opcion != 6);
        }
    }
}
