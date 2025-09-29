namespace Conversor_de_numeros
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnConverter_Click(object sender, EventArgs e)
        {
            if (int.TryParse(txtNumero.Text, out int numero))
            {
                lblBinario.Text = $"{Convert.ToString(numero, 2)}";
                lblOctal.Text = $"{Convert.ToString(numero, 8)}";
                lblHexadecimal.Text = $"{Convert.ToString(numero, 16).ToUpper()}";
            }
            else
            {
                MessageBox.Show("Por favor, insira um número inteiro válido.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
