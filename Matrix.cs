namespace LinearAlgebra
{
    public class Matrix
    {
        private readonly int m_rows,m_columns;
        private double [,] m_array;
        private Matrix() {
            m_rows = m_columns = 0;
            m_array = new double[1,1];
        }
        public Matrix(int rows,int columns) { 
            this.m_rows = rows;
            this.m_columns = columns;
            this.m_array = new double[rows,columns];
        }

        public static Matrix Identity(int size)
        {
            Matrix identity = new Matrix(size, size);
            for(int i = 0; i < size; i++)
                identity.m_array[i,i] = 1.0;
            return identity;
        }

        public static Matrix operator +(Matrix a)
        {
            Matrix result = new Matrix(a.m_rows, a.m_columns);
            
            for(int i = 0; i < a.m_rows; i++)
                for(int j = 0; j < a.m_columns; j++)
                    result.m_array[i,j] = +a.m_array[i,j];
            return result;
        }

        public static Matrix operator -(Matrix a)
        {
            Matrix result = new Matrix(a.m_rows, a.m_columns);
            
            for(int i = 0; i < a.m_rows; i++)
                for(int j = 0; j < a.m_columns; j++)
                    result.m_array[i,j] = -a.m_array[i,j];
            return result;
        }

        public static Matrix operator +(double scalar, Matrix a)
        {
            Matrix result = new Matrix(a.m_rows, a.m_columns);
            
            for(int i = 0; i < a.m_rows; i++)
                for(int j = 0; j < a.m_columns; j++)
                    result.m_array[i,j] = scalar + a.m_array[i,j];
            return result;
        }

        public static Matrix operator +(Matrix a,double scalar)
        {
            Matrix result = new Matrix(a.m_rows, a.m_columns);

            for (int i = 0; i < a.m_rows; i++)
                for (int j = 0; j < a.m_columns; j++)
                    result.m_array[i, j] = scalar + a.m_array[i, j];
            return result;
        }

        public static Matrix operator -(Matrix a, double scalar)
        {
            Matrix result = new Matrix(a.m_rows, a.m_columns);
            
            for(int i = 0; i < a.m_rows; i++)
                for(int j = 0; j < a.m_columns; j++)
                    result.m_array[i,j] = a.m_array[i,j] - scalar;
            return result;
        }
        public static Matrix operator -(double scalar,Matrix a)
        {
            Matrix result = new Matrix(a.m_rows, a.m_columns);

            for (int i = 0; i < a.m_rows; i++)
                for (int j = 0; j < a.m_columns; j++)
                    result.m_array[i, j] = scalar - a.m_array[i, j];
            return result;
        }

        public static Matrix operator +(Matrix a, Matrix b)
        {
            if (a.m_rows != b.m_rows || a.m_columns != b.m_columns)
                throw new System.ArgumentException("Matrices must have the same dimensions for addition.");
            Matrix result = new Matrix(a.m_rows, a.m_columns);
            
            for(int i = 0; i < a.m_rows; i++)
                for(int j = 0; j < a.m_columns; j++)
                    result.m_array[i,j] = a.m_array[i,j] + b.m_array[i,j];

            return result;
        }

        public static Matrix operator - (Matrix a, Matrix b)
        {
            if (a.m_rows != b.m_rows || a.m_columns != b.m_columns)
                throw new System.ArgumentException("Matrices must have the same dimensions for subtraction.");
            Matrix result = new Matrix(a.m_rows, a.m_columns);
            
            for(int i = 0; i < a.m_rows; i++)
                for(int j = 0; j < a.m_columns; j++)
                    result.m_array[i,j] = a.m_array[i,j] - b.m_array[i,j];
            return result;
        }

        public static Matrix operator * (Matrix a, Matrix b)
        {
            if (a.m_columns != b.m_rows)
                throw new System.ArgumentException("Number of columns of the first matrix must equal number of rows of the second matrix for multiplication.");
            Matrix result = new Matrix(a.m_rows, b.m_columns);
            
            for(int i = 0; i < a.m_rows; i++)
                for(int j = 0; j < b.m_columns; j++)
                    for(int k = 0; k < a.m_columns; k++)
                        result.m_array[i,j] += a.m_array[i,k] * b.m_array[k,j];
            return result;
        }

        public static Matrix operator * (double scalar, Matrix a)
        {
            Matrix result = new Matrix(a.m_rows, a.m_columns);
            
            for(int i = 0; i < a.m_rows; i++)
                for(int j = 0; j < a.m_columns; j++)
                    result.m_array[i,j] = scalar * a.m_array[i,j];
            return result;
        }
        public static Matrix operator * (Matrix a,double scalar)
        {
            Matrix result = new Matrix(a.m_rows, a.m_columns);
            
            for(int i = 0; i < a.m_rows; i++)
                for(int j = 0; j < a.m_columns; j++)
                    result.m_array[i,j] = scalar * a.m_array[i,j];
            return result;
        }
        public static Matrix operator / (Matrix a,double scalar)
        {
            Matrix result = new Matrix(a.m_rows, a.m_columns);
            
            for(int i = 0; i < a.m_rows; i++)
                for(int j = 0; j < a.m_columns; j++)
                    result.m_array[i,j] = a.m_array[i,j] / scalar;
            return result;
        }

        public Matrix Inverse()
        {
            if (m_rows != m_columns)
                throw new System.InvalidOperationException("Only square matrices can be inverted.");
            int n = m_rows;
            Matrix result = Identity(n);
            Matrix copy = new Matrix(n, n);
            // Copy the original matrix
            for (int i = 0; i < n; i++)
                for (int j = 0; j < n; j++)
                    copy.m_array[i, j] = m_array[i, j];
            // Perform Gaussian elimination
            for (int i = 0; i < n; i++)
            {
                // Find pivot
                double pivot = copy.m_array[i, i];
                if (pivot == 0)
                    throw new System.InvalidOperationException("Matrix is singular and cannot be inverted.");
                // Normalize pivot row
                for (int j = 0; j < n; j++)
                {
                    copy.m_array[i, j] /= pivot;
                    result.m_array[i, j] /= pivot;
                }
                // Eliminate other rows
                for (int k = 0; k < n; k++)
                {
                    if (k == i) continue;
                    double factor = copy.m_array[k, i];
                    for (int j = 0; j < n; j++)
                    {
                        copy.m_array[k, j] -= factor * copy.m_array[i, j];
                        result.m_array[k, j] -= factor * result.m_array[i, j];
                    }
                }
            }
            return result;
        }

        public Matrix Trans() { 
            Matrix result = new Matrix(m_columns, m_rows);
            for(int i = 0; i < m_rows; i++)
                for(int j = 0; j < m_columns; j++)
                    result.m_array[j,i] = m_array[i,j];
            return result;
        }

        public Matrix Range(int rowStart, int rowEnd, int colStart, int colEnd)
        {
            if (rowStart < 0 || rowEnd >= m_rows || colStart < 0 || colEnd >= m_columns || rowStart > rowEnd || colStart > colEnd)
                throw new System.ArgumentOutOfRangeException("Invalid range specified.");
            Matrix result = new Matrix(rowEnd - rowStart + 1, colEnd - colStart + 1);
            for (int i = rowStart; i <= rowEnd; i++)
                for (int j = colStart; j <= colEnd; j++)
                    result.m_array[i - rowStart, j - colStart] = m_array[i, j];
            return result;
        }

        public Matrix Assign(Matrix source, int destRowStart, int destColStart)
        {
            if (destRowStart < 0 || destColStart < 0 || destRowStart + source.m_rows > m_rows || destColStart + source.m_columns > m_columns)
                throw new System.ArgumentOutOfRangeException("Source matrix does not fit in the destination matrix at the specified position.");
            for (int i = 0; i < source.m_rows; i++)
                for (int j = 0; j < source.m_columns; j++)
                    m_array[destRowStart + i, destColStart + j] = source.m_array[i, j];
            return this;
        }

        public Matrix MergeV(Matrix source)
        {
            if(source.m_columns != m_columns)
            {
                throw new System.ArgumentException("Matrices must have the same number of columns to merge vertically.");
            }

            Matrix result = new Matrix(m_rows + source.m_rows, m_columns);
            result.Assign(this, 0, 0);
            return result.Assign(source, m_rows, 0);
        }

        public Matrix MergeH(Matrix source)
        {
            if (source.m_rows != m_rows)
            {
                throw new System.ArgumentException("Matrices must have the same number of rows to merge horizontally.");
            }

            Matrix result = new Matrix(m_rows, m_columns + source.m_columns);
            result.Assign(this, 0, 0);
            return result.Assign(source, 0, m_columns);
        }

        
        public int Rows
        {
            get { return m_rows; }
        }

        public int Columns 
        {
            get { return m_columns; } 
        }


        public double this[int row, int column]
        {
            get 
            {
                return m_array[row,column];
            }
            set 
            {
                m_array[row,column] = value;
            }
        }

        public override string ToString()
        {
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            for(int i = 0; i < m_rows; i++)
            {
                sb.Append("\n[ ");
                for(int j = 0; j < m_columns; j++)
                {
                    sb.Append(m_array[i,j].ToString("F2"));
                    if (j < m_columns - 1)
                        sb.Append(", ");
                }
                sb.Append(" ]\n");
            }
            return sb.ToString();
        }
    }
}
