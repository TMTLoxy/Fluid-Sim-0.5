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
            this.txb_FrameCount = new System.Windows.Forms.TextBox();
            this.txbD_SimulationFrameCount = new System.Windows.Forms.TextBox();
            this.txb_SimulationFrameCount = new System.Windows.Forms.TextBox();
            this.txb_GraphicsFrameCount = new System.Windows.Forms.TextBox();
            this.txbD_GraphicsFrameCount = new System.Windows.Forms.TextBox();
            this.cb_showParticles = new System.Windows.Forms.CheckBox();
            this.cb_showInfluence = new System.Windows.Forms.CheckBox();
            this.cb_showObjects = new System.Windows.Forms.CheckBox();
            this.rb_DisplayDensity = new System.Windows.Forms.RadioButton();
            this.rb_DisplayPressure = new System.Windows.Forms.RadioButton();
            this.rb_DisplaySpeed = new System.Windows.Forms.RadioButton();
            this.SuspendLayout();
            // 
            // PauseSim_btn
            // 
            this.PauseSim_btn.Location = new System.Drawing.Point(1653, 14);
            this.PauseSim_btn.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.PauseSim_btn.Name = "PauseSim_btn";
            this.PauseSim_btn.Size = new System.Drawing.Size(112, 35);
            this.PauseSim_btn.TabIndex = 0;
            this.PauseSim_btn.Text = "Pause";
            this.PauseSim_btn.UseVisualStyleBackColor = true;
            this.PauseSim_btn.Click += new System.EventHandler(this.PauseSim_btn_Click);
            // 
            // EndSim_btn
            // 
            this.EndSim_btn.Location = new System.Drawing.Point(1653, 59);
            this.EndSim_btn.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.EndSim_btn.Name = "EndSim_btn";
            this.EndSim_btn.Size = new System.Drawing.Size(112, 35);
            this.EndSim_btn.TabIndex = 1;
            this.EndSim_btn.Text = "End";
            this.EndSim_btn.UseVisualStyleBackColor = true;
            this.EndSim_btn.Click += new System.EventHandler(this.EndSim_btn_Click);
            // 
            // SimulationClock
            // 
            this.SimulationClock.Enabled = true;
            this.SimulationClock.Tick += new System.EventHandler(this.SimulationClock_Tick);
            // 
            // GraphicsClock
            // 
            this.GraphicsClock.Enabled = true;
            this.GraphicsClock.Tick += new System.EventHandler(this.GraphicsClock_Tick);
            // 
            // txb_FrameCount
            // 
            this.txb_FrameCount.BackColor = System.Drawing.SystemColors.Menu;
            this.txb_FrameCount.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txb_FrameCount.Location = new System.Drawing.Point(12, 12);
            this.txb_FrameCount.Name = "txb_FrameCount";
            this.txb_FrameCount.Size = new System.Drawing.Size(100, 19);
            this.txb_FrameCount.TabIndex = 2;
            this.txb_FrameCount.Text = "Frame Count:";
            // 
            // txbD_SimulationFrameCount
            // 
            this.txbD_SimulationFrameCount.Location = new System.Drawing.Point(100, 44);
            this.txbD_SimulationFrameCount.Name = "txbD_SimulationFrameCount";
            this.txbD_SimulationFrameCount.Size = new System.Drawing.Size(61, 26);
            this.txbD_SimulationFrameCount.TabIndex = 3;
            // 
            // txb_SimulationFrameCount
            // 
            this.txb_SimulationFrameCount.BackColor = System.Drawing.SystemColors.Menu;
            this.txb_SimulationFrameCount.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txb_SimulationFrameCount.Location = new System.Drawing.Point(12, 44);
            this.txb_SimulationFrameCount.Name = "txb_SimulationFrameCount";
            this.txb_SimulationFrameCount.Size = new System.Drawing.Size(82, 19);
            this.txb_SimulationFrameCount.TabIndex = 4;
            this.txb_SimulationFrameCount.Text = "Simulation";
            // 
            // txb_GraphicsFrameCount
            // 
            this.txb_GraphicsFrameCount.BackColor = System.Drawing.SystemColors.Menu;
            this.txb_GraphicsFrameCount.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txb_GraphicsFrameCount.Location = new System.Drawing.Point(12, 79);
            this.txb_GraphicsFrameCount.Name = "txb_GraphicsFrameCount";
            this.txb_GraphicsFrameCount.Size = new System.Drawing.Size(100, 19);
            this.txb_GraphicsFrameCount.TabIndex = 5;
            this.txb_GraphicsFrameCount.Text = "Graphics";
            // 
            // txbD_GraphicsFrameCount
            // 
            this.txbD_GraphicsFrameCount.Location = new System.Drawing.Point(100, 79);
            this.txbD_GraphicsFrameCount.Name = "txbD_GraphicsFrameCount";
            this.txbD_GraphicsFrameCount.Size = new System.Drawing.Size(61, 26);
            this.txbD_GraphicsFrameCount.TabIndex = 6;
            // 
            // cb_showParticles
            // 
            this.cb_showParticles.AutoSize = true;
            this.cb_showParticles.Location = new System.Drawing.Point(22, 111);
            this.cb_showParticles.Name = "cb_showParticles";
            this.cb_showParticles.Size = new System.Drawing.Size(139, 24);
            this.cb_showParticles.TabIndex = 7;
            this.cb_showParticles.Text = "Show Particles";
            this.cb_showParticles.UseVisualStyleBackColor = true;
            // 
            // cb_showInfluence
            // 
            this.cb_showInfluence.AutoSize = true;
            this.cb_showInfluence.Location = new System.Drawing.Point(22, 141);
            this.cb_showInfluence.Name = "cb_showInfluence";
            this.cb_showInfluence.Size = new System.Drawing.Size(149, 24);
            this.cb_showInfluence.TabIndex = 8;
            this.cb_showInfluence.Text = "Show Influence ";
            this.cb_showInfluence.UseVisualStyleBackColor = true;
            // 
            // cb_showObjects
            // 
            this.cb_showObjects.AutoSize = true;
            this.cb_showObjects.Checked = true;
            this.cb_showObjects.CheckState = System.Windows.Forms.CheckState.Checked;
            this.cb_showObjects.Location = new System.Drawing.Point(22, 171);
            this.cb_showObjects.Name = "cb_showObjects";
            this.cb_showObjects.Size = new System.Drawing.Size(133, 24);
            this.cb_showObjects.TabIndex = 9;
            this.cb_showObjects.Text = "Show Objects";
            this.cb_showObjects.UseVisualStyleBackColor = true;
            // 
            // rb_DisplayDensity
            // 
            this.rb_DisplayDensity.AutoSize = true;
            this.rb_DisplayDensity.Checked = true;
            this.rb_DisplayDensity.Location = new System.Drawing.Point(1666, 102);
            this.rb_DisplayDensity.Name = "rb_DisplayDensity";
            this.rb_DisplayDensity.Size = new System.Drawing.Size(87, 24);
            this.rb_DisplayDensity.TabIndex = 10;
            this.rb_DisplayDensity.TabStop = true;
            this.rb_DisplayDensity.Text = "Density";
            this.rb_DisplayDensity.UseVisualStyleBackColor = true;
            this.rb_DisplayDensity.CheckedChanged += new System.EventHandler(this.rb_DisplayDensity_CheckedChanged);
            // 
            // rb_DisplayPressure
            // 
            this.rb_DisplayPressure.AutoSize = true;
            this.rb_DisplayPressure.Location = new System.Drawing.Point(1668, 132);
            this.rb_DisplayPressure.Name = "rb_DisplayPressure";
            this.rb_DisplayPressure.Size = new System.Drawing.Size(97, 24);
            this.rb_DisplayPressure.TabIndex = 11;
            this.rb_DisplayPressure.Text = "Pressure";
            this.rb_DisplayPressure.UseVisualStyleBackColor = true;
            this.rb_DisplayPressure.CheckedChanged += new System.EventHandler(this.rb_DisplayPressure_CheckedChanged);
            // 
            // rb_DisplaySpeed
            // 
            this.rb_DisplaySpeed.AutoSize = true;
            this.rb_DisplaySpeed.Location = new System.Drawing.Point(1668, 162);
            this.rb_DisplaySpeed.Name = "rb_DisplaySpeed";
            this.rb_DisplaySpeed.Size = new System.Drawing.Size(81, 24);
            this.rb_DisplaySpeed.TabIndex = 12;
            this.rb_DisplaySpeed.Text = "Speed";
            this.rb_DisplaySpeed.UseVisualStyleBackColor = true;
            this.rb_DisplaySpeed.CheckedChanged += new System.EventHandler(this.rb_DisplaySpeed_CheckedChanged);
            // 
            // Simulation
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(144F, 144F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(1778, 944);
            this.Controls.Add(this.rb_DisplaySpeed);
            this.Controls.Add(this.rb_DisplayPressure);
            this.Controls.Add(this.rb_DisplayDensity);
            this.Controls.Add(this.cb_showObjects);
            this.Controls.Add(this.cb_showInfluence);
            this.Controls.Add(this.cb_showParticles);
            this.Controls.Add(this.txbD_GraphicsFrameCount);
            this.Controls.Add(this.txb_GraphicsFrameCount);
            this.Controls.Add(this.txb_SimulationFrameCount);
            this.Controls.Add(this.txbD_SimulationFrameCount);
            this.Controls.Add(this.txb_FrameCount);
            this.Controls.Add(this.EndSim_btn);
            this.Controls.Add(this.PauseSim_btn);
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "Simulation";
            this.Text = "Simulation";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.Simulation_KeyDown);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button PauseSim_btn;
        private System.Windows.Forms.Button EndSim_btn;
        private System.Windows.Forms.Timer SimulationClock;
        private System.Windows.Forms.Timer GraphicsClock;
        private System.Windows.Forms.TextBox txb_FrameCount;
        private System.Windows.Forms.TextBox txbD_SimulationFrameCount;
        private System.Windows.Forms.TextBox txb_SimulationFrameCount;
        private System.Windows.Forms.TextBox txb_GraphicsFrameCount;
        private System.Windows.Forms.TextBox txbD_GraphicsFrameCount;
        private System.Windows.Forms.CheckBox cb_showParticles;
        private System.Windows.Forms.CheckBox cb_showInfluence;
        private System.Windows.Forms.CheckBox cb_showObjects;
        private System.Windows.Forms.RadioButton rb_DisplayDensity;
        private System.Windows.Forms.RadioButton rb_DisplayPressure;
        private System.Windows.Forms.RadioButton rb_DisplaySpeed;
    }
}