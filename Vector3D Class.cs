namespace Vector3DClass
{
    [System.Serializable]
    public class Vector3D
    {
        #region Private Variables
        float x, y, z;
        float W;

        #endregion

        #region Constructors
        public Vector3D() //Constructor that sets all components to 0
        {
            x = 0;
            y = 0;
            z = 0;
            W = 1;
        }
        public Vector3D(Vector3D v) //Constructor that creates a copy of the supplied Vector3D v
        {
            x = v.x;
            y = v.y;
            z = v.z;
            W = v.W;
        }
        public Vector3D(float a, float b, float c) //Constructor that sets the x, y, and z components to supplied values.
        {
            x = a;
            y = b;
            z = c;
            W = 1;
        }

        public Vector3D(float a, float b, float c, float w) //Constructor that sets the x, y, and z components to supplied values.
        {
            x = a;
            y = b;
            z = c;
            W = w;
        }

        #endregion

        #region Setters

        public void SetRectGivenRect(float a, float b) //2D Rectangular Component Setter
        {
            x = a;
            y = b;
        }
        public void SetRectGivenRect(float a, float b, float c) //3D Rectangular Component Setter
        {
            x = a;
            y = b;
            z = c;
        }
        public void SetRectGivenPolar(float magnitude, float heading)
        {
            heading = DegreesToRadians(heading);

            x = magnitude * (float)(Math.Cos(heading));
            y = magnitude * (float)(Math.Sin(heading));
        }
        public void SetRectGivenMagHeadPitch(float magnitude, float heading, float pitch)
        {
            heading = DegreesToRadians(heading);
            pitch = DegreesToRadians(pitch);

            x = magnitude * (float)Math.Cos(pitch) * (float)Math.Cos(heading);
            y = magnitude * (float)Math.Cos(pitch) * (float)Math.Sin(heading);
            z = magnitude * (float)Math.Sin(pitch);
        }

        #endregion

        #region Printers

        public string PrintRect() //Returns the vector as a string
        {
            string s = $"({x:N2}, {y:N2}, {z:N2}, {W:N2})";
            return s;
        }
        public string PrintMag() //Returns the magnitude squared as a string
        {
            float n = MathF.Sqrt(x * x + y * y + z * z);
            return n.ToString();
        }

        public string PrintPolar()
        {
            string polarForm = ($"{GetMag()}@{GetHeading()} degrees");
            return polarForm;
        }

        #endregion

        #region Getters

        public float GetMag() //Gets the magnitude of the Vector
        {
            float n = MathF.Sqrt(x * x + y * y + z * z);
            return n;
        }
        public float GetMagSq() //Gets the magnitude squared of the vector
        {
            float n = x * x + y * y + z * z;
            return n;
        }

        //Getters
        public float GetX()
        {
            return x;
        }
        public float GetY()
        {
            return y;
        }
        public float GetZ()
        {
            return z;
        }
        public float GetW()
        {
            return W;
        }

        public float GetPitch()
        {
            float P;
            if (GetMag() == 0)
            {
                P = 0;
            }
            else
            {
                P = (float)Math.Asin(z / GetMag());
                P = RadiansToDegrees(P);
            }

            return P;
        }

        public float GetHeading() //Returns the heading of a Vector3D
        {
            float H;
            float value = (float)Math.Sqrt(x * x + y * y);
            if (value == 0)
            {
                H = 0;
            }
            else
            {
                value = x / value;
                H = (float)Math.Acos(value);
                H = RadiansToDegrees(H);

                if (y < 0)
                {
                    H = 360 - H;
                }
            }
            return H;
        }

        #endregion

        #region Overloaded Operators
        public static Vector3D operator +(Vector3D a, Vector3D b) //This will overload the + operator to add two vectors
        {
            Vector3D sum = new Vector3D();
            sum.SetRectGivenRect(a.GetX() + b.GetX(), a.GetY() + b.GetY(), a.GetZ() + b.GetZ());
            return sum;
        }

        public static Vector3D operator -(Vector3D a, Vector3D b) //This will overload the - operator to subtract two vectors
        {
            Vector3D v = new Vector3D();
            v.x = a.GetX() - b.GetX();
            v.y = a.GetY() - b.GetY();
            v.z = a.GetZ() - b.GetZ();
            return v;
        }
        public static Vector3D operator *(float scalar, Vector3D a) //This will overload the * operator to multiply a scalar and a vector
        {
            Vector3D v = new Vector3D();
            v.x = scalar * a.GetX();
            v.y = scalar * a.GetY();
            v.z = scalar * a.GetZ();
            return v;
        }

        public static Vector3D operator *(Vector3D a, float scalar) //This will overload the * operator to multiply a scalar and a vector
        {
            Vector3D v = new Vector3D();
            v.x = scalar * a.GetX();
            v.y = scalar * a.GetY();
            v.z = scalar * a.GetZ();
            return v;
        }

        public static Vector3D operator ~(Vector3D v) //This will overload the ~ operator to normalize a vector
        {
            float m = v.GetMag();
            if (m == 0f) //Account for division by zero
            {
                v.SetRectGivenRect(0f, 0f, 0f);
            }
            else
            {
                float n = 1f / m;

                v.x *= n;
                v.y *= n;
                v.z *= n;
            }
            return v;
        }
        #endregion

        #region processes

        float DegreesToRadians(float input) //Converts degrees to radians
        {
            input *= ((float)Math.PI / 180f);
            return input;
        }

        float RadiansToDegrees(float input) //Converts radians to degrees
        {
            input *= (180f / (float)Math.PI);
            return input;
        }

        public static float DotProduct(Vector3D a, Vector3D b) //Calculates the dot product of 2 vectors
        {
            float dotProd = (a.x * b.x) + (a.y * b.y) + (a.z * b.z);
            return dotProd;
        }

        public static float DotProduct4D(Vector3D a, Vector3D b) //Calculates the dot product of 2 vectors including w
        {
            float dotProd = (a.x * b.x) + (a.y * b.y) + (a.z * b.z) + (a.W * b.W);
            return dotProd;
        }

        float CalcTheta(Vector3D a, Vector3D b) //Returns IN RADIANS
        {
            float theta = ((DotProduct(a, b)) * (1 / (a.GetMag() * b.GetMag())));
            return theta;
        }

        static float CalcAlphaRad(Vector3D a) //Returns IN RADIANS
        {
            return (float)Math.Acos(a.GetX() / a.GetMag());
        }
        static float CalcBetaRad(Vector3D a) //Returns IN RADIANS
        {
            return (float)Math.Acos(a.GetY() / a.GetMag());
        }
        static float CalcGammaRad(Vector3D a) //Returns IN RADIANS
        {
            return (float)Math.Acos(a.GetZ() / a.GetMag());
        }

        //Returns the parallel projection of vector u onto vector v
        public static Vector3D GetParallelProj(Vector3D u, Vector3D v)
        {
            float value = DotProduct(u, v);
            value /= v.GetMagSq();
            return value * v;
        }

        //Returns the perpendicular projection of vector u onto vector v
        public static Vector3D GetPerpProj(Vector3D u, Vector3D v)
        {
            return u - GetParallelProj(u, v);
        }

        //Returns the cross product of 2 vectors
        public static Vector3D CrossProductComponent(Vector3D u, Vector3D v)
        {
            float x = u.y * v.z - u.z * v.y;
            float y = u.z * v.x - u.x * v.z;
            float z = u.x * v.y - u.y * v.x;
            return new Vector3D(x, y, z);
        }

        public static Vector3D ClosestPointOnLine(Vector3D Q, Vector3D P, Vector3D d)
        {
            Vector3D PQ = Q - P;
            return new Vector3D(P + GetParallelProj(PQ, d));
        }

        public static Vector3D ClosestPointOnPlane(Vector3D Q, Vector3D P, Vector3D n)
        {
            Vector3D PQ = Q - P;
            return new Vector3D(Q - GetParallelProj(n, PQ));
        }

        public static Vector3D ConvertStringToVector(string input)
        {
            string[] inputs = input.Trim().Split(',');

            float x = float.Parse(inputs[0]);
            float y = float.Parse(inputs[1]);
            float z = inputs.Length > 2 ? float.Parse(inputs[2]) : 0f; // 2D input: z defaults to 0
            float w = inputs.Length > 3 ? float.Parse(inputs[3]) : 1f; // w defaults to 1

            return new Vector3D(x, y, z, w);
        }

        #endregion

        #region MatrixTransformations

        // Translates a matrix 
        public static Vector3D MatrixTranslation(Vector3D vertex, Vector3D translation)
        {
            Vector3D row1 = new Vector3D(1, 0, 0, translation.GetX());
            Vector3D row2 = new Vector3D(0, 1, 0, translation.GetY());
            Vector3D row3 = new Vector3D(0, 0, 1, translation.GetZ());
            Vector3D row4 = new Vector3D(0, 0, 0, 1);

            return new Vector3D(
                DotProduct4D(row1, vertex),
                DotProduct4D(row2, vertex),
                DotProduct4D(row3, vertex),
                DotProduct4D(row4, vertex));
        }

        // Applies a 4x4 matrix (given as 4 row vectors) to a vertex, essentially a helper for matrix multiplication
        private static Vector3D ApplyMatrix(Vector3D r1, Vector3D r2, Vector3D r3, Vector3D r4, Vector3D vertex)
        {
            return new Vector3D(
                DotProduct4D(r1, vertex),
                DotProduct4D(r2, vertex),
                DotProduct4D(r3, vertex),
                DotProduct4D(r4, vertex));
        }

        // Raw scaling (at the origin)
        public static Vector3D MatrixRawScale(Vector3D vertex, float sx, float sy, float sz)
        {
            return ApplyMatrix(
                new Vector3D(sx, 0, 0, 0),
                new Vector3D(0, sy, 0, 0),
                new Vector3D(0, 0, sz, 0),
                new Vector3D(0, 0, 0, 1),
                vertex);
        }

        // Scaling about a center: translate center to origin, scale, translate back
        public static Vector3D MatrixCenterScale(Vector3D vertex, Vector3D center, float sx, float sy, float sz)
        {
            Vector3D toOrigin = new Vector3D(-center.GetX(), -center.GetY(), -center.GetZ());
            Vector3D back = new Vector3D(center.GetX(), center.GetY(), center.GetZ());

            Vector3D v = MatrixTranslation(vertex, toOrigin); //Translate to relative position to the origin
            v = MatrixRawScale(v, sx, sy, sz); //Scale
            v = MatrixTranslation(v, back); //Translate back
            return v;
        }

        // Rotation about the X-axis (right-hand rule)
        public static Vector3D MatrixRotateX(Vector3D vertex, float theta)
        {
            float c = MathF.Cos(theta); //Calculate ahead of time
            float s = MathF.Sin(theta); //Calculate ahead of time

            return ApplyMatrix(
                new Vector3D(1, 0, 0, 0),
                new Vector3D(0, c, -s, 0),
                new Vector3D(0, s, c, 0),
                new Vector3D(0, 0, 0, 1),
                vertex);
        }

        // Rotation about the Y-axis (right-hand rule)
        public static Vector3D MatrixRotateY(Vector3D vertex, float theta)
        {
            float c = MathF.Cos(theta); //Calculate ahead of time
            float s = MathF.Sin(theta); //Calculate ahead of time

            return ApplyMatrix(
                new Vector3D(c, 0, s, 0),
                new Vector3D(0, 1, 0, 0),
                new Vector3D(-s, 0, c, 0),
                new Vector3D(0, 0, 0, 1),
                vertex);
        }

        // Rotation about the Z-axis (right-hand rule)
        public static Vector3D MatrixRotateZ(Vector3D vertex, float theta)
        {
            float c = MathF.Cos(theta); //Calculate ahead of time
            float s = MathF.Sin(theta); //Calculate ahead of time

            return ApplyMatrix(
                new Vector3D(c, -s, 0, 0),
                new Vector3D(s, c, 0, 0),
                new Vector3D(0, 0, 1, 0),
                new Vector3D(0, 0, 0, 1),
                vertex);
        }

        // Rotation about an arbitrary axis through point p with direction d
        public static Vector3D MatrixRotateArbitrary(Vector3D vertex, Vector3D p, Vector3D d, float theta)
        {
            if (d.GetMagSq() < 1e-12f) return new Vector3D(vertex);// zero-length axis, nothing to rotate about

            Vector3D zAxis = new Vector3D(0, 0, 1); //Get Z axis
            Vector3D w = GetPerpProj(d, zAxis); //Get the perpendicular projection of d on the z axis

            float gamma = 0;
            if (w.GetMagSq() > 1e-12f)// if w is zero, d is already on the z-axis
            {
                gamma = CalcBetaRad(w); //Calculate the gamma 
                if (w.GetX() < 0) gamma = -gamma;
            }

            Vector3D v = MatrixRotateZ(d, gamma);
            float beta = CalcGammaRad(v);

            Vector3D negP = new Vector3D(-p.GetX(), -p.GetY(), -p.GetZ());

            Vector3D result = MatrixTranslation(vertex, negP); //Translate in the direction -P
            result = MatrixRotateZ(result, gamma); //Move to align with Z axis
            result = MatrixRotateX(result, beta); // Rotate around X axis
            result = MatrixRotateZ(result, theta); // Rotate about Z axis by theta
            result = MatrixRotateX(result, -beta); // rotate back around X axis
            result = MatrixRotateZ(result, -gamma); // rotate back around Z axis
            result = MatrixTranslation(result, p); // translate back in the direction of P
            return result;
        }

        #endregion

    } // end class Vector3D

} // end namespace
