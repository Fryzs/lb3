namespace WinFormsApp5
{
    /// <summary>Діалог налаштувань тексту: колір, розмір, шрифт і видимість.</summary>
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
            UiTheme.Theme.Apply(this);
            AcceptButton = button5;
            CancelButton = button6;
        }

        /// <summary>Чи показувати текст (перемикач On/Off).</summary>
        public bool ShowText { get; private set; } = true;

        /// <summary>Підставляє поточні налаштування головної форми у зразок.</summary>
        public void LoadSettings(Font font, Color color, bool visible)
        {
            ExampleText.Font = font;
            ExampleText.ForeColor = color;
            trackBar1.Value = Math.Clamp((int)Math.Round(font.Size), trackBar1.Minimum, trackBar1.Maximum);
            SetShowText(visible);
        }

        private void SetShowText(bool show)
        {
            ShowText = show;
            button4.Tag = show ? 1 : 0;
            button4.Text = show ? "On" : "Off";
            ExampleText.Visible = show;
        }

        // Кнопки кольорів (Red / Blue / Yellow): колір тексту = колір напису на кнопці.
        private void button1_Click(object sender, EventArgs e)
        {
            ExampleText.ForeColor = ((Button)sender).ForeColor;
        }

        private void trackBar1_Scroll(object sender, EventArgs e)
        {
            // Стиль шрифту зберігається (раніше скидався на звичайний).
            ExampleText.Font = new Font(ExampleText.Font.FontFamily, trackBar1.Value, ExampleText.Font.Style);
        }

        // On / Off
        private void button4_Click(object sender, EventArgs e)
        {
            SetShowText(!ShowText);
        }

        // Мітки зі зразками шрифтів (Cambria / NSimSun / Candara).
        private void label1_Click_1(object sender, EventArgs e)
        {
            var sample = ((Label)sender).Font;
            ExampleText.Font = new Font(sample.FontFamily, ExampleText.Font.Size, sample.Style);
        }
    }
}
