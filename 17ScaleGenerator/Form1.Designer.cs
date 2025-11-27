namespace _17ScaleGenerator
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
            btnPlay = new Button();
            btnStop = new Button();
            btnGenerateScales = new Button();
            lbxGenerator = new ListBox();
            lblGenerator = new Label();
            lbxMOS = new ListBox();
            lblMOS = new Label();
            lblRoot = new Label();
            lbxRoot = new ListBox();
            lbxNotes = new ListBox();
            lblNotes = new Label();
            SuspendLayout();
            // 
            // btnPlay
            // 
            btnPlay.Location = new Point(632, 415);
            btnPlay.Name = "btnPlay";
            btnPlay.Size = new Size(75, 23);
            btnPlay.TabIndex = 0;
            btnPlay.Text = "Play Sound";
            btnPlay.UseVisualStyleBackColor = true;
            btnPlay.Click += btnPlay_Click;
            // 
            // btnStop
            // 
            btnStop.Location = new Point(713, 415);
            btnStop.Name = "btnStop";
            btnStop.Size = new Size(75, 23);
            btnStop.TabIndex = 1;
            btnStop.Text = "Stop";
            btnStop.UseVisualStyleBackColor = true;
            btnStop.Click += btnStop_Click;
            // 
            // btnGenerateScales
            // 
            btnGenerateScales.Location = new Point(551, 415);
            btnGenerateScales.Name = "btnGenerateScales";
            btnGenerateScales.Size = new Size(75, 23);
            btnGenerateScales.TabIndex = 2;
            btnGenerateScales.Text = "Generate Scales";
            btnGenerateScales.UseVisualStyleBackColor = true;
            btnGenerateScales.Click += btnGenerateScales_Click;
            // 
            // lbxGenerator
            // 
            lbxGenerator.FormattingEnabled = true;
            lbxGenerator.ItemHeight = 15;
            lbxGenerator.Items.AddRange(new object[] { "1", "2", "3", "4", "5", "6", "7", "8", "9", "10", "11", "12", "13", "14", "15", "16" });
            lbxGenerator.Location = new Point(139, 44);
            lbxGenerator.Name = "lbxGenerator";
            lbxGenerator.Size = new Size(120, 394);
            lbxGenerator.TabIndex = 3;
            lbxGenerator.SelectedIndexChanged += lbxGenerator_SelectedIndexChanged;
            // 
            // lblGenerator
            // 
            lblGenerator.AutoSize = true;
            lblGenerator.Location = new Point(139, 11);
            lblGenerator.Name = "lblGenerator";
            lblGenerator.Size = new Size(93, 15);
            lblGenerator.TabIndex = 4;
            lblGenerator.Text = "Select Generator";
            // 
            // lbxMOS
            // 
            lbxMOS.FormattingEnabled = true;
            lbxMOS.ItemHeight = 15;
            lbxMOS.Items.AddRange(new object[] { " " });
            lbxMOS.Location = new Point(266, 45);
            lbxMOS.Name = "lbxMOS";
            lbxMOS.Size = new Size(120, 394);
            lbxMOS.TabIndex = 5;
            lbxMOS.SelectedIndexChanged += lbxMOS_SelectedIndexChanged;
            // 
            // lblMOS
            // 
            lblMOS.AutoSize = true;
            lblMOS.Location = new Point(265, 11);
            lblMOS.Name = "lblMOS";
            lblMOS.Size = new Size(39, 15);
            lblMOS.TabIndex = 6;
            lblMOS.Text = "Scales";
            // 
            // lblRoot
            // 
            lblRoot.AutoSize = true;
            lblRoot.Location = new Point(12, 11);
            lblRoot.Name = "lblRoot";
            lblRoot.Size = new Size(66, 15);
            lblRoot.TabIndex = 8;
            lblRoot.Text = "Select Root";
            // 
            // lbxRoot
            // 
            lbxRoot.FormattingEnabled = true;
            lbxRoot.ItemHeight = 15;
            lbxRoot.Items.AddRange(new object[] { "C", "Db", "C#", "D", "Eb", "D#", "E", "F", "Gb", "F#", "G", "Ab", "G#", "A", "Bb", "A#", "B" });
            lbxRoot.Location = new Point(12, 44);
            lbxRoot.Name = "lbxRoot";
            lbxRoot.Size = new Size(120, 394);
            lbxRoot.TabIndex = 7;
            lbxRoot.SelectedIndexChanged += lbxRoot_SelectedIndexChanged;
            // 
            // lbxNotes
            // 
            lbxNotes.FormattingEnabled = true;
            lbxNotes.ItemHeight = 15;
            lbxNotes.Items.AddRange(new object[] { " " });
            lbxNotes.Location = new Point(392, 45);
            lbxNotes.Name = "lbxNotes";
            lbxNotes.SelectionMode = SelectionMode.MultiSimple;
            lbxNotes.Size = new Size(153, 394);
            lbxNotes.TabIndex = 9;
            lbxNotes.SelectedIndexChanged += lbxNotes_SelectedIndexChanged;
            // 
            // lblNotes
            // 
            lblNotes.AutoSize = true;
            lblNotes.Location = new Point(392, 11);
            lblNotes.Name = "lblNotes";
            lblNotes.Size = new Size(38, 15);
            lblNotes.TabIndex = 10;
            lblNotes.Text = "Notes";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblNotes);
            Controls.Add(lbxNotes);
            Controls.Add(lblRoot);
            Controls.Add(lbxRoot);
            Controls.Add(lblMOS);
            Controls.Add(lbxMOS);
            Controls.Add(lblGenerator);
            Controls.Add(lbxGenerator);
            Controls.Add(btnGenerateScales);
            Controls.Add(btnStop);
            Controls.Add(btnPlay);
            Name = "Form1";
            Text = "17 EDO MOS Generator";
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private Button btnPlay;
        private Button btnStop;
        private Button btnGenerateScales;
        private ListBox lbxGenerator;
        private Label lblGenerator;
        private ListBox lbxMOS;
        private Label lblMOS;
        private Label lblRoot;
        private ListBox lbxRoot;
        private ListBox lbxNotes;
        private Label lblNotes;
    }
}