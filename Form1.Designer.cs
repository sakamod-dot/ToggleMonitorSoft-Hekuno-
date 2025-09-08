namespace WinFormsApp2
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            listBoxMonitors = new ListBox();
            buttonReload = new Button();
            label1 = new Label();
            pictureBox1 = new PictureBox();
            profile1 = new RadioButton();
            profile2 = new RadioButton();
            ShortCutset = new CheckBox();
            shortcutTextBox = new TextBox();
            Record = new Button();
            label2 = new Label();
            listBox1 = new ListBox();
            label3 = new Label();
            listBox2 = new ListBox();
            button1 = new Button();
            Clear = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // listBoxMonitors
            // 
            listBoxMonitors.Font = new Font("Noto Sans JP", 9F, FontStyle.Regular, GraphicsUnit.Point, 128);
            listBoxMonitors.FormattingEnabled = true;
            listBoxMonitors.ItemHeight = 17;
            listBoxMonitors.Location = new Point(12, 34);
            listBoxMonitors.Name = "listBoxMonitors";
            listBoxMonitors.Size = new Size(371, 157);
            listBoxMonitors.TabIndex = 0;
            listBoxMonitors.MouseDown += listBoxMonitors_MouseDown;
            // 
            // buttonReload
            // 
            buttonReload.Font = new Font("Noto Sans JP", 9F, FontStyle.Regular, GraphicsUnit.Point, 128);
            buttonReload.Location = new Point(12, 197);
            buttonReload.Name = "buttonReload";
            buttonReload.Size = new Size(75, 34);
            buttonReload.TabIndex = 1;
            buttonReload.Text = "Reload";
            buttonReload.UseVisualStyleBackColor = true;
            buttonReload.Click += buttonReload_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Noto Sans JP Medium", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 128);
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(90, 21);
            label1.TabIndex = 2;
            label1.Text = "MonitorList";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(0, 386);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(205, 68);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 3;
            pictureBox1.TabStop = false;
            // 
            // profile1
            // 
            profile1.AutoSize = true;
            profile1.Location = new Point(426, 34);
            profile1.Name = "profile1";
            profile1.Size = new Size(96, 19);
            profile1.TabIndex = 4;
            profile1.TabStop = true;
            profile1.Text = "A(FirstProfile)";
            profile1.UseVisualStyleBackColor = true;
            // 
            // profile2
            // 
            profile2.AutoSize = true;
            profile2.Location = new Point(599, 34);
            profile2.Name = "profile2";
            profile2.Size = new Size(94, 19);
            profile2.TabIndex = 5;
            profile2.TabStop = true;
            profile2.Text = "B(LastProfile)";
            profile2.UseVisualStyleBackColor = true;
            // 
            // ShortCutset
            // 
            ShortCutset.AutoSize = true;
            ShortCutset.Location = new Point(12, 246);
            ShortCutset.Name = "ShortCutset";
            ShortCutset.Size = new Size(112, 19);
            ShortCutset.TabIndex = 6;
            ShortCutset.Text = "Set Shortcut Key";
            ShortCutset.UseVisualStyleBackColor = true;
            // 
            // shortcutTextBox
            // 
            shortcutTextBox.Location = new Point(12, 271);
            shortcutTextBox.Name = "shortcutTextBox";
            shortcutTextBox.Size = new Size(297, 23);
            shortcutTextBox.TabIndex = 7;
            // 
            // Record
            // 
            Record.Location = new Point(308, 271);
            Record.Name = "Record";
            Record.Size = new Size(75, 23);
            Record.TabIndex = 8;
            Record.Text = "Record";
            Record.UseVisualStyleBackColor = true;
            Record.Click += Record_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("游明朝 Demibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 128);
            label2.Location = new Point(426, 73);
            label2.Name = "label2";
            label2.Size = new Size(115, 20);
            label2.TabIndex = 9;
            label2.Text = "Enable Monitor";
            // 
            // listBox1
            // 
            listBox1.AllowDrop = true;
            listBox1.FormattingEnabled = true;
            listBox1.ItemHeight = 15;
            listBox1.Location = new Point(426, 97);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(120, 94);
            listBox1.TabIndex = 10;
            listBox1.DragDrop += listBox1_DragDrop;
            listBox1.DragEnter += listBox_DragEnter;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("游明朝 Demibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 128);
            label3.Location = new Point(599, 73);
            label3.Name = "label3";
            label3.Size = new Size(119, 20);
            label3.TabIndex = 11;
            label3.Text = "Disable Monitor";
            // 
            // listBox2
            // 
            listBox2.AllowDrop = true;
            listBox2.FormattingEnabled = true;
            listBox2.ItemHeight = 15;
            listBox2.Location = new Point(599, 97);
            listBox2.Name = "listBox2";
            listBox2.Size = new Size(120, 94);
            listBox2.TabIndex = 12;
            listBox2.DragDrop += listBox2_DragDrop;
            listBox2.DragEnter += listBox_DragEnter;
            // 
            // button1
            // 
            button1.Font = new Font("851手書き雑フォント", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 128);
            button1.Location = new Point(12, 332);
            button1.Name = "button1";
            button1.Size = new Size(75, 48);
            button1.TabIndex = 13;
            button1.Text = "save";
            button1.UseVisualStyleBackColor = true;
            // 
            // Clear
            // 
            Clear.Location = new Point(12, 300);
            Clear.Name = "Clear";
            Clear.Size = new Size(75, 23);
            Clear.TabIndex = 14;
            Clear.Text = "Clear";
            Clear.UseVisualStyleBackColor = true;
            Clear.Click += Clear_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(Clear);
            Controls.Add(button1);
            Controls.Add(listBox2);
            Controls.Add(label3);
            Controls.Add(listBox1);
            Controls.Add(label2);
            Controls.Add(Record);
            Controls.Add(shortcutTextBox);
            Controls.Add(ShortCutset);
            Controls.Add(profile2);
            Controls.Add(profile1);
            Controls.Add(pictureBox1);
            Controls.Add(label1);
            Controls.Add(buttonReload);
            Controls.Add(listBoxMonitors);
            Font = new Font("Yu Gothic UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 128);
            Name = "Form1";
            Text = "HekunoMS";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox listBoxMonitors;
        private Button buttonReload;
        private Label label1;
        private PictureBox pictureBox1;
        private RadioButton profile1;
        private RadioButton profile2;
        private CheckBox ShortCutset;
        private TextBox shortcutTextBox;
        private Button Record;
        private Label label2;
        private ListBox listBox1;
        private Label label3;
        private ListBox listBox2;
        private Button button1;
        private Button Clear;
    }
}
