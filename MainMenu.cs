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
            int graphicsFrameInterval = (int)(1 / graphicsRefreshRate);
            int resolution = (int)Math.Pow(2, 4 - graphicsResolution);

            int simulationFrameInterval = (int)(1f / simRefreshRate);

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
        private bool assignParameters()
        {
            bool passedDataChecks = true;
            string errorMessage = string.Empty;
            #region parse data input
            #region particle count
            if (int.TryParse(txbR_ParticleCount.Text, NumberStyles.Integer, CultureInfo.InvariantCulture, out int particleNo))
            {
                particleCount = (int)particleNo;
            }
            else
            {
                errorMessage += " Enter integer particle count.";
                passedDataChecks = false;
            }
            #endregion
            #region particle mass
            if (!cb_AutoParticleMass.Checked)
            {
                if (float.TryParse(txbR_ParticleMass.Text, NumberStyles.Float, CultureInfo.InvariantCulture, out float particleM))
                {
                    particleMass = particleM;
                }
                else
                {
                    errorMessage += " Enter float particle mass.";
                    passedDataChecks = false;
                }
            }
            #endregion
            #region gravity
            if (float.TryParse(txbR_Gravity.Text, NumberStyles.Float, CultureInfo.InvariantCulture, out float grav))
            {
                gravity = grav;
            }
            else
            {
                errorMessage += " Enter float gravity.";
                passedDataChecks = false;
            }
            #endregion
            #region SOS
            if (float.TryParse(txbR_SOS.Text, NumberStyles.Float, CultureInfo.InvariantCulture, out float sos))
            {
                SOS = sos;
            }
            else
            {
                errorMessage += " Enter float SOS.";
                passedDataChecks = false;
            }
            #endregion
            #region Rest Density
            if (float.TryParse(txbR_RestDensity.Text, NumberStyles.Float, CultureInfo.InvariantCulture, out float density))
            {
                restDensity = density;
            }
            else
            {
                errorMessage += " Enter float RD.";
                passedDataChecks = false;
            }
            #endregion
            #region Viscosity Multiplier
            if (float.TryParse(txbR_ViscosityMultiplier.Text, NumberStyles.Float, CultureInfo.InvariantCulture, out float vm))
            {
                viscosityMultiplier = vm;
            }
            else
            {
                errorMessage += " Enter float VM.";
                passedDataChecks = false;
            }
            #endregion
            #region Smoothing Radius
            if (float.TryParse(txbR_SmoothingRadius.Text, NumberStyles.Float, CultureInfo.InvariantCulture, out float SR))
            {
                smoothingRadius = SR;
            }
            else
            {
                errorMessage += " Enter float SR.";
                passedDataChecks = false;
            }
            #endregion
            #region Sim Refresh Rate
            if (float.TryParse(txbR_SimRefreshRate.Text, NumberStyles.Float, CultureInfo.InvariantCulture, out float SRR))
            {
                simRefreshRate = SRR;
            }
            else
            {
                errorMessage += " Enter float SRR.";
                passedDataChecks = false;
            }
            #endregion
            #region Graphics Smoothing Radius
            if (float.TryParse(txbR_GraphicsSmoothingRadius.Text, NumberStyles.Float, CultureInfo.InvariantCulture, out float GSR))
            {
                graphicsSmoothingRadius = GSR;
            }
            else
            {
                errorMessage += " Enter float GSR.";
                passedDataChecks = false;
            }
            #endregion
            #region Graphics Refresh Rate
            if (float.TryParse(txbR_GraphicsRefreshRate.Text, NumberStyles.Float, CultureInfo.InvariantCulture, out float GRR))
            {
                graphicsRefreshRate = GRR;
            }
            else
            {
                errorMessage += " Enter float GRR.";
                passedDataChecks = false;
            }
            #endregion
            #region Graphics Resolution
            //if (int.TryParse(txbR_GraphicsResolution.Text, NumberStyles.Integer, CultureInfo.InvariantCulture, out int GR))
            //{
            //    graphicsResolution = GR;
            //}
            //else
            //{
            //    errorMessage += " Enter int GR.";
            //    passedDataChecks = false;
            //}
            #endregion
            #endregion

            if (!passedDataChecks)
            {
                MessageBox.Show(errorMessage);
                return passedDataChecks;
            }
            else return passedDataChecks;
        }
        private int textToTrackBar(string input, float scale)
        {
            int value;
            if (input.Length == 0) value = 0;
            else
            {
                if (float.TryParse(input, NumberStyles.Float, CultureInfo.InvariantCulture, out float parsed))
                {
                    value = (int)(parsed * scale);
                }
                else return -1;
            }
            return value;
        }

        #region Particle Mass
        private void tkb_ParticleMass_Scroll(object sender, EventArgs e)
        {
            float value = ((float)(tkb_ParticleMass.Value) / particleMassScale);
            txbR_ParticleMass.Text = value.ToString();
            particleMass = value;
        }
        private void txbR_ParticleMass_TextChanged(object sender, EventArgs e)
        {
            string input = txbR_ParticleMass.Text;
            int value = textToTrackBar(input, particleMassScale);
            if (value < 0 || value > particleMassMax) return;
            tkb_ParticleMass.Value = value;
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
                particleMass = restDensity * idealParticleDistance * idealParticleDistance;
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

        private void txbR_Gravity_TextChanged(object sender, EventArgs e)
        {
            string input = txbR_Gravity.Text;
            int value = textToTrackBar(input, gravityScale);
            if (value < 0 || value > gravityMax) return;
            tkb_Gravity.Value = value;
            gravity = value;
        }
        #endregion
        #region Speed Of Sound
        private void tkb_SOS_Scroll(object sender, EventArgs e)
        {
            float i = tkb_SOS.Value / SOSScale;
            txbR_SOS.Text = i.ToString();
            SOS = i;
        }

        private void txbR_SOS_TextChanged(object sender, EventArgs e)
        {
            string input = txbR_SOS.Text;
            int value = textToTrackBar(input, SOSScale);
            if (value < 0 || value > SOSMax) return;
            tkb_SOS.Value = value;
            SOS = value;
        }
        #endregion
        #region Rest Density
        private void tkb_RestDensity_Scroll(object sender, EventArgs e)
        {
            float i = tkb_RestDensity.Value / restDensityScale;
            txbR_RestDensity.Text = i.ToString();
            restDensity = i;
        }

        private void txbR_RestDensity_TextChanged(object sender, EventArgs e)
        {
            string input = txbR_RestDensity.Text;
            int value = textToTrackBar(input, restDensityScale);
            if (value < 0 || value > restDensityScale) return;
            tkb_RestDensity.Value = value;
            restDensity = value;
        }
        #endregion
        #region Viscosity Multiplier
        private void tkb_ViscosityMultiplier_Scroll(object sender, EventArgs e)
        {
            float i = tkb_ViscosityMultiplier.Value / viscosityMultiplierScale;
            txbR_ViscosityMultiplier.Text = i.ToString();
            viscosityMultiplier = i;
        }

        private void txbR_ViscosityMultiplier_TextChanged(object sender, EventArgs e)
        {
            string input = txbR_ViscosityMultiplier.Text;
            int value = textToTrackBar(input, viscosityMultiplierScale);
            if (value < 0 || value > viscosityMultiplierMax) return;
            tkb_ViscosityMultiplier.Value = value;
            viscosityMultiplier = value;
        }

        #endregion
        #region Smoothing Radius
        private void tkb_SmoothingRadius_Scroll(object sender, EventArgs e)
        {
            float i = tkb_SmoothingRadius.Value / smoothingRadiusScale;
            txbR_SmoothingRadius.Text = i.ToString();
            smoothingRadius = i;
        }
        private void txbR_SmoothingRadius_TextChanged(object sender, EventArgs e)
        {
            string input = txbR_SmoothingRadius.Text;
            int value = textToTrackBar(input, smoothingRadiusScale);
            if (value < 0 || value > smoothingRadiusMax) return;
            tkb_SmoothingRadius.Value = value;
            smoothingRadius = value;
        }
        #endregion
        #region Simulation Refresh Rate
        private void tkb_SimRefreshRate_Scroll(object sender, EventArgs e)
        {
            float i = tkb_SimRefreshRate.Value / simRefreshRateScale;
            txbR_SimRefreshRate.Text = i.ToString();
            simRefreshRate = i;
        }
        private void txbR_SimRefreshRate_TextChanged(object sender, EventArgs e)
        {
            string input = txbR_SimRefreshRate.Text;
            int value = textToTrackBar(input, simRefreshRateScale);
            if (value < 0 || value > simRefreshRateMax) return;
            tkb_SimRefreshRate.Value = value;
            simRefreshRate = value;
        }
        #endregion

        #region Graphics Smoothing Radius
        private void tkb_GraphicsSmoothingRadius_Scroll(object sender, EventArgs e)
        {
            float i = tkb_GraphicsSmoothingRadius.Value / graphicsSmoothingRadiusScale;
            txbR_GraphicsSmoothingRadius.Text = i.ToString();
            graphicsSmoothingRadius = i;
        }
        private void txbR_GraphicsSmoothingRadius_TextChanged(object sender, EventArgs e)
        {
            string input = txbR_GraphicsSmoothingRadius.Text;
            int value = textToTrackBar(input, graphicsSmoothingRadiusScale);
            if (value < 0 || value > graphicsSmoothingRadiusMax) return;
            tkb_GraphicsSmoothingRadius.Value = value;
            graphicsSmoothingRadius = value;
        }
        #endregion
        #region Graphics Refresh Rate
        private void tkb_GraphicsRefreshRate_Scroll(object sender, EventArgs e)
        {
            float i = tkb_GraphicsRefreshRate.Value / graphicsRefreshRateScale;
            txbR_GraphicsRefreshRate.Text = i.ToString();
            graphicsRefreshRate = i;
        }
        private void txbR_GraphicsRefreshRate_TextChanged(object sender, EventArgs e)
        {
            string input = txbR_GraphicsRefreshRate.Text;
            int value = textToTrackBar(input, graphicsRefreshRateScale);
            if (value < 0 || value > graphicsRefreshRateMax) return;
            tkb_GraphicsRefreshRate.Value = value;
            graphicsRefreshRate = value;
        }
        #endregion
        #region Graphics Resolution
        private void tkb_GraphicsResolution_Scroll(object sender, EventArgs e)
        {
            int i = tkb_GraphicsResolution.Value / graphicsResolutionScale;
            txbR_GraphicsResolution.Text = i.ToString();
            graphicsResolution = i;
        }
        private void txbR_GraphicsResolution_TextChanged(object sender, EventArgs e)
        {
            string input = txbR_GraphicsResolution.Text;
            int value = textToTrackBar(input, graphicsResolutionScale);
            if (value < 0 || value > graphicsResolutionMax) return;
            tkb_GraphicsResolution.Value = value;
            graphicsResolution = value;
        }
        #endregion

        #endregion
    }
}
