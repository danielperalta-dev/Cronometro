namespace Cronometro
{
    public partial class frmCronometro : Form
    {
        private TimeSpan tiempo;
        public frmCronometro()
        {
            InitializeComponent();
            tmrCronometro.Interval = 200;
            if (!TimeSpan.TryParse(lblCronometro.Text, out tiempo))
                tiempo = TimeSpan.Zero;

            lblCronometro.Text = tiempo.ToString(@"mm\:ss");

        }

        private void tmrCronometro_Tick(object sender, EventArgs e)
        {
            tiempo = tiempo.Add(TimeSpan.FromSeconds(1));
            lblCronometro.Text = tiempo.ToString(@"mm\:ss");
        }

        private void lblCronometro_Click(object sender, EventArgs e)
        {
        }

        private void btnIniciar_Click(object sender, EventArgs e)
        {
            tmrCronometro.Start();
        }

        private void btnDetener_Click(object sender, EventArgs e)
        {
            tmrCronometro.Stop();
        }

        private void btnReiniciar_Click(object sender, EventArgs e)
        {
            tiempo = TimeSpan.Zero;
            lblCronometro.Text = tiempo.ToString(@"mm\:ss");
        }
    }
}
