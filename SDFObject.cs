using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Xml.Schema;
using System.Drawing;
using System.Security.Policy;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Fluid_Sim_0._5;

namespace Fluid_Sim_0._4
{
    interface estNormal
    {
        Vector2 estimateNormal(Vector2 d);
    }


    #region Main Object
    public abstract class SDFObject
    {
        protected float boundaryRadius;
        protected Vector2 centre;
        protected int type;
        protected ObjectType objectType;
        public SDFObject(Vector2 centre)
        {
            this.centre = centre;
            objectType = new ObjectType();
            boundaryRadius = calculateBoundaryRadius(centre);
        }
        public abstract (Vector2 correctionVector, float SDF) SDF(Vector2 d);
        // where d is particle position

        public abstract float calculateBoundaryRadius(Vector2 centre);
        // gets distance from centre 

        #region binomial stuff
        public int F(int n)
        {
            for (int i = 1; i < n; i++)
            {
                n *= n - i;
            }
            return n;
        }
        public float Bi(int n, int i)
        {
            int nF = F(n);
            int iF = F(i);
            int inF = F(n - i);
            return nF / (iF * inF);
        }
        #endregion
        public Vector2 getCentre() => centre;
        public float getBoundaryRadius() => boundaryRadius;
        public int getType() => type;
    }
    #endregion


    #region Box
    public class SDFBox : SDFObject
    {
        private float width;
        private float height;

        private float Ux;
        private float Lx;

        private float Uy;
        private float Ly;


        public SDFBox(Vector2 centre, float width, float height) : base(centre)
        {
            type = 2;
            this.centre = centre;
            this.width = width;
            this.height = height;
            boundaryRadius = calculateBoundaryRadius(centre);
            objectType = ObjectType.Box;

            Ux = centre.X + width / 2;
            Lx = centre.X - width / 2;
            Uy = centre.Y + height / 2;
            Ly = centre.Y - height / 2;
        }

        

        public override float calculateBoundaryRadius(Vector2 centre)
        {
            float centreToCorner = (float)Math.Sqrt(width / 2f * width / 2f + height / 2f * height / 2f);
            return centreToCorner + centreToCorner / 4;
        }


        public override (Vector2 correctionVector, float SDF) SDF(Vector2 d)
        {
            Vector2 correctionVector = Vector2.Zero;

            float[] distances = getDistances(d);
            float minDist = float.MaxValue;
            int minI = -1;
            for (int i = 0; i < distances.Length; i++)
            {
                if (distances[i] < minDist)
                {
                    minDist = distances[i];
                    minI = i;
                }
            }

            bool inside = isInside(distances);
            if (inside)
            {
                correctionVector = getCorrectionVector(minI, minDist);
                return (correctionVector, -minDist);
            }
            return (correctionVector, 1f); // return basically nothing as outside the box so can ignore
        }



        public float[] getDistances(Vector2 d)
        {
            float[] distances = new float[4];
            distances[0] = Ux - d.X; // right
            distances[1] = d.X - Lx; // left
            distances[2] = Uy - d.Y; // bottom
            distances[3] = d.Y - Ly; // top
            // it is meant to be bottom top as in forms, if you imagine the form as a graph, 
            // the origin is in the top left corner

            return distances;
        }


        public bool isInside(float[] distances)
        {
            for (int i = 0; i < distances.Length; i++)
            {
                if (distances[i] < 0) return false;
            }
            return true;
        }

        public Vector2 getCorrectionVector(int minI, float minDist)
        {
            if (minI == 0) return new Vector2(minDist, 0); // right
            else if (minI == 1) return new Vector2(-minDist, 0); // left
            else if (minI == 2) return new Vector2(0, minDist); // bottom
            else return new Vector2(0, -minDist); // top
        }

        public float getWidth() => width;
        public float getHeight() => height;
    }
    #endregion


    #region Circle
    public class SDFCircle : SDFObject
    {
        private float radius;
        

        public SDFCircle(Vector2 centre, float radius) : base(centre)
        {
            type = 3;
            this.centre = centre;
            this.radius = radius;
            boundaryRadius = calculateBoundaryRadius(centre);
            objectType = ObjectType.Circle;
        }



        public override (Vector2 correctionVector, float SDF) SDF(Vector2 d)
        {
            Vector2 toCentre = d - centre;
            float sqrDist = toCentre.X * toCentre.X + toCentre.Y * toCentre.Y;
            float dist = (float)Math.Sqrt(sqrDist);
            float SDF = dist - radius;
            if (SDF < 0)
            {
                Vector2 n = Vector2.Normalize(toCentre);
                Vector2 correctionVector = n * -SDF;
                return (correctionVector, SDF);
            }
            return (Vector2.Zero, 1f);
        }

        public override float calculateBoundaryRadius(Vector2 centre)
        {
            return radius + radius / 4; 
        }


        public float getRadius() => radius;
    }
    #endregion
}