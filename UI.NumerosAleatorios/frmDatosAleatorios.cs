namespace UI.NumerosAleatorios

{
    public partial class Form1 : Form
    {
        Empleado Empleado = new Empleado();

        public Form1()
        {
            InitializeComponent();
        }

        private void frmDatosAleatorios(object sender, EventArgs e)
        {

        }

        private void btnmostrarMensaje_Click(object sender, EventArgs e)
        {
            Limpiar();
            Empleado.GenerarDatos();
            txtNumero.Text = Empleado.IntNumero.ToString();
            txtNombre.Text = Empleado.StrNombre;
            dtmFechaNacimiento.Value = Empleado.DtmFechaNacimiento;
            if (Empleado.StrSexo == "Masculino")
                rbtMasculino.Checked = true;
            else
                rbtFemenino.Checked = true;

            chbSeguro.Checked = Empleado.BlnSeguroMedico;
            txtGrupo.Text = Empleado.ChrGrupo.ToString();
            txtSueldo.Text = Empleado.DblSueldo.ToString("C2");

        }

        private void Limpiar()
        {
            txtNumero.Clear();
            txtNombre.Clear();
            rbtMasculino.Checked = false;
            rbtFemenino.Checked = false;
            chbSeguro.Checked = false;
            txtGrupo.Clear();
            txtSueldo.Clear();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }
    }
}
