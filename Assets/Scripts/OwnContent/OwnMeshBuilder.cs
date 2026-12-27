using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace VasyaCity
{
    /// <summary> Builds simple meshes out of boxes. Color is stored in vertices. </summary>
    public class OwnMeshBuilder
    {
        private readonly List<Vector3> m_vertices = new List<Vector3>();
        private readonly List<Vector3> m_normals = new List<Vector3>();
        private readonly List<Color32> m_colors = new List<Color32>();
        private readonly List<int>[] m_indices;

        private static Material s_material;
        private static Material s_paintMaterial;

        /// <summary> Displays vertex colors. </summary>
        public static Material Material => s_material != null ? s_material : (s_material = CreateMaterial(0));

        /// <summary> Displays vertex colors multiplied by the main paint color of a vehicle. </summary>
        public static Material PaintMaterial => s_paintMaterial != null ? s_paintMaterial : (s_paintMaterial = CreateMaterial(1));


        public OwnMeshBuilder(int numSubMeshes = 1)
        {
            m_indices = new List<int>[numSubMeshes];
            for (int i = 0; i < numSubMeshes; i++)
                m_indices[i] = new List<int>();
        }

        private static Material CreateMaterial(int carColorIndex)
        {
            var material = new Material(Shader.Find("SanAndreasUnity/Vehicle"));
            material.SetInt(SanAndreasUnity.Importing.Conversion.Geometry.CarColorIndexId, carColorIndex);
            material.SetFloat("_Smoothness", 0.1f);
            return material;
        }

        public OwnMeshBuilder Box(Vector3 center, Vector3 size, Color32 color, int subMesh = 0)
        {
            Vector3 half = size * 0.5f;

            for (int axis = 0; axis < 3; axis++)
            {
                for (int sign = -1; sign <= 1; sign += 2)
                {
                    Vector3 normal = Vector3.zero;
                    normal[axis] = sign;
                    Vector3 v = Vector3.zero;
                    v[(axis + 1) % 3] = 1f;
                    Vector3 u = Vector3.Cross(normal, v);

                    this.Quad(
                        center + Vector3.Scale(normal, half),
                        Vector3.Scale(u, half),
                        Vector3.Scale(v, half),
                        normal,
                        color,
                        subMesh);
                }
            }

            return this;
        }

        /// <summary> Vectors u and v go from the center to the edges. Cross product of v and u has to be the normal. </summary>
        public OwnMeshBuilder Quad(Vector3 center, Vector3 u, Vector3 v, Vector3 normal, Color32 color, int subMesh = 0)
        {
            int first = m_vertices.Count;

            this.Vertex(center - u - v, normal, color);
            this.Vertex(center - u + v, normal, color);
            this.Vertex(center + u + v, normal, color);
            this.Vertex(center + u - v, normal, color);

            m_indices[subMesh].AddRange(new[] { first, first + 1, first + 2, first, first + 2, first + 3 });

            return this;
        }

        /// <summary> Cylinder whose axis is X. </summary>
        public OwnMeshBuilder Wheel(float radius, float width, int numSides, Color32 tireColor, Color32 rimColor)
        {
            this.Cylinder(radius, width, numSides, tireColor);
            this.Cylinder(radius * 0.55f, width * 1.05f, numSides, rimColor);
            // makes the rotation visible
            this.Box(Vector3.zero, new Vector3(width * 1.1f, radius * 1.7f, radius * 0.2f), rimColor);
            return this;
        }

        private void Cylinder(float radius, float width, int numSides, Color32 color)
        {
            float halfWidth = width * 0.5f;

            for (int i = 0; i < numSides; i++)
            {
                Vector3 a = PointOnCircle(i, numSides);
                Vector3 b = PointOnCircle(i + 1, numSides);

                // side
                int first = m_vertices.Count;
                this.Vertex(a * radius + Vector3.left * halfWidth, a, color);
                this.Vertex(a * radius + Vector3.right * halfWidth, a, color);
                this.Vertex(b * radius + Vector3.right * halfWidth, b, color);
                this.Vertex(b * radius + Vector3.left * halfWidth, b, color);
                this.Triangle(first, first + 2, first + 1);
                this.Triangle(first, first + 3, first + 2);

                // caps
                for (int sign = -1; sign <= 1; sign += 2)
                {
                    Vector3 normal = Vector3.right * sign;
                    first = m_vertices.Count;
                    this.Vertex(normal * halfWidth, normal, color);
                    this.Vertex((sign > 0 ? a : b) * radius + normal * halfWidth, normal, color);
                    this.Vertex((sign > 0 ? b : a) * radius + normal * halfWidth, normal, color);
                    this.Triangle(first, first + 1, first + 2);
                }
            }
        }

        private static Vector3 PointOnCircle(int index, int count)
        {
            float angle = 2f * Mathf.PI * index / count;
            return new Vector3(0f, Mathf.Cos(angle), Mathf.Sin(angle));
        }

        private void Vertex(Vector3 position, Vector3 normal, Color32 color)
        {
            m_vertices.Add(position);
            m_normals.Add(normal);
            m_colors.Add(color);
        }

        private void Triangle(int a, int b, int c)
        {
            m_indices[0].Add(a);
            m_indices[0].Add(b);
            m_indices[0].Add(c);
        }

        public Mesh Build(string name)
        {
            var mesh = new Mesh { name = name, indexFormat = IndexFormat.UInt32 };
            mesh.SetVertices(m_vertices);
            mesh.SetNormals(m_normals);
            mesh.SetColors(m_colors);
            mesh.subMeshCount = m_indices.Length;
            for (int i = 0; i < m_indices.Length; i++)
                mesh.SetTriangles(m_indices[i], i);
            mesh.RecalculateBounds();
            return mesh;
        }

        public GameObject BuildObject(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(MeshFilter), typeof(MeshRenderer));
            go.transform.SetParent(parent, false);
            go.GetComponent<MeshFilter>().sharedMesh = this.Build(name);
            go.GetComponent<MeshRenderer>().sharedMaterial = Material;
            return go;
        }
    }
}
