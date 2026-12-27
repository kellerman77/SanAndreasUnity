using System.IO;
using System.Text;
using SanAndreasUnity.Importing;
using SanAndreasUnity.Importing.Animation;
using SanAndreasUnity.Importing.Items;
using SanAndreasUnity.Importing.Items.Definitions;
using SanAndreasUnity.Importing.Vehicles;
using UGameCore.Utilities;
using UnityEngine;

namespace VasyaCity
{
    /// <summary>
    /// Content of the game "Vasya in the City". It is created from code, so the engine can run without
    /// any files of the original GTA. Set "content_mode" to "gta" in config to use the original behavior.
    /// </summary>
    public static class OwnContent
    {
        public const int VasyaId = 20001;
        public const int CarId = 20101;

        public const string VasyaModelName = "vasya";
        public const string CarModelName = "zhuzha";

        public const float EnterVehicleRadius = 2.2f;

        private static bool? s_isEnabled;
        public static bool IsEnabled => s_isEnabled ?? (s_isEnabled = Config.GetString("content_mode") == "own").Value;

        private const string WalkCycleGroup =
            "default, own, walkcycle, 6\n" +
            "walk\n" +
            "run\n" +
            "panic\n" +
            "idle\n" +
            "fly\n" +
            "walk_start\n" +
            "end\n";


        public static void Register()
        {
            Zone.defaultZoneName = "Вася в сити";
            ZoneHelpers.zoneInfoList = OwnCity.Zones;

            RegisterAnimations();

            SanAndreasUnity.Importing.Conversion.Geometry.Register(OwnPedModel.Create(VasyaModelName));
            SanAndreasUnity.Importing.Conversion.Geometry.Register(OwnCarModel.Create(CarModelName));

            // id, model, textures, type, behaviour, anim group, can drive, flags, anim file, radio 1, radio 2
            Item.AddDefinition(new PedestrianDef(
                $"{VasyaId}, {VasyaModelName}, none, CIVMALE, STAT_AVERAGE_GUY, man, 0, 0, null, 0, 0"));

            // id, model, textures, type, handling, name, anims, class, frequency, flags, extras,
            // wheel id, front wheel diameter, rear wheel diameter, upgrade id
            Item.AddDefinition(new VehicleDef(
                $"{CarId}, {CarModelName}, none, car, ZHUZHA, ZHUZHA, null, normal, 10, 0, 0, " +
                $"-1, {Str(OwnCarModel.WheelDiameter)}, {Str(OwnCarModel.WheelDiameter)}, -1"));

            Handling.SetEntries(new Handling.IEntry[] { new Handling.Car(CarHandling) });
        }

        private static void RegisterAnimations()
        {
            SanAndreasUnity.Importing.Conversion.Animation.CustomProvider = OwnAnimations.Load;

            AnimationGroup._sGroups.Clear();

            LoadAnimGroups(Encoding.UTF8.GetBytes(WalkCycleGroup));
            LoadAnimGroups(Resources.Load<TextAsset>("Data/auxanimgrp").bytes);
        }

        private static void LoadAnimGroups(byte[] bytes)
        {
            using (var reader = new StreamReader(new MemoryStream(bytes)))
                AnimationGroup.LoadFromStreamReader(reader);
        }

        private static string Str(float f) => f.ToString(System.Globalization.CultureInfo.InvariantCulture);

        // Order of values is defined by Handling.Car. Units depend on scales in VehiclePhysicsConstants.
        private static readonly string CarHandling = string.Join(" ", new[]
        {
            "ZHUZHA",
            "1000", // mass
            "2000", // turn mass
            "3.0", // drag
            "0.0", "0.0", "-0.25", // center of mass: right, forward, up
            "70", // buoyancy
            "0.7", "0.8", "0.5", // traction
            "5", "100", // gears, max velocity
            "8.0", // engine acceleration
            "10.0", // engine inertia
            "R", "P", // rear wheel drive, petrol
            "1500.0", // brakes
            "0.5", // brake bias
            "0", // ABS
            "32.0", // steering lock
            "0.35", "0.06", "0.0", // suspension: force, damping, high speed damping
            "0.14", "-0.14", // suspension: upper and lower limit
            "0.5", "0.0", // suspension: bias, anti-dive
            "0.2", // seat offset
            "0.5", // collision damage
            "1000", // price
            "0", "0", // model and handling flags
            "0", "0", // lights
            "0", // anim group
        });
    }
}
