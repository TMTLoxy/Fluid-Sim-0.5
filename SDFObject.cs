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
//TO-DO
// only check closest 3 segments for sdf calc rather then all of them just to optimise

namespace Fluid_Sim_0._4
{
    // TO-DO list in Program.cs
    interface estNormal
    {
        Vector2 estimateNormal(Vector2 d);
        // estimates the normal at point d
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

    #region Bezier Curve
    public class SDFBezier : SDFObject
    {
        private int degree;
        private Vector2 middle; // average of start and end points used to find closest edges to d
        private List<Vector2> referancePoints;
        private List<Vector2> segments; // used before running to find normals and stuff
        private List<Vector2> segmentPoints;
        private int segmentPointsCount;

        public SDFBezier(Vector2 centre, int degree, List<Vector2> referancePoints) : base(centre)
        {
            type = 0;
            this.degree = degree;
            this.referancePoints = referancePoints;
            generateSegments();
            segmentPointsCount = segments.Count;
            middle = (segmentPoints[0] + (segmentPoints[segmentPoints.Count - 1])) / 2;
        }

        public Vector2 bezierEquation(float t)
        {
            // finds a point on any bezier curve given value t which is a value 0-1 and indicates how far along the curve the point is
            Vector2 p = new Vector2(0, 0);
            for (int i = 0; i < degree; i++)
            {
                float bi = Bi(degree, i);
                float exp = (float)Math.Pow(1 - t, degree - i) * (float)Math.Pow(t, i);
                p += bi * exp * referancePoints[i];
            }
            return p;
        }

        public override (Vector2 correctionVector, float SDF) SDF(Vector2 d)
        {
            Vector2 correctionVector = Vector2.Zero; // need to do code to return normal will do later
            // for each segment, find the shortest distance to the segment from d
            float minDist = float.MaxValue;
            Vector2 closestPoint = new Vector2(0, 0);
            for (int i = 0; i < segments.Count - 1; i++)
            {
                // gets shortest distance to straight edge/segment
                Vector2 ba = segmentPoints[i + 1] - segmentPoints[i];
                float dotA = Vector2.Dot(d - segmentPoints[i], ba);
                float SqrBa = ba.X * ba.X + ba.Y * ba.Y;
                float t = dotA / SqrBa;
                float dist = Math.Max(0, Math.Min(1, t));
                if (dist < minDist)
                {
                    minDist = dist;
                    closestPoint = segmentPoints[i] * t - ba;
                }
            }
            if (isInside(d, closestPoint, centre)) return (correctionVector, 0 - minDist);
            return (correctionVector, minDist);
        }
        public bool isInside(Vector2 d, Vector2 closestPoint, Vector2 centre)
        {
            // kinda iffy method but should work in almost all cases
            // checks distance from centre to closest point and distance from centre to d, if dist is < closest point then d is inside
            Vector2 distToCentre = centre - d;
            Vector2 centreToClosest = closestPoint - centre;
            if (distToCentre.LengthSquared() >= centreToClosest.LengthSquared()) return false;
            return true;
        }

        public override float calculateBoundaryRadius(Vector2 centre)
        {
            throw new NotImplementedException();
        }
        public void generateSegments()
        {
            // generates a list of vectors along the curve (segments) that are used to approximate the curve during particle collisions
            float tInterval = 0.01f;
            float t = 0;
            Vector2 lastPoint = bezierEquation(t);
            segmentPoints.Add(lastPoint);
            for (int i = 1; i < 1 / tInterval; i++)
            {
                t += tInterval;
                Vector2 newPoint = bezierEquation(t);
                segmentPoints.Add(newPoint);
                segments.Add(newPoint - lastPoint);
                lastPoint = newPoint;
            }
        }

        public Vector2 getMiddle() => middle;
    }
    #endregion

    #region Bezier Shape
    public class SDFBezierShape : SDFObject, estNormal
    {
        private List<SDFBezier> edges;
        public SDFBezierShape(Vector2 centre, List<SDFBezier> edges) : base(centre)
        {
            boundaryRadius = calculateBoundaryRadius(centre);
            this.edges = edges;
            type = 1;
        }
        public override (Vector2 correctionVector, float SDF) SDF(Vector2 d)
        {
            Vector2 correctionVector = Vector2.Zero; // need to do code to return normal will do later
            // eventually only use 3 closest line segments for efficiency

            // returns the mid distance to the shape from d, negative means inside shape, positive means outside
            float sdf = float.MaxValue;
            foreach (var segment in edges)
            {
                sdf = (float)Math.Min(sdf, segment.SDF(d).SDF);
            }
            return (correctionVector, sdf);
        }
        public Vector2 estimateNormal(Vector2 p)
        {
            // estimates a normal vector using very small epsilon value to go either side of the point and create a normal based of the SDF values returned at those points
            float eps = 0.001f;
            float dx = SDF(p + new Vector2(eps, 0)).SDF - SDF(p - new Vector2(eps, 0)).SDF;
            float dy = SDF(p + new Vector2(0, eps)).SDF - SDF(p - new Vector2(0, eps)).SDF;
            Vector2 n = new Vector2(dx, dy);
            return Vector2.Normalize(n);
        }

        public override float calculateBoundaryRadius(Vector2 centre)
        {
            float maxDist = 0;
            foreach (var segment in edges)
            {
                maxDist = (float)Math.Max(maxDist, segment.calculateBoundaryRadius(centre));
            }
            // + 20 is a random amount, is thickens of boundary, thicker = more accurate but slower to run
            return maxDist + 20;
        }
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