namespace Lab2.WinForms
{
    partial class MainForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            mainMenuStrip = new MenuStrip();
            Timer = new ToolStripMenuItem();
            Start = new ToolStripMenuItem();
            Stop = new ToolStripMenuItem();
            txtLondon = new TextBox();
            txtVladivostok = new TextBox();
            txtMoscow = new TextBox();
            labelMoskow = new Label();
            labelLondon = new Label();
            labelVladivostok = new Label();
            mainMenuStrip.SuspendLayout();
            SuspendLayout();
            // 
            // mainMenuStrip
            // 
            mainMenuStrip.BackColor = SystemColors.Control;
            mainMenuStrip.Items.AddRange(new ToolStripItem[] { Timer });
            resources.ApplyResources(mainMenuStrip, "mainMenuStrip");
            mainMenuStrip.Name = "mainMenuStrip";
            // 
            // Timer
            // 
            Timer.DropDownItems.AddRange(new ToolStripItem[] { Start, Stop });
            Timer.Name = "Timer";
            resources.ApplyResources(Timer, "Timer");
            // 
            // Start
            // 
            Start.Name = "Start";
            resources.ApplyResources(Start, "Start");
            Start.Click += Start_Click;
            // 
            // Stop
            // 
            Stop.Name = "Stop";
            resources.ApplyResources(Stop, "Stop");
            Stop.Click += Stop_Click;
            // 
            // txtLondon
            // 
            resources.ApplyResources(txtLondon, "txtLondon");
            txtLondon.Name = "txtLondon";
            txtLondon.ReadOnly = true;
            txtLondon.TabStop = false;
            // 
            // txtVladivostok
            // 
            resources.ApplyResources(txtVladivostok, "txtVladivostok");
            txtVladivostok.Name = "txtVladivostok";
            txtVladivostok.ReadOnly = true;
            txtVladivostok.TabStop = false;
            // 
            // txtMoscow
            // 
            txtMoscow.AcceptsReturn = true;
            resources.ApplyResources(txtMoscow, "txtMoscow");
            txtMoscow.Name = "txtMoscow";
            txtMoscow.ReadOnly = true;
            txtMoscow.TabStop = false;
            // 
            // labelMoskow
            // 
            resources.ApplyResources(labelMoskow, "labelMoskow");
            labelMoskow.Name = "labelMoskow";
            // 
            // labelLondon
            // 
            resources.ApplyResources(labelLondon, "labelLondon");
            labelLondon.Name = "labelLondon";
            // 
            // labelVladivostok
            // 
            resources.ApplyResources(labelVladivostok, "labelVladivostok");
            labelVladivostok.Name = "labelVladivostok";
            // 
            // MainForm
            // 
            resources.ApplyResources(this, "$this");
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            Controls.Add(labelVladivostok);
            Controls.Add(labelLondon);
            Controls.Add(labelMoskow);
            Controls.Add(txtVladivostok);
            Controls.Add(txtLondon);
            Controls.Add(txtMoscow);
            Controls.Add(mainMenuStrip);
            KeyPreview = true;
            MainMenuStrip = mainMenuStrip;
            Name = "MainForm";
            mainMenuStrip.ResumeLayout(false);
            mainMenuStrip.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip mainMenuStrip;
        private ToolStripMenuItem Timer;
        private ToolStripMenuItem Start;
        private ToolStripMenuItem Stop;
        private TextBox txtLondon;
        private TextBox txtVladivostok;
        private TextBox txtMoscow;
        private Label labelMoskow;
        private Label labelLondon;
        private Label labelVladivostok;
    }
}
