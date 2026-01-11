using System;
using System.Drawing;
using System.Windows.Forms;
using System.Xml;

namespace GeneradorInterfazXML
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            GenerarInterfazDesdeXML("Interfaz.xml");
        }

        private void GenerarInterfazDesdeXML(string ruta)
        {
            try
            {
                XmlDocument doc = new XmlDocument();
                doc.Load(ruta);

                // Solo buscamos los controles de primer nivel (los que cuelgan de Interfaz)
                XmlNodeList nodosRaiz = doc.SelectNodes("/Interfaz/Control");
                if (nodosRaiz != null)
                {
                    foreach (XmlNode nodo in nodosRaiz)
                    {
                        Control c = CrearControlRecursivo(nodo);
                        if (c != null) this.Controls.Add(c);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private Control CrearControlRecursivo(XmlNode nodo)
        {
            string tipo = nodo.Attributes["tipo"]?.Value;
            Control nuevo = null;

            switch (tipo)
            {
                case "Label": nuevo = new Label(); break;
                case "Button":
                    nuevo = new Button();
                    nuevo.Click += (s, e) => MessageBox.Show("Botón pulsado: " + nuevo.Text); // Requisito de funcionalidad [cite: 27]
                    break;
                case "GroupBox":
                    nuevo = new GroupBox(); break;
                    case "DataGridView": // Extensión de Tablas 
                        DataGridView dgv = new DataGridView();
                        dgv.ColumnCount = 3;
                        dgv.Columns[0].Name = "ID";
                        dgv.Columns[1].Name = "Nombre";
                        dgv.Columns[2].Name = "Fecha";
                        nuevo = dgv;
                        break;
                    }

                    if (nuevo != null)
                    {
                        nuevo.Text = nodo.Attributes["texto"]?.Value;
                        nuevo.Location = new Point(int.Parse(nodo.Attributes["x"].Value), int.Parse(nodo.Attributes["y"].Value));
                        nuevo.Size = new Size(int.Parse(nodo.Attributes["ancho"].Value), int.Parse(nodo.Attributes["alto"].Value));

                        XmlNodeList hijos = nodo.SelectNodes("Control");
                        foreach (XmlNode hijo in hijos)
                        {
                            Control cEscuincle = CrearControlRecursivo(hijo);
                            if (cEscuincle != null) nuevo.Controls.Add(cEscuincle);
                        }
                    }
                    return nuevo;
            }
        }
    }