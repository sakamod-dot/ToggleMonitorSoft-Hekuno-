using System;
using System.Windows.Forms;

namespace WinFormsApp2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadMonitors();
        }


        private void buttonReload_Click(object sender, EventArgs e)
        {
            LoadMonitors();
        }


        private void LoadMonitors()
        {
            // モニター情報をリスト表示
            listBoxMonitors.Items.Clear();
            foreach (var screen in Screen.AllScreens)
            {
                string info = $"デバイス名: {screen.DeviceName}  解像度: {screen.Bounds.Width}x{screen.Bounds.Height}  {(screen.Primary ? "[プライマリ]" : "")}";
                listBoxMonitors.Items.Add(info);
            }
        }

        private void listBoxMonitors_MouseDown(object sender, MouseEventArgs e)
        {
            if (listBox1.SelectedItem == null) return;

        }
    }
}
