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
            textVladivostok = new TextBox();
            textMoscow = new TextBox();
            labelMoskow = new Label();
            labelLondon = new Label();
            labelVladivostok = new Label();
            mainMenuStrip.SuspendLayout();
            SuspendLayout();
            // 
            // mainMenuStrip
            // 
            resources.ApplyResources(mainMenuStrip, "mainMenuStrip");
            mainMenuStrip.BackColor = SystemColors.Control;
            mainMenuStrip.Items.AddRange(new ToolStripItem[] { Timer });
            mainMenuStrip.Name = "mainMenuStrip";
            // 
            // Timer
            // 
            resources.ApplyResources(Timer, "Timer");
            Timer.DropDownItems.AddRange(new ToolStripItem[] { Start, Stop });
            Timer.Name = "Timer";
            // 
            // Start
            // 
            resources.ApplyResources(Start, "Start");
            Start.Name = "Start";
            Start.Click += Start_Click;
            // 
            // Stop
            // 
            resources.ApplyResources(Stop, "Stop");
            Stop.Name = "Stop";
            Stop.Click += Stop_Click;
            // 
            // txtLondon
            // 
            resources.ApplyResources(txtLondon, "txtLondon");
            txtLondon.Name = "txtLondon";
            txtLondon.ReadOnly = true;
            txtLondon.TabStop = false;
            // 
            // textVladivostok
            // 
            resources.ApplyResources(textVladivostok, "textVladivostok");
            textVladivostok.Name = "textVladivostok";
            textVladivostok.ReadOnly = true;
            textVladivostok.TabStop = false;
            // 
            // textMoscow
            // 
            textMoscow.AcceptsReturn = true;
            resources.ApplyResources(textMoscow, "textMoscow");
            textMoscow.Name = "textMoscow";
            textMoscow.ReadOnly = true;
            textMoscow.TabStop = false;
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
            Controls.Add(textVladivostok);
            Controls.Add(txtLondon);
            Controls.Add(textMoscow);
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
        private TextBox textVladivostok;
        private TextBox textMoscow;
        private Label labelMoskow;
        private Label labelLondon;
        private Label labelVladivostok;
    }
}
