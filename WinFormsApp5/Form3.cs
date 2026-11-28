namespace WinFormsApp5
{
    /// <summary>Форма входу (навчальні дані: admin / admin).</summary>
    public partial class Form3 : Form
    {
        private const string DemoLogin = "admin";
        private const string DemoPassword = "admin";

        public Form3()
        {
            InitializeComponent();
            UiTheme.Theme.Apply(this);
            AcceptButton = button1;
            CancelButton = button2;

            // Підказки замість тексту, який доводилось стирати вручну.
            textBox1.Text = "";
            textBox1.PlaceholderText = "Login";
            textBox2.Text = "";
            textBox2.PlaceholderText = "Password";
            textBox2.UseSystemPasswordChar = true;
        }

        public bool IsAuthenticated { get; private set; }

        private void button1_Click(object sender, EventArgs e)
        {
            IsAuthenticated = textBox1.Text == DemoLogin && textBox2.Text == DemoPassword;
            button1.Tag = IsAuthenticated ? 1 : -1;
            if (IsAuthenticated) return;

            // Невірні дані: вікно лишається відкритим для повторної спроби.
            MessageBox.Show(this, "Wrong info", "Login", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            DialogResult = DialogResult.None;
            textBox2.SelectAll();
            textBox2.Focus();
        }
    }
}
