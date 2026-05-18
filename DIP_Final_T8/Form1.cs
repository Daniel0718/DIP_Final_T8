namespace DIP_Final_T8
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int result = NativeMethods.Add(3, 5);
            MessageBox.Show($"3 + 5 = {result}");
        }
    }
}
