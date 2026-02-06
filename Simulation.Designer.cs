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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Simulation));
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
            resources.ApplyResources(this.PauseSim_btn, "PauseSim_btn");
            this.PauseSim_btn.Name = "PauseSim_btn";
            this.PauseSim_btn.UseVisualStyleBackColor = true;
            this.PauseSim_btn.Click += new System.EventHandler(this.PauseSim_btn_Click);
            // 
            // EndSim_btn
            // 
            resources.ApplyResources(this.EndSim_btn, "EndSim_btn");
            this.EndSim_btn.Name = "EndSim_btn";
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
            resources.ApplyResources(this.txb_FrameCount, "txb_FrameCount");
            this.txb_FrameCount.Name = "txb_FrameCount";
            // 
            // txbD_SimulationFrameCount
            // 
            resources.ApplyResources(this.txbD_SimulationFrameCount, "txbD_SimulationFrameCount");
            this.txbD_SimulationFrameCount.Name = "txbD_SimulationFrameCount";
            // 
            // txb_SimulationFrameCount
            // 
            this.txb_SimulationFrameCount.BackColor = System.Drawing.SystemColors.Menu;
            this.txb_SimulationFrameCount.BorderStyle = System.Windows.Forms.BorderStyle.None;
            resources.ApplyResources(this.txb_SimulationFrameCount, "txb_SimulationFrameCount");
            this.txb_SimulationFrameCount.Name = "txb_SimulationFrameCount";
            // 
            // txb_GraphicsFrameCount
            // 
            this.txb_GraphicsFrameCount.BackColor = System.Drawing.SystemColors.Menu;
            this.txb_GraphicsFrameCount.BorderStyle = System.Windows.Forms.BorderStyle.None;
            resources.ApplyResources(this.txb_GraphicsFrameCount, "txb_GraphicsFrameCount");
            this.txb_GraphicsFrameCount.Name = "txb_GraphicsFrameCount";
            // 
            // txbD_GraphicsFrameCount
            // 
            resources.ApplyResources(this.txbD_GraphicsFrameCount, "txbD_GraphicsFrameCount");
            this.txbD_GraphicsFrameCount.Name = "txbD_GraphicsFrameCount";
            // 
            // cb_showParticles
            // 
            resources.ApplyResources(this.cb_showParticles, "cb_showParticles");
            this.cb_showParticles.Name = "cb_showParticles";
            this.cb_showParticles.UseVisualStyleBackColor = true;
            // 
            // cb_showInfluence
            // 
            resources.ApplyResources(this.cb_showInfluence, "cb_showInfluence");
            this.cb_showInfluence.Name = "cb_showInfluence";
            this.cb_showInfluence.UseVisualStyleBackColor = true;
            // 
            // cb_showObjects
            // 
            resources.ApplyResources(this.cb_showObjects, "cb_showObjects");
            this.cb_showObjects.Checked = true;
            this.cb_showObjects.CheckState = System.Windows.Forms.CheckState.Checked;
            this.cb_showObjects.Name = "cb_showObjects";
            this.cb_showObjects.UseVisualStyleBackColor = true;
            // 
            // rb_DisplayDensity
            // 
            resources.ApplyResources(this.rb_DisplayDensity, "rb_DisplayDensity");
            this.rb_DisplayDensity.Checked = true;
            this.rb_DisplayDensity.Name = "rb_DisplayDensity";
            this.rb_DisplayDensity.TabStop = true;
            this.rb_DisplayDensity.UseVisualStyleBackColor = true;
            this.rb_DisplayDensity.CheckedChanged += new System.EventHandler(this.rb_DisplayDensity_CheckedChanged);
            // 
            // rb_DisplayPressure
            // 
            resources.ApplyResources(this.rb_DisplayPressure, "rb_DisplayPressure");
            this.rb_DisplayPressure.Name = "rb_DisplayPressure";
            this.rb_DisplayPressure.UseVisualStyleBackColor = true;
            this.rb_DisplayPressure.CheckedChanged += new System.EventHandler(this.rb_DisplayPressure_CheckedChanged);
            // 
            // rb_DisplaySpeed
            // 
            resources.ApplyResources(this.rb_DisplaySpeed, "rb_DisplaySpeed");
            this.rb_DisplaySpeed.Name = "rb_DisplaySpeed";
            this.rb_DisplaySpeed.UseVisualStyleBackColor = true;
            this.rb_DisplaySpeed.CheckedChanged += new System.EventHandler(this.rb_DisplaySpeed_CheckedChanged);
            // 
            // Simulation
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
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
            this.Name = "Simulation";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Simulation_FormClosing);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.Simulation_KeyDown);
            this.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Simulation_MouseDown);
            this.MouseMove += new System.Windows.Forms.MouseEventHandler(this.Simulation_MouseMove);
            this.MouseUp += new System.Windows.Forms.MouseEventHandler(this.Simulation_MouseUp);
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