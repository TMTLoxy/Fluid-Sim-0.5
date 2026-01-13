using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.AxHost;

namespace Fluid_Sim_0._5
{
    public partial class MainMenu : Form
    {
        private bool updatingGUI = false;

        private float idealParticleDistance = 1.5f;

        private int particleCount;

        private float particleMass = 0f; //auto
        private float particleMassMax = 5f;
        private float particleMassScale = 200f;

        private float gravity = 0f; //10
        private float gravityMax = 100f;
        private float gravityScale = 10f;

        private float SOS = 0f; //30
        private float SOSMax = 100f;
        private float SOSScale = 10f;

        private float restDensity = 0f; //0.5
        private float restDensityMax = 5f;
        private float restDensityScale = 200f;

        private float viscosityMultiplier = 0f; //0.25
        private float viscosityMultiplierMax = 10f;
        private float viscosityMultiplierScale = 100f;

        private float smoothingRadius = 0f; //20
        private float smoothingRadiusMax = 50f;
        private float smoothingRadiusScale = 20f;

        private float simRefreshRate = 0f; // 60
        private float simRefreshRateMax = 100f;
        private float simRefreshRateScale = 10f;

        private float graphicsSmoothingRadius = 0f; //40
        private float graphicsSmoothingRadiusMax = 50f;
        private float graphicsSmoothingRadiusScale = 20f;

        private float graphicsRefreshRate = 10f; //20
        private float graphicsRefreshRateMax = 100f;
        private float graphicsRefreshRateScale = 10f;

        private int graphicsResolution = 0; // the second index on the slider
        private int graphicsResolutionMax = 4;
        private int graphicsResolutionScale = 1;
        public MainMenu()
        {
            InitializeComponent();
            #region Tooltips
            tt_ParticleCount.SetToolTip(txb_ParticleCount, 
                "Number of particles in sim\nRecommended 1-3k");

            #endregion
        }

        private void StartSim_btn_Click(object sender, EventArgs e)
        {
            manualSettings();
        }

        public void manualSettings()
        {
            string particleCountS = txbR_ParticleCount.Text;
            if (int.TryParse(particleCountS, NumberStyles.Float, CultureInfo.InvariantCulture, out int parsed))
            {
                particleCount = parsed;
            }
            else
            {
                MessageBox.Show("Wrong Particle Count");
                return;
            }
            if (cb_AutoParticleMass.Checked)
            {
                particleMass = restDensity * idealParticleDistance * idealParticleDistance;
            }
            else particleMass = tkb_ParticleMass.Value / particleMassScale;
            float graphicsFrameInterval = 1f / graphicsRefreshRate;
            int resolution = (int)Math.Pow(2, 4 - graphicsResolution);

            float simulationFrameInterval = 1f / simRefreshRate;

            Simulation SimulationWindow = new Simulation(
                this,
                graphicsFrameInterval, graphicsSmoothingRadius, resolution,
                smoothingRadius, simulationFrameInterval, viscosityMultiplier,
                particleCount, particleMass,
                SOS, restDensity, gravity);
            SimulationWindow.Show();
            this.Hide();
        }

        #region GUI
        #region Preview Panel
        //private void pnl_SimulationPreview_Paint(object sender, PaintEventArgs e)
        //{

        //}
        #endregion
        #region Particle Mass
        private void tkb_ParticleMass_Scroll(object sender, EventArgs e)
        {
            float value = tkb_ParticleMass.Value / particleMassScale;
            txbR_ParticleMass.Text = value.ToString();
            particleMass = value;
        }
        private void txbR_ParticleMass_Enter(object sender, EventArgs e)
        {
            txb_ParticleMass.ForeColor = Color.Black;
            tkb_ParticleMass.Enabled = true;
            txbR_ParticleMass.BackColor = Color.White;
            cb_AutoParticleMass.Checked = false;
        }

        private void cb_AutoParticleMass_CheckedChanged(object sender, EventArgs e)
        {
            if (cb_AutoParticleMass.Checked)
            {
                txb_ParticleMass.ForeColor = Color.Gray;
                tkb_ParticleMass.Enabled = false;
                txbR_ParticleMass.BackColor = Color.Gray;
                txbR_ParticleMass.Text = "";
            }
            else
            {
                txb_ParticleMass.ForeColor = Color.Black;
                tkb_ParticleMass.Enabled = true;
                txbR_ParticleMass.BackColor = Color.White;
            }
        }

        #endregion

        #region Gravity
        private void tkb_Gravity_Scroll(object sender, EventArgs e)
        {
            float i = tkb_Gravity.Value / gravityScale;
            txbR_Gravity.Text = i.ToString();
            gravity = i;
        }

        #endregion
        #region Speed Of Sound
        private void tkb_SOS_Scroll(object sender, EventArgs e)
        {
            float i = tkb_SOS.Value / SOSScale;
            txbR_SOS.Text = i.ToString();
            SOS = i;
        }
        #endregion
        #region Rest Density
        private void tkb_RestDensity_Scroll(object sender, EventArgs e)
        {
            float i = tkb_RestDensity.Value / restDensityScale;
            txbR_RestDensity.Text = i.ToString();
            restDensity = i;
        }

        #endregion
        #region Viscosity Multiplier
        private void tkb_ViscosityMultiplier_Scroll(object sender, EventArgs e)
        {
            float i = tkb_ViscosityMultiplier.Value / viscosityMultiplierScale;
            txbR_ViscosityMultiplier.Text = i.ToString();
            viscosityMultiplier = i;
        }

        #endregion
        #region Smoothing Radius
        private void tkb_SmoothingRadius_Scroll(object sender, EventArgs e)
        {
            float i = tkb_SmoothingRadius.Value / smoothingRadiusScale;
            txbR_SmoothingRadius.Text = i.ToString();
            smoothingRadius = i;
        }
        #endregion
        #region Simulation Refresh Rate
        private void tkb_SimRefreshRate_Scroll(object sender, EventArgs e)
        {
            float i = tkb_SimRefreshRate.Value / simRefreshRateScale;
            txbR_SimRefreshRate.Text = i.ToString();
            simRefreshRate = i;
        }
        #endregion

        #region Graphics Smoothing Radius
        private void tkb_GraphicsSmoothingRadius_Scroll(object sender, EventArgs e)
        {
            float i = tkb_GraphicsSmoothingRadius.Value / graphicsSmoothingRadiusScale;
            txbR_GraphicsSmoothingRadius.Text = i.ToString();
            graphicsSmoothingRadius = i;
        }
        #endregion
        #region Graphics Refresh Rate
        private void tkb_GraphicsRefreshRate_Scroll(object sender, EventArgs e)
        {
            float i = tkb_GraphicsRefreshRate.Value / graphicsRefreshRateScale;
            txbR_GraphicsRefreshRate.Text = i.ToString();
            graphicsRefreshRate = i;
        }
        #endregion
        #region Graphics Resolution
        private void tkb_GraphicsResolution_Scroll(object sender, EventArgs e)
        {
            int i = tkb_GraphicsResolution.Value / graphicsResolutionScale;
            txbR_GraphicsResolution.Text = i.ToString();
            graphicsResolution = i;
        }
        #endregion

        #endregion
    }
}
