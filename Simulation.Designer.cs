namespace Fluid_Sim_0._5
{
    partial class Simulation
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
            this.components = new System.ComponentModel.Container();
            this.PauseSim_btn = new System.Windows.Forms.Button();
            this.EndSim_btn = new System.Windows.Forms.Button();
            this.SimulationClock = new System.Windows.Forms.Timer(this.components);
            this.GraphicsClock = new System.Windows.Forms.Timer(this.components);
            this.SuspendLayout();
            // 
            // PauseSim_btn
            // 
            this.PauseSim_btn.Location = new System.Drawing.Point(713, 12);
            this.PauseSim_btn.Name = "PauseSim_btn";
            this.PauseSim_btn.Size = new System.Drawing.Size(75, 23);
            this.PauseSim_btn.TabIndex = 0;
            this.PauseSim_btn.Text = "Pause";
            this.PauseSim_btn.UseVisualStyleBackColor = true;
            this.PauseSim_btn.Click += new System.EventHandler(this.PauseSim_btn_Click);
            // 
            // EndSim_btn
            // 
            this.EndSim_btn.Location = new System.Drawing.Point(713, 41);
            this.EndSim_btn.Name = "EndSim_btn";
            this.EndSim_btn.Size = new System.Drawing.Size(75, 23);
            this.EndSim_btn.TabIndex = 1;
            this.EndSim_btn.Text = "End";
            this.EndSim_btn.UseVisualStyleBackColor = true;
            this.EndSim_btn.Click += new System.EventHandler(this.EndSim_btn_Click);
            // 
            // Simulation
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.EndSim_btn);
            this.Controls.Add(this.PauseSim_btn);
            this.Name = "Simulation";
            this.Text = "Simulation";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button PauseSim_btn;
        private System.Windows.Forms.Button EndSim_btn;
        private System.Windows.Forms.Timer SimulationClock;
        private System.Windows.Forms.Timer GraphicsClock;
    }
}