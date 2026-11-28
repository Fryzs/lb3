namespace WinFormsApp5
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            UiTheme.Theme.Apply(this);
        }

        // Edit Text — діалог налаштувань тексту.
        private void button1_Click(object sender, EventArgs e)
        {
            using var form = new Form2();
            form.LoadSettings(Example.Font, Example.ForeColor, Example.Visible);

            // Налаштування застосовуються лише після OK. Раніше розмір шрифту брався
            // з висоти мітки в пікселях, вибраний шрифт (Cambria тощо) не
            // застосовувався, а видимість змінювалась навіть після "Cancel".
            if (form.ShowDialog(this) != DialogResult.OK) return;

            Example.Font = form.ExampleText.Font;
            Example.ForeColor = form.ExampleText.ForeColor;
            Example.Visible = form.ShowText;
        }

        private void loginToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using var form3 = new Form3();
            if (form3.ShowDialog(this) == DialogResult.OK && form3.IsAuthenticated)
                SetLoggedIn(true);
        }

        private void logoutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SetLoggedIn(false);
        }

        private void SetLoggedIn(bool loggedIn)
        {
            EditText.Visible = loggedIn;
            loginToolStripMenuItem.Visible = !loggedIn;
            logoutToolStripMenuItem.Visible = loggedIn;
        }
    }
}
