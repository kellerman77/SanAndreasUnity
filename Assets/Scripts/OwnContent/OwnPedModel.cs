using System.Collections.Generic;
using SanAndreasUnity.Importing.Conversion;
using UnityEngine;

namespace VasyaCity
{
    /// <summary>
    /// Placeholder model of Vasya, made of boxes. Every bone has its own mesh. Names of bones are the ones
    /// that <see cref="SanAndreasUnity.Behaviours.PedModel"/> looks for.
    /// Origin of the model is in the pelvis, which is also the center of the character controller.
    /// Feet are a bit lower than the capsule, because the controller stays above the ground by its skin width.
    /// </summary>
    public static class OwnPedModel
    {
        private static readonly Color32 Skin = new Color32(232, 184, 148, 255);
        private static readonly Color32 Hair = new Color32(110, 70, 35, 255);
        private static readonly Color32 Shirt = new Color32(240, 140, 40, 255);
        private static readonly Color32 Stripe = new Color32(250, 235, 200, 255);
        private static readonly Color32 Trousers = new Color32(50, 75, 120, 255);
        private static readonly Color32 Shoes = new Color32(245, 245, 245, 255);
        private static readonly Color32 Cap = new Color32(30, 130, 120, 255);
        private static readonly Color32 Eyes = new Color32(30, 30, 40, 255);

        private class Skeleton
        {
            public readonly List<Geometry.GeometryFrame> Frames = new List<Geometry.GeometryFrame>();
            public readonly List<Geometry> Geometries = new List<Geometry>();

            public int Add(string name, int parent, Vector3 position, OwnMeshBuilder mesh = null)
            {
                int index = this.Frames.Count;
                int geometryIndex = -1;
                if (mesh != null)
                {
                    geometryIndex = this.Geometries.Count;
                    this.Geometries.Add(new Geometry(mesh.Build(name), new[] { OwnMeshBuilder.Material }));
                }
                this.Frames.Add(new Geometry.GeometryFrame(index, name, position, parent, geometryIndex));
                return index;
            }
        }

        private static OwnMeshBuilder Mesh() => new OwnMeshBuilder();

        public static Geometry.GeometryParts Create(string modelName)
        {
            var s = new Skeleton();

            int unnamed = s.Add("unnamed", -1, Vector3.zero);
            int root = s.Add("Root", unnamed, Vector3.zero,
                Mesh().Box(new Vector3(0f, 0.02f, 0f), new Vector3(0.32f, 0.18f, 0.2f), Trousers));
            s.Add("Pelvis", root, Vector3.zero);

            // torso

            int spine = s.Add("Spine", root, new Vector3(0f, 0.1f, 0f),
                Mesh().Box(new Vector3(0f, 0.09f, 0f), new Vector3(0.32f, 0.2f, 0.2f), Shirt));
            s.Add("Belly", spine, new Vector3(0f, 0.08f, 0.08f));
            int chest = s.Add("Spine1", spine, new Vector3(0f, 0.18f, 0f),
                Mesh()
                    .Box(new Vector3(0f, 0.12f, 0f), new Vector3(0.38f, 0.26f, 0.22f), Shirt)
                    .Box(new Vector3(0f, 0.08f, 0f), new Vector3(0.385f, 0.06f, 0.225f), Stripe));
            s.Add("L breast", chest, new Vector3(-0.08f, 0.12f, 0.1f));
            s.Add("R breast", chest, new Vector3(0.08f, 0.12f, 0.1f));

            // head

            int neck = s.Add("Neck", chest, new Vector3(0f, 0.24f, 0f),
                Mesh().Box(new Vector3(0f, 0.03f, 0f), new Vector3(0.1f, 0.1f, 0.1f), Skin));
            int head = s.Add("Head", neck, new Vector3(0f, 0.07f, 0f),
                Mesh()
                    .Box(new Vector3(0f, 0.11f, 0f), new Vector3(0.2f, 0.22f, 0.21f), Skin)
                    .Box(new Vector3(0f, 0.12f, -0.09f), new Vector3(0.21f, 0.14f, 0.06f), Hair)
                    .Box(new Vector3(0f, 0.225f, 0f), new Vector3(0.22f, 0.07f, 0.23f), Cap)
                    .Box(new Vector3(0f, 0.2f, 0.15f), new Vector3(0.18f, 0.02f, 0.12f), Cap)
                    .Box(new Vector3(-0.05f, 0.13f, 0.106f), new Vector3(0.03f, 0.03f, 0.01f), Eyes)
                    .Box(new Vector3(0.05f, 0.13f, 0.106f), new Vector3(0.03f, 0.03f, 0.01f), Eyes)
                    .Box(new Vector3(0f, 0.09f, 0.115f), new Vector3(0.035f, 0.05f, 0.03f), Skin));
            s.Add("Jaw", head, new Vector3(0f, 0.03f, 0.06f));

            // limbs

            AddArm(s, chest, "L", -1f);
            AddArm(s, chest, "R", 1f);
            AddLeg(s, root, "L", -1f);
            AddLeg(s, root, "R", 1f);

            return new Geometry.GeometryParts(modelName, s.Geometries.ToArray(), s.Frames.ToArray(), null);
        }

        private static void AddArm(Skeleton s, int chest, string side, float sign)
        {
            int clavicle = s.Add($"Bip01 {side} Clavicle", chest, new Vector3(0.08f * sign, 0.21f, 0f));
            int upperArm = s.Add($"{side} UpperArm", clavicle, new Vector3(0.16f * sign, 0f, 0f),
                Mesh().Box(new Vector3(0f, -0.12f, 0f), new Vector3(0.1f, 0.28f, 0.12f), Shirt));
            int foreArm = s.Add($"{side} ForeArm", upperArm, new Vector3(0f, -0.27f, 0f),
                Mesh().Box(new Vector3(0f, -0.11f, 0f), new Vector3(0.08f, 0.25f, 0.09f), Skin));
            int hand = s.Add($"{side} Hand", foreArm, new Vector3(0f, -0.24f, 0f),
                Mesh().Box(new Vector3(0f, -0.04f, 0f), new Vector3(0.06f, 0.1f, 0.1f), Skin));
            s.Add($"{side} Finger", hand, new Vector3(0f, -0.08f, 0f));
        }

        private static void AddLeg(Skeleton s, int root, string side, float sign)
        {
            int thigh = s.Add($"{side} Thigh", root, new Vector3(0.09f * sign, -0.05f, 0f),
                Mesh().Box(new Vector3(0f, -0.21f, 0f), new Vector3(0.14f, 0.46f, 0.17f), Trousers));
            int calf = s.Add($"{side} Calf", thigh, new Vector3(0f, -0.44f, 0f),
                Mesh().Box(new Vector3(0f, -0.2f, 0f), new Vector3(0.12f, 0.42f, 0.14f), Trousers));
            s.Add($"{side} Foot", calf, new Vector3(0f, -0.41f, 0f),
                Mesh().Box(new Vector3(0f, -0.015f, 0.05f), new Vector3(0.12f, 0.08f, 0.27f), Shoes));
        }
    }
}
