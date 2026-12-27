using System.Collections.Generic;
using SanAndreasUnity.Importing.Conversion;
using UnityEngine;

namespace VasyaCity
{
    /// <summary>
    /// Placeholder model of a small city car, made of boxes. Names of frames are the ones that
    /// <see cref="SanAndreasUnity.Behaviours.Vehicles.Vehicle"/> looks for.
    /// Origin of the model is at the height of wheel axles.
    /// </summary>
    public static class OwnCarModel
    {
        public const float WheelDiameter = 0.62f;

        private const float WheelX = 0.72f, WheelZ = 1.15f;

        private static readonly Color32 Paint = new Color32(255, 255, 255, 255);
        private static readonly Color32 Glass = new Color32(70, 95, 110, 255);
        private static readonly Color32 Dark = new Color32(45, 45, 50, 255);
        private static readonly Color32 Rim = new Color32(200, 200, 205, 255);
        private static readonly Color32 FrontLight = new Color32(255, 250, 215, 255);
        private static readonly Color32 RearLight = new Color32(200, 30, 30, 255);
        private static readonly Color32 Wood = new Color32(150, 100, 60, 255);


        public static Geometry.GeometryParts Create(string modelName)
        {
            var frames = new List<Geometry.GeometryFrame>();

            int Add(string name, int parent, Vector3 position, int geometryIndex = -1)
            {
                frames.Add(new Geometry.GeometryFrame(frames.Count, name, position, parent, geometryIndex));
                return frames.Count - 1;
            }

            int root = Add(modelName, -1, Vector3.zero);
            Add("chassis", root, Vector3.zero, 0);
            Add("engine", root, new Vector3(0f, 0.35f, 1.35f));
            Add("petrolcap", root, new Vector3(0.8f, 0.4f, -1.2f));
            Add("ped_frontseat", root, new Vector3(0.36f, 0.3f, -0.05f));

            // the first wheel has to have a mesh, others are copied from it
            int firstWheel = Add("wheel_rf_dummy", root, new Vector3(WheelX, 0f, WheelZ));
            Add("wheel", firstWheel, Vector3.zero, 1);
            Add("wheel_lf_dummy", root, new Vector3(-WheelX, 0f, WheelZ));
            Add("wheel_rb_dummy", root, new Vector3(WheelX, 0f, -WheelZ));
            Add("wheel_lb_dummy", root, new Vector3(-WheelX, 0f, -WheelZ));

            var geometries = new[]
            {
                new Geometry(CreateBody().Build("chassis"), new[] { OwnMeshBuilder.Material, OwnMeshBuilder.PaintMaterial }),
                new Geometry(
                    new OwnMeshBuilder().Wheel(WheelDiameter * 0.5f, 0.2f, 16, Dark, Rim).Build("wheel"),
                    new[] { OwnMeshBuilder.Material }),
            };

            return new Geometry.GeometryParts(modelName, geometries, frames.ToArray(), AttachCollision);
        }

        private static OwnMeshBuilder CreateBody()
        {
            const int paint = 1;
            var body = new OwnMeshBuilder(2);

            // bottom part, with a gap above the wheels
            body.Box(new Vector3(0f, 0.05f, 0f), new Vector3(1.15f, 0.25f, 3.4f), Dark);
            body.Box(new Vector3(0f, 0.2f, 0f), new Vector3(1.6f, 0.4f, 1.5f), Paint, paint);
            body.Box(new Vector3(0f, 0.5f, 0f), new Vector3(1.6f, 0.26f, 3.5f), Paint, paint);

            // bumpers
            body.Box(new Vector3(0f, 0.2f, 1.75f), new Vector3(1.55f, 0.16f, 0.14f), Dark);
            body.Box(new Vector3(0f, 0.2f, -1.75f), new Vector3(1.55f, 0.16f, 0.14f), Dark);

            // pillars and roof, windows are open so that the driver can be seen
            for (int x = -1; x <= 1; x += 2)
            {
                body.Box(new Vector3(0.74f * x, 0.9f, 0.75f), new Vector3(0.07f, 0.6f, 0.07f), Paint, paint);
                body.Box(new Vector3(0.74f * x, 0.9f, -0.4f), new Vector3(0.07f, 0.6f, 0.07f), Paint, paint);
                body.Box(new Vector3(0.74f * x, 0.9f, -1.5f), new Vector3(0.07f, 0.6f, 0.1f), Paint, paint);
                body.Box(new Vector3(0.74f * x, 0.9f, -0.95f), new Vector3(0.03f, 0.5f, 1.0f), Glass);

                body.Box(new Vector3(0.58f * x, 0.5f, 1.76f), new Vector3(0.26f, 0.16f, 0.04f), FrontLight);
                body.Box(new Vector3(0.66f * x, 0.5f, -1.76f), new Vector3(0.14f, 0.2f, 0.04f), RearLight);
                body.Box(new Vector3(0.87f * x, 0.72f, 0.7f), new Vector3(0.14f, 0.1f, 0.06f), Dark);
            }
            body.Box(new Vector3(0f, 0.88f, -1.52f), new Vector3(1.42f, 0.5f, 0.03f), Glass);
            body.Box(new Vector3(0f, 1.23f, -0.38f), new Vector3(1.56f, 0.07f, 2.36f), Paint, paint);

            // roof rack with planks
            for (int i = -2; i <= 2; i++)
                body.Box(new Vector3(0.25f * i, 1.33f, -0.4f), new Vector3(0.16f, 0.04f, 1.7f), Wood);
            body.Box(new Vector3(0f, 1.29f, 0.2f), new Vector3(1.3f, 0.05f, 0.05f), Dark);
            body.Box(new Vector3(0f, 1.29f, -1f), new Vector3(1.3f, 0.05f, 0.05f), Dark);

            return body;
        }

        private static void AttachCollision(Transform parent)
        {
            var go = new GameObject("Collision");
            go.transform.SetParent(parent, false);

            AddBox(go, new Vector3(0f, 0.38f, 0f), new Vector3(1.6f, 0.5f, 3.6f));
            AddBox(go, new Vector3(0f, 0.95f, -0.38f), new Vector3(1.5f, 0.64f, 2.3f));
        }

        private static void AddBox(GameObject go, Vector3 center, Vector3 size)
        {
            var box = go.AddComponent<BoxCollider>();
            box.center = center;
            box.size = size;
        }
    }
}
