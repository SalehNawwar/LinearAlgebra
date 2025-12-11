using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace LinearAlgebra
{
    public class Quaternion
    {
        private double w, x, y, z;

        public Quaternion()
        {
            w = 1;
            x = y = z = 0;
        }
        public Quaternion(Quaternion q)
        {
            w = q.w;
            x = q.x;
            y = q.y;
            z = q.z;
        }
        public Quaternion(double w, double x, double y, double z)
        {
            this.w = w;
            this.x = x;
            this.y = y;
            this.z = z;
        }

        public static Quaternion operator +(Quaternion a)
        {
            return new Quaternion(a.w, a.x, a.y, a.z);
        }

        public static Quaternion operator -(Quaternion a)
        {
            return new Quaternion(-a.w, -a.x, -a.y, -a.z);
        }

        public static Quaternion operator +(Quaternion a, Quaternion b)
        {
            return new Quaternion(a.w + b.w, a.x + b.x, a.y + b.y, a.z + b.z);
        }

        public static Quaternion operator -(Quaternion a, Quaternion b)
        {
            return new Quaternion(a.w - b.w, a.x - b.x, a.y - b.y, a.z - b.z);
        }

        public static Quaternion operator *(double scalar, Quaternion q)
        {
            return new Quaternion(q.w * scalar, q.x * scalar, q.y * scalar, q.z * scalar);
        }
        public static Quaternion operator *(Quaternion q, double scalar)
        {
            return new Quaternion(q.w * scalar, q.x * scalar, q.y * scalar, q.z * scalar);
        }

        public static Quaternion operator /(Quaternion q, double scalar)
        {
            scalar = 1 / scalar;
            return new Quaternion(q.w * scalar, q.x * scalar, q.y * scalar, q.z * scalar);
        }

        public static Quaternion operator +(Quaternion a, double scalar)
        {
            return new Quaternion(a.w + scalar, a.x + scalar, a.y + scalar, a.z + scalar);
        }

        public static Quaternion operator +(double scalar, Quaternion a)
        {
            return new Quaternion(a.w + scalar, a.x + scalar, a.y + scalar, a.z + scalar);
        }

        public static Quaternion operator -(Quaternion a, double scalar)
        {
            return new Quaternion(a.w - scalar, a.x - scalar, a.y - scalar, a.z - scalar);
        }

        public static Quaternion operator -(double scalar, Quaternion a)
        {
            return new Quaternion(scalar - a.w, scalar - a.x, scalar - a.y, scalar - a.z);
        }

        public static Quaternion operator *(Quaternion a, Quaternion b)
        {
            return new Quaternion(
                a.w * b.w - a.x * b.x - a.y * b.y - a.z * b.z,
                a.w * b.x + a.x * b.w + a.y * b.z - a.z * b.y,
                a.w * b.y - a.x * b.z + a.y * b.w + a.z * b.x,
                a.w * b.z + a.x * b.y - a.y * b.x + a.z * b.w
            );
        }

        public Quaternion Conjugate()
        {
            return new Quaternion(w, -x, -y, -z);
        }

        public double Norm2()
        {
            return w * w + x * x + y * y + z * z;
        }
        public double Norm()
        {
            return Math.Sqrt(Norm2());
        }

        public void Normalize()
        {
            double norm = 1/Norm();
            this.w *= norm;
            this.x *= norm;
            this.y *= norm;
            this.z *= norm;
        }

        public double W { get { return w; } }
        public double X { get { return x; } }
        public double Y { get { return y; } }
        public double Z { get { return z; } }
        
        public Matrix ToColumnMatrix()
        {
            var matrix = new Matrix(4, 1);
            matrix[0,0] = this.w;
            matrix[1,0] = this.x;
            matrix[2,0] = this.y;
            matrix[3,0] = this.z;
            return matrix;
        }

        public Matrix ToRotationMatrix()
        {
            var matrix = new Matrix(3, 3);
            matrix[0, 0] = 1 - 2 * (y * y + z * z); matrix[0, 1] = 2 * (-w * z + x * y); matrix[0, 2] = 2 * (w * y + x * z);
            matrix[1, 0] = 2 * (w * z + x * y); matrix[1, 1] = 1 - 2 * (x * x + z * z); matrix[1, 2] = 2 * (-w * x + y * z);
            matrix[2, 0] = 2 * (-w * y + x * z); matrix[2,1] = 2 * (w * x + y * z); matrix[2, 2] = 1 - 2 * (x * x + y * y);

            return matrix;
        }

        public Vector3d ToEuler()
        {
            double roll = Math.Atan2(2 * (w * x + y * z), 1 - 2 * (x * x + y * y));
            double pitch = Math.Asin(2 * (w * y - z * x));
            double yaw = Math.Atan2(2 * (w * z + x * y), 1 - 2 * (y * y + z * z));
            return new Vector3d(roll, pitch, yaw);

        }
    }
}
