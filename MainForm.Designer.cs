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
            mainMenuStrip.SuspendLayout();
            SuspendLayout();
            // 
            // mainMenuStrip
            // 
            resources.ApplyResources(mainMenuStrip, "mainMenuStrip");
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
            // 
            // Stop
            // 
            resources.ApplyResources(Stop, "Stop");
            Stop.Name = "Stop";
            // 
            // MainForm
            // 
            resources.ApplyResources(this, "$this");
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(mainMenuStrip);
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
    }
}
