using OpenTK;
using OpenTK.Graphics.OpenGL;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab_5
{
    class Objectoid
    {
        private bool visibility;
        private bool isGravityBound;
        private Color color;
        private List<Vector3> coordList;
        private Randomizer rando;

        private const int GRAVITY_OFFSET = 1;

        public Objectoid()
        {
            rando = new Randomizer();

            visibility = true;
            color = rando.GenerateColor();
            isGravityBound = true;

            coordList = new List<Vector3>();
            int size_offset = rando.RadomInt(3,7);
            int height_offset = rando.RadomInt(40,60);
            int radial_offset = rando.RadomInt(5,15);

            coordList.Add(new Vector3( 0 * size_offset + radial_offset,0 * size_offset + height_offset,  1 * size_offset));
            coordList.Add(new Vector3(0 * size_offset + radial_offset, 0 * size_offset + height_offset, 0 * size_offset));
            coordList.Add(new Vector3(1 * size_offset + radial_offset, 0 * size_offset + height_offset, 1 * size_offset));
            coordList.Add(new Vector3(1 * size_offset + radial_offset, 0 * size_offset + height_offset, 0 * size_offset));
            coordList.Add(new Vector3(1 * size_offset + radial_offset, 1 * size_offset + height_offset, 1 * size_offset));
            coordList.Add(new Vector3(1 * size_offset + radial_offset, 1 * size_offset + height_offset, 0 * size_offset));
            coordList.Add(new Vector3(0 * size_offset + radial_offset, 1 * size_offset + height_offset, 1 * size_offset));
            coordList.Add(new Vector3(0 * size_offset + radial_offset, 1 * size_offset + height_offset, 0 * size_offset));
        }
        public void Drow()
        {
            if (visibility)
            {
                GL.Color3(color);
                GL.Begin(PrimitiveType.QuadStrip);
                foreach (Vector3 c in coordList)
                {
                    GL.Vertex3(c);
                }
                GL.End();
            }
        }
        public void UpdatePosition()
        {
            if (isGravityBound && visibility && !GroundColision())
            {
                for (int i = 0; i < coordList.Count; i++)
                {
                    coordList[i] = new Vector3(coordList[i].X, coordList[i].Y - GRAVITY_OFFSET, coordList[i].Z);
                }
            }
        }
        public bool GroundColision()
        {
            foreach (Vector3 c in coordList)
            {
                if (c.Y <= 0)
                {
                    return true;
                }
            }
            return false;
        }
        public void ToggleVisibility()
        {
            visibility = !visibility;
        }
        public void ToggleGravityBinding()
        {
            isGravityBound = !isGravityBound;
        }
        public void SetGravityEffect()
        {
            isGravityBound = true;
        }
        public void UnsetGravityEffect()
        {
            isGravityBound = false;
        }

    }
    
}

