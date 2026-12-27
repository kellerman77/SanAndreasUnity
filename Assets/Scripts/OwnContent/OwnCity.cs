using System.Collections.Generic;
using SanAndreasUnity.Behaviours;
using SanAndreasUnity.Behaviours.Vehicles;
using SanAndreasUnity.Behaviours.World;
using SanAndreasUnity.Importing;
using SanAndreasUnity.Net;
using UGameCore.Utilities;
using UnityEngine;
using Quaternion = UnityEngine.Quaternion;
using Vector3 = UnityEngine.Vector3;

namespace VasyaCity
{
    /// <summary>
    /// Small test district: 5 x 5 blocks with a park in the center. Everything is made of boxes.
    /// The same district is created every time, because the random generator has a fixed seed.
    /// </summary>
    public class OwnCity : MonoBehaviour
    {
        private const int BlocksPerSide = 5;
        private const float BlockSize = 56f;
        private const float RoadWidth = 14f;
        private const float Step = BlockSize + RoadWidth;
        private const float HalfSize = (BlocksPerSide * Step + RoadWidth) * 0.5f;
        private const float PavementWidth = 4f;
        private const float PavementHeight = 0.15f;
        private const float GrassMargin = 40f;

        private const int Center = BlocksPerSide / 2;

        // center of the road which is on the right side of the park
        private const float MainRoadX = Step * 0.5f;

        private static readonly Color32 Asphalt = new Color32(72, 74, 80, 255);
        private static readonly Color32 Marking = new Color32(225, 225, 215, 255);
        private static readonly Color32 Pavement = new Color32(165, 160, 152, 255);
        private static readonly Color32 Grass = new Color32(104, 150, 72, 255);
        private static readonly Color32 Yard = new Color32(134, 158, 104, 255);
        private static readonly Color32 Trunk = new Color32(105, 75, 50, 255);
        private static readonly Color32 Post = new Color32(60, 65, 70, 255);
        private static readonly Color32 Lamp = new Color32(255, 240, 190, 255);
        private static readonly Color32 Window = new Color32(75, 100, 125, 255);
        private static readonly Color32 LitWindow = new Color32(250, 215, 130, 255);
        private static readonly Color32 Roof = new Color32(95, 85, 85, 255);
        private static readonly Color32 Door = new Color32(110, 60, 45, 255);

        private static readonly Color32[] Walls =
        {
            new Color32(222, 184, 150, 255),
            new Color32(196, 120, 100, 255),
            new Color32(170, 190, 200, 255),
            new Color32(225, 215, 180, 255),
            new Color32(150, 180, 160, 255),
            new Color32(205, 160, 185, 255),
        };

        private static readonly Color32[] CarColors =
        {
            new Color32(220, 60, 50, 255),
            new Color32(60, 130, 200, 255),
            new Color32(245, 195, 60, 255),
            new Color32(90, 165, 95, 255),
        };

        public static Zone[] Zones { get; } =
        {
            new Zone(-28, -28, -100, 28, 28, 300, "Парк"),
            new Zone(-(int)HalfSize, -(int)HalfSize, -100, (int)HalfSize, (int)HalfSize, 300, "Тестовый район"),
        };

        private class CitySpawnHandler : SpawnHandler
        {
            public override bool GetSpawnPosition(Player player, out TransformDataStruct transformData)
            {
                // on the pavement, next to the first car
                Vector3 position = new Vector3(MainRoadX + RoadWidth * 0.5f + 1.2f, 1.2f, -12f);
                if (Player.AllPlayersList.Count > 1)
                    position.z += Random.Range(-10f, 0f);
                transformData = new TransformDataStruct(position, Quaternion.Euler(0f, -45f, 0f));
                return true;
            }
        }

        private System.Random m_random;


        public static void Create()
        {
            var city = new GameObject("Vasya City").AddComponent<OwnCity>();
            city.Build();

            if (SpawnManager.Instance != null)
            {
                SpawnManager.Instance.SpawnHandler = new CitySpawnHandler();
                SpawnManager.Instance.addWeaponsToSpawnedPlayers = false; // there are no own weapons yet
            }

            if (DayTimeManager.Singleton != null)
                DayTimeManager.Singleton.disableLightDuringNight = false; // lamps don't give light yet

            ReplaceTeleportPlaces();
        }

        private static void ReplaceTeleportPlaces()
        {
            var container = GameObject.Find("Player Spawns");
            if (null == container)
                return;

            for (int i = container.transform.childCount - 1; i >= 0; i--)
            {
                Transform child = container.transform.GetChild(i);
                child.SetParent(null);
                Destroy(child.gameObject);
            }

            AddTeleportPlace(container.transform, "Парк", new Vector3(0f, 1.2f, -22f));
            AddTeleportPlace(container.transform, "Главная улица", new Vector3(MainRoadX + 8f, 1.2f, -12f));
            AddTeleportPlace(container.transform, "Окраина", new Vector3(0f, 1.2f, HalfSize + 10f));
        }

        private static void AddTeleportPlace(Transform container, string placeName, Vector3 position)
        {
            var place = new GameObject(placeName).transform;
            place.SetParent(container, false);
            place.SetPositionAndRotation(position, Quaternion.identity);
        }

        /// <summary> Called by the engine when loading is finished. </summary>
        private void OnLoaderFinished()
        {
            if (!NetStatus.IsServer)
                return;

            float laneX = MainRoadX + RoadWidth * 0.5f - 1.6f;
            // driver's door is on the side of the pavement, where Vasya appears
            SpawnCar(new Vector3(laneX, 0.6f, -10f), 180f, 0);
            SpawnCar(new Vector3(laneX, 0.6f, 12f), 0f, 1);
            SpawnCar(new Vector3(-MainRoadX - RoadWidth * 0.5f + 1.6f, 0.6f, 5f), 180f, 2);
            SpawnCar(new Vector3(-10f, 0.6f, MainRoadX + RoadWidth * 0.5f - 1.6f), -90f, 3);
        }

        private static void SpawnCar(Vector3 position, float angle, int colorIndex)
        {
            F.RunExceptionSafe(() =>
            {
                Vehicle vehicle = Vehicle.Create(OwnContent.CarId, position, Quaternion.Euler(0f, angle, 0f));
                Color32 color = CarColors[colorIndex];
                vehicle.SetColors(new[] { color, color, color, color });
            });
        }

        public static Color32 GetMapColor(float x, float z)
        {
            float edge = Mathf.Max(Mathf.Abs(x), Mathf.Abs(z));
            if (edge > HalfSize + GrassMargin)
                return new Color32(115, 138, 173, 255);
            if (edge > HalfSize)
                return Grass;

            // distance to the center of the closest block
            float blockX = Mathf.Abs(Mathf.Repeat(x + Step * 0.5f, Step) - Step * 0.5f);
            float blockZ = Mathf.Abs(Mathf.Repeat(z + Step * 0.5f, Step) - Step * 0.5f);
            if (Mathf.Max(blockX, blockZ) > BlockSize * 0.5f)
                return Asphalt;

            return Mathf.Max(Mathf.Abs(x), Mathf.Abs(z)) < BlockSize * 0.5f ? Grass : Pavement;
        }


        private void Build()
        {
            m_random = new System.Random(2026);

            this.BuildGround();
            this.BuildRoadMarkings();

            for (int x = 0; x < BlocksPerSide; x++)
            {
                for (int z = 0; z < BlocksPerSide; z++)
                {
                    Vector3 center = new Vector3((x - Center) * Step, 0f, (z - Center) * Step);
                    if (x == Center && z == Center)
                        this.BuildPark(center);
                    else
                        this.BuildBlock($"Block {x} {z}", center);
                }
            }
        }

        private void BuildGround()
        {
            float grassSize = (HalfSize + GrassMargin) * 2f;

            var mesh = new OwnMeshBuilder();
            mesh.Box(new Vector3(0f, -5.05f, 0f), new Vector3(grassSize, 10f, grassSize), Grass);
            mesh.Box(new Vector3(0f, -0.1f, 0f), new Vector3(HalfSize * 2f, 0.2f, HalfSize * 2f), Asphalt);
            GameObject go = mesh.BuildObject("Ground", this.transform);

            AddCollider(go, new Vector3(0f, -5.05f, 0f), new Vector3(grassSize, 10f, grassSize));
            AddCollider(go, new Vector3(0f, -5f, 0f), new Vector3(HalfSize * 2f, 10f, HalfSize * 2f));

            // invisible walls, so that nobody falls off the edge
            for (int sign = -1; sign <= 1; sign += 2)
            {
                float edge = (grassSize * 0.5f + 0.5f) * sign;
                AddCollider(go, new Vector3(edge, 25f, 0f), new Vector3(1f, 60f, grassSize));
                AddCollider(go, new Vector3(0f, 25f, edge), new Vector3(grassSize, 60f, 1f));
            }
        }

        private void BuildRoadMarkings()
        {
            var mesh = new OwnMeshBuilder();

            for (int road = 0; road <= BlocksPerSide; road++)
            {
                float across = (road - BlocksPerSide * 0.5f) * Step;
                for (float along = -HalfSize + 3f; along < HalfSize; along += 6f)
                {
                    // no markings on crossroads
                    if (Mathf.Abs(Mathf.Repeat(along, Step) - Step * 0.5f) < RoadWidth * 0.5f + 1f)
                        continue;

                    mesh.Box(new Vector3(across, 0.005f, along), new Vector3(0.2f, 0.02f, 2.5f), Marking);
                    mesh.Box(new Vector3(along, 0.005f, across), new Vector3(2.5f, 0.02f, 0.2f), Marking);
                }
            }

            mesh.BuildObject("Road markings", this.transform);
        }

        private OwnMeshBuilder BeginBlock(GameObject go, Color32 innerColor)
        {
            var mesh = new OwnMeshBuilder();
            Vector3 center = new Vector3(0f, PavementHeight * 0.5f, 0f);
            Vector3 size = new Vector3(BlockSize, PavementHeight, BlockSize);
            mesh.Box(center, size, Pavement);
            AddCollider(go, center, size);

            float innerSize = BlockSize - PavementWidth * 2f;
            mesh.Box(new Vector3(0f, PavementHeight, 0f), new Vector3(innerSize, 0.04f, innerSize), innerColor);

            // lamps on corners
            for (int x = -1; x <= 1; x += 2)
            {
                for (int z = -1; z <= 1; z += 2)
                {
                    Vector3 pos = new Vector3(x, 0f, z) * (BlockSize * 0.5f - 0.8f);
                    mesh.Box(pos + Vector3.up * 2.5f, new Vector3(0.14f, 5f, 0.14f), Post);
                    mesh.Box(pos + Vector3.up * 5f, new Vector3(0.5f, 0.2f, 0.5f), Lamp);
                    AddCollider(go, pos + Vector3.up * 2.5f, new Vector3(0.14f, 5f, 0.14f));
                }
            }

            return mesh;
        }

        private GameObject CreateObject(string objectName, Vector3 position)
        {
            var go = new GameObject(objectName);
            go.transform.SetParent(this.transform, false);
            go.transform.localPosition = position;
            return go;
        }

        private void BuildBlock(string blockName, Vector3 position)
        {
            GameObject go = this.CreateObject(blockName, position);
            OwnMeshBuilder mesh = this.BeginBlock(go, Yard);

            // 4 houses with yards between them
            for (int x = -1; x <= 1; x += 2)
            {
                for (int z = -1; z <= 1; z += 2)
                {
                    float width = this.Range(14f, 19f);
                    float depth = this.Range(14f, 19f);
                    int numFloors = m_random.Next(2, 9);
                    this.BuildHouse(mesh, go, new Vector3(x * 13.5f, PavementHeight, z * 13.5f), width, depth, numFloors);
                }
            }

            for (int i = -1; i <= 1; i++)
                this.BuildTree(mesh, go, new Vector3(this.Range(-1.5f, 1.5f), PavementHeight, i * 16f));

            mesh.BuildObject("Mesh", go.transform);
        }

        private void BuildHouse(OwnMeshBuilder mesh, GameObject go, Vector3 position, float width, float depth, int numFloors)
        {
            const float floorHeight = 3f;
            float height = numFloors * floorHeight + 0.6f;

            Vector3 center = position + Vector3.up * height * 0.5f;
            Vector3 size = new Vector3(width, height, depth);
            mesh.Box(center, size, Walls[m_random.Next(Walls.Length)]);
            mesh.Box(position + Vector3.up * (height + 0.15f), new Vector3(width + 0.6f, 0.3f, depth + 0.6f), Roof);
            AddCollider(go, center, size);

            Vector3[] normals = { Vector3.forward, Vector3.back, Vector3.left, Vector3.right };
            foreach (Vector3 normal in normals)
            {
                Vector3 side = Vector3.Cross(normal, Vector3.up);
                float distance = (normal.x != 0f ? width : depth) * 0.5f + 0.03f;
                float sideLength = normal.x != 0f ? depth : width;
                int numWindows = Mathf.FloorToInt((sideLength - 1f) / 3f);

                for (int floor = 0; floor < numFloors; floor++)
                {
                    for (int i = 0; i < numWindows; i++)
                    {
                        Vector3 pos = position
                                      + normal * distance
                                      + side * ((i - (numWindows - 1) * 0.5f) * 3f)
                                      + Vector3.up * (floor * floorHeight + 1.9f);

                        // door is in the middle of the ground floor
                        if (floor == 0 && i == numWindows / 2)
                            mesh.Quad(pos + Vector3.down * 0.8f, side * 0.7f, Vector3.up * 1.1f, normal, Door);
                        else
                            mesh.Quad(pos, side * 0.7f, Vector3.up * 0.75f, normal, m_random.Next(6) == 0 ? LitWindow : Window);
                    }
                }
            }
        }

        private void BuildPark(Vector3 position)
        {
            GameObject go = this.CreateObject("Park", position);
            OwnMeshBuilder mesh = this.BeginBlock(go, Grass);

            // paths
            float innerSize = BlockSize - PavementWidth * 2f;
            mesh.Box(new Vector3(0f, PavementHeight + 0.02f, 0f), new Vector3(3f, 0.04f, innerSize), Pavement);
            mesh.Box(new Vector3(0f, PavementHeight + 0.025f, 0f), new Vector3(innerSize, 0.04f, 3f), Pavement);

            // pavilion in the center
            for (int x = -1; x <= 1; x += 2)
            {
                for (int z = -1; z <= 1; z += 2)
                {
                    Vector3 pos = new Vector3(x * 2.6f, PavementHeight + 1.5f, z * 2.6f);
                    mesh.Box(pos, new Vector3(0.25f, 3f, 0.25f), Trunk);
                    AddCollider(go, pos, new Vector3(0.25f, 3f, 0.25f));
                }
            }
            mesh.Box(new Vector3(0f, PavementHeight + 3.1f, 0f), new Vector3(6.4f, 0.25f, 6.4f), Walls[1]);
            mesh.Box(new Vector3(0f, PavementHeight + 3.4f, 0f), new Vector3(4f, 0.4f, 4f), Walls[1]);
            AddCollider(go, new Vector3(0f, PavementHeight + 3.1f, 0f), new Vector3(6.4f, 0.25f, 6.4f));

            // trees, away from paths and the pavilion
            for (int x = -1; x <= 1; x += 2)
            {
                for (int z = -1; z <= 1; z += 2)
                {
                    for (int i = 0; i < 4; i++)
                    {
                        this.BuildTree(mesh, go, new Vector3(
                            x * (6f + (i % 2) * 9f + this.Range(0f, 4f)),
                            PavementHeight,
                            z * (6f + (i / 2) * 9f + this.Range(0f, 4f))));
                    }
                }
            }

            mesh.BuildObject("Mesh", go.transform);
        }

        private void BuildTree(OwnMeshBuilder mesh, GameObject go, Vector3 position)
        {
            float height = this.Range(2.2f, 3.4f);
            float crown = this.Range(2.2f, 3.2f);
            byte green = (byte)m_random.Next(110, 160);

            mesh.Box(position + Vector3.up * height * 0.5f, new Vector3(0.35f, height, 0.35f), Trunk);
            mesh.Box(position + Vector3.up * (height + crown * 0.3f), new Vector3(crown, crown * 0.7f, crown), new Color32(65, green, 60, 255));
            mesh.Box(position + Vector3.up * (height + crown * 0.8f), Vector3.one * crown * 0.6f, new Color32(80, (byte)(green + 15), 70, 255));

            AddCollider(go, position + Vector3.up * height * 0.5f, new Vector3(0.35f, height, 0.35f));
        }

        private float Range(float min, float max)
        {
            return min + (float)m_random.NextDouble() * (max - min);
        }

        private static void AddCollider(GameObject go, Vector3 center, Vector3 size)
        {
            var box = go.AddComponent<BoxCollider>();
            box.center = center;
            box.size = size;
        }
    }
}
