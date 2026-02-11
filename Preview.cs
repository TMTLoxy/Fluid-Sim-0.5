using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Diagnostics.Contracts;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Numerics;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.AccessControl;
using System.Security.Cryptography;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;

namespace Fluid_Sim_0._5
{
    public enum ObjectType
    {
        Box, 
        Circle
    }
    


    // used to store each object's ID and its position in the objects list 
    // this is the simplest way to keep track of objects and handle deleteing and adding new ones
    public struct ID
    {
        public int id;
        public int index;

        public ID(int id, int index)
        {
            this.id = id;
            this.index = index;
        }
    }



    public class Preview
    {
        private List<PreviewObject> objects = new List<PreviewObject>();

        private int width;
        private int height;
        private Bitmap display;
        private Graphics graphic;
        private Brush objectBrush = new SolidBrush(Color.Gray);

        private ID currentlyEditing;
        private bool isDragging = false;

        public Preview(int panelWidth, int panelHeight)
        {
            width = panelWidth;
            height = panelHeight;
            display = new Bitmap(width, height);
            graphic = Graphics.FromImage(display);

            currentlyEditing = new ID(-1, -1);
        }


        #region mice controls

        public void mouseDown(Vector2 pos)
        {
            List<PreviewObject> intersectingObjects = findObjectsAtMouse(pos);
            if (intersectingObjects.Count == 0)
            {
                currentlyEditing = new ID(-1, -1);
                refreshDisplay();
                return;
            }
            ;
            isDragging = true;
            ID highestID = new ID(-1, -1);
            for (int i = 0; i < intersectingObjects.Count; i++)
            {
                ID objID = intersectingObjects[i].ID();
                if (objID.id > highestID.id) highestID = objID;
            }
            currentlyEditing = highestID;
            refreshDisplay();
        }

        public void mouseMove(Vector2 pos)
        {
            update(pos);
            refreshDisplay();
        }

        public void mouseUp()
        {
            if (isDragging)
            {
                isDragging = false;
            }
            refreshDisplay();
        }


        public void update(Vector2 newPos)
        {
            if (currentlyEditing.index < 0) return;
            for (int i = 0; i < objects.Count; i++)
            {
                if (objects[i].ID().index == currentlyEditing.index)
                {
                    objects[i].updatePos(newPos);
                    refreshDisplay();
                    break;
                }
            }
        }

        
        public List<PreviewObject> findObjectsAtMouse(Vector2 pos)
        {
            List<PreviewObject> intersectingObjects = new List<PreviewObject>();
            for (int i = 0; i < objects.Count; i++)
            {
                PreviewObject obj = objects[i];
                if (isInsideBoundingBox(pos, obj)) intersectingObjects.Add(obj);
            }
            return intersectingObjects;
        }


        public bool isInsideBoundingBox(Vector2 pos, PreviewObject obj)
        {
            BoundingBox bound = obj.BoundingBox();

            float uX = bound.brVertex.X;
            float lX = bound.tlVertex.X;

            float uY = bound.brVertex.Y;
            float lY = bound.tlVertex.Y;
            if (pos.X <= uX & pos.X >= lX)
            {
                if (pos.Y <= uY & pos.Y >= lY)
                {
                    return true;
                }
            }
            return false;
        }

        #endregion


        #region object manipulation

        public void scaleObject(float scale)
        {
            if (currentlyEditing.index < 0) return;
            objects[currentlyEditing.index].setScale(scale);
            refreshDisplay();
        }


        #region dimensions

        public void circleRadiusScroll(int value)
        {
            if (currentlyEditing.index < 0) return;
            if (objects[currentlyEditing.index].Type() != ObjectType.Circle) return;
            PreviewCircle circle = (PreviewCircle)objects[currentlyEditing.index];
            circle.setRadius(value);
            objects[currentlyEditing.index] = circle;
            refreshDisplay();
        }


        public void boxWidthScroll(int value)
        {
            if (currentlyEditing.index < 0) return;
            if (objects[currentlyEditing.index].Type() != ObjectType.Box) return;
            PreviewBox box = (PreviewBox)objects[currentlyEditing.index];
            box.setWidth(value);
            objects[currentlyEditing.index] = box;
            refreshDisplay();
        }


        public void boxHeightScroll(int value)
        {
            if (currentlyEditing.index < 0) return;
            if (objects[currentlyEditing.index].Type() != ObjectType.Box) return;
            PreviewBox box = (PreviewBox)objects[currentlyEditing.index];
            box.setHeight(value);
            objects[currentlyEditing.index] = box;
            refreshDisplay();
        }

        #endregion

        #endregion



        #region create/delete objects

        public void addBox()
        {
            Vector2 initialPos = new Vector2(width / 2, height / 2);
            float initialWidth = 40;
            float initialHeight = 40;
            int id = getHighestID() + 1;
            int index = objects.Count;
            ID ID = new ID(id, index);
            currentlyEditing = ID;
            PreviewBox box = new PreviewBox(initialPos, ID, initialWidth, initialHeight);
            objects.Add(box);
            refreshDisplay();
            refreshIndexes();
        }

        public void addCircle()
        {
            Vector2 initialPos = new Vector2(width / 2, height / 2);
            float initialRadius = 20;
            int id = getHighestID() + 1;
            int index = objects.Count;
            ID ID = new ID(id, index);
            currentlyEditing = ID;
            PreviewCircle circle = new PreviewCircle(initialPos, ID, initialRadius);
            objects.Add(circle);
            refreshDisplay();
            refreshIndexes();
        }

        public void deleteObject()
        {
            for (int i = 0; i < objects.Count; i++)
            {
                if (objects[i].ID().index == currentlyEditing.index)
                {
                    objects.Remove(objects[i]);
                    break;
                }
            }
            refreshDisplay();
            refreshIndexes();
        }



        public void refreshIndexes()
        {
            int index = currentlyEditing.index;
            for (int i = 0; i < objects.Count; i++)
            {
                if (objects[i].ID().index == index) currentlyEditing.index = i;
                int ID = objects[i].ID().id;
                objects[i].setID(new ID(ID, i));
            }
        }

        #endregion


        public void refreshDisplay()
        {
            display = new Bitmap(width, height);
            graphic = Graphics.FromImage(display);

            graphic.Clear(Color.Transparent);

            for (int i = 0; i < objects.Count; i++)
            {
                drawObject(objects[i]);
            }
        }


        public void drawObject(PreviewObject obj)
        {
            ObjectType type = obj.Type();
            Brush brush;
            if (obj.ID().index == currentlyEditing.index) brush = new SolidBrush(Color.Blue);
            else brush = objectBrush;
            if (type == ObjectType.Box)
            {
                PreviewBox box = (PreviewBox)obj;
                Vector2 pos = box.Pos();
                Vector2 tl = box.BoundingBox().tlVertex;
                float width = 2 * (pos.X - tl.X);
                float height = 2 * (pos.Y - tl.Y);
                graphic.FillRectangle(brush, tl.X, tl.Y, width, height);
            }
            else if (type == ObjectType.Circle)
            {
                PreviewCircle circle = (PreviewCircle)obj;
                Vector2 tl = circle.BoundingBox().tlVertex;
                float radius = circle.Pos().X - tl.X;
                float dia = radius * 2;
                graphic.FillEllipse(brush, tl.X, tl.Y, dia, dia);
            }
        }


        public int getHighestID()
        {
            int id = -1;
            for (int i = 0; i < objects.Count; i++)
            {
                int objID = objects[i].ID().id;
                if (objID > id) id = objID;
            }
            return id;
        }


        public bool objectSelected()
        {
            if (currentlyEditing.index > -1) return true;
            return false;
        }



        public List<PreviewObject> Objects() => objects;
        public PreviewObject getCurrentObject() => objects[currentlyEditing.index];
        public Bitmap Bitmap() => display;
        public ID CurrentlyEditing() => currentlyEditing;
        public bool IsDragging() => isDragging;
        public int Width() => width;
    }



    public struct BoundingBox
    {
        public Vector2 tlVertex;
        public Vector2 brVertex;
    }


    public abstract class PreviewObject
    {
        protected Vector2 pos;
        protected ID id;
        
        protected BoundingBox boundingBox;
        protected ObjectType objectType;
        protected float scale;



        public PreviewObject(Vector2 pos, ID id)
        {
            this.pos = pos;
            objectType = new ObjectType();
            boundingBox = new BoundingBox();
            this.id = id;
            scale = 1;
        }



        public void updatePos(Vector2 newPos)
        {
            Vector2 movementVector = newPos - pos;
            pos = newPos;
            boundingBox.tlVertex += movementVector;
            boundingBox.brVertex += movementVector;
        }


        public abstract void setBoundingBox();
        

        public void setID(ID id)
        {
            this.id = id;
        }

        public void setScale(float scale)
        {
            this.scale = scale;
            setBoundingBox();
        }


        public Vector2 Pos() => pos;
        public ID ID() => id;
        public BoundingBox BoundingBox() => boundingBox;
        public ObjectType Type() => objectType;
        public float Scale() => scale;
    }

    public class PreviewCircle : PreviewObject
    {
        private float radius;


        public PreviewCircle (Vector2 pos, ID id, float radius) : base(pos, id)
        {
            objectType = ObjectType.Circle;
            this.radius = radius;

            setBoundingBox();
        }


        public override void setBoundingBox()
        {
            float var = radius * scale;
            boundingBox.tlVertex = new Vector2(pos.X - var, pos.Y - var);
            boundingBox.brVertex = new Vector2(pos.X + var, pos.Y + var);
        }


        public void setRadius(float radius)
        {
            this.radius = radius;
            setBoundingBox();
        }


        public float Radius() => radius;
        public float realRadius() => radius * scale;
    }



    public class PreviewBox : PreviewObject
    {
        private float width;
        private float height;


        public PreviewBox (Vector2 pos, ID id, float width, float height) : base(pos, id)
        {
            this.width = width;
            this.height = height;
            objectType = ObjectType.Box;
            setBoundingBox();
        }


        public override void setBoundingBox()
        {
            float varX = scale * width / 2;
            float varY = scale * height / 2;
            boundingBox.tlVertex = new Vector2(pos.X - varX, pos.Y - varY);
            boundingBox.brVertex = new Vector2(pos.X + varX, pos.Y + varY);
        }



        public void setSize(float width, float height)
        {
            this.width = width;
            this.height = height;
            setBoundingBox();
        }

        public void setWidth(float width)
        {
            this.width = width;
            setBoundingBox();
        }

        public void setHeight(float height)
        {
            this.height = height;
            setBoundingBox();
        }


        public float Width() => width;
        public float Height() => height;
        public float realWidth() => width * scale;
        public float realHeight() => height * scale;
    }
}