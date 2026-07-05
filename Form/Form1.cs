namespace TempratureWinForm
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

        }

        private void ctrlTemprature1_TemperatureSelected(int obj)
        {
            lblTemprature.Text = $"{obj}°C";
        }
    }
}
