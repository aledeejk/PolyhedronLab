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

                    // Разбиваем многоугольник на треугольники (веером)
                    for (int i = 1; i < pts.Length - 1; i++)
                    {
                        RasterizeTriangle(rgbValues, width, height, stride,
                            pts[0], pts[i], pts[i + 1],
                            colors[0], colors[i], colors[i + 1],
                            norms[0], norms[i], norms[i + 1],
                            worldCoords[face.Indices[0]], worldCoords[face.Indices[i]], worldCoords[face.Indices[i + 1]],
                            uvs[0], uvs[i], uvs[i + 1],
                            zVals[0], zVals[i], zVals[i + 1]);
                    }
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

        private void RasterizeTriangle(byte[] rgbValues, int imgWidth, int imgHeight, int stride,
            PointF a, PointF b, PointF c,
            Color ca, Color cb, Color cc, // Цвета (Гуро)
            Point3D na, Point3D nb, Point3D nc, // Нормали (Фонг)
            Point3D wa, Point3D wb, Point3D wc, // Мировые коорд (Свет)
            Point2D uva, Point2D uvb, Point2D uvc, // UV (Текстура)
            double za, double zb, double zc) // Глубина Z
        {
            int minX = (int)Math.Max(0, Math.Min(a.X, Math.Min(b.X, c.X)));
            int maxX = (int)Math.Min(imgWidth - 1, Math.Max(a.X, Math.Max(b.X, c.X)));
            int minY = (int)Math.Max(0, Math.Min(a.Y, Math.Min(b.Y, c.Y)));
            int maxY = (int)Math.Min(imgHeight - 1, Math.Max(a.Y, Math.Max(b.Y, c.Y)));

            float d = (b.Y - c.Y) * (a.X - c.X) + (c.X - b.X) * (a.Y - c.Y);
            if (Math.Abs(d) < 1e-5f) return;

            for (int y = minY; y <= maxY; y++)
            {
                int rowOffset = y * stride;
                for (int x = minX; x <= maxX; x++)
                {
                    // Барицентрические координаты
                    float w0 = ((b.Y - c.Y) * (x - c.X) + (c.X - b.X) * (y - c.Y)) / d;
                    float w1 = ((c.Y - a.Y) * (x - c.X) + (a.X - c.X) * (y - c.Y)) / d;
                    float w2 = 1 - w0 - w1;
                    if (w0 < 0 || w1 < 0 || w2 < 0) continue; // Вне треугольника

                    int r, gg, bCol;

                    // 1. Перспективно-корректная интерполяция глубины (Z)
                    double zInterp = 1.0 / (w0 / za + w1 / zb + w2 / zc);

                    if (UseTexture)
                    {
                        // 2. Перспективно-корректная интерполяция UV
                        double u = (w0 * uva.U / za + w1 * uvb.U / zb + w2 * uvc.U / zc) * zInterp;
                        double v = (w0 * uva.V / za + w1 * uvb.V / zb + w2 * uvc.V / zc) * zInterp;

                        // Сэмплирование текстуры (с заворотом)
                        int texX = (int)(u * (textureBitmap.Width - 1)) % textureBitmap.Width;
                        int texY = (int)(v * (textureBitmap.Height - 1)) % textureBitmap.Height;
                        if (texX < 0) texX += textureBitmap.Width;
                        if (texY < 0) texY += textureBitmap.Height;

                        var texColor = textureBitmap.GetPixel(texX, texY);

                        // Освещение для текстуры (берем интерполированную нормаль для Фонга)
                        Point3D interpN = (na * w0 + nb * w1 + nc * w2).Normalized();
                        Point3D wPos = wa * w0 + wb * w1 + wc * w2;

                        var lightCol = UsePhong ? ShadeToon(wPos, interpN)
                                                : ShadeLambert(wPos, interpN);

                        // Поканальный расчет освещения
                        r = texColor.R * lightCol.R / 255;
                        gg = texColor.G * lightCol.G / 255;
                        bCol = texColor.B * lightCol.B / 255;
                    }
                    else if (UsePhong)
                    {
                        // 1.2 Шейдинг Фонга для модели туншейдинг:
                        // Интерполировать нормали между вершинами методом интерполяции, с последующей нормализацией.
                        // Закрасить грань, вычисляя цвет в соответствии с моделью туншейдинга и интерполированной нормалью.
                        Point3D interpN = (na * w0 + nb * w1 + nc * w2).Normalized();
                        Point3D wPos = wa * w0 + wb * w1 + wc * w2;
                        var pixelColor = ShadeToon(wPos, interpN);
                        r = pixelColor.R; gg = pixelColor.G; bCol = pixelColor.B;
                    }
                    else
                    {
                        // 1.1 Шейдинг Гуро
                        r = (int)(w0 * ca.R + w1 * cb.R + w2 * cc.R);
                        gg = (int)(w0 * ca.G + w1 * cb.G + w2 * cc.G);
                        bCol = (int)(w0 * ca.B + w1 * cb.B + w2 * cc.B);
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