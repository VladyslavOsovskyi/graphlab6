using System;
using System.Collections.Generic;
using System.IO;

namespace Lab6Graph
{
    public class Point3D
    {
        public float X { get; set; }
        public float Y { get; set; }
        public float Z { get; set; }

        public Point3D(float x, float y, float z)
        {
            X = x; Y = y; Z = z;
        }
    }

    public class Polyhedron
    {
        public List<Point3D> Vertices { get; set; } = new List<Point3D>();

        public int[,] Matrix { get; set; }

        public void LoadFromFile(string path)
        {
            Vertices.Clear();
            string[] lines = File.ReadAllLines(path);

            int n = int.Parse(lines[0]);
            Matrix = new int[n, n];

            for (int i = 1; i <= n; i++)
            {
                string[] coords = lines[i].Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                float x = Convert.ToSingle(coords[0]);
                float y = Convert.ToSingle(coords[1]);
                float z = Convert.ToSingle(coords[2]);
                Vertices.Add(new Point3D(x, y, z));
            }

            for (int i = 0; i < n; i++)
            {
                string[] row = lines[n + 1 + i].Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                for (int j = 0; j < n; j++)
                {
                    Matrix[i, j] = int.Parse(row[j]);
                }
            }
        }

        public Point3D GetCenter()
        {
            float sumX = 0, sumY = 0, sumZ = 0;
            foreach (var v in Vertices)
            {
                sumX += v.X;
                sumY += v.Y;
                sumZ += v.Z;
            }
            int n = Vertices.Count;
            return new Point3D(sumX / n, sumY / n, sumZ / n);
        }

        // =========================================================
        //                 МАТРИЧНИЙ ДВИГУН (ЛАБА 5)
        // =========================================================

        // Множення двох матриць 4x4
        private float[,] MultiplyMatrices(float[,] m1, float[,] m2)
        {
            float[,] result = new float[4, 4];
            for (int i = 0; i < 4; i++)
                for (int j = 0; j < 4; j++)
                    for (int k = 0; k < 4; k++)
                        result[i, j] += m1[i, k] * m2[k, j];
            return result;
        }

        // Створення матриці зсуву
        private float[,] GetTranslationMatrix(float dx, float dy, float dz)
        {
            return new float[,] {
                { 1, 0, 0, dx },
                { 0, 1, 0, dy },
                { 0, 0, 1, dz },
                { 0, 0, 0, 1  }
            };
        }

        // Застосування фінальної матриці перетворення до точки (з однорідною координатою W=1)
        private Point3D TransformPoint(Point3D p, float[,] m)
        {
            float x = m[0, 0] * p.X + m[0, 1] * p.Y + m[0, 2] * p.Z + m[0, 3] * 1;
            float y = m[1, 0] * p.X + m[1, 1] * p.Y + m[1, 2] * p.Z + m[1, 3] * 1;
            float z = m[2, 0] * p.X + m[2, 1] * p.Y + m[2, 2] * p.Z + m[2, 3] * 1;
            return new Point3D(x, y, z);
        }

        // =========================================================
        //     КОМПОЗИТНІ ПЕРЕТВОРЕННЯ В ОДНОРІДНИХ КООРДИНАТАХ
        // =========================================================

        public void Scale(float factor)
        {
            Point3D c = GetCenter();
            float[,] T1 = GetTranslationMatrix(-c.X, -c.Y, -c.Z); // Зсув до початку координат

            float[,] S = new float[,] {
                { factor, 0,      0,      0 },
                { 0,      factor, 0,      0 },
                { 0,      0,      factor, 0 },
                { 0,      0,      0,      1 }
            };

            float[,] T2 = GetTranslationMatrix(c.X, c.Y, c.Z); // Зсув назад

            // Композиція: T2 * S * T1
            float[,] finalMatrix = MultiplyMatrices(T2, MultiplyMatrices(S, T1));

            foreach (var v in Vertices)
            {
                Point3D newP = TransformPoint(v, finalMatrix);
                v.X = newP.X; v.Y = newP.Y; v.Z = newP.Z;
            }
        }

        public void RotateX(float angleDeg)
        {
            float angleRad = (float)(angleDeg * Math.PI / 180.0);
            float cos = (float)Math.Cos(angleRad);
            float sin = (float)Math.Sin(angleRad);
            Point3D c = GetCenter();

            float[,] T1 = GetTranslationMatrix(-c.X, -c.Y, -c.Z);

            float[,] R = new float[,] {
                { 1, 0,    0,   0 },
                { 0, cos, -sin, 0 },
                { 0, sin,  cos, 0 },
                { 0, 0,    0,   1 }
            };

            float[,] T2 = GetTranslationMatrix(c.X, c.Y, c.Z);
            float[,] finalMatrix = MultiplyMatrices(T2, MultiplyMatrices(R, T1));

            foreach (var v in Vertices)
            {
                Point3D newP = TransformPoint(v, finalMatrix);
                v.X = newP.X; v.Y = newP.Y; v.Z = newP.Z;
            }
        }

        public void RotateY(float angleDeg)
        {
            float angleRad = (float)(angleDeg * Math.PI / 180.0);
            float cos = (float)Math.Cos(angleRad);
            float sin = (float)Math.Sin(angleRad);
            Point3D c = GetCenter();

            float[,] T1 = GetTranslationMatrix(-c.X, -c.Y, -c.Z);

            float[,] R = new float[,] {
                {  cos, 0, sin, 0 },
                {  0,   1, 0,   0 },
                { -sin, 0, cos, 0 },
                {  0,   0, 0,   1 }
            };

            float[,] T2 = GetTranslationMatrix(c.X, c.Y, c.Z);
            float[,] finalMatrix = MultiplyMatrices(T2, MultiplyMatrices(R, T1));

            foreach (var v in Vertices)
            {
                Point3D newP = TransformPoint(v, finalMatrix);
                v.X = newP.X; v.Y = newP.Y; v.Z = newP.Z;
            }
        }

        public void RotateZ(float angleDeg)
        {
            float angleRad = (float)(angleDeg * Math.PI / 180.0);
            float cos = (float)Math.Cos(angleRad);
            float sin = (float)Math.Sin(angleRad);
            Point3D c = GetCenter();

            float[,] T1 = GetTranslationMatrix(-c.X, -c.Y, -c.Z);

            float[,] R = new float[,] {
                { cos, -sin, 0, 0 },
                { sin,  cos, 0, 0 },
                { 0,    0,   1, 0 },
                { 0,    0,   0, 1 }
            };

            float[,] T2 = GetTranslationMatrix(c.X, c.Y, c.Z);
            float[,] finalMatrix = MultiplyMatrices(T2, MultiplyMatrices(R, T1));

            foreach (var v in Vertices)
            {
                Point3D newP = TransformPoint(v, finalMatrix);
                v.X = newP.X; v.Y = newP.Y; v.Z = newP.Z;
            }
        }
    }
}