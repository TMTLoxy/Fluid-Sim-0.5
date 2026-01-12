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
            this.components = new System.ComponentModel.Container();
            this.StartSim_btn = new System.Windows.Forms.Button();
            this.pnl_SimulationPreview = new System.Windows.Forms.Panel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.txbR_GraphicsResolution = new System.Windows.Forms.TextBox();
            this.tkb_GraphicsResolution = new System.Windows.Forms.TrackBar();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.txbR_GraphicsSmoothingRadius = new System.Windows.Forms.TextBox();
            this.tkb_GraphicsSmoothingRadius = new System.Windows.Forms.TrackBar();
            this.txb_GraphicsSmoothingRadius = new System.Windows.Forms.TextBox();
            this.txbR_GraphicsRefreshRate = new System.Windows.Forms.TextBox();
            this.tkb_GraphicsRefreshRate = new System.Windows.Forms.TrackBar();
            this.txb_GraphicsRefreshRate = new System.Windows.Forms.TextBox();
            this.txbR_SimRefreshRate = new System.Windows.Forms.TextBox();
            this.tkb_SimRefreshRate = new System.Windows.Forms.TrackBar();
            this.txb_SimRefreshRate = new System.Windows.Forms.TextBox();
            this.txbR_SmoothingRadius = new System.Windows.Forms.TextBox();
            this.tkb_SmoothingRadius = new System.Windows.Forms.TrackBar();
            this.txb_SmoothingRadius = new System.Windows.Forms.TextBox();
            this.cb_AutoParticleMass = new System.Windows.Forms.CheckBox();
            this.txbR_ParticleMass = new System.Windows.Forms.TextBox();
            this.tkb_ParticleMass = new System.Windows.Forms.TrackBar();
            this.txb_ParticleMass = new System.Windows.Forms.TextBox();
            this.txbR_ViscosityMultiplier = new System.Windows.Forms.TextBox();
            this.tkb_ViscosityMultiplier = new System.Windows.Forms.TrackBar();
            this.txb_ViscosityMultiplier = new System.Windows.Forms.TextBox();
            this.txbR_RestDensity = new System.Windows.Forms.TextBox();
            this.tkb_RestDensity = new System.Windows.Forms.TrackBar();
            this.txb_RestDensity = new System.Windows.Forms.TextBox();
            this.txbR_SOS = new System.Windows.Forms.TextBox();
            this.tkb_SOS = new System.Windows.Forms.TrackBar();
            this.txb_SOS = new System.Windows.Forms.TextBox();
            this.txbR_Gravity = new System.Windows.Forms.TextBox();
            this.tkb_Gravity = new System.Windows.Forms.TrackBar();
            this.txb_Gravity = new System.Windows.Forms.TextBox();
            this.txbR_ParticleCount = new System.Windows.Forms.TextBox();
            this.txb_ParticleCount = new System.Windows.Forms.TextBox();
            this.tt_ParticleCount = new System.Windows.Forms.ToolTip(this.components);
            this.tt_ParticleMass = new System.Windows.Forms.ToolTip(this.components);
            this.tt_Gravity = new System.Windows.Forms.ToolTip(this.components);
            this.tt_SOS = new System.Windows.Forms.ToolTip(this.components);
            this.tt_RestDensity = new System.Windows.Forms.ToolTip(this.components);
            this.tt_ViscosityMultiplier = new System.Windows.Forms.ToolTip(this.components);
            this.tt_SmoothingRadius = new System.Windows.Forms.ToolTip(this.components);
            this.tt_SimRefreshRate = new System.Windows.Forms.ToolTip(this.components);
            this.tt_GraphicsSmoothingRadius = new System.Windows.Forms.ToolTip(this.components);
            this.tt_GraphicsRefreshRate = new System.Windows.Forms.ToolTip(this.components);
            this.tt_GraphicsResolution = new System.Windows.Forms.ToolTip(this.components);
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tkb_GraphicsResolution)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tkb_GraphicsSmoothingRadius)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tkb_GraphicsRefreshRate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tkb_SimRefreshRate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tkb_SmoothingRadius)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tkb_ParticleMass)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tkb_ViscosityMultiplier)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tkb_RestDensity)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tkb_SOS)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tkb_Gravity)).BeginInit();
            this.SuspendLayout();
            // 
            // StartSim_btn
            // 
            this.StartSim_btn.Location = new System.Drawing.Point(4, 589);
            this.StartSim_btn.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.StartSim_btn.Name = "StartSim_btn";
            this.StartSim_btn.Size = new System.Drawing.Size(368, 75);
            this.StartSim_btn.TabIndex = 0;
            this.StartSim_btn.Text = "Start Sim";
            this.StartSim_btn.UseVisualStyleBackColor = true;
            this.StartSim_btn.Click += new System.EventHandler(this.StartSim_btn_Click);
            // 
            // pnl_SimulationPreview
            // 
            this.pnl_SimulationPreview.Location = new System.Drawing.Point(12, 4);
            this.pnl_SimulationPreview.Name = "pnl_SimulationPreview";
            this.pnl_SimulationPreview.Size = new System.Drawing.Size(800, 445);
            this.pnl_SimulationPreview.TabIndex = 1;
            // 
            // panel1
            // 
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.txbR_GraphicsResolution);
            this.panel1.Controls.Add(this.tkb_GraphicsResolution);
            this.panel1.Controls.Add(this.textBox1);
            this.panel1.Controls.Add(this.txbR_GraphicsSmoothingRadius);
            this.panel1.Controls.Add(this.tkb_GraphicsSmoothingRadius);
            this.panel1.Controls.Add(this.txb_GraphicsSmoothingRadius);
            this.panel1.Controls.Add(this.txbR_GraphicsRefreshRate);
            this.panel1.Controls.Add(this.tkb_GraphicsRefreshRate);
            this.panel1.Controls.Add(this.txb_GraphicsRefreshRate);
            this.panel1.Controls.Add(this.txbR_SimRefreshRate);
            this.panel1.Controls.Add(this.tkb_SimRefreshRate);
            this.panel1.Controls.Add(this.txb_SimRefreshRate);
            this.panel1.Controls.Add(this.txbR_SmoothingRadius);
            this.panel1.Controls.Add(this.tkb_SmoothingRadius);
            this.panel1.Controls.Add(this.txb_SmoothingRadius);
            this.panel1.Controls.Add(this.cb_AutoParticleMass);
            this.panel1.Controls.Add(this.txbR_ParticleMass);
            this.panel1.Controls.Add(this.tkb_ParticleMass);
            this.panel1.Controls.Add(this.txb_ParticleMass);
            this.panel1.Controls.Add(this.txbR_ViscosityMultiplier);
            this.panel1.Controls.Add(this.tkb_ViscosityMultiplier);
            this.panel1.Controls.Add(this.txb_ViscosityMultiplier);
            this.panel1.Controls.Add(this.txbR_RestDensity);
            this.panel1.Controls.Add(this.tkb_RestDensity);
            this.panel1.Controls.Add(this.txb_RestDensity);
            this.panel1.Controls.Add(this.txbR_SOS);
            this.panel1.Controls.Add(this.tkb_SOS);
            this.panel1.Controls.Add(this.txb_SOS);
            this.panel1.Controls.Add(this.txbR_Gravity);
            this.panel1.Controls.Add(this.tkb_Gravity);
            this.panel1.Controls.Add(this.txb_Gravity);
            this.panel1.Controls.Add(this.txbR_ParticleCount);
            this.panel1.Controls.Add(this.txb_ParticleCount);
            this.panel1.Controls.Add(this.StartSim_btn);
            this.panel1.Location = new System.Drawing.Point(818, 4);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(378, 682);
            this.panel1.TabIndex = 2;
            // 
            // txbR_GraphicsResolution
            // 
            this.txbR_GraphicsResolution.BackColor = System.Drawing.SystemColors.Window;
            this.txbR_GraphicsResolution.Location = new System.Drawing.Point(307, 403);
            this.txbR_GraphicsResolution.Name = "txbR_GraphicsResolution";
            this.txbR_GraphicsResolution.Size = new System.Drawing.Size(62, 26);
            this.txbR_GraphicsResolution.TabIndex = 34;
            this.txbR_GraphicsResolution.TextChanged += new System.EventHandler(this.txbR_GraphicsResolution_TextChanged);
            // 
            // tkb_GraphicsResolution
            // 
            this.tkb_GraphicsResolution.AutoSize = false;
            this.tkb_GraphicsResolution.Location = new System.Drawing.Point(131, 403);
            this.tkb_GraphicsResolution.Maximum = 4;
            this.tkb_GraphicsResolution.Name = "tkb_GraphicsResolution";
            this.tkb_GraphicsResolution.Size = new System.Drawing.Size(170, 30);
            this.tkb_GraphicsResolution.TabIndex = 33;
            this.tkb_GraphicsResolution.TickFrequency = 0;
            this.tkb_GraphicsResolution.Scroll += new System.EventHandler(this.tkb_GraphicsResolution_Scroll);
            // 
            // textBox1
            // 
            this.textBox1.BackColor = System.Drawing.SystemColors.Menu;
            this.textBox1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBox1.Location = new System.Drawing.Point(13, 403);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(109, 19);
            this.textBox1.TabIndex = 32;
            this.textBox1.Text = "Resolution";
            // 
            // txbR_GraphicsSmoothingRadius
            // 
            this.txbR_GraphicsSmoothingRadius.BackColor = System.Drawing.SystemColors.Window;
            this.txbR_GraphicsSmoothingRadius.Location = new System.Drawing.Point(307, 332);
            this.txbR_GraphicsSmoothingRadius.Name = "txbR_GraphicsSmoothingRadius";
            this.txbR_GraphicsSmoothingRadius.Size = new System.Drawing.Size(62, 26);
            this.txbR_GraphicsSmoothingRadius.TabIndex = 31;
            this.txbR_GraphicsSmoothingRadius.TextChanged += new System.EventHandler(this.txbR_GraphicsSmoothingRadius_TextChanged);
            // 
            // tkb_GraphicsSmoothingRadius
            // 
            this.tkb_GraphicsSmoothingRadius.AutoSize = false;
            this.tkb_GraphicsSmoothingRadius.Location = new System.Drawing.Point(131, 332);
            this.tkb_GraphicsSmoothingRadius.Maximum = 1000;
            this.tkb_GraphicsSmoothingRadius.Name = "tkb_GraphicsSmoothingRadius";
            this.tkb_GraphicsSmoothingRadius.Size = new System.Drawing.Size(170, 30);
            this.tkb_GraphicsSmoothingRadius.TabIndex = 30;
            this.tkb_GraphicsSmoothingRadius.TickFrequency = 0;
            this.tkb_GraphicsSmoothingRadius.Scroll += new System.EventHandler(this.tkb_GraphicsSmoothingRadius_Scroll);
            // 
            // txb_GraphicsSmoothingRadius
            // 
            this.txb_GraphicsSmoothingRadius.BackColor = System.Drawing.SystemColors.Menu;
            this.txb_GraphicsSmoothingRadius.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txb_GraphicsSmoothingRadius.Location = new System.Drawing.Point(-1, 332);
            this.txb_GraphicsSmoothingRadius.Multiline = true;
            this.txb_GraphicsSmoothingRadius.Name = "txb_GraphicsSmoothingRadius";
            this.txb_GraphicsSmoothingRadius.Size = new System.Drawing.Size(138, 26);
            this.txb_GraphicsSmoothingRadius.TabIndex = 29;
            this.txb_GraphicsSmoothingRadius.Text = "Smoothing Radius";
            // 
            // txbR_GraphicsRefreshRate
            // 
            this.txbR_GraphicsRefreshRate.BackColor = System.Drawing.SystemColors.Window;
            this.txbR_GraphicsRefreshRate.Location = new System.Drawing.Point(307, 368);
            this.txbR_GraphicsRefreshRate.Name = "txbR_GraphicsRefreshRate";
            this.txbR_GraphicsRefreshRate.Size = new System.Drawing.Size(62, 26);
            this.txbR_GraphicsRefreshRate.TabIndex = 28;
            this.txbR_GraphicsRefreshRate.TextChanged += new System.EventHandler(this.txbR_GraphicsRefreshRate_TextChanged);
            // 
            // tkb_GraphicsRefreshRate
            // 
            this.tkb_GraphicsRefreshRate.AutoSize = false;
            this.tkb_GraphicsRefreshRate.Location = new System.Drawing.Point(131, 368);
            this.tkb_GraphicsRefreshRate.Maximum = 1000;
            this.tkb_GraphicsRefreshRate.Name = "tkb_GraphicsRefreshRate";
            this.tkb_GraphicsRefreshRate.Size = new System.Drawing.Size(170, 30);
            this.tkb_GraphicsRefreshRate.TabIndex = 27;
            this.tkb_GraphicsRefreshRate.TickFrequency = 0;
            this.tkb_GraphicsRefreshRate.Scroll += new System.EventHandler(this.tkb_GraphicsRefreshRate_Scroll);
            // 
            // txb_GraphicsRefreshRate
            // 
            this.txb_GraphicsRefreshRate.BackColor = System.Drawing.SystemColors.Menu;
            this.txb_GraphicsRefreshRate.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txb_GraphicsRefreshRate.Location = new System.Drawing.Point(13, 368);
            this.txb_GraphicsRefreshRate.Name = "txb_GraphicsRefreshRate";
            this.txb_GraphicsRefreshRate.Size = new System.Drawing.Size(109, 19);
            this.txb_GraphicsRefreshRate.TabIndex = 26;
            this.txb_GraphicsRefreshRate.Text = "Refresh Rate";
            // 
            // txbR_SimRefreshRate
            // 
            this.txbR_SimRefreshRate.BackColor = System.Drawing.SystemColors.Window;
            this.txbR_SimRefreshRate.Location = new System.Drawing.Point(307, 273);
            this.txbR_SimRefreshRate.Name = "txbR_SimRefreshRate";
            this.txbR_SimRefreshRate.Size = new System.Drawing.Size(62, 26);
            this.txbR_SimRefreshRate.TabIndex = 25;
            this.txbR_SimRefreshRate.TextChanged += new System.EventHandler(this.txbR_SimRefreshRate_TextChanged);
            // 
            // tkb_SimRefreshRate
            // 
            this.tkb_SimRefreshRate.AutoSize = false;
            this.tkb_SimRefreshRate.Location = new System.Drawing.Point(131, 273);
            this.tkb_SimRefreshRate.Maximum = 1000;
            this.tkb_SimRefreshRate.Name = "tkb_SimRefreshRate";
            this.tkb_SimRefreshRate.Size = new System.Drawing.Size(170, 30);
            this.tkb_SimRefreshRate.TabIndex = 24;
            this.tkb_SimRefreshRate.TickFrequency = 0;
            this.tkb_SimRefreshRate.Scroll += new System.EventHandler(this.tkb_SimRefreshRate_Scroll);
            // 
            // txb_SimRefreshRate
            // 
            this.txb_SimRefreshRate.BackColor = System.Drawing.SystemColors.Menu;
            this.txb_SimRefreshRate.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txb_SimRefreshRate.Location = new System.Drawing.Point(3, 273);
            this.txb_SimRefreshRate.Name = "txb_SimRefreshRate";
            this.txb_SimRefreshRate.Size = new System.Drawing.Size(139, 19);
            this.txb_SimRefreshRate.TabIndex = 23;
            this.txb_SimRefreshRate.Text = "Sim Refresh Rate";
            // 
            // txbR_SmoothingRadius
            // 
            this.txbR_SmoothingRadius.BackColor = System.Drawing.SystemColors.Window;
            this.txbR_SmoothingRadius.Location = new System.Drawing.Point(307, 237);
            this.txbR_SmoothingRadius.Name = "txbR_SmoothingRadius";
            this.txbR_SmoothingRadius.Size = new System.Drawing.Size(62, 26);
            this.txbR_SmoothingRadius.TabIndex = 22;
            this.txbR_SmoothingRadius.TextChanged += new System.EventHandler(this.txbR_SmoothingRadius_TextChanged);
            // 
            // tkb_SmoothingRadius
            // 
            this.tkb_SmoothingRadius.AutoSize = false;
            this.tkb_SmoothingRadius.Location = new System.Drawing.Point(131, 237);
            this.tkb_SmoothingRadius.Maximum = 1000;
            this.tkb_SmoothingRadius.Name = "tkb_SmoothingRadius";
            this.tkb_SmoothingRadius.Size = new System.Drawing.Size(170, 30);
            this.tkb_SmoothingRadius.TabIndex = 21;
            this.tkb_SmoothingRadius.TickFrequency = 0;
            this.tkb_SmoothingRadius.Scroll += new System.EventHandler(this.tkb_SmoothingRadius_Scroll);
            // 
            // txb_SmoothingRadius
            // 
            this.txb_SmoothingRadius.BackColor = System.Drawing.SystemColors.Menu;
            this.txb_SmoothingRadius.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txb_SmoothingRadius.Location = new System.Drawing.Point(-2, 237);
            this.txb_SmoothingRadius.Name = "txb_SmoothingRadius";
            this.txb_SmoothingRadius.Size = new System.Drawing.Size(139, 19);
            this.txb_SmoothingRadius.TabIndex = 20;
            this.txb_SmoothingRadius.Text = "Smoothing Radius";
            // 
            // cb_AutoParticleMass
            // 
            this.cb_AutoParticleMass.AutoSize = true;
            this.cb_AutoParticleMass.Location = new System.Drawing.Point(44, 57);
            this.cb_AutoParticleMass.Name = "cb_AutoParticleMass";
            this.cb_AutoParticleMass.Size = new System.Drawing.Size(69, 24);
            this.cb_AutoParticleMass.TabIndex = 19;
            this.cb_AutoParticleMass.Text = "Auto";
            this.cb_AutoParticleMass.UseVisualStyleBackColor = true;
            this.cb_AutoParticleMass.CheckedChanged += new System.EventHandler(this.cb_AutoParticleMass_CheckedChanged);
            // 
            // txbR_ParticleMass
            // 
            this.txbR_ParticleMass.BackColor = System.Drawing.SystemColors.Window;
            this.txbR_ParticleMass.Location = new System.Drawing.Point(307, 32);
            this.txbR_ParticleMass.Name = "txbR_ParticleMass";
            this.txbR_ParticleMass.Size = new System.Drawing.Size(62, 26);
            this.txbR_ParticleMass.TabIndex = 18;
            this.txbR_ParticleMass.TextChanged += new System.EventHandler(this.txbR_ParticleMass_TextChanged);
            this.txbR_ParticleMass.Enter += new System.EventHandler(this.txbR_ParticleMass_Enter);
            // 
            // tkb_ParticleMass
            // 
            this.tkb_ParticleMass.AutoSize = false;
            this.tkb_ParticleMass.Location = new System.Drawing.Point(131, 32);
            this.tkb_ParticleMass.Maximum = 1000;
            this.tkb_ParticleMass.Name = "tkb_ParticleMass";
            this.tkb_ParticleMass.Size = new System.Drawing.Size(170, 30);
            this.tkb_ParticleMass.TabIndex = 17;
            this.tkb_ParticleMass.TickFrequency = 0;
            this.tkb_ParticleMass.Scroll += new System.EventHandler(this.tkb_ParticleMass_Scroll);
            // 
            // txb_ParticleMass
            // 
            this.txb_ParticleMass.BackColor = System.Drawing.SystemColors.Menu;
            this.txb_ParticleMass.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txb_ParticleMass.Location = new System.Drawing.Point(13, 32);
            this.txb_ParticleMass.Name = "txb_ParticleMass";
            this.txb_ParticleMass.Size = new System.Drawing.Size(100, 19);
            this.txb_ParticleMass.TabIndex = 16;
            this.txb_ParticleMass.Text = "Particle Mass";
            // 
            // txbR_ViscosityMultiplier
            // 
            this.txbR_ViscosityMultiplier.BackColor = System.Drawing.SystemColors.Window;
            this.txbR_ViscosityMultiplier.Location = new System.Drawing.Point(307, 201);
            this.txbR_ViscosityMultiplier.Name = "txbR_ViscosityMultiplier";
            this.txbR_ViscosityMultiplier.Size = new System.Drawing.Size(62, 26);
            this.txbR_ViscosityMultiplier.TabIndex = 15;
            this.txbR_ViscosityMultiplier.TextChanged += new System.EventHandler(this.txbR_ViscosityMultiplier_TextChanged);
            // 
            // tkb_ViscosityMultiplier
            // 
            this.tkb_ViscosityMultiplier.AutoSize = false;
            this.tkb_ViscosityMultiplier.Location = new System.Drawing.Point(131, 201);
            this.tkb_ViscosityMultiplier.Maximum = 1000;
            this.tkb_ViscosityMultiplier.Name = "tkb_ViscosityMultiplier";
            this.tkb_ViscosityMultiplier.Size = new System.Drawing.Size(170, 30);
            this.tkb_ViscosityMultiplier.TabIndex = 14;
            this.tkb_ViscosityMultiplier.TickFrequency = 0;
            this.tkb_ViscosityMultiplier.Scroll += new System.EventHandler(this.tkb_ViscosityMultiplier_Scroll);
            // 
            // txb_ViscosityMultiplier
            // 
            this.txb_ViscosityMultiplier.BackColor = System.Drawing.SystemColors.Menu;
            this.txb_ViscosityMultiplier.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txb_ViscosityMultiplier.Location = new System.Drawing.Point(3, 201);
            this.txb_ViscosityMultiplier.Name = "txb_ViscosityMultiplier";
            this.txb_ViscosityMultiplier.Size = new System.Drawing.Size(132, 19);
            this.txb_ViscosityMultiplier.TabIndex = 13;
            this.txb_ViscosityMultiplier.Text = "Viscosity Multiplier";
            // 
            // txbR_RestDensity
            // 
            this.txbR_RestDensity.BackColor = System.Drawing.SystemColors.Window;
            this.txbR_RestDensity.Location = new System.Drawing.Point(307, 165);
            this.txbR_RestDensity.Name = "txbR_RestDensity";
            this.txbR_RestDensity.Size = new System.Drawing.Size(62, 26);
            this.txbR_RestDensity.TabIndex = 12;
            this.txbR_RestDensity.TextChanged += new System.EventHandler(this.txbR_RestDensity_TextChanged);
            // 
            // tkb_RestDensity
            // 
            this.tkb_RestDensity.AutoSize = false;
            this.tkb_RestDensity.Location = new System.Drawing.Point(131, 165);
            this.tkb_RestDensity.Maximum = 1000;
            this.tkb_RestDensity.Name = "tkb_RestDensity";
            this.tkb_RestDensity.Size = new System.Drawing.Size(170, 30);
            this.tkb_RestDensity.TabIndex = 11;
            this.tkb_RestDensity.TickFrequency = 0;
            this.tkb_RestDensity.Scroll += new System.EventHandler(this.tkb_RestDensity_Scroll);
            // 
            // txb_RestDensity
            // 
            this.txb_RestDensity.BackColor = System.Drawing.SystemColors.Menu;
            this.txb_RestDensity.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txb_RestDensity.Location = new System.Drawing.Point(13, 165);
            this.txb_RestDensity.Name = "txb_RestDensity";
            this.txb_RestDensity.Size = new System.Drawing.Size(124, 19);
            this.txb_RestDensity.TabIndex = 10;
            this.txb_RestDensity.Text = "Rest Density";
            // 
            // txbR_SOS
            // 
            this.txbR_SOS.BackColor = System.Drawing.SystemColors.Window;
            this.txbR_SOS.Location = new System.Drawing.Point(307, 129);
            this.txbR_SOS.Name = "txbR_SOS";
            this.txbR_SOS.Size = new System.Drawing.Size(62, 26);
            this.txbR_SOS.TabIndex = 9;
            this.txbR_SOS.TextChanged += new System.EventHandler(this.txbR_SOS_TextChanged);
            // 
            // tkb_SOS
            // 
            this.tkb_SOS.AutoSize = false;
            this.tkb_SOS.Location = new System.Drawing.Point(131, 129);
            this.tkb_SOS.Maximum = 1000;
            this.tkb_SOS.Name = "tkb_SOS";
            this.tkb_SOS.Size = new System.Drawing.Size(170, 30);
            this.tkb_SOS.TabIndex = 8;
            this.tkb_SOS.TickFrequency = 0;
            this.tkb_SOS.Scroll += new System.EventHandler(this.tkb_SOS_Scroll);
            // 
            // txb_SOS
            // 
            this.txb_SOS.BackColor = System.Drawing.SystemColors.Menu;
            this.txb_SOS.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txb_SOS.Location = new System.Drawing.Point(13, 131);
            this.txb_SOS.Name = "txb_SOS";
            this.txb_SOS.Size = new System.Drawing.Size(124, 19);
            this.txb_SOS.TabIndex = 7;
            this.txb_SOS.Text = "Speed Of Sound";
            // 
            // txbR_Gravity
            // 
            this.txbR_Gravity.BackColor = System.Drawing.SystemColors.Window;
            this.txbR_Gravity.Location = new System.Drawing.Point(307, 93);
            this.txbR_Gravity.Name = "txbR_Gravity";
            this.txbR_Gravity.Size = new System.Drawing.Size(62, 26);
            this.txbR_Gravity.TabIndex = 6;
            this.txbR_Gravity.TextChanged += new System.EventHandler(this.txbR_Gravity_TextChanged);
            // 
            // tkb_Gravity
            // 
            this.tkb_Gravity.AutoSize = false;
            this.tkb_Gravity.Location = new System.Drawing.Point(131, 93);
            this.tkb_Gravity.Maximum = 1000;
            this.tkb_Gravity.Name = "tkb_Gravity";
            this.tkb_Gravity.Size = new System.Drawing.Size(170, 30);
            this.tkb_Gravity.TabIndex = 5;
            this.tkb_Gravity.TickFrequency = 0;
            this.tkb_Gravity.Scroll += new System.EventHandler(this.tkb_Gravity_Scroll);
            // 
            // txb_Gravity
            // 
            this.txb_Gravity.BackColor = System.Drawing.SystemColors.Menu;
            this.txb_Gravity.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txb_Gravity.Location = new System.Drawing.Point(13, 96);
            this.txb_Gravity.Name = "txb_Gravity";
            this.txb_Gravity.Size = new System.Drawing.Size(63, 19);
            this.txb_Gravity.TabIndex = 4;
            this.txb_Gravity.Text = "Gravity";
            // 
            // txbR_ParticleCount
            // 
            this.txbR_ParticleCount.Location = new System.Drawing.Point(131, 4);
            this.txbR_ParticleCount.Name = "txbR_ParticleCount";
            this.txbR_ParticleCount.Size = new System.Drawing.Size(100, 26);
            this.txbR_ParticleCount.TabIndex = 3;
            // 
            // txb_ParticleCount
            // 
            this.txb_ParticleCount.BackColor = System.Drawing.SystemColors.Menu;
            this.txb_ParticleCount.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txb_ParticleCount.Location = new System.Drawing.Point(13, 7);
            this.txb_ParticleCount.Name = "txb_ParticleCount";
            this.txb_ParticleCount.Size = new System.Drawing.Size(112, 19);
            this.txb_ParticleCount.TabIndex = 2;
            this.txb_ParticleCount.Text = "Particle Count:";
            // 
            // MainMenu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(144F, 144F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(1200, 692);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.pnl_SimulationPreview);
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "MainMenu";
            this.Text = "MainMenu";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tkb_GraphicsResolution)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tkb_GraphicsSmoothingRadius)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tkb_GraphicsRefreshRate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tkb_SimRefreshRate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tkb_SmoothingRadius)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tkb_ParticleMass)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tkb_ViscosityMultiplier)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tkb_RestDensity)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tkb_SOS)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tkb_Gravity)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button StartSim_btn;
        private System.Windows.Forms.Panel pnl_SimulationPreview;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TextBox txb_ParticleCount;
        private System.Windows.Forms.TrackBar tkb_Gravity;
        private System.Windows.Forms.TextBox txb_Gravity;
        private System.Windows.Forms.TextBox txbR_ParticleCount;
        private System.Windows.Forms.TextBox txbR_Gravity;
        private System.Windows.Forms.TextBox txbR_SOS;
        private System.Windows.Forms.TrackBar tkb_SOS;
        private System.Windows.Forms.TextBox txb_SOS;
        private System.Windows.Forms.TextBox txb_RestDensity;
        private System.Windows.Forms.TextBox txbR_RestDensity;
        private System.Windows.Forms.TrackBar tkb_RestDensity;
        private System.Windows.Forms.TrackBar tkb_ViscosityMultiplier;
        private System.Windows.Forms.TextBox txb_ViscosityMultiplier;
        private System.Windows.Forms.TextBox txbR_ViscosityMultiplier;
        private System.Windows.Forms.TextBox txbR_ParticleMass;
        private System.Windows.Forms.TrackBar tkb_ParticleMass;
        private System.Windows.Forms.TextBox txb_ParticleMass;
        private System.Windows.Forms.CheckBox cb_AutoParticleMass;
        private System.Windows.Forms.TextBox txb_SmoothingRadius;
        private System.Windows.Forms.TextBox txbR_SmoothingRadius;
        private System.Windows.Forms.TrackBar tkb_SmoothingRadius;
        private System.Windows.Forms.TextBox txb_SimRefreshRate;
        private System.Windows.Forms.TextBox txbR_SimRefreshRate;
        private System.Windows.Forms.TrackBar tkb_SimRefreshRate;
        private System.Windows.Forms.TextBox txb_GraphicsRefreshRate;
        private System.Windows.Forms.TextBox txbR_GraphicsRefreshRate;
        private System.Windows.Forms.TrackBar tkb_GraphicsRefreshRate;
        private System.Windows.Forms.TextBox txb_GraphicsSmoothingRadius;
        private System.Windows.Forms.TextBox txbR_GraphicsSmoothingRadius;
        private System.Windows.Forms.TrackBar tkb_GraphicsSmoothingRadius;
        private System.Windows.Forms.TextBox txbR_GraphicsResolution;
        private System.Windows.Forms.TrackBar tkb_GraphicsResolution;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.ToolTip tt_ParticleCount;
        private System.Windows.Forms.ToolTip tt_ParticleMass;
        private System.Windows.Forms.ToolTip tt_Gravity;
        private System.Windows.Forms.ToolTip tt_SOS;
        private System.Windows.Forms.ToolTip tt_RestDensity;
        private System.Windows.Forms.ToolTip tt_ViscosityMultiplier;
        private System.Windows.Forms.ToolTip tt_SmoothingRadius;
        private System.Windows.Forms.ToolTip tt_SimRefreshRate;
        private System.Windows.Forms.ToolTip tt_GraphicsSmoothingRadius;
        private System.Windows.Forms.ToolTip tt_GraphicsRefreshRate;
        private System.Windows.Forms.ToolTip tt_GraphicsResolution;
    }
}