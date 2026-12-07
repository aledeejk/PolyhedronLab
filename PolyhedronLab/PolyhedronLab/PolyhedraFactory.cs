using System;
using System.Collections.Generic;
using System.Linq;

namespace PolyhedronLab
{
    public static class PolyhedraFactory
    {
        public static Polyhedron Create(int index)
        {
            switch (index)
            {
                case 0: return Tetrahedron();
                case 1: return Hexahedron();
                case 2: return Octahedron();
                case 3: return Icosahedron();
                case 4: return Dodecahedron();
                default: return Hexahedron();
            }
        }

        public static Polyhedron Tetrahedron()
        {
            var p = new Polyhedron();
            // 4 грани * 3 вершины = 12 уникальных вершин
            p.Vertices.AddRange(new[]
            {
                // Грань 1 (0,1,2)
                new Point3D( 1,  1,  1), new Point3D( 1, -1, -1), new Point3D(-1,  1, -1),
                // Грань 2 (0,3,1)
                new Point3D( 1,  1,  1), new Point3D(-1, -1,  1), new Point3D( 1, -1, -1),
                // Грань 3 (0,2,3)
                new Point3D( 1,  1,  1), new Point3D(-1,  1, -1), new Point3D(-1, -1,  1),
                // Грань 4 (1,3,2)
                new Point3D( 1, -1, -1), new Point3D(-1, -1,  1), new Point3D(-1,  1, -1),
            });
            p.Faces.AddRange(new[]
            {
                new Face(new[]{0,1,2}), new Face(new[]{3,4,5}),
                new Face(new[]{6,7,8}), new Face(new[]{9,10,11}),
            });

            for (int i = 0; i < 4; i++)
            {
                p.UVs.Add(new Point2D(0.5, 1)); // Верх
                p.UVs.Add(new Point2D(0, 0));   // Левый низ
                p.UVs.Add(new Point2D(1, 0));   // Правый низ
            }
            return p;
        }

        public static Polyhedron Hexahedron()
        {
            var p = new Polyhedron();

            // Передняя грань (Z = -1)
            p.Vertices.Add(new Point3D(-1, -1, -1));
            p.Vertices.Add(new Point3D(-1, 1, -1));
            p.Vertices.Add(new Point3D(1, 1, -1));
            p.Vertices.Add(new Point3D(1, -1, -1));

            // Задняя грань (Z = 1)
            p.Vertices.Add(new Point3D(1, -1, 1));
            p.Vertices.Add(new Point3D(1, 1, 1));
            p.Vertices.Add(new Point3D(-1, 1, 1));
            p.Vertices.Add(new Point3D(-1, -1, 1));

            // Левая грань (X = -1)
            p.Vertices.Add(new Point3D(-1, -1, -1));
            p.Vertices.Add(new Point3D(-1, -1, 1));
            p.Vertices.Add(new Point3D(-1, 1, 1));
            p.Vertices.Add(new Point3D(-1, 1, -1));

            // Правая грань (X = 1)
            p.Vertices.Add(new Point3D(1, -1, -1));
            p.Vertices.Add(new Point3D(1, 1, -1));
            p.Vertices.Add(new Point3D(1, 1, 1));
            p.Vertices.Add(new Point3D(1, -1, 1));

            // Верхняя грань (Y = 1)
            p.Vertices.Add(new Point3D(-1, 1, -1));
            p.Vertices.Add(new Point3D(-1, 1, 1));
            p.Vertices.Add(new Point3D(1, 1, 1));
            p.Vertices.Add(new Point3D(1, 1, -1));

            // Нижняя грань (Y = -1)
            p.Vertices.Add(new Point3D(-1, -1, -1));
            p.Vertices.Add(new Point3D(1, -1, -1));
            p.Vertices.Add(new Point3D(1, -1, 1));
            p.Vertices.Add(new Point3D(-1, -1, 1));

            p.Faces.AddRange(new[]
            {
                new Face(new[]{0,1,2,3}), new Face(new[]{4,5,6,7}),
                new Face(new[]{8,9,10,11}), new Face(new[]{12,13,14,15}),
                new Face(new[]{16,17,18,19}), new Face(new[]{20,21,22,23}),
            });

            for (int i = 0; i < 6; i++)
            {
                // UV координаты для углов квадрата
                p.UVs.Add(new Point2D(0, 1));
                p.UVs.Add(new Point2D(0, 0));
                p.UVs.Add(new Point2D(1, 0));
                p.UVs.Add(new Point2D(1, 1));
            }
            return p;
        }

        public static Polyhedron Octahedron()
        {
            var p = new Polyhedron();
            double phi = (1 + Math.Sqrt(5)) / 2;
            var origV = new[] {
                new Point3D( phi,  0,  0), new Point3D(-phi,  0,  0),
                new Point3D( 0,  phi,  0), new Point3D( 0, -phi,  0),
                new Point3D( 0,  0,  phi), new Point3D( 0,  0, -phi),
            };
            int[,] f = {
                {0,2,4},{2,1,4},{1,3,4},{3,0,4},
                {2,0,5},{1,2,5},{3,1,5},{0,3,5}
            };

            // 8 граней * 3 вершины = 24 вершины
            for (int i = 0; i < 8; i++)
            {
                p.Vertices.Add(origV[f[i, 0]]);
                p.Vertices.Add(origV[f[i, 1]]);
                p.Vertices.Add(origV[f[i, 2]]);
                p.Faces.Add(new Face(new[] { i * 3, i * 3 + 1, i * 3 + 2 }));
            }

            for (int i = 0; i < 8; i++)
            {
                p.UVs.Add(new Point2D(0.5, 1));
                p.UVs.Add(new Point2D(0, 0));
                p.UVs.Add(new Point2D(1, 0));
            }
            return p;
        }

        public static Polyhedron Icosahedron()
        {
            var p = new Polyhedron();
            double phi = (1 + Math.Sqrt(5)) / 2;
            var icoVerts = new[]
            {
                new Point3D(-1,  phi, 0), new Point3D( 1,  phi, 0),
                new Point3D(-1, -phi, 0), new Point3D( 1, -phi, 0),
                new Point3D( 0, -1,  phi), new Point3D( 0,  1,  phi),
                new Point3D( 0, -1, -phi), new Point3D( 0,  1, -phi),
                new Point3D( phi, 0, -1), new Point3D( phi, 0,  1),
                new Point3D(-phi, 0, -1), new Point3D(-phi, 0,  1),
            };

            int[,] f = {
                        {0,5,11},{0,1,5},{0,7,1},{0,10,7},{0,11,10},
                        {1,9,5},{5,4,11},{11,2,10},{10,6,7},{7,8,1},
                        {3,4,9},{3,2,4},{3,6,2},{3,8,6},{3,9,8},
                        {4,5,9},{2,11,4},{6,10,2},{8,7,6},{9,1,8}
                        };

            // 20 граней × 3 вершины = 60
            for (int i = 0; i < 20; i++)
            {
                int baseIdx = p.Vertices.Count;
                p.Vertices.Add(icoVerts[f[i, 0]]);
                p.Vertices.Add(icoVerts[f[i, 1]]);
                p.Vertices.Add(icoVerts[f[i, 2]]);
                p.Faces.Add(new Face(new[] { baseIdx, baseIdx + 1, baseIdx + 2 }));

                p.UVs.Add(new Point2D(0.5, 1)); // верх
                p.UVs.Add(new Point2D(0.0, 0)); // левый низ
                p.UVs.Add(new Point2D(1.0, 0)); // правый низ
            }
            return p;
        }
        public static Polyhedron Dodecahedron()
        {
            var p = new Polyhedron();
            double phi = (1 + Math.Sqrt(5)) / 2;
            var icoVerts = new[]
            {
                new Point3D(-1,  phi, 0), new Point3D( 1,  phi, 0),
                new Point3D(-1, -phi, 0), new Point3D( 1, -phi, 0),
                new Point3D( 0, -1,  phi), new Point3D( 0,  1,  phi),
                new Point3D( 0, -1, -phi), new Point3D( 0,  1, -phi),
                new Point3D( phi, 0, -1), new Point3D( phi, 0,  1),
                new Point3D(-phi, 0, -1), new Point3D(-phi, 0,  1),
            };
            int[][] icoFaces =
            {
                new[]{0,11,5}, new[]{0,5,1}, new[]{0,1,7}, new[]{0,7,10}, new[]{0,10,11},
                new[]{1,5,9},  new[]{5,11,4},new[]{11,10,2},new[]{10,7,6}, new[]{7,1,8},
                new[]{3,9,4},  new[]{3,4,2}, new[]{3,2,6}, new[]{3,6,8}, new[]{3,8,9},
                new[]{4,9,5},  new[]{2,4,11},new[]{6,2,10},new[]{8,6,7}, new[]{9,8,1}
            };

            // 20 «додекаэдрических» вершин = центры 20 граней икосаэдра
            var dodecaVerts = new List<Point3D>();
            for (int i = 0; i < icoFaces.Length; i++)
            {
                var v1 = icoVerts[icoFaces[i][0]];
                var v2 = icoVerts[icoFaces[i][1]];
                var v3 = icoVerts[icoFaces[i][2]];
                var c = new Point3D(
                    (v1.X + v2.X + v3.X) / 3.0,
                    (v1.Y + v2.Y + v3.Y) / 3.0,
                    (v1.Z + v2.Z + v3.Z) / 3.0);
                dodecaVerts.Add(c.Normalized());
            }

            // Строим 12 пятиугольных граней и дублируем вершины.
            for (int i = 0; i < 12; i++)
            {
                var faceIdx = new List<int>();
                for (int f = 0; f < icoFaces.Length; f++)
                    if (icoFaces[f][0] == i || icoFaces[f][1] == i || icoFaces[f][2] == i)
                        faceIdx.Add(f);

                var center = new Point3D(0, 0, 0);
                foreach (var idx in faceIdx) center += dodecaVerts[idx];
                center = center * (1.0 / faceIdx.Count);

                var axis = icoVerts[i].Normalized();
                var u = Point3D.Cross(axis, new Point3D(0, 1, 0));
                if (u.Length < 0.1) u = Point3D.Cross(axis, new Point3D(1, 0, 0));
                u = u.Normalized();
                var v = Point3D.Cross(axis, u).Normalized();

                var sorted = Enumerable.ToArray(Enumerable.OrderBy(faceIdx, idx =>
                {
                    var dir = dodecaVerts[idx] - center;
                    double x = Point3D.Dot(dir, u), y = Point3D.Dot(dir, v);
                    return Math.Atan2(y, x);
                }));

                int baseIdx = p.Vertices.Count;
                for (int k = 0; k < sorted.Length; k++)
                    p.Vertices.Add(dodecaVerts[sorted[k]]);
                p.Faces.Add(new Face(Enumerable.Range(baseIdx, sorted.Length).ToList()));

                // UV пятиугольника — по кругу
                for (int k = 0; k < 5; k++)
                {
                    double angle = 2 * Math.PI * k / 5.0 - Math.PI / 2.0;
                    p.UVs.Add(new Point2D(0.5 + 0.4 * Math.Cos(angle),
                                          0.5 + 0.4 * Math.Sin(angle)));
                }
            }
            return p;
        }

    }
}