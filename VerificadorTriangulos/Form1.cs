namespace VerificadorTriangulos;

public partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();
    }

    private void btnVerificar_Click(object sender, EventArgs e)
    {
        if (!double.TryParse(txtLadoA.Text, out double ladoA)
            || !double.TryParse(txtLadoB.Text, out double ladoB)
            || !double.TryParse(txtLadoC.Text, out double ladoC))
        {
            MostrarMensaje("Debe ingresar numeros validos.", Color.DarkRed);
            return;
        }

        if (ladoA <= 0 || ladoB <= 0 || ladoC <= 0)
        {
            MostrarMensaje("Los lados deben ser mayores a cero.", Color.DarkRed);
            return;
        }

        if (!FormaTriangulo(ladoA, ladoB, ladoC))
        {
            MostrarMensaje("Los valores no forman un triangulo.", Color.DarkRed);
            return;
        }

        string tipo = ClasificarTriangulo(ladoA, ladoB, ladoC);
        MostrarMensaje("El triangulo es " + tipo, Color.DarkGreen);
    }

    private void btnLimpiar_Click(object sender, EventArgs e)
    {
        txtLadoA.Clear();
        txtLadoB.Clear();
        txtLadoC.Clear();
        MostrarMensaje("Ingrese los lados y presione Verificar", Color.Black);
        txtLadoA.Focus();
    }

    private bool FormaTriangulo(double ladoA, double ladoB, double ladoC)
    {
        return ladoA + ladoB > ladoC
            && ladoA + ladoC > ladoB
            && ladoB + ladoC > ladoA;
    }

    private string ClasificarTriangulo(double ladoA, double ladoB, double ladoC)
    {
        if (ladoA == ladoB && ladoB == ladoC)
        {
            return "EQUILATERO";
        }
        else if (ladoA == ladoB || ladoA == ladoC || ladoB == ladoC)
        {
            return "ISOSCELES";
        }
        else
        {
            return "ESCALENO";
        }
    }

    private void MostrarMensaje(string mensaje, Color color)
    {
        lblResultado.Text = mensaje;
        lblResultado.ForeColor = color;
    }
}
