using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace LinearAlgebra
{
    public class Vector3d
    {
        private double x, y, z;
        public Vector3d()
        {
            x = y = z = 0;
        }
        public Vector3d(Vector3d v)
        {
            x = v.x;
            y = v.y;
            z = v.z;
        }
        public Vector3d(double x, double y, double z)
        {
            this.x = x;
            this.y = y;
            this.z = z;
        }

        public static Vector3d operator +(Vector3d a, Vector3d b)
        {
            return new Vector3d(a.x + b.x, a.y + b.y, a.z + b.z);
        }

        public static Vector3d operator -(Vector3d a, Vector3d b)
        {
            return new Vector3d(a.x - b.x, a.y - b.y, a.z - b.z);
        }

        public static Vector3d operator *(Vector3d v, double scalar)
        {
            return new Vector3d(v.x * scalar, v.y * scalar, v.z * scalar);
        }
        public static Vector3d operator *(double scalar,Vector3d v)
        {
            return new Vector3d(v.x * scalar, v.y * scalar, v.z * scalar);
        }

        public static Vector3d operator +(Vector3d a, double scalar)
        {
            return new Vector3d(a.x + scalar, a.y + scalar, a.z + scalar);
        }
        public static Vector3d operator +(double scalar, Vector3d a)
        {
            return new Vector3d(a.x + scalar, a.y + scalar, a.z + scalar);
        }

        public static Vector3d operator -(Vector3d a, double scalar)
        {
            return new Vector3d(a.x - scalar, a.y - scalar, a.z - scalar);
        }

        public static Vector3d operator -(double scalar, Vector3d a)
        {
            return new Vector3d(scalar - a.x, scalar - a.y, scalar - a.z);
        }

        public double Norm2()
        {
            return x * x + y * y + z * z;
        }

        public double Norm()
        {
            return Math.Sqrt(Norm2());
        }

        public static double Dot(Vector3d a, Vector3d b)
        {
            return a.x * b.x + a.y * b.y + a.z * b.z;
        }

        public static Vector3d Cross(Vector3d a, Vector3d b)
        {
            return new Vector3d(
                a.y * b.z - a.z * b.y,
                a.z * b.x - a.x * b.z,
                a.x * b.y - a.y * b.x
            );
        }

        public static Vector3d operator /(Vector3d v, double scalar)
        {
            if (scalar == 0)
                throw new DivideByZeroException("Cannot divide by zero.");
            return new Vector3d(v.x / scalar, v.y / scalar, v.z / scalar);
        }

        public void Normalize()
        {
            double norm = 1/Norm();
            if (norm == 0)
                throw new InvalidOperationException("Cannot normalize a zero vector.");
            this.x *= norm;
            this.y *= norm;
            this.z *= norm;
        }

        public static  Vector3d UnitX()
        {
            return new Vector3d(1, 0, 0);
        }

        public static Vector3d UnitY()
        {
            return new Vector3d(0, 1, 0);
        }

        public static Vector3d UnitZ()
        {
            return new Vector3d(0, 0, 1);
        }

        public Vector3d Rotate(Matrix matrix)
        {
            return new Vector3d(
                matrix[0, 0] * x + matrix[0, 1] * y + matrix[0, 2] * z,
                matrix[1, 0] * x + matrix[1, 1] * y + matrix[1, 2] * z,
                matrix[2, 0] * x + matrix[2, 1] * y + matrix[2, 2] * z
                );   
        }

        public Vector3d Rotate(Quaternion q)
        {
            Quaternion p = new Quaternion(0, x, y, z);
            Quaternion qConj = q.Conjugate();
            Quaternion result = q * p * qConj;
            return new Vector3d(result.X, result.Y, result.Z);
        }

        public Vector3d Rotate(Vector3d unitAxis,double angle)
        {
            double ca2 = Math.Cos(angle/2);
            double sa2 = Math.Sin(angle / 2);
            Quaternion q = new Quaternion(
                ca2,
                sa2 * unitAxis.x,
                sa2 * unitAxis.y,
                sa2 * unitAxis.z
                );
            return Rotate(q);
        }

        public Vector3d Reflect(Vector3d normal)
        {
            normal.Normalize();
            double dotProduct = Dot(this, normal);
            return this - 2 * dotProduct * normal;
        }

        public double X { 
            get { return x; }
            set { x = value; }
        }

        public double Y
        {
            get { return y; }
            set { y = value; }
        }

        public double Z
        {
            get { return z; }
            set { z = value; }
        }

        public override string ToString()
        {
            return $"{x}, {y}, {z}";
        }

        public Matrix ToColumnMatrix()
        {
            var matrix = new Matrix(3, 1);
            matrix[0,0] = this.X;
            matrix[1,0] = this.Y;
            matrix[2,0] = this.Z;
            return matrix;
        }
    }
}
