using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;

namespace PolyhedronLab
{
    public class Light
    {
        public Point3D Position = new Point3D(10, 10, 10);
        public Color Color = Color.White;
        public double Intensity = 1.0;
    }

    public class Renderer
    {
        public double RotX { get; set; } = 25;
        public double RotY { get; set; } = -35;
        public bool PerspectiveMode { get; set; } = false;

        public Color ObjectColor { get; set; } = Color.SteelBlue;
        public Light Light { get; set; } = new Light();
        public bool UsePhong { get; set; } = true;
        public bool UseTexture { get; set; } = true;

        private Bitmap textureBitmap;

        public Renderer()
        {
            // Генерируем текстуру 64x64 в шахматную клетку
            textureBitmap = new Bitmap(64, 64);
            using (var g = Graphics.FromImage(textureBitmap))
            {
                g.Clear(Color.LightGray);
                using (var brush = new SolidBrush(Color.DarkSlateGray))
                {
                    int size = 8;
                    for (int y = 0; y < 64; y += size)
                        for (int x = 0; x < 64; x += size)
                            if ((x / size + y / size) % 2 == 0)
                                g.FillRectangle(brush, x, y, size, size);
                }
            }
        }

        private Matrix4x4 ViewMatrix() => Matrix4x4.RotateX(RotX) * Matrix4x4.RotateY(RotY);

        public void Draw(Graphics g, Polyhedron poly, int cx, int cy)
        {
            if (poly == null || poly.Vertices.Count == 0) return;
            var view = ViewMatrix();
            double baseScale = 100.0, cameraDist = 15.0;
            DrawAxes(g, cx, cy, view, Math.Min(cx, cy) * 0.8);

            var projected = new PointF[poly.Vertices.Count];
            var viewCoords = new Point3D[poly.Vertices.Count];
            var depths = new double[poly.Vertices.Count];
            var worldCoords = new Point3D[poly.Vertices.Count];

            for (int i = 0; i < poly.Vertices.Count; i++)
            {
                var world = poly.Vertices[i];
                worldCoords[i] = world;
                var v = world.Apply(view);
                viewCoords[i] = v;
                if (PerspectiveMode)
                {
                    double zDist = cameraDist - v.Z; if (zDist < 0.1) zDist = 0.1;
                    double pScale = cameraDist / zDist;
                    projected[i] = new PointF((float)(cx + v.X * pScale * baseScale), (float)(cy - v.Y * pScale * baseScale));
                    depths[i] = zDist; // Сохраняем Z для перспективной коррекции
                }
                else
                {
                    projected[i] = new PointF((float)(cx + v.X * baseScale), (float)(cy - v.Y * baseScale));
                    depths[i] = 1.0; // Для ортографической проекции коррекция не нужна (Z=1)
                }
            }

            var vertexNormals = poly.ComputeVertexNormals();

            // Удаление нелицевых граней (Back-face culling)
            var visibleFaces = new List<(Face face, double avg)>();
            foreach (var face in poly.Faces)
            {
                if (face.Indices.Count < 3) continue;
                var p0 = viewCoords[face.Indices[0]];
                var p1 = viewCoords[face.Indices[1]];
                var p2 = viewCoords[face.Indices[2]];
                var n = Point3D.Cross(p1 - p0, p2 - p0).Normalized();

                // Если нормаль смотрит от нас — грань нелицевая
                if (Point3D.Dot(n, new Point3D(0, 0, -1)) > 0) continue;

                double sum = 0;
                foreach (var idx in face.Indices) sum += depths[idx];
                visibleFaces.Add((face, sum / face.Indices.Count));
            }
            visibleFaces.Sort((a, b) => a.avg.CompareTo(b.avg)); // Сортировка по глубине

            int width = (int)Math.Max(1, g.VisibleClipBounds.Width);
            int height = (int)Math.Max(1, g.VisibleClipBounds.Height);

            using (var bmp = new Bitmap(width, height, PixelFormat.Format32bppArgb))
            {
                var bmpData = bmp.LockBits(new Rectangle(0, 0, width, height), ImageLockMode.WriteOnly, bmp.PixelFormat);
                int stride = bmpData.Stride;
                IntPtr ptr = bmpData.Scan0;
                int bytes = Math.Abs(stride) * height;
                byte[] rgbValues = new byte[bytes];

                // Белый фон
                for (int i = 0; i < rgbValues.Length; i += 4)
                {
                    rgbValues[i] = 255; rgbValues[i + 1] = 255; rgbValues[i + 2] = 255; rgbValues[i + 3] = 255;
                }

                foreach (var (face, _) in visibleFaces)
                {
                    var pts = new PointF[face.Indices.Count];
                    var colors = new Color[face.Indices.Count]; // Для Гуро
                    var norms = new Point3D[face.Indices.Count]; // Для Фонга
                    var uvs = new Point2D[face.Indices.Count]; // Для текстуры
                    var zVals = new double[face.Indices.Count]; // Для перспективы

                    for (int i = 0; i < face.Indices.Count; i++)
                    {
                        int vi = face.Indices[i];
                        pts[i] = projected[vi];
                        norms[i] = vertexNormals[vi];
                        zVals[i] = depths[vi];
                        colors[i] = ShadeLambert(worldCoords[vi], vertexNormals[vi]);

                        // Берем UV, если есть, иначе (0,0)
                        uvs[i] = (poly.UVs.Count > vi) ? poly.UVs[vi] : new Point2D(0, 0);
                    }

                    // Собираем мировые координаты для текущей грани
                    Point3D[] faceWorlds = new Point3D[pts.Length];
                    for (int i = 0; i < pts.Length; i++) faceWorlds[i] = worldCoords[face.Indices[i]];

                    // Заливаем грань целиком билинейной интерполяцией
                    RasterizePolygon(rgbValues, width, height, stride, pts, colors, norms, faceWorlds, uvs, zVals);
                }

                System.Runtime.InteropServices.Marshal.Copy(rgbValues, 0, ptr, bytes);
                bmp.UnlockBits(bmpData);
                g.DrawImage(bmp, 0, 0);
            }

            // Контуры
            foreach (var (face, _) in visibleFaces)
            {
                var pts = new PointF[face.Indices.Count];
                for (int i = 0; i < face.Indices.Count; i++) pts[i] = projected[face.Indices[i]];
                using (var pen = new Pen(Color.FromArgb(60, 0, 0, 60), 1f)) g.DrawPolygon(pen, pts);
            }
        }

        private Color ShadeLambert(Point3D point, Point3D normal)
        {
            var L = (Light.Position - point).Normalized();
            var N = normal.Normalized();
            double diff = Math.Max(0.0, Point3D.Dot(N, L));
            double ambient = 0.2;
            double k = ambient + diff * Light.Intensity * 0.8;

            int r = (int)Math.Min(255, ObjectColor.R * Light.Color.R / 255.0 * k);
            int gg = (int)Math.Min(255, ObjectColor.G * Light.Color.G / 255.0 * k);
            int b = (int)Math.Min(255, ObjectColor.B * Light.Color.B / 255.0 * k);
            return Color.FromArgb(255, r, gg, b);
        }

        // 1.2 Модель туншейдинг
        private Color ShadeToon(Point3D point, Point3D normal)
        {
            var L = (Light.Position - point).Normalized();
            var N = normal.Normalized();
            double diff = Math.Max(0.0, Point3D.Dot(N, L));

            // 4 полосы яркости
            double k;
            if (diff < 0.20) k = 0.30;
            else if (diff < 0.50) k = 0.55;
            else if (diff < 0.80) k = 0.80;
            else k = 1.00;

            int r = (int)Math.Min(255, ObjectColor.R * Light.Color.R / 255.0 * k);
            int gg = (int)Math.Min(255, ObjectColor.G * Light.Color.G / 255.0 * k);
            int b = (int)Math.Min(255, ObjectColor.B * Light.Color.B / 255.0 * k);
            return Color.FromArgb(255, r, gg, b);
        }

        private void RasterizePolygon(byte[] rgbValues, int imgWidth, int imgHeight, int stride,
    PointF[] pts, Color[] colors, Point3D[] norms, Point3D[] wCoords, Point2D[] uvs, double[] zVals)
        {
            int n = pts.Length;
            if (n < 3) return;

            double minYf = double.MaxValue, maxYf = double.MinValue;
            for (int i = 0; i < n; i++)
            {
                if (pts[i].Y < minYf) minYf = pts[i].Y;
                if (pts[i].Y > maxYf) maxYf = pts[i].Y;
            }
            int minY = (int)Math.Max(0, Math.Floor(minYf));
            int maxY = (int)Math.Min(imgHeight - 1, Math.Ceiling(maxYf));

            for (int y = minY; y <= maxY; y++)
            {
                int rowOffset = y * stride;
                List<Intersection> intersections = new List<Intersection>();

                // 1-й проход: находим пересечения скан-линии с рёбрами (линейная интерполяция по Y)
                for (int i = 0; i < n; i++)
                {
                    int j = (i + 1) % n;
                    PointF p1 = pts[i];
                    PointF p2 = pts[j];

                    if (p1.Y == p2.Y) continue; // горизонтальное ребро пропускаем

                    if ((y >= p1.Y && y < p2.Y) || (y >= p2.Y && y < p1.Y))
                    {
                        double t = (y - p1.Y) / (p2.Y - p1.Y);
                        double x = p1.X + t * (p2.X - p1.X);

                        intersections.Add(new Intersection
                        {
                            X = x,
                            C = InterpolateColor(colors[i], colors[j], t),
                            N = InterpolatePoint3D(norms[i], norms[j], t),
                            W = InterpolatePoint3D(wCoords[i], wCoords[j], t),
                            UV = InterpolatePoint2D(uvs[i], uvs[j], t),
                            Z = zVals[i] + t * (zVals[j] - zVals[i])
                        });
                    }
                }

                if (intersections.Count < 2) continue;
                intersections.Sort((a, b) => a.X.CompareTo(b.X));

                var left = intersections[0];
                var right = intersections[intersections.Count - 1];

                int startX = (int)Math.Max(0, Math.Ceiling(left.X));
                int endX = (int)Math.Min(imgWidth - 1, Math.Floor(right.X));

                if (startX > endX) continue;

                // 2-й проход: интерполяция вдоль строки (линейная интерполяция по X)
                for (int x = startX; x <= endX; x++)
                {
                    double t = (right.X - left.X) > 1e-5 ? (x - left.X) / (right.X - left.X) : 0;

                    Color c = InterpolateColor(left.C, right.C, t);
                    Point3D nrm = InterpolatePoint3D(left.N, right.N, t);
                    Point3D wPos = InterpolatePoint3D(left.W, right.W, t);
                    Point2D uv = InterpolatePoint2D(left.UV, right.UV, t);

                    int r, gg, bCol;

                    if (UseTexture)
                    {
                        int texX = (int)(uv.U * (textureBitmap.Width - 1)) % textureBitmap.Width;
                        int texY = (int)(uv.V * (textureBitmap.Height - 1)) % textureBitmap.Height;
                        if (texX < 0) texX += textureBitmap.Width;
                        if (texY < 0) texY += textureBitmap.Height;

                        var texColor = textureBitmap.GetPixel(texX, texY);
                        Point3D interpN = nrm.Normalized();
                        var lightCol = UsePhong ? ShadeToon(wPos, interpN) : ShadeLambert(wPos, interpN);

                        r = texColor.R * lightCol.R / 255;
                        gg = texColor.G * lightCol.G / 255;
                        bCol = texColor.B * lightCol.B / 255;
                    }
                    else if (UsePhong)
                    {
                        // 1.2 Шейдинг Фонга для туншейдинга
                        Point3D interpN = nrm.Normalized();
                        var pc = ShadeToon(wPos, interpN);
                        r = pc.R; gg = pc.G; bCol = pc.B;
                    }
                    else
                    {
                        // 1.1 Шейдинг Гуро для Ламберта
                        r = c.R; gg = c.G; bCol = c.B;
                    }

                    int idx = rowOffset + x * 4;
                    if (idx >= 0 && idx < rgbValues.Length - 3)
                    {
                        rgbValues[idx] = (byte)Math.Clamp(bCol, 0, 255);
                        rgbValues[idx + 1] = (byte)Math.Clamp(gg, 0, 255);
                        rgbValues[idx + 2] = (byte)Math.Clamp(r, 0, 255);
                        rgbValues[idx + 3] = 255;
                    }
                }
            }
        }

        // Вспомогательные методы и структура
        private struct Intersection
        {
            public double X;
            public Color C;
            public Point3D N;
            public Point3D W;
            public Point2D UV;
            public double Z;
        }

        private Color InterpolateColor(Color c1, Color c2, double t)
        {
            return Color.FromArgb(
                (int)(c1.R + (c2.R - c1.R) * t),
                (int)(c1.G + (c2.G - c1.G) * t),
                (int)(c1.B + (c2.B - c1.B) * t));
        }

        private Point3D InterpolatePoint3D(Point3D p1, Point3D p2, double t)
        {
            return new Point3D(
                p1.X + (p2.X - p1.X) * t,
                p1.Y + (p2.Y - p1.Y) * t,
                p1.Z + (p2.Z - p1.Z) * t);
        }

        private Point2D InterpolatePoint2D(Point2D p1, Point2D p2, double t)
        {
            return new Point2D(
                p1.U + (p2.U - p1.U) * t,
                p1.V + (p2.V - p1.V) * t);
        }

        private void DrawAxes(Graphics g, int cx, int cy, Matrix4x4 view, double len)
        {
            PointF Proj(Point3D p)
            {
                var v = p.Apply(view);
                double sx = cx + v.X, sy = cy - v.Y;
                double dx = sx - cx, dy = sy - cy, l = Math.Sqrt(dx * dx + dy * dy);
                if (l > 0) { sx = cx + dx / l * len; sy = cy + dy / l * len; }
                return new PointF((float)sx, (float)sy);
            }
            var p0 = new PointF(cx, cy);
            var px = Proj(new Point3D(1, 0, 0));
            var py = Proj(new Point3D(0, 1, 0));
            var pz = Proj(new Point3D(0, 0, 1));
            using (var pen = new Pen(Color.Red, 3f)) { g.DrawLine(pen, p0, px); g.DrawString("X", SystemFonts.DefaultFont, Brushes.Red, px.X + 5, px.Y); }
            using (var pen = new Pen(Color.Green, 3f)) { g.DrawLine(pen, p0, py); g.DrawString("Y", SystemFonts.DefaultFont, Brushes.Green, py.X + 5, py.Y); }
            using (var pen = new Pen(Color.Blue, 3f)) { g.DrawLine(pen, p0, pz); g.DrawString("Z", SystemFonts.DefaultFont, Brushes.Blue, pz.X + 5, pz.Y); }
        }
    }
}