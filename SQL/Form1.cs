using System;
using System.Linq;
using System.Windows.Forms;

namespace SQL
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            // EVENTOS DEL MENÚ
            sALIRToolStripMenuItem.Click += sALIRToolStripMenuItem_Click;
            fACTURASToolStripMenuItem.Click += fACTURASToolStripMenuItem_Click;
            cATALOGOToolStripMenuItem.Click += cATALOGOToolStripMenuItem_Click;
            cAMBIARCONTRASEÑAToolStripMenuItem.Click += cAMBIARCONTRASEÑAToolStripMenuItem_Click;
            cASCADAToolStripMenuItem.Click += cASCADAToolStripMenuItem_Click;
            hORIZONTALToolStripMenuItem.Click += hORIZONTALToolStripMenuItem_Click;
            vERTICALToolStripMenuItem.Click += vERTICALToolStripMenuItem_Click;
            aCERCADEToolStripMenuItem.Click += aCERCADEToolStripMenuItem_Click;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Mostrar formulario de LOGIN antes de mostrar el MDI
            Form2 login = new Form2();

            if (login.ShowDialog() != DialogResult.OK)
            {
                // Si el login falla → cerrar aplicación
                Application.Exit();
            }
        }

        // ───────────────────────────────────────────────
        //   FUNCIÓN PARA EVITAR ABRIR DOS FORMULARIOS
        // ───────────────────────────────────────────────
        private Form AbrirFormulario(Type formType)
        {
            foreach (Form frm in this.MdiChildren)
            {
                if (frm.GetType() == formType)
                {
                    frm.Activate();    // activar si ya está abierto
                    return frm;        // retornar sin abrir otro
                }
            }

            Form nuevo = (Form)Activator.CreateInstance(formType);
            nuevo.MdiParent = this;
            nuevo.Show();
            return nuevo;
        }

        // ───────────────────────────────────────────────
        //   MENÚ ARCHIVO → SALIR
        // ───────────────────────────────────────────────
        private void sALIRToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        // ───────────────────────────────────────────────
        //   MENÚ OPERACIONES → FACTURAS
        // ───────────────────────────────────────────────
        private void fACTURASToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirFormulario(typeof(Form4));
        }

        // ───────────────────────────────────────────────
        //   MENÚ OPERACIONES → CATALOGO
        // ───────────────────────────────────────────────
        private void cATALOGOToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirFormulario(typeof(Form3));
        }

        // ───────────────────────────────────────────────
        //   MENÚ OPERACIONES → CAMBIAR CONTRASEÑA
        // ───────────────────────────────────────────────
        private void cAMBIARCONTRASEÑAToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirFormulario(typeof(Form5));
        }

        // ───────────────────────────────────────────────
        //   MENÚ VENTANA → CASCADA
        // ───────────────────────────────────────────────
        private void cASCADAToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.Cascade);
        }

        // ───────────────────────────────────────────────
        //   MENÚ VENTANA → HORIZONTAL
        // ───────────────────────────────────────────────
        private void hORIZONTALToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileHorizontal);
        }

        // ───────────────────────────────────────────────
        //   MENÚ VENTANA → VERTICAL
        // ───────────────────────────────────────────────
        private void vERTICALToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileVertical);
        }

        // ───────────────────────────────────────────────
        //   MENÚ AYUDA → ACERCA DE…
        // ───────────────────────────────────────────────
        private void aCERCADEToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Abrir el formulario "Acerca de"
            Form6 acercaDe = new Form6();
            acercaDe.ShowDialog();  // Mostrar como ventana modal
        }
    }
}
