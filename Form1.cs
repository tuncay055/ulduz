namespace ulduztoplama
{
    public partial class Form1 : Form
    {


        Random random = new Random();

        int xal = 0;
        int vaxt = 30;

        private void UlduzuYerlestir()
        {
            int x = random.Next(0, pnlOyun.Width - btnUlduz.Width);
            int y = random.Next(0, pnlOyun.Height - btnUlduz.Height);

            btnUlduz.Location = new Point(x, y);
        }

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnBasla_Click(object sender, EventArgs e)
        {

            xal = 0;
            vaxt = 30;

            lblXal.Text = "Xal: 0";
            lblVaxt.Text = "Vaxt: 30";

            btnUlduz.Visible = true;
            btnBasla.Enabled = false;

            UlduzuYerlestir();

            timerOyun.Start();
            timerVaxt.Start();

        }

        private void btnUlduz_Click(object sender, EventArgs e)
        {

            xal++;
            lblXal.Text = "Xal: " + xal;

            UlduzuYerlestir();

        }

        private void timerOyun_Tick(object sender, EventArgs e)
        {

            UlduzuYerlestir();

        }

        private void timerVaxt_Tick(object sender, EventArgs e)
        {

            vaxt--;

            lblVaxt.Text = "Vaxt: " + vaxt;

            if (vaxt == 0)
            {
                timerVaxt.Stop();
                timerOyun.Stop();

                btnUlduz.Visible = false;
                btnBasla.Enabled = true;

                MessageBox.Show("Oyun bitdi! Yekun xal: " + xal,
                                "Nəticə");
            }

        }
    }
}
