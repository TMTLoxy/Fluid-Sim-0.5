namespace Fluid_Sim_0._5
{
    partial class MainMenu
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.StartSim_btn = new System.Windows.Forms.Button();
            this.pnl_SimulationPreview = new System.Windows.Forms.Panel();
            this.SuspendLayout();
            // 
            // StartSim_btn
            // 
            this.StartSim_btn.Location = new System.Drawing.Point(843, 603);
            this.StartSim_btn.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.StartSim_btn.Name = "StartSim_btn";
            this.StartSim_btn.Size = new System.Drawing.Size(344, 75);
            this.StartSim_btn.TabIndex = 0;
            this.StartSim_btn.Text = "Start Sim";
            this.StartSim_btn.UseVisualStyleBackColor = true;
            this.StartSim_btn.Click += new System.EventHandler(this.StartSim_btn_Click);
            // 
            // pnl_SimulationPreview
            // 
            this.pnl_SimulationPreview.Location = new System.Drawing.Point(12, 12);
            this.pnl_SimulationPreview.Name = "pnl_SimulationPreview";
            this.pnl_SimulationPreview.Size = new System.Drawing.Size(800, 445);
            this.pnl_SimulationPreview.TabIndex = 1;
            // 
            // MainMenu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(144F, 144F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(1200, 692);
            this.Controls.Add(this.pnl_SimulationPreview);
            this.Controls.Add(this.StartSim_btn);
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "MainMenu";
            this.Text = "MainMenu";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button StartSim_btn;
        private System.Windows.Forms.Panel pnl_SimulationPreview;
    }
}