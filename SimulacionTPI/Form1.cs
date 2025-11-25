using iTextSharp.text;
using iTextSharp.text.pdf;
using iTextSharp.text.pdf.draw;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using static SimulacionTPI.Form1;

namespace SimulacionTPI
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // --- 1. Generación de Variables Aleatorias ---
        public static class Generador
        {
            private static Random rnd = new Random();

            public static double Uniforme()
            {
                return rnd.NextDouble();
            }

            // Distribución Exponencial para TIEMPOS ENTRE LLEGADAS (Poisson)
            // x = -media * ln(u)
            public static double Exponencial(double media)
            {
                double u = Uniforme();
                if (u == 0) u = 0.0000001;
                return -media * Math.Log(u);
            }

            // Distribución Normal (Teorema del Límite Central - Suma de 12)
            // x = sigma * (Sum(u) - 6) + mu
            public static double Normal(double media, double desvio)
            {
                double sum = 0;
                for (int i = 0; i < 12; i++)
                {
                    sum += Uniforme();
                }
                return desvio * (sum - 6) + media;
            }

            // Generación de Tipo de Cliente (Montecarlo con Empírica Discreta)
            public static TipoCliente GenerarTipoCliente()
            {
                double r = Uniforme();
                if (r < 0.60) return TipoCliente.Estandar;      // 60%
                if (r < 0.90) return TipoCliente.Express;       // 30%
                return TipoCliente.CarroCompleto;               // 10%
            }

            public static int GenerarArticulos(TipoCliente tipo)
            {
                switch (tipo)
                {
                    case TipoCliente.Estandar: return rnd.Next(11, 41);
                    case TipoCliente.Express: return rnd.Next(1, 11);
                    case TipoCliente.CarroCompleto: return rnd.Next(41, 101);
                    default: return 1;
                }
            }
        }

        // --- 2. Entidades del Dominio ---
        public enum TipoCliente { Estandar, Express, CarroCompleto }

        public class Cliente
        {
            public int Id { get; set; }
            public TipoCliente Tipo { get; set; }
            public int Articulos { get; set; }
            public double HoraLlegada { get; set; }
            public double HoraInicioAtencion { get; set; }
            public double HoraSalida { get; set; }
            public double TiempoServicioEstimado { get; set; }

            public double TiempoEnCola => HoraInicioAtencion - HoraLlegada;
            public double TiempoEnSistema => HoraSalida - HoraLlegada;

            // Prioridad: 1 artículo
            public bool EsPrioridad => Articulos == 1;

            public Cliente(int id, double horaLlegada, ConfiguracionSimulacion config)
            {
                Id = id;
                HoraLlegada = horaLlegada;
                Tipo = Generador.GenerarTipoCliente();
                Articulos = Generador.GenerarArticulos(Tipo);

                // Asignar tiempo de servicio según distribución Normal
                switch (Tipo)
                {
                    case TipoCliente.Estandar: // N(100, 20)
                        TiempoServicioEstimado = Math.Max(0, Generador.Normal(config.MediaEstandar, config.DesvioEstandar));
                        break;
                    case TipoCliente.Express: // N(70, 10)
                        TiempoServicioEstimado = Math.Max(0, Generador.Normal(config.MediaExpress, config.DesvioExpress));
                        break;
                    case TipoCliente.CarroCompleto: // N(600, 120)
                        TiempoServicioEstimado = Math.Max(0, Generador.Normal(config.MediaCarro, config.DesvioCarro));
                        break;
                }
            }
        }

        public class Caja
        {
            public int Id { get; set; }
            public bool Ocupada { get; set; }
            public Cliente ClienteActual { get; set; }
            public double TiempoFinAtencion { get; set; }
            public double TiempoTotalOcupada { get; set; }

            public Caja(int id)
            {
                Id = id;
                Ocupada = false;
                TiempoFinAtencion = 0;
                TiempoTotalOcupada = 0;
            }
        }

        // --- 3. Configuración y Resultados ---

        public class ConfiguracionSimulacion
        {
            public int CantidadCajas { get; set; }
            public double Lambda1 { get; set; } // 8-12
            public double Lambda2 { get; set; } // 12-15
            public double Lambda3 { get; set; } // 15-22

            public double MediaEstandar { get; set; }
            public double DesvioEstandar { get; set; }

            public double MediaExpress { get; set; }
            public double DesvioExpress { get; set; }

            public double MediaCarro { get; set; }
            public double DesvioCarro { get; set; }
        }

        public ConfiguracionSimulacion GetConfiguracionActual()
        {
            return new ConfiguracionSimulacion
            {
                CantidadCajas = (int)numCajas.Value,
                Lambda1 = (double)numLambda1.Value,
                Lambda2 = (double)numLambda2.Value,
                Lambda3 = (double)numLambda3.Value,
                MediaEstandar = (double)numMediaEst.Value,
                DesvioEstandar = (double)numDesvEst.Value,
                MediaExpress = (double)numMediaExpress.Value,
                DesvioExpress = (double)numDesvExpress.Value,
                MediaCarro = (double)numMediaCarro.Value,
                DesvioCarro = (double)numDesvCarro.Value
            };
        }

        public class ResultadosSimulacion
        {
            public double W { get; set; }
            public double Wq { get; set; }

            public double[] UtilizacionCajas { get; set; }
            public double UtilizacionPromedioDia { get; set; }
            public double LqPromedio { get; set; }
            public int MaxCola { get; set; }
            public double MaxTiempoEspera { get; set; }
            public double P50 { get; set; }
            public double P90 { get; set; }
            public double P95 { get; set; }
            public Dictionary<TipoCliente, double> PromedioSistemaPorTipo { get; set; }
            public int TotalClientesAtendidos { get; set; }

            public double TiempoFinalizacion { get; set; }
        }

        // --- 4. Motor de Simulación ---
        public class MotorSimulacion
        {
            private const double HORA_CIERRE = 50400; // 14 horas * 3600
            private ConfiguracionSimulacion _config;

            public MotorSimulacion(ConfiguracionSimulacion config)
            {
                _config = config;
            }

            public ResultadosSimulacion SimularDia()
            {
                double reloj = 0;

                // Crear Cajas dinámicamente según la configuración
                List<Caja> cajas = new List<Caja>();
                for (int i = 1; i <= _config.CantidadCajas; i++)
                {
                    cajas.Add(new Caja(i));
                }

                List<Cliente> cola = new List<Cliente>();
                List<Cliente> clientesAtendidos = new List<Cliente>();

                // Generar primera llegada
                double proximaLlegada = GenerarProximaLlegada(reloj);

                // Variables de estado y estadísticas
                double areaQ = 0;
                int maxColaObservada = 0;
                bool abierto = true;

                // Bucle de Eventos (Next-Event Algorithm)
                while (abierto || cajas.Any(c => c.Ocupada) || cola.Count > 0)
                {
                    double tiempoEvento = double.MaxValue;
                    int tipoEvento = -1; // 0: Llegada, 1..N: Salida Caja

                    // A: Posible Llegada
                    if (abierto && proximaLlegada < tiempoEvento)
                    {
                        tiempoEvento = proximaLlegada;
                        tipoEvento = 0;
                    }

                    // B: Posibles Salidas
                    for (int i = 0; i < cajas.Count; i++)
                    {
                        if (cajas[i].Ocupada && cajas[i].TiempoFinAtencion < tiempoEvento)
                        {
                            tiempoEvento = cajas[i].TiempoFinAtencion;
                            tipoEvento = i + 1; // ID 1..N corresponde a índice 0..N-1
                        }
                    }

                    if (tiempoEvento == double.MaxValue) break;

                    // Avanzar reloj y actualizar estadísticas de Cola
                    areaQ += cola.Count * (tiempoEvento - reloj);
                    if (cola.Count > maxColaObservada) maxColaObservada = cola.Count;

                    reloj = tiempoEvento;

                    // Verificar cierre
                    if (reloj >= HORA_CIERRE && abierto)
                    {
                        abierto = false;
                        proximaLlegada = double.MaxValue;
                    }

                    // Ejecutar Evento
                    if (tipoEvento == 0) // LLEGADA
                    {
                        Cliente nuevo = new Cliente(clientesAtendidos.Count + cola.Count + 1, reloj, _config);

                        var cajaLibre = cajas.FirstOrDefault(c => !c.Ocupada);

                        if (cajaLibre != null)
                        {
                            OcuparCaja(cajaLibre, nuevo, reloj);
                        }
                        else
                        {
                            InsertarEnColaConPrioridad(cola, nuevo);
                        }

                        if (abierto) proximaLlegada = GenerarProximaLlegada(reloj);
                    }
                    else // SALIDA
                    {
                        int indiceCaja = tipoEvento - 1;
                        Caja caja = cajas[indiceCaja];
                        Cliente saliente = caja.ClienteActual;
                        saliente.HoraSalida = reloj;
                        clientesAtendidos.Add(saliente);

                        caja.Ocupada = false;
                        caja.ClienteActual = null;

                        if (cola.Count > 0)
                        {
                            Cliente siguiente = cola[0];
                            cola.RemoveAt(0);
                            OcuparCaja(caja, siguiente, reloj);
                        }
                    }
                }

                return CalcularMetricas(clientesAtendidos, cajas, areaQ, reloj, maxColaObservada);
            }

            private void OcuparCaja(Caja caja, Cliente cliente, double reloj)
            {
                caja.Ocupada = true;
                caja.ClienteActual = cliente;
                cliente.HoraInicioAtencion = reloj;
                caja.TiempoFinAtencion = reloj + cliente.TiempoServicioEstimado;
                caja.TiempoTotalOcupada += cliente.TiempoServicioEstimado;
            }

            private void InsertarEnColaConPrioridad(List<Cliente> cola, Cliente cliente)
            {
                if (cliente.EsPrioridad)
                {
                    int index = cola.FindLastIndex(c => c.EsPrioridad);
                    if (index == -1) cola.Insert(0, cliente);
                    else cola.Insert(index + 1, cliente);
                }
                else
                {
                    cola.Add(cliente);
                }
            }

            private double GenerarProximaLlegada(double relojActual)
            {
                // Poisson no homogéneo: lambda cambia según hora (Usando CONFIGURACION)
                double lambdaHora = _config.Lambda3; // Default 15-22h

                if (relojActual < 14400) lambdaHora = _config.Lambda1;        // 08-12
                else if (relojActual < 25200) lambdaHora = _config.Lambda2;   // 12-15

                // Lambda en segundos = ClientesHora / 3600
                double mediaSegundos = 3600.0 / lambdaHora;

                return relojActual + Generador.Exponencial(mediaSegundos);
            }

            private ResultadosSimulacion CalcularMetricas(List<Cliente> clientes, List<Caja> cajas, double areaQ, double tiempoTotal, int maxCola)
            {
                var r = new ResultadosSimulacion();

                r.TiempoFinalizacion = tiempoTotal;

                if (clientes.Count == 0) return r;

                r.TotalClientesAtendidos = clientes.Count;
                r.W = clientes.Average(c => c.TiempoEnSistema);
                r.Wq = clientes.Average(c => c.TiempoEnCola);

                r.UtilizacionCajas = cajas.Select(c => (c.TiempoTotalOcupada / tiempoTotal) * 100).ToArray();
                r.UtilizacionPromedioDia = r.UtilizacionCajas.Average();

                r.LqPromedio = areaQ / tiempoTotal;
                r.MaxCola = maxCola;
                r.MaxTiempoEspera = clientes.Max(c => c.TiempoEnCola);

                var tiemposCola = clientes.Select(c => c.TiempoEnCola).OrderBy(t => t).ToList();
                r.P50 = tiemposCola[(int)(tiemposCola.Count * 0.50)];
                r.P90 = tiemposCola[(int)(tiemposCola.Count * 0.90)];
                r.P95 = tiemposCola[(int)(tiemposCola.Count * 0.95)];

                r.PromedioSistemaPorTipo = clientes
                    .GroupBy(c => c.Tipo)
                    .ToDictionary(g => g.Key, g => g.Average(c => c.TiempoEnSistema));

                return r;
            }
        }

        public Dictionary<string, string> GetMetricasGlobalesUI()
        {
            string Limpiar(string texto)
            {
                if (string.IsNullOrEmpty(texto) || !texto.Contains(":")) return texto;
                return texto.Substring(texto.IndexOf(':') + 1).Trim();
            }
            // Extrae los valores de los Label para el reporte
            return new Dictionary<string, string>
            {
                {"W", Limpiar(lblW.Text)},
                {"Wq", Limpiar(lblWq.Text)},
                {"Lq", Limpiar(lblLq.Text)},
                {"MaxCola", Limpiar(lblMaxCola.Text)},
                {"MaxEspera", Limpiar(lblMaxEspera.Text)},
                {"Percentiles", Limpiar(lblPercentiles.Text)},
                {"HoraCierre", Limpiar(lblHoraCierre.Text)}
            };
        }

        private ResultadosSimulacion _resultadosGlobales = null;
        private DataTable _dtTipos = null;

        // --- Evento del Botón ---
        private void btnSimular_Click(object sender, EventArgs e)
        {
            int replicaciones = (int)numReplicaciones.Value;

            if (replicaciones < 7)
            {
                MessageBox.Show("Por favor simula al menos 7 días para ver variaciones semanales.");
                return;
            }

            // 1. Leer Configuración de la UI
            var config = new ConfiguracionSimulacion
            {
                CantidadCajas = (int)numCajas.Value,
                Lambda1 = (double)numLambda1.Value,
                Lambda2 = (double)numLambda2.Value,
                Lambda3 = (double)numLambda3.Value,
                MediaEstandar = (double)numMediaEst.Value,
                DesvioEstandar = (double)numDesvEst.Value,

                MediaExpress = (double)numMediaExpress.Value,
                DesvioExpress = (double)numDesvExpress.Value,

                MediaCarro = (double)numMediaCarro.Value,
                DesvioCarro = (double)numDesvCarro.Value
            };

            MotorSimulacion motor = new MotorSimulacion(config);
            List<ResultadosSimulacion> historico = new List<ResultadosSimulacion>();

            // 2. Ejecutar las replicaciones
            for (int i = 0; i < replicaciones; i++)
            {
                historico.Add(motor.SimularDia());
            }

            // 3. Calcular Medias Generales (Globales)
            double mediaW = historico.Average(h => h.W);
            double mediaWq = historico.Average(h => h.Wq);
            double mediaLqGlobal = historico.Average(h => h.LqPromedio);
            double mediaMaxCola = historico.Average(h => h.MaxCola);
            double mediaMaxEsp = historico.Average(h => h.MaxTiempoEspera);
            double mediaTiempoFin = historico.Average(h => h.TiempoFinalizacion);
            TimeSpan duracionTrabajo = TimeSpan.FromSeconds(mediaTiempoFin);
            DateTime horaApertura = new DateTime(2025, 1, 1, 8, 0, 0); // 08:00 AM
            DateTime horaCierreReal = horaApertura.AddSeconds(mediaTiempoFin);

            double p50 = historico.Average(h => h.P50);
            double p90 = historico.Average(h => h.P90);
            double p95 = historico.Average(h => h.P95);

            

            // Mostrar Labels Generales
            lblW.Text = $"Tiempo en Sistema Promedio (W): {FormatearTiempo(mediaW)}";
            lblWq.Text = $"Tiempo en Cola Promedio (Wq): {FormatearTiempo(mediaWq)}";
            lblLq.Text = $"Largo de Cola Promedio (Lq): {mediaLqGlobal:F0} personas";
            lblMaxCola.Text = $"Cola Máxima Promedio: {mediaMaxCola:F0} personas";
            lblMaxEspera.Text = $"Espera Máxima Promedio: {FormatearTiempo(mediaMaxEsp)}";
            lblPercentiles.Text = $"Percentiles de Cola Wq: P50:{(p50 / 60):F1} | P90:{(p90 / 60):F1} | P95:{(p95 / 60):F1}";
            lblHoraCierre.Text = $"Hora de Cierre Promedio: {horaCierreReal:HH:mm} ({(int)duracionTrabajo.TotalHours}h {duracionTrabajo.Minutes}min)";

            // Grilla de Tipos
            var tipos = new[] { TipoCliente.Estandar, TipoCliente.Express, TipoCliente.CarroCompleto };
            DataTable dtTipos = new DataTable();
            dtTipos.Columns.Add("Tipo"); dtTipos.Columns.Add("Tiempo de Sistema");
            foreach (var tipo in tipos)
            {
                var vals = historico.Where(h => h.PromedioSistemaPorTipo.ContainsKey(tipo))
                                    .Select(h => h.PromedioSistemaPorTipo[tipo]);
                if (vals.Any()) dtTipos.Rows.Add(tipo, FormatearTiempo(vals.Average()));
            }
            dgvTipos.DataSource = dtTipos;

            // --- 4. REPORTE DE PERÍODOS DETALLADO ---
            DataTable dtPer = new DataTable();
            dtPer.Columns.Add("Período"); dtPer.Columns.Add("Total Clientes"); dtPer.Columns.Add("W"); dtPer.Columns.Add("Wq");
            dtPer.Columns.Add("Lq"); dtPer.Columns.Add("Cola Máx. (Peor Caso)"); dtPer.Columns.Add("Espera Máx. (Peor Caso)");
            dtPer.Columns.Add("P50"); dtPer.Columns.Add("P90"); dtPer.Columns.Add("P95");

            // Helper interno para agregar fila de periodo
            void AddPeriodoRow(string nombre, List<ResultadosSimulacion> data, bool sumarClientes = false, double factorProyeccion = 1)
            {
                if (data == null || data.Count == 0) // Proyección
                {
                    double totalProyectado = historico.Average(h => h.TotalClientesAtendidos) * factorProyeccion;
                    dtPer.Rows.Add(nombre, totalProyectado.ToString("N0"), "-", "-", "-", "-", "-", "-", "-", "-");
                    return;
                }

                double totalCli = sumarClientes ? data.Sum(h => h.TotalClientesAtendidos) : data[0].TotalClientesAtendidos;
                dtPer.Rows.Add(
                    nombre, totalCli.ToString("N0"),
                    FormatearTiempo(data.Average(h => h.W)),
                    FormatearTiempo(data.Average(h => h.Wq)),
                    data.Average(h => h.LqPromedio).ToString("F0") + " per.",
                    data.Max(h => h.MaxCola) + " per.",
                    FormatearTiempo(data.Max(h => h.MaxTiempoEspera)),
                    (data.Average(h => h.P50) / 60).ToString("F1"),
                    (data.Average(h => h.P90) / 60).ToString("F1"),
                    (data.Average(h => h.P95) / 60).ToString("F1")
                );
            }

            AddPeriodoRow("Día 1", new List<ResultadosSimulacion> { historico[0] });
            AddPeriodoRow("Semana (primeros 6d)", historico.Take(6).ToList(), true);
            AddPeriodoRow("Mes (primeros 24d)", historico.Count >= 24 ? historico.Take(24).ToList() : null, true, 24);
            AddPeriodoRow("Año (primeros 288d)", historico.Count >= 288 ? historico.Take(288).ToList() : null, true, 288);

            dgvPeriodos.DataSource = dtPer;
            dgvPeriodos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;


            // --- 5. UTILIZACIÓN DE CAJAS ---
            dgvUtilizacionCajas.Rows.Clear();
            dgvUtilizacionCajas.Columns.Clear();
            dgvUtilizacionCajas.Columns.Add("Periodo", "Período");
            for (int i = 0; i < config.CantidadCajas; i++) dgvUtilizacionCajas.Columns.Add($"Caja{i + 1}", $"Caja {i + 1} (%)");

            void AddUtilRow(string nombre, List<ResultadosSimulacion> data)
            {
                List<string> row = new List<string> { nombre };
                if (data == null) // Proyección (usamos promedio global)
                {
                    for (int i = 0; i < config.CantidadCajas; i++)
                        row.Add(historico.Average(h => h.UtilizacionCajas[i]).ToString("F1"));
                }
                else
                {
                    for (int i = 0; i < config.CantidadCajas; i++)
                        row.Add(data.Average(h => h.UtilizacionCajas[i]).ToString("F1"));
                }
                dgvUtilizacionCajas.Rows.Add(row.ToArray());
            }

            AddUtilRow("Día 1", new List<ResultadosSimulacion> { historico[0] });
            AddUtilRow("Semana (primeros 6d)", historico.Take(6).ToList());
            AddUtilRow("Mes (primeros 24d)", historico.Count >= 24 ? historico.Take(24).ToList() : null);
            AddUtilRow("Año (primeros 288d)", historico.Count >= 288 ? historico.Take(288).ToList() : null);

            dgvUtilizacionCajas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;


            // --- TAB 2 (Histórico por Cortes) ---
            // 1. Cortes Semanales (cada 6 días)
            DataTable dtSemanal = GenerarDataTableCortes(historico, 6, "Semana");
            dgvCortesSemanal.DataSource = dtSemanal;
            dgvCortesSemanal.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

            // 2. Cortes Mensuales (cada 24 días)
            // Solo si hay suficientes datos para al menos un mes
            if (historico.Count >= 24)
            {
                DataTable dtMensual = GenerarDataTableCortes(historico, 24, "Mes");
                dgvCortesMensual.DataSource = dtMensual;
                dgvCortesMensual.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            }
            else
            {
                dgvCortesMensual.DataSource = null; // Limpiar si re-simulan con menos días
            }

            // 3. Cortes Anuales (cada 288 días)
            if (historico.Count >= 288)
            {
                DataTable dtAnual = GenerarDataTableCortes(historico, 288, "Año");
                dgvCortesAnual.DataSource = dtAnual;
                dgvCortesAnual.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            }
            else
            {
                dgvCortesAnual.DataSource = null;
            }


            _resultadosGlobales = historico.First();
            _dtTipos = dtTipos;
        }

        // Helper para formatear segundos a "minutos (horas)"
        private string FormatearTiempo(double segundos)
        {
            double minutos = segundos / 60.0;
            double horas = segundos / 3600.0;
            // Ejemplo salida: "120.5 min (2.01 h)"
            return $"{minutos:N1} min ({horas:N2} h)";
        }

        // Método para generar tablas por bloques (cortes)
        private DataTable GenerarDataTableCortes(List<ResultadosSimulacion> historico, int tamanoBloque, string nombrePeriodo)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("Periodo");
            dt.Columns.Add("Total Clientes");
            dt.Columns.Add("W");
            dt.Columns.Add("Wq");
            dt.Columns.Add("Lq");
            dt.Columns.Add("Cola Máx. (Peor caso)");
            dt.Columns.Add("Espera Máx. (Peor caso)");
            dt.Columns.Add("P50");
            dt.Columns.Add("P90");
            dt.Columns.Add("P95");

            int totalDias = historico.Count;
            int numeroCorte = 1;

            // Recorremos la lista dando saltos del tamaño del bloque (6, 24, 288)
            for (int i = 0; i < totalDias; i += tamanoBloque)
            {
                // Tomamos el grupo de días correspondiente (ej: del 0 al 5, del 6 al 11...)
                // Skip salta los anteriores, Take toma los siguientes X
                var grupo = historico.Skip(i).Take(tamanoBloque).ToList();

                // Ignorar periodos incompletos (ej: si simulas 10 días, la segunda semana tiene solo 4)
                if (grupo.Count < tamanoBloque) break; 

                if (grupo.Any())
                {
                    double avgW = grupo.Average(h => h.W);
                    double avgWq = grupo.Average(h => h.Wq);
                    double avgLq = grupo.Average(h => h.LqPromedio);
                    int maxColaPeriodo = grupo.Max(h => h.MaxCola); // El peor caso dentro de esa semana/mes
                    double maxEspPeriodo = grupo.Max(h => h.MaxTiempoEspera);
                    double p50 = grupo.Average(h => h.P50);
                    double p90 = grupo.Average(h => h.P90);
                    double p95 = grupo.Average(h => h.P95);
                    double totalCli = grupo.Sum(h => h.TotalClientesAtendidos);


                    dt.Rows.Add(
                        $"{nombrePeriodo} {numeroCorte} (Días {i + 1}-{i + grupo.Count})",
                        totalCli.ToString("N0"),
                        FormatearTiempo(avgW),
                        FormatearTiempo(avgWq),
                        avgLq.ToString("F0") + " per.",
                        maxColaPeriodo + " per.",
                        FormatearTiempo(maxEspPeriodo),
                        (p50 / 60).ToString("F1"),
                        (p90 / 60).ToString("F1"),
                        (p95 / 60).ToString("F1")
                    );

                    numeroCorte++;
                }
            }

            return dt;
        }

        private void btnExportarPDF_Click(object sender, EventArgs e)
        {
            if (_resultadosGlobales == null)
            {
                MessageBox.Show("Debes ejecutar la simulación primero para generar un reporte.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Llama al método de exportación con todos los datos y DGVs necesarios
            PdfExportar.Exportar(
                this,
                "Reporte de Simulación de Cajas de Supermercado",
                _resultadosGlobales,
                _dtTipos,
                dgvPeriodos,
                dgvUtilizacionCajas,
                dgvCortesSemanal,
                dgvCortesMensual,
                dgvCortesAnual
            );
        }
    }

    public static class PdfExportar
    {
        // -------------------------------------------------------------
        // --- 2.1. Métodos Principales de Exportación de PDF ---
        // -------------------------------------------------------------

        public static void Exportar(Form1 form, string titulo, ResultadosSimulacion resultadosGlobales,
                                    DataTable dtTipos, DataGridView dgvPeriodos, DataGridView dgvUtilizacionCajas,
                                    DataGridView dgvCortesSemanal, DataGridView dgvCortesMensual, DataGridView dgvCortesAnual)
        {
            try
            {
                // Configuración de diálogo para guardar archivo
                SaveFileDialog sfd = new SaveFileDialog
                {
                    Filter = "PDF (*.pdf)|*.pdf",
                    FileName = $"ReporteSimulacion_{DateTime.Now:yyyyMMdd}.pdf"
                };

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    using (FileStream stream = new FileStream(sfd.FileName, FileMode.Create))
                    {
                        Document pdfDoc = new Document(PageSize.A4, 25, 25, 30, 30);
                        PdfWriter.GetInstance(pdfDoc, stream);
                        pdfDoc.Open();

                        // Fuentes
                        Font tituloFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 18, BaseColor.BLACK);
                        Font subtituloFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 14, BaseColor.DARK_GRAY);
                        Font textoFont = FontFactory.GetFont(FontFactory.HELVETICA, 10, BaseColor.BLACK);

                        // --- 1. Título General ---
                        pdfDoc.Add(new Paragraph(titulo, tituloFont) { Alignment = Element.ALIGN_CENTER });
                        pdfDoc.Add(Chunk.NEWLINE);

                        // --- 2. Configuración de la Simulación ---
                        AgregarSeccionConfiguracion(pdfDoc, form.GetConfiguracionActual(), subtituloFont, textoFont);
                        pdfDoc.Add(new Chunk(new LineSeparator()));

                        // --- 3. Resumen Global de Métricas ---
                        AgregarSeccionResumenGlobal(pdfDoc, resultadosGlobales, form.GetMetricasGlobalesUI(), subtituloFont, textoFont);
                        pdfDoc.Add(new Chunk(new LineSeparator()));

                        // --- 4. Tablas de Resultados (DataGridViews) ---
                        AgregarTabla(pdfDoc, "Tiempo de Sistema Promedio por Tipo de Cliente", dtTipos, subtituloFont);
                        pdfDoc.Add(Chunk.NEWLINE);

                        AgregarTablaDGV(pdfDoc, "Métricas de Períodos", dgvPeriodos, subtituloFont);
                        pdfDoc.Add(Chunk.NEWLINE);
                        pdfDoc.NewPage();

                        AgregarTablaDGV(pdfDoc, "Utilización Promedio de Cajas", dgvUtilizacionCajas, subtituloFont);
                        pdfDoc.Add(Chunk.NEWLINE);

                        // Tablas de Cortes (Histórico)
                        AgregarTablaDGV(pdfDoc, "Cortes Semanales de Resultados", dgvCortesSemanal, subtituloFont);
                        pdfDoc.Add(Chunk.NEWLINE);

                        if (dgvCortesMensual.Rows.Count > 0)
                        {
                            AgregarTablaDGV(pdfDoc, "Cortes Mensuales de Resultados", dgvCortesMensual, subtituloFont);
                            pdfDoc.Add(Chunk.NEWLINE);
                        }

                        if (dgvCortesAnual.Rows.Count > 0)
                        {
                            AgregarTablaDGV(pdfDoc, "Cortes Anuales de Resultados", dgvCortesAnual, subtituloFont);
                            pdfDoc.Add(Chunk.NEWLINE);
                        }


                        pdfDoc.Close();
                    }

                    MessageBox.Show($"Reporte PDF generado con éxito en:\n{sfd.FileName}", "Exportación Exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al generar el PDF: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // -------------------------------------------------------------
        // --- 2.2. Helpers para Agregar Contenido al PDF ---
        // -------------------------------------------------------------

        private static void AgregarSeccionConfiguracion(Document pdfDoc, ConfiguracionSimulacion config, Font subtituloFont, Font textoFont)
        {
            pdfDoc.Add(new Paragraph("Parámetros de Simulación", subtituloFont));

            PdfPTable tabla = new PdfPTable(2) { WidthPercentage = 100, SpacingBefore = 5f, SpacingAfter = 5f };
            tabla.SetWidths(new float[] { 1f, 1f });

            AgregarCeldaParametro(tabla, "Cajas Abiertas", config.CantidadCajas.ToString(), textoFont);
            AgregarCeldaParametro(tabla, "Tasa de llegada (8-12h)", $"{config.Lambda1:F2} clientes/h", textoFont);
            AgregarCeldaParametro(tabla, "Tasa de llegada (12-15h)", $"{config.Lambda2:F2} clientes/h", textoFont);
            AgregarCeldaParametro(tabla, "Tasa de llegada (15-22h)", $"{config.Lambda3:F2} clientes/h", textoFont);
            AgregarCeldaParametro(tabla, "Media Cliente Estandar", $"{config.MediaEstandar:F1} seg", textoFont);
            AgregarCeldaParametro(tabla, "Desvío Cliente Estandar", $"{config.DesvioEstandar:F1} seg", textoFont);
            AgregarCeldaParametro(tabla, "Media Cliente Express", $"{config.MediaExpress:F1} seg", textoFont);
            AgregarCeldaParametro(tabla, "Desvío Cliente Express", $"{config.DesvioExpress:F1} seg", textoFont);
            AgregarCeldaParametro(tabla, "Media Cliente Carro Completo", $"{config.MediaCarro:F1} seg", textoFont);
            AgregarCeldaParametro(tabla, "Desvío Cliente Carro Completo", $"{config.DesvioCarro:F1} seg", textoFont);

            pdfDoc.Add(tabla);
        }

        private static void AgregarSeccionResumenGlobal(Document pdfDoc, ResultadosSimulacion resultados, Dictionary<string, string> metricasUI, Font subtituloFont, Font textoFont)
        {
            pdfDoc.Add(new Paragraph("Resumen de Resultados Globales", subtituloFont));

            PdfPTable tabla = new PdfPTable(2) { WidthPercentage = 100, SpacingBefore = 5f, SpacingAfter = 10f };
            tabla.SetWidths(new float[] { 1f, 1f });

            // Utilizamos las métricas formateadas de la UI para la consistencia
            AgregarCeldaParametro(tabla, "W: Tiempo en Sistema Promedio", metricasUI.ContainsKey("W") ? metricasUI["W"] : "N/D", textoFont);
            AgregarCeldaParametro(tabla, "Wq: Tiempo en Cola Promedio", metricasUI.ContainsKey("Wq") ? metricasUI["Wq"] : "N/D", textoFont);
            AgregarCeldaParametro(tabla, "Lq: Largo de Cola Promedio", metricasUI.ContainsKey("Lq") ? metricasUI["Lq"] : "N/D", textoFont);
            AgregarCeldaParametro(tabla, "Cola Máxima Promedio", metricasUI.ContainsKey("MaxCola") ? metricasUI["MaxCola"] : "N/D", textoFont);
            AgregarCeldaParametro(tabla, "Espera Máxima Promedio", metricasUI.ContainsKey("MaxEspera") ? metricasUI["MaxEspera"] : "N/D", textoFont); 
            AgregarCeldaParametro(tabla, "Percentiles de Cola Wq", metricasUI.ContainsKey("Percentiles") ? metricasUI["Percentiles"] : "N/D", textoFont);
            AgregarCeldaParametro(tabla, "Hora de Cierre Promedio", metricasUI.ContainsKey("HoraCierre") ? metricasUI["HoraCierre"] : "N/D", textoFont);

            pdfDoc.Add(tabla);
        }

        private static void AgregarCeldaParametro(PdfPTable tabla, string etiqueta, string valor, Font textoFont)
        {
            tabla.AddCell(new Phrase($"{etiqueta}:", textoFont));
            tabla.AddCell(new Phrase(valor, textoFont));
        }

        private static void AgregarTablaDGV(Document pdfDoc, string titulo, DataGridView dgv, Font subtituloFont)
        {
            pdfDoc.Add(new Paragraph(titulo, subtituloFont) { SpacingBefore = 10f, SpacingAfter = 5f });

            if (dgv.Rows.Count == 0 || dgv.Columns.Count == 0)
            {
                pdfDoc.Add(new Paragraph("Tabla sin datos.", FontFactory.GetFont(FontFactory.HELVETICA_OBLIQUE, 10)));
                return;
            }

            PdfPTable pdfTable = new PdfPTable(dgv.Columns.Count) { WidthPercentage = 100 };

            // Estilo de celda de encabezado
            PdfPCell headerCell = new PdfPCell
            {
                BackgroundColor = new BaseColor(200, 200, 200), // Gris claro
                Padding = 5
            };
            Font headerFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 8, BaseColor.BLACK);
            Font cellFont = FontFactory.GetFont(FontFactory.HELVETICA, 8, BaseColor.BLACK);

            // Agregar encabezados
            foreach (DataGridViewColumn col in dgv.Columns)
            {
                headerCell.Phrase = new Phrase(col.HeaderText, headerFont);
                pdfTable.AddCell(headerCell);
            }

            // Agregar filas
            foreach (DataGridViewRow row in dgv.Rows)
            {
                if (row.IsNewRow) continue;
                foreach (DataGridViewCell cell in row.Cells)
                {
                    pdfTable.AddCell(new Phrase(cell.Value?.ToString() ?? "", cellFont));
                }
            }

            pdfDoc.Add(pdfTable);
        }

        // Sobrecarga para DataTables (como el de Tipos, que no está ligado a la vista final)
        private static void AgregarTabla(Document pdfDoc, string titulo, DataTable dt, Font subtituloFont)
        {
            pdfDoc.Add(new Paragraph(titulo, subtituloFont) { SpacingBefore = 10f, SpacingAfter = 5f });

            if (dt.Rows.Count == 0 || dt.Columns.Count == 0)
            {
                pdfDoc.Add(new Paragraph("Tabla sin datos.", FontFactory.GetFont(FontFactory.HELVETICA_OBLIQUE, 10)));
                return;
            }

            PdfPTable pdfTable = new PdfPTable(dt.Columns.Count) { WidthPercentage = 100 };

            PdfPCell headerCell = new PdfPCell { BackgroundColor = new BaseColor(200, 200, 200), Padding = 5 };
            Font headerFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 8, BaseColor.BLACK);
            Font cellFont = FontFactory.GetFont(FontFactory.HELVETICA, 8, BaseColor.BLACK);

            // Agregar encabezados
            foreach (DataColumn col in dt.Columns)
            {
                headerCell.Phrase = new Phrase(col.ColumnName, headerFont);
                pdfTable.AddCell(headerCell);
            }

            // Agregar filas
            foreach (DataRow row in dt.Rows)
            {
                foreach (object item in row.ItemArray)
                {
                    pdfTable.AddCell(new Phrase(item?.ToString() ?? "", cellFont));
                }
            }

            pdfDoc.Add(pdfTable);
        }
    }
}