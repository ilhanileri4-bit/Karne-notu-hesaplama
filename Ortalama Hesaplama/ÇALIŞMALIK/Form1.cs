namespace ÇALIŞMALIK
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int sınav1, sınav2, sözlü1, sözlü2,not;
            sınav1=Convert.ToInt32(textBox1.Text);
            sınav2 = Convert.ToInt32(textBox2.Text);
            sözlü1=Convert.ToInt32(textBox3.Text);
            sözlü2=Convert.ToInt32(textBox4.Text);
            not = (sınav1 + sınav2 + sözlü1 + sözlü2) / 4;
            label5.Text = (not.ToString());
            if (not >= 50)
                MessageBox.Show("dersi geçtin helal olsun");
            else
                MessageBox.Show("git ders çalış saygıdeğer insan");

        }
    }
}
