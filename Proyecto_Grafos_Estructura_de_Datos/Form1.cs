using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Proyecto_Grafos_Estructura_de_Datos
{
    /// <summary>
    /// Carrera Universitaria: Ingeniería Informática
    /// Curso: Estructura de Datos (INFO-105)
    /// Profesor: Alexander Benjamin Curling
    /// Proyecto III: Sistemas de Rutas Inteligentes en una Ciudad Simulada
    /// Estudiantes: José Pablo Muñoz Zúñiga, Michael Steven Mora Ceas, Eddy Josue Guadamuz Gonzalez
    /// </summary>

    /// <summary>
    /// Formulario principal: orquesta la interacción entre la capa de datos (Grafo),
    /// la representación visual (mapa, nodos, aristas) y la lógica de presentación (animación, menús UI).
    ///
    /// DOCUMENTACIÓN AVANZADA (nivel senior):
    /// - Responsabilidades: inicializa el grafo, provee mecanismos de dibujo escalable,
    ///   expone operaciones para Dijkstra/Floyd/Warshall y anima la ruta resultante.
    /// - Principios aplicados: separación de responsabilidades (Grafo = lógica de negocio),
    ///   UI = renderizado/entrada del usuario; métodos auxiliares puros para cálculo de coordenadas.
    /// - Extensibilidad: añadir capas (servicio de rutas, persistencia) sin tocar la UI.
    /// - Consideraciones de rendimiento: dibujado mediante <see cref="Bitmap"/> y <see cref="Graphics"/>
    ///   para reducir flicker; si se necesita alta frecuencia de animación considerar doble buffer manual
    ///   o control custom con OnPaint optimizado.
    /// </summary>
    public partial class Form1 : Form
    {
        /// <summary>
        /// Constructor del formulario. Inicializa componentes, datos y temporizador de animación.
        /// </summary>
        public Form1()
        {
            InitializeComponent();

            aristas = new List<(string, string, int)>();

            InicializarGrafo();
            InicializarPosiciones();
            CargarComboLugares();
            CargarMapa("mapa.png");

            animTimer = new Timer { Interval = 500 };
            animTimer.Tick += AnimTimer_Tick;

            DibujarGrafo();
        }

        #region Campos (visibles aquí por claridad)

        private Grafo grafo;
        private List<(string origen, string destino, int peso)> aristas;
        private Dictionary<string, PointF> posiciones;
        private Bitmap mapaOriginal;

        private Timer animTimer;
        private List<PointF> rutaAnimada;
        private int animIndex;

        private string origenSel;
        private string destinoSel;

        #endregion

        #region Inicialización y carga

        /// <summary>
        /// Carga la imagen del mapa desde el directorio del ejecutable.
        /// - Uso: mapa.png (respetar nombre en la carpeta bin/Debug o bin/Release).
        /// - Robustez: informa al usuario si el archivo no existe.
        /// </summary>
        /// <param name="archivo">Nombre relativo del archivo de mapa.</param>
        private void CargarMapa(string archivo)
        {
            string ruta = System.IO.Path.Combine(Application.StartupPath, archivo);
            if (System.IO.File.Exists(ruta))
                mapaOriginal = new Bitmap(ruta);
            else
                MessageBox.Show($"El archivo {archivo} no se encontró.");
        }

        /// <summary>
        /// Inicializa nombres de nodos y aristas de ejemplo.
        /// - Nivel senior: separar datos (nombres y aristas) en recursos externos (JSON/CSV) para producción.
        /// </summary>
        private void InicializarGrafo()
        {
            grafo = new Grafo(20);

            string[] nombres = {
                "Parque Norte", "Familia Rodriguez", "UCR", "Familia Perez", "Familia López",
                "Familia López2", "Parque Sur", "Iglesia1", "Parque Central", "Clinica1",
                "Iglesia2", "Centro Comercial1", "Centro Comercial2", "Clinica2", "Familia Herrera",
                "Parque Nacional", "Coronado", "Mall San Pedro", "San Antonio", "Heladería y Escuela Primaria"
            };

            for (int i = 0; i < nombres.Length; i++)
                grafo.AsignarNombre(i, nombres[i]);

            AgregarArista("Parque Norte", "Familia Rodriguez", 5);
            AgregarArista("Familia Rodriguez", "UCR", 3);
            AgregarArista("Parque Norte", "Familia Perez", 2);
            AgregarArista("UCR", "Familia López", 4);
        }

        /// <summary>
        /// Wrapper para añadir aristas tanto a la capa de datos como a la lista de dibujo.
        /// </summary>
        private void AgregarArista(string a, string b, int peso)
        {
            grafo.AgregarArista(a, b, peso);
            aristas.Add((a, b, peso));
        }

        /// <summary>
        /// Define coordenadas "modelo" para cada nodo.
        /// - Estas coordenadas están en el sistema de referencia del mapa original
        ///   y se escalan al tamaño actual del PictureBox en tiempo de dibujo.
        /// </summary>
        private void InicializarPosiciones()
        {
            posiciones = new Dictionary<string, PointF>
            {
                ["Parque Norte"] = new PointF(120, 60),
                ["Familia Rodriguez"] = new PointF(220, 80),
                ["UCR"] = new PointF(300, 140),
                ["Familia Perez"] = new PointF(60, 140),
                ["Familia López"] = new PointF(380, 180),
                ["Familia López2"] = new PointF(420, 190),
                ["Parque Sur"] = new PointF(120, 420),
                ["Iglesia1"] = new PointF(460, 60),
                ["Parque Central"] = new PointF(240, 260),
                ["Clinica1"] = new PointF(300, 300),
                ["Iglesia2"] = new PointF(420, 300),
                ["Centro Comercial1"] = new PointF(300, 350),
                ["Centro Comercial2"] = new PointF(350, 330),
                ["Clinica2"] = new PointF(200, 340),
                ["Familia Herrera"] = new PointF(160, 240),
                ["Parque Nacional"] = new PointF(80, 500),
                ["Coronado"] = new PointF(520, 480),
                ["Mall San Pedro"] = new PointF(300, 400),
                ["San Antonio"] = new PointF(320, 440),
                ["Heladería y Escuela Primaria"] = new PointF(380, 330)
            };
        }

        /// <summary>
        /// Población inicial de los ComboBox con los nodos disponibles.
        /// </summary>
        private void CargarComboLugares()
        {
            var lugares = posiciones.Keys.ToArray();
            comboOrigen.Items.AddRange(lugares);
            comboDestino.Items.AddRange(lugares);
            comboOrigen.SelectedIndex = 0;
            comboDestino.SelectedIndex = 1;
        }

        #endregion

        #region Eventos de UI (botones)

        /// <summary>
        /// Evento invocado por el botón Dijkstra:
        /// - Llama a la capa Grafo para obtener la ruta.
        /// - Pinta resultados en el TextBox.
        /// - Inicia animación de la ruta (si existe).
        /// </summary>
        private void btnDijkstra_Click(object sender, EventArgs e)
        {
            origenSel = comboOrigen.SelectedItem?.ToString();
            destinoSel = comboDestino.SelectedItem?.ToString();

            if (string.IsNullOrWhiteSpace(origenSel) || string.IsNullOrWhiteSpace(destinoSel))
            {
                MessageBox.Show("Seleccione origen y destino.");
                return;
            }

            string res = grafo.DijkstraTexto(origenSel, destinoSel);
            textoResultados.Text = res;

            var ruta = ObtenerRutaDesdeTexto(res);
            IniciarAnimacion(ruta);
        }

        /// <summary>
        /// Muestra todas las rutas mínimas (Floyd) en el TextBox y refresca la vista.
        /// </summary>
        private void btnFloyd_Click(object sender, EventArgs e)
        {
            textoResultados.Text = grafo.FloydTexto();
            DibujarGrafo();
        }

        /// <summary>
        /// Muestra la matriz de alcanzabilidad (Warshall) en el TextBox y refresca la vista.
        /// </summary>
        private void btnWarshall_Click(object sender, EventArgs e)
        {
            textoResultados.Text = grafo.WarshallTexto();
            DibujarGrafo();
        }

        #endregion

        #region Animación de la ruta

        /// <summary>
        /// Prepara la lista de puntos escalados y arranca el temporizador que dibuja progresivamente.
        /// </summary>
        /// <param name="ruta">Lista de nombres de nodos en orden de recorrido.</param>
        private void IniciarAnimacion(List<string> ruta)
        {
            if (ruta == null || ruta.Count < 2) return;
            rutaAnimada = ruta.Select(n => Escalar(posiciones[n])).ToList();
            animIndex = 0;
            animTimer.Start();
        }

        /// <summary>
        /// Tick del temporizador: avanza la animación un segmento a la vez.
        /// </summary>
        private void AnimTimer_Tick(object sender, EventArgs e)
        {
            if (rutaAnimada == null) { animTimer.Stop(); return; }
            if (animIndex >= rutaAnimada.Count - 1) { animTimer.Stop(); return; }

            DibujarGrafo(rutaAnimada.Take(animIndex + 2).ToList());
            animIndex++;
        }

        #endregion

        #region Dibujo y representación

        /// <summary>
        /// Dibuja todo el grafo sobre una imagen escalada del mapa original.
        /// - Aristas: color gris claro.
        /// - Ruta: resaltada en azul.
        /// - Nodos: círculos con etiquetas.
        /// 
        /// Observaciones de diseño:
        /// - Para UI con zoom y pan, cambiar PictureBox por control custom y manejar transformaciones del Graphics.
        /// - El método no produce side-effects fuera del PBO del PictureBox (mapaRuta.Image).
        /// </summary>
        private void DibujarGrafo(List<PointF> ruta = null)
        {
            if (mapaOriginal == null) return;

            Bitmap bmp = new Bitmap(mapaRuta.Width, mapaRuta.Height);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                g.DrawImage(mapaOriginal, 0, 0, mapaRuta.Width, mapaRuta.Height);

                using (Pen p = new Pen(Color.LightGray, 2))
                {
                    foreach (var a in aristas)
                        g.DrawLine(p, Escalar(posiciones[a.origen]), Escalar(posiciones[a.destino]));
                }

                if (ruta != null && ruta.Count > 1)
                {
                    using (Pen pr = new Pen(Color.Blue, 4))
                    {
                        for (int i = 0; i < ruta.Count - 1; i++)
                            g.DrawLine(pr, ruta[i], ruta[i + 1]);
                    }
                }

                foreach (var n in posiciones)
                {
                    PointF c = Escalar(n.Value);
                    float r = 10f;
                    g.FillEllipse(Brushes.White, c.X - r, c.Y - r, r * 2, r * 2);
                    g.DrawEllipse(Pens.Black, c.X - r, c.Y - r, r * 2, r * 2);
                    g.DrawString(n.Key, this.Font, Brushes.Black, c.X + 12, c.Y - 8);
                }
            }

            // Swap image atomically para evitar blink
            var prev = mapaRuta.Image;
            mapaRuta.Image = bmp;
            prev?.Dispose();
        }

        /// <summary>
        /// Escala una coordenada del sistema original al tamaño actual del PictureBox.
        /// </summary>
        private PointF Escalar(PointF p)
        {
            if (mapaOriginal == null) return p;
            float sx = (float)mapaRuta.Width / mapaOriginal.Width;
            float sy = (float)mapaRuta.Height / mapaOriginal.Height;
            return new PointF(p.X * sx, p.Y * sy);
        }

        #endregion

        #region Utilidades

        /// <summary>
        /// Extrae la secuencia de nodos desde el string retornado por DijkstraTexto.
        /// Implementado como utilitario de UI; la representación semántica real proviene de Grafo.DijkstraRuta.
        /// </summary>
        private List<string> ObtenerRutaDesdeTexto(string t)
        {
            string linea = t.Split('\n').FirstOrDefault(l => l.Contains("Ruta:"));
            if (linea == null) return new List<string>();
            return linea.Replace("Ruta:", "").Trim().Split('→').Select(x => x.Trim()).ToList();
        }

        #endregion

        #region Manejo de clics en mapa

        /// <summary>
        /// Maneja clics en el mapa para seleccionar origen/destino por proximidad a los nodos.
        /// Protocolo: primer clic -> establece origen; segundo clic -> establece destino.
        /// Si se desea comportamiento distinto (p. ej. alternar selección), modificar aquí.
        /// </summary>
        private void mapaRuta_MouseClick(object sender, MouseEventArgs e)
        {
            if (mapaOriginal == null) return;
            foreach (var nodo in posiciones)
            {
                var puntoEsc = Escalar(nodo.Value);
                double dx = e.Location.X - puntoEsc.X;
                double dy = e.Location.Y - puntoEsc.Y;
                double dist = Math.Sqrt(dx * dx + dy * dy);
                if (dist < 15)
                {
                    if (string.IsNullOrEmpty(origenSel))
                    {
                        origenSel = nodo.Key;
                        comboOrigen.SelectedItem = nodo.Key;
                    }
                    else
                    {
                        destinoSel = nodo.Key;
                        comboDestino.SelectedItem = nodo.Key;
                    }
                    DibujarGrafo();
                    break;
                }
            }
        }

        #endregion
    }
}
