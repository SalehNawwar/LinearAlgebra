using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LinearAlgebra
{
    public class PlaneBody
    {
        public double Length = 6,Width=1,WingLength=2,WingChord=0.8,WingThick=0.2;
        public Matrix vertices;
        public int[] indexArray;
        public Color[] colors = new Color[] {
            Color.Red,Color.Blue,Color.Green,Color.Yellow
        };

        public int[] colorIndexArray;
        public PlaneBody() {
            vertices = new Matrix(3, 24);
            // front face
            vertices[0, 0] = Length / 2;
            vertices[1, 0] = Width / 2;
            vertices[2, 0] = -Width / 2 ;
            
            vertices[0, 1] = Length / 2;
            vertices[1, 1] = Width / 2;
            vertices[2, 1] = Width / 2 ;
            
            vertices[0, 2] = Length / 2;
            vertices[1, 2] = -Width / 2;
            vertices[2, 2] = Width / 2 ;

            vertices[0, 3] = Length / 2;
            vertices[1, 3] = -Width / 2;
            vertices[2, 3] = -Width / 2 ;

            // back face
            vertices[0, 4] = -Length / 2;
            vertices[1, 4] = Width / 2;
            vertices[2, 4] = -Width / 2 ;
            
            vertices[0, 5] = -Length / 2;
            vertices[1, 5] = Width / 2;
            vertices[2, 5] = Width / 2 ;
            
            vertices[0, 6] = -Length / 2;
            vertices[1, 6] = -Width / 2;
            vertices[2, 6] = Width / 2 ;

            vertices[0, 7] = -Length / 2;
            vertices[1, 7] = -Width / 2;
            vertices[2, 7] = -Width / 2 ;


            // right wing body face
            vertices[0, 8] = 0;
            vertices[1, 8] = Width / 2;
            vertices[2, 8] = 0 ;
            
            vertices[0, 9] = WingChord;
            vertices[1, 9] = Width / 2;
            vertices[2, 9] = 0;
            
            vertices[0, 10] = WingChord;
            vertices[1, 10] = Width / 2;
            vertices[2, 10] = -WingThick ;

            vertices[0, 11] = 0;
            vertices[1, 11] = Width / 2;
            vertices[2, 11] = -WingThick ;

            // left wing body face
            vertices[0, 12] = 0;
            vertices[1, 12] = -Width / 2;
            vertices[2, 12] = 0 ;
            
            vertices[0, 13] = WingChord;
            vertices[1, 13] = -Width / 2;
            vertices[2, 13] = 0;
            
            vertices[0, 14] = WingChord;
            vertices[1, 14] = -Width / 2;
            vertices[2, 14] = -WingThick ;

            vertices[0, 15] = 0;
            vertices[1, 15] = -Width / 2;
            vertices[2, 15] = -WingThick ;


            // left wing tip face
            vertices[0, 16] = 0;
            vertices[1, 16] = -Width / 2 - WingLength;
            vertices[2, 16] = 0 ;
            
            vertices[0, 17] = WingChord;
            vertices[1, 17] = -Width / 2 - WingLength;
            vertices[2, 17] = 0;
            
            vertices[0, 18] = WingChord;
            vertices[1, 18] = -Width / 2 - WingLength;
            vertices[2, 18] = -WingThick ;

            vertices[0, 19] = 0;
            vertices[1, 19] = -Width / 2 - WingLength;
            vertices[2, 19] = -WingThick ;


            // right wing tip face
            vertices[0, 20] = 0;
            vertices[1, 20] = +Width / 2 + WingLength;
            vertices[2, 20] = 0 ;
            
            vertices[0, 21] = WingChord;
            vertices[1, 21] = +Width / 2 + WingLength;
            vertices[2, 21] = 0;
            
            vertices[0, 22] = WingChord;
            vertices[1, 22] = +Width / 2 + WingLength;
            vertices[2, 22] = -WingThick ;

            vertices[0, 23] = 0;
            vertices[1, 23] = +Width / 2 + WingLength;
            vertices[2, 23] = -WingThick ;

            colorIndexArray = new int[16]
            {
                0,1,1,1,1,1,2,2,2,2,2,2,2,2,2,2
            };

            indexArray = new int[64] {
                0,1,2,3, // front face
                4,7,6,5, // back face
                0,4,5,1, // right side
                3,2,6,7, // left side
                0,3,7,4, // top side
                2,1,5,6, // bottom side
                
                20,21,22,23,
                8,20,23,11,
                9,10,22,21,
                11,23,22,10,
                8,9,21,20,
                
                16,19,18,17,
                15,19,16,12,
                18,14,13,17,
                15,14,18,19,
                12,16,17,13,

            };
        }
    }
}
