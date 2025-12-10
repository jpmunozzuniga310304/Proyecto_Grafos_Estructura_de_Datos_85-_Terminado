using System;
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
    /// Partial class generado manualmente que contiene la inicialización y disposición
    /// de los controles del formulario principal. Conserva ToolTips y enlace de eventos.
    /// Documentación de nivel senior: los tamaños y ubicaciones se han mantenido para compatibilidad
    /// con diseños basados en píxeles; para escalar automáticamente, migrar a TableLayoutPanel o Anchor/Dock robustos.
    /// </summary>
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private ToolTip toolTip;

        /// <summary>
        /// Liberación de recursos del diseñador.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        #region Inicialización de componentes

        /// <summary>
        /// Inicializa los controles del formulario.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.toolTip = new System.Windows.Forms.ToolTip(this.components);
            this.comboOrigen = new System.Windows.Forms.ComboBox();
            this.comboDestino = new System.Windows.Forms.ComboBox();
            this.btnDijkstra = new System.Windows.Forms.Button();
            this.btnFloyd = new System.Windows.Forms.Button();
            this.btnWarshall = new System.Windows.Forms.Button();
            this.textoResultados = new System.Windows.Forms.TextBox();
            this.mapaRuta = new System.Windows.Forms.PictureBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.mapaRuta)).BeginInit();
            this.SuspendLayout();
            // 
            // comboOrigen
            // 
            this.comboOrigen.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboOrigen.Location = new System.Drawing.Point(20, 25);
            this.comboOrigen.Name = "comboOrigen";
            this.comboOrigen.Size = new System.Drawing.Size(200, 21);
            this.comboOrigen.TabIndex = 8;
            this.toolTip.SetToolTip(this.comboOrigen, "Seleccione el nodo de origen.");
            // 
            // comboDestino
            // 
            this.comboDestino.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboDestino.Location = new System.Drawing.Point(240, 25);
            this.comboDestino.Name = "comboDestino";
            this.comboDestino.Size = new System.Drawing.Size(200, 21);
            this.comboDestino.TabIndex = 7;
            this.toolTip.SetToolTip(this.comboDestino, "Seleccione el nodo de destino.");
            // 
            // btnDijkstra
            // 
            this.btnDijkstra.Location = new System.Drawing.Point(737, 14);
            this.btnDijkstra.Name = "btnDijkstra";
            this.btnDijkstra.Size = new System.Drawing.Size(120, 40);
            this.btnDijkstra.TabIndex = 6;
            this.btnDijkstra.Text = "Dijkstra";
            this.toolTip.SetToolTip(this.btnDijkstra, "Ejecutar algoritmo Dijkstra.");
            this.btnDijkstra.Click += new System.EventHandler(this.btnDijkstra_Click);
            // 
            // btnFloyd
            // 
            this.btnFloyd.Location = new System.Drawing.Point(867, 14);
            this.btnFloyd.Name = "btnFloyd";
            this.btnFloyd.Size = new System.Drawing.Size(120, 40);
            this.btnFloyd.TabIndex = 5;
            this.btnFloyd.Text = "Floyd";
            this.toolTip.SetToolTip(this.btnFloyd, "Ejecutar algoritmo Floyd–Warshall.");
            this.btnFloyd.Click += new System.EventHandler(this.btnFloyd_Click);
            // 
            // btnWarshall
            // 
            this.btnWarshall.Location = new System.Drawing.Point(997, 14);
            this.btnWarshall.Name = "btnWarshall";
            this.btnWarshall.Size = new System.Drawing.Size(120, 40);
            this.btnWarshall.TabIndex = 4;
            this.btnWarshall.Text = "Warshall";
            this.toolTip.SetToolTip(this.btnWarshall, "Ejecutar algoritmo Warshall.");
            this.btnWarshall.Click += new System.EventHandler(this.btnWarshall_Click);
            // 
            // textoResultados
            // 
            this.textoResultados.Location = new System.Drawing.Point(1139, 66);
            this.textoResultados.Multiline = true;
            this.textoResultados.Name = "textoResultados";
            this.textoResultados.ReadOnly = true;
            this.textoResultados.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.textoResultados.Size = new System.Drawing.Size(320, 749);
            this.textoResultados.TabIndex = 3;
            this.toolTip.SetToolTip(this.textoResultados, "Resultados mostrados aquí.");
            // 
            // mapaRuta
            // 
            this.mapaRuta.BackColor = System.Drawing.Color.Black;
            this.mapaRuta.Location = new System.Drawing.Point(20, 70);
            this.mapaRuta.Name = "mapaRuta";
            this.mapaRuta.Size = new System.Drawing.Size(1097, 745);
            this.mapaRuta.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.mapaRuta.TabIndex = 0;
            this.mapaRuta.TabStop = false;
            this.toolTip.SetToolTip(this.mapaRuta, "Haga clic en los nodos para seleccionar origen/destino.");
            this.mapaRuta.MouseClick += new System.Windows.Forms.MouseEventHandler(this.mapaRuta_MouseClick);
            // 
            // label1
            // 
            this.label1.Location = new System.Drawing.Point(20, 5);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(120, 17);
            this.label1.TabIndex = 2;
            this.label1.Text = "Origen:";
            // 
            // label2
            // 
            this.label2.Location = new System.Drawing.Point(240, 5);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(120, 17);
            this.label2.TabIndex = 1;
            this.label2.Text = "Destino:";
            // 
            // Form1
            // 
            this.ClientSize = new System.Drawing.Size(1471, 842);
            this.Controls.Add(this.mapaRuta);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.textoResultados);
            this.Controls.Add(this.btnWarshall);
            this.Controls.Add(this.btnFloyd);
            this.Controls.Add(this.btnDijkstra);
            this.Controls.Add(this.comboDestino);
            this.Controls.Add(this.comboOrigen);
            this.Name = "Form1";
            this.Text = "Sistema de Rutas Inteligentes";
            ((System.ComponentModel.ISupportInitialize)(this.mapaRuta)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        #region Campos del diseñador

        private ComboBox comboOrigen;
        private ComboBox comboDestino;
        private Button btnDijkstra;
        private Button btnFloyd;
        private Button btnWarshall;
        private TextBox textoResultados;
        private Label label1;
        private Label label2;
        private PictureBox mapaRuta;

        #endregion
    }
}
