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
            this.btnPlay = new System.Windows.Forms.Button();
            this.btnStop = new System.Windows.Forms.Button();
            this.btnGenerateScales = new System.Windows.Forms.Button();
            this.lbxGenerator = new System.Windows.Forms.ListBox();
            this.lblGenerator = new System.Windows.Forms.Label();
            this.lbxMOS = new System.Windows.Forms.ListBox();
            this.lblMOS = new System.Windows.Forms.Label();
            this.lblRoot = new System.Windows.Forms.Label();
            this.lbxRoot = new System.Windows.Forms.ListBox();
            this.lbxNotes = new System.Windows.Forms.ListBox();
            this.lblNotes = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btnPlay
            // 
            this.btnPlay.Location = new System.Drawing.Point(632, 415);
            this.btnPlay.Name = "btnPlay";
            this.btnPlay.Size = new System.Drawing.Size(75, 23);
            this.btnPlay.TabIndex = 0;
            this.btnPlay.Text = "Play Sound";
            this.btnPlay.UseVisualStyleBackColor = true;
            this.btnPlay.Click += new System.EventHandler(this.btnPlay_Click);
            // 
            // btnStop
            // 
            this.btnStop.Location = new System.Drawing.Point(713, 415);
            this.btnStop.Name = "btnStop";
            this.btnStop.Size = new System.Drawing.Size(75, 23);
            this.btnStop.TabIndex = 1;
            this.btnStop.Text = "Stop";
            this.btnStop.UseVisualStyleBackColor = true;
            this.btnStop.Click += new System.EventHandler(this.btnStop_Click);
            // 
            // btnGenerateScales
            // 
            this.btnGenerateScales.Location = new System.Drawing.Point(551, 415);
            this.btnGenerateScales.Name = "btnGenerateScales";
            this.btnGenerateScales.Size = new System.Drawing.Size(75, 23);
            this.btnGenerateScales.TabIndex = 2;
            this.btnGenerateScales.Text = "Generate Scales";
            this.btnGenerateScales.UseVisualStyleBackColor = true;
            this.btnGenerateScales.Click += new System.EventHandler(this.btnGenerateScales_Click);
            // 
            // lbxGenerator
            // 
            this.lbxGenerator.FormattingEnabled = true;
            this.lbxGenerator.ItemHeight = 15;
            this.lbxGenerator.Items.AddRange(new object[] {
            "1",
            "2",
            "3",
            "4",
            "5",
            "6",
            "7",
            "8",
            "9",
            "10",
            "11",
            "12",
            "13",
            "14",
            "15",
            "16"});
            this.lbxGenerator.Location = new System.Drawing.Point(139, 44);
            this.lbxGenerator.Name = "lbxGenerator";
            this.lbxGenerator.Size = new System.Drawing.Size(120, 394);
            this.lbxGenerator.TabIndex = 3;
            this.lbxGenerator.SelectedIndexChanged += new System.EventHandler(this.lbxGenerator_SelectedIndexChanged);
            // 
            // lblGenerator
            // 
            this.lblGenerator.AutoSize = true;
            this.lblGenerator.Location = new System.Drawing.Point(139, 11);
            this.lblGenerator.Name = "lblGenerator";
            this.lblGenerator.Size = new System.Drawing.Size(93, 15);
            this.lblGenerator.TabIndex = 4;
            this.lblGenerator.Text = "Select Generator";
            // 
            // lbxMOS
            // 
            this.lbxMOS.FormattingEnabled = true;
            this.lbxMOS.ItemHeight = 15;
            this.lbxMOS.Items.AddRange(new object[] {
            " "});
            this.lbxMOS.Location = new System.Drawing.Point(266, 45);
            this.lbxMOS.Name = "lbxMOS";
            this.lbxMOS.Size = new System.Drawing.Size(120, 394);
            this.lbxMOS.TabIndex = 5;
            this.lbxMOS.SelectedIndexChanged += new System.EventHandler(this.lbxMOS_SelectedIndexChanged);
            // 
            // lblMOS
            // 
            this.lblMOS.AutoSize = true;
            this.lblMOS.Location = new System.Drawing.Point(265, 11);
            this.lblMOS.Name = "lblMOS";
            this.lblMOS.Size = new System.Drawing.Size(39, 15);
            this.lblMOS.TabIndex = 6;
            this.lblMOS.Text = "Scales";
            // 
            // lblRoot
            // 
            this.lblRoot.AutoSize = true;
            this.lblRoot.Location = new System.Drawing.Point(12, 11);
            this.lblRoot.Name = "lblRoot";
            this.lblRoot.Size = new System.Drawing.Size(66, 15);
            this.lblRoot.TabIndex = 8;
            this.lblRoot.Text = "Select Root";
            // 
            // lbxRoot
            // 
            this.lbxRoot.FormattingEnabled = true;
            this.lbxRoot.ItemHeight = 15;
            this.lbxRoot.Items.AddRange(new object[] {
            "C",
            "Db",
            "C#",
            "D",
            "Eb",
            "D#",
            "E",
            "F",
            "Gb",
            "F#",
            "G",
            "Ab",
            "G#",
            "A",
            "Bb",
            "A#",
            "B"});
            this.lbxRoot.Location = new System.Drawing.Point(12, 44);
            this.lbxRoot.Name = "lbxRoot";
            this.lbxRoot.Size = new System.Drawing.Size(120, 394);
            this.lbxRoot.TabIndex = 7;
            this.lbxRoot.SelectedIndexChanged += new System.EventHandler(this.lbxRoot_SelectedIndexChanged);
            // 
            // lbxNotes
            // 
            this.lbxNotes.FormattingEnabled = true;
            this.lbxNotes.ItemHeight = 15;
            this.lbxNotes.Items.AddRange(new object[] {
            " "});
            this.lbxNotes.Location = new System.Drawing.Point(392, 45);
            this.lbxNotes.Name = "lbxNotes";
            this.lbxNotes.Size = new System.Drawing.Size(120, 394);
            this.lbxNotes.TabIndex = 9;
            // 
            // lblNotes
            // 
            this.lblNotes.AutoSize = true;
            this.lblNotes.Location = new System.Drawing.Point(392, 11);
            this.lblNotes.Name = "lblNotes";
            this.lblNotes.Size = new System.Drawing.Size(38, 15);
            this.lblNotes.TabIndex = 10;
            this.lblNotes.Text = "Notes";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.lblNotes);
            this.Controls.Add(this.lbxNotes);
            this.Controls.Add(this.lblRoot);
            this.Controls.Add(this.lbxRoot);
            this.Controls.Add(this.lblMOS);
            this.Controls.Add(this.lbxMOS);
            this.Controls.Add(this.lblGenerator);
            this.Controls.Add(this.lbxGenerator);
            this.Controls.Add(this.btnGenerateScales);
            this.Controls.Add(this.btnStop);
            this.Controls.Add(this.btnPlay);
            this.Name = "Form1";
            this.Text = "17 EDO MOS Generator";
            this.ResumeLayout(false);
            this.PerformLayout();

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