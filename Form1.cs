using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Runtime.InteropServices; // RegisterHotKey用

namespace WinFormsApp2
{
    public partial class Form1 : Form
    {
        [DllImport("user32.dll")]
        private static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);

        [DllImport("user32.dll")]
        private static extern bool UnregisterHotKey(IntPtr hWnd, int id);

        private bool isRecording = false;
        private List<string> shortcuts = new List<string>();
        private Keys lastPressedKey = Keys.None;
        private ModifierKeys currentModifiers = ModifierKeys.None;


        [Flags]
        private enum ModifierKeys : uint
        {
            None = 0,
            Alt = 1,
            Control = 2,
            Shift = 4,
            Win = 8
        }

        public Form1()
        {
            InitializeComponent();
            this.KeyPreview = true;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadMonitors();
            shortcutTextBox.Multiline = true; // 複数行の入力を可能にする
            shortcutTextBox.ReadOnly = true;  // 手動での編集を防ぐ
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
                MessageBox.Show("Duplicate item detected. Each item can only belong to one list.", "Value Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (isRecording)
            {
                // モディファイアキーの状態を更新
                currentModifiers = ModifierKeys.None;
                if (Control.ModifierKeys.HasFlag(Keys.Control)) currentModifiers |= ModifierKeys.Control;
                if (Control.ModifierKeys.HasFlag(Keys.Alt)) currentModifiers |= ModifierKeys.Alt;
                if (Control.ModifierKeys.HasFlag(Keys.Shift)) currentModifiers |= ModifierKeys.Shift;

                // モディファイアキーでない通常のキーが押された場合
                if (!IsModifierKey(e.KeyCode) && e.KeyCode != lastPressedKey)
                {
                    lastPressedKey = e.KeyCode;
                    RecordHotkey(e.KeyCode);
                }

                e.Handled = true;
            }
            base.OnKeyDown(e);
        }
        protected override void OnKeyUp(KeyEventArgs e)
        {
            if (isRecording && !IsModifierKey(e.KeyCode))
            {
                lastPressedKey = Keys.None;
            }
            base.OnKeyUp(e);
        }

        private bool IsModifierKey(Keys key)
        {
            return key == Keys.ControlKey || key == Keys.Alt || key == Keys.ShiftKey ||
                   key == Keys.LControlKey || key == Keys.RControlKey ||
                   key == Keys.LShiftKey || key == Keys.RShiftKey ||
                   key == Keys.LMenu || key == Keys.RMenu;
        }

        private void RecordHotkey(Keys key)
        {
            // モディファイアキーをWin32 APIの形式に変換
            uint fsModifiers = 0;
            if (currentModifiers.HasFlag(ModifierKeys.Alt)) fsModifiers |= 0x0001;
            if (currentModifiers.HasFlag(ModifierKeys.Control)) fsModifiers |= 0x0002;
            if (currentModifiers.HasFlag(ModifierKeys.Shift)) fsModifiers |= 0x0004;

            // キーコードを取得
            uint vk = (uint)key;

            // テスト用に一時的なホットキーを登録してみる
            bool canRegister = RegisterHotKey(IntPtr.Zero, 9999, fsModifiers, vk);
            UnregisterHotKey(IntPtr.Zero, 9999);

            if (!canRegister)
            {
                MessageBox.Show(
                    "\r\nThis combination cannot be registered as a global hotkey.\ntry another combination",
                    "ValueError",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                Clear_Click(this, EventArgs.Empty);
                return;
            }

            List<string> modifierStrings = new List<string>();

            // モディファイアキーの文字列を追加
            if (currentModifiers.HasFlag(ModifierKeys.Control)) modifierStrings.Add("Ctrl");
            if (currentModifiers.HasFlag(ModifierKeys.Alt)) modifierStrings.Add("Alt");
            if (currentModifiers.HasFlag(ModifierKeys.Shift)) modifierStrings.Add("Shift");

            // キー名を追加
            string keyName = GetKeyName(key);
            if (!string.IsNullOrEmpty(keyName))
            {
                modifierStrings.Add(keyName);
                string shortcut = string.Join(" + ", modifierStrings);

                // テキストボックスに追加
                if (!string.IsNullOrEmpty(shortcutTextBox.Text))
                {
                    shortcutTextBox.Text += Environment.NewLine;
                }
                shortcutTextBox.Text += shortcut;
                shortcuts.Add(shortcut);
            }
        }

        private string GetKeyName(Keys key)
        {
            // 数字キー
            if (key >= Keys.D0 && key <= Keys.D9)
                return key.ToString().Replace("D", "");

            // ファンクションキー
            if (key >= Keys.F1 && key <= Keys.F24)
                return key.ToString();

            // 文字キー
            if (key >= Keys.A && key <= Keys.Z)
                return key.ToString();

            // その他の特殊キー
            switch (key)
            {
                case Keys.Space: return "Space";
                case Keys.Enter: return "Enter";
                case Keys.Tab: return "Tab";
                case Keys.Escape: return "Esc";
                case Keys.Insert: return "Insert";
                case Keys.Delete: return "Delete";
                case Keys.Home: return "Home";
                case Keys.End: return "End";
                case Keys.PageUp: return "PageUp";
                case Keys.PageDown: return "PageDown";
                default: return "";
            }
        }

        private void Record_Click(object sender, EventArgs e)
        {
            isRecording = !isRecording;
            if (isRecording)
            {
                shortcutTextBox.Clear();
                ((Button)sender).Text = "Stop Recording";
                lastPressedKey = Keys.None;
                currentModifiers = ModifierKeys.None;
            }
            else
            {
                ((Button)sender).Text = "Record";
            }
        }

        private void Clear_Click(object sender, EventArgs e)
        {
            shortcutTextBox.Clear();
            shortcuts.Clear();
            lastPressedKey = Keys.None;
            currentModifiers = ModifierKeys.None;
        }

    }
}
