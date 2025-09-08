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
            if (listBoxMonitors.SelectedItem == null) return;
            listBoxMonitors.DoDragDrop(listBoxMonitors.SelectedItem, DragDropEffects.Move);
        }

        private void listBox_DragEnter(object sender, DragEventArgs e)
        {
            Console.WriteLine("DragEnter イベント発生"); // Debug
            if (e.Data.GetDataPresent(typeof(string)))
            {
                Console.WriteLine("DataPresent(string) は True"); // Debug
                e.Effect = DragDropEffects.Move;
            }
            else
            {
                Console.WriteLine("DataPresent(string) は False"); // Debug
                e.Effect = DragDropEffects.None;
            }
        }

        private void listBox1_DragDrop(object sender, DragEventArgs e)
        {
            Console.WriteLine("listBox1_DragDrop イベント発生"); // Debug
            string item = (string)e.Data.GetData(typeof(string));
            
            if (!listBox1.Items.Contains(item) && !listBox2.Items.Contains(item))
            {
                listBox1.Items.Add(item);
                listBoxMonitors.Items.Remove(item);
            }
            else
            {
                MessageBox.Show("Duplicate item detected. Each item can only belong to one list.", "Value Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void listBox2_DragDrop(object sender, DragEventArgs e)
        {
            Console.WriteLine("listBox2_DragDrop イベント発生"); // Debug
            string item = (string)e.Data.GetData(typeof(string));
            if (!listBox2.Items.Contains(item) && !listBox1.Items.Contains(item))
            {
                listBox2.Items.Add(item);
                listBoxMonitors.Items.Remove(item);
            }
            else
            {
                MessageBox.Show("Duplicate item detected. Each item can only belong to one list.", "Value Error",MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void Record_Click(object sender, EventArgs e)
        {

        }
    }
}
