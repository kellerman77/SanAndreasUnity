using System.Collections.Generic;
using SanAndreasUnity.Behaviours;
using UnityEngine;
using EngineAnimation = SanAndreasUnity.Importing.Conversion.Animation;

namespace VasyaCity
{
    /// <summary>
    /// Placeholder animations, created from code. Clips are found by the names that the engine asks for.
    /// Unknown clips are replaced with the idle one, so a missing animation never stops the game.
    /// </summary>
    public static class OwnAnimations
    {
        // Rotation around X axis: negative values move a limb forward, positive ones move it backward.

        private class Pose
        {
            public readonly Dictionary<string, Vector3> Rotations = new Dictionary<string, Vector3>();
            public Vector3 RootPosition;
            public Vector3 Velocity;

            public Pose Set(string bone, float x, float y = 0f, float z = 0f)
            {
                this.Rotations[bone] = new Vector3(x, y, z);
                return this;
            }

            public Pose Root(float x, float y, float z)
            {
                this.RootPosition = new Vector3(x, y, z);
                return this;
            }

            public Pose Move(float up, float forward)
            {
                this.Velocity = new Vector3(0f, up, forward);
                return this;
            }
        }

        private static readonly string[] s_bones =
        {
            "Root", "Spine", "Spine1", "Neck", "Head",
            "LUpperArm", "LForeArm", "RUpperArm", "RForeArm",
            "LThigh", "LCalf", "LFoot", "RThigh", "RCalf", "RFoot",
        };

        private static readonly Dictionary<string, EngineAnimation> s_cache = new Dictionary<string, EngineAnimation>();


        public static EngineAnimation Load(string fileName, string clipName, FrameContainer frames)
        {
            // all models have the same skeleton, so clips can be shared
            if (s_cache.TryGetValue(clipName, out EngineAnimation animation) && animation.Clip != null)
                return animation;

            float length = GetPoses(clipName, out Pose[] poses);
            animation = new EngineAnimation(
                CreateClip(clipName, length, poses, frames),
                poses[0].RootPosition,
                poses[poses.Length - 1].RootPosition);
            s_cache[clipName] = animation;
            return animation;
        }

        private static float GetPoses(string clipName, out Pose[] poses)
        {
            // file with anim groups contains some invisible characters after names
            switch (clipName.Trim('\uFEFF', ' ').ToLowerInvariant())
            {
                case "walk":
                case "walk_start":
                case "walk_armed":
                    poses = Gait(28f, 30f, 22f, 10f, 2f, 1.6f);
                    return 1.0f;

                case "run":
                case "run_armed":
                    poses = Gait(45f, 70f, 45f, 80f, 10f, 4.5f);
                    return 0.7f;

                case "sprint_civi":
                case "panic":
                    poses = Gait(60f, 95f, 65f, 95f, 16f, 7f);
                    return 0.55f;

                case "guncrouchfwd":
                    poses = new[] { Crouch(-85f, -45f), Crouch(-45f, -85f), Crouch(-85f, -45f) };
                    foreach (var pose in poses)
                        pose.Move(0f, 1.3f);
                    return 0.9f;

                case "weapon_crouch":
                case "crouch_roll_l":
                case "crouch_roll_r":
                    poses = new[] { Crouch(-75f, -75f), Crouch(-75f, -75f) };
                    return 1f;

                case "jump_launch":
                    poses = new[] { Jump(-20f).Move(3.5f, 3f), Jump(-40f).Move(3.5f, 3f) };
                    return 0.2f;

                case "jump_glide":
                    poses = new[] { Jump(-40f).Move(3f, 3f), Jump(-50f).Move(-1f, 3f), Jump(-25f).Move(-6f, 3f) };
                    return 0.7f;

                case "jump_land":
                    poses = new[] { Jump(-35f).Move(0f, 1f), Idle(0f) };
                    return 0.2f;

                case "handsup":
                    poses = new[] { HandsUp(), HandsUp() };
                    return 1f;

                case "fly":
                    poses = new[] { Jump(-15f), Jump(-15f) };
                    return 1f;

                // Engine places the ped so that the root comes to the seat at the end of the entering clip,
                // and leaves the seat at the start of the exiting clip.

                case "car_getin_lhs":
                    poses = new[] { Idle(0f), Sit(0f).Root(GetOutDistance, -GetOutHeight, 0f) };
                    return 0.8f;

                case "car_getin_rhs":
                    poses = new[] { Idle(0f), Sit(0f).Root(-GetOutDistance, -GetOutHeight, 0f) };
                    return 0.8f;

                case "car_getout_lhs":
                    poses = new[] { Sit(0f).Root(GetOutDistance, -GetOutHeight, 0f), Idle(0f) };
                    return 0.8f;

                case "car_getout_rhs":
                    poses = new[] { Sit(0f).Root(-GetOutDistance, -GetOutHeight, 0f), Idle(0f) };
                    return 0.8f;

                case "drive_l":
                    poses = new[] { Sit(0f), Sit(-25f) };
                    return 1f;

                case "drive_r":
                    poses = new[] { Sit(0f), Sit(25f) };
                    return 1f;

                case "car_sit":
                case "car_sitp":
                    poses = new[] { Sit(0f), Sit(0f) };
                    return 1f;

                default:
                    poses = new[] { Idle(0f), Idle(2f), Idle(0f) };
                    return 2.5f;
            }
        }

        /// <summary> How far from the seat Vasya stands after he gets out. </summary>
        private const float GetOutDistance = 1.25f;
        private const float GetOutHeight = 0.41f;

        private static Pose Idle(float breath)
        {
            return new Pose()
                .Set("Spine1", breath)
                .Set("LUpperArm", breath, 0f, -4f).Set("RUpperArm", breath, 0f, 4f)
                .Set("LForeArm", -8f).Set("RForeArm", -8f);
        }

        private static Pose[] Gait(float thigh, float knee, float arm, float elbow, float lean, float speed)
        {
            // left leg forward, passing, right leg forward, passing
            return new[]
            {
                Step(-thigh, 5f, thigh * 0.7f, knee * 0.4f, arm, elbow, lean, speed),
                Step(0f, 5f, -thigh * 0.3f, knee, 0f, elbow, lean, speed),
                Step(thigh * 0.7f, knee * 0.4f, -thigh, 5f, -arm, elbow, lean, speed),
                Step(-thigh * 0.3f, knee, 0f, 5f, 0f, elbow, lean, speed),
                Step(-thigh, 5f, thigh * 0.7f, knee * 0.4f, arm, elbow, lean, speed),
            };
        }

        private static Pose Step(
            float leftThigh, float leftKnee, float rightThigh, float rightKnee, float arm, float elbow, float lean, float speed)
        {
            return new Pose()
                .Set("Spine", lean)
                .Set("LThigh", leftThigh).Set("LCalf", leftKnee)
                .Set("RThigh", rightThigh).Set("RCalf", rightKnee)
                .Set("LUpperArm", arm, 0f, -4f).Set("RUpperArm", -arm, 0f, 4f)
                .Set("LForeArm", -elbow).Set("RForeArm", -elbow)
                .Move(0f, speed);
        }

        private static Pose Crouch(float leftThigh, float rightThigh)
        {
            return new Pose()
                .Root(0f, -0.46f, 0f) // legs are bent, so bring feet back to the ground
                .Set("Spine", 25f)
                .Set("LThigh", leftThigh).Set("LCalf", 125f)
                .Set("RThigh", rightThigh).Set("RCalf", 125f)
                .Set("LForeArm", -60f).Set("RForeArm", -60f);
        }

        private static Pose Jump(float thigh)
        {
            return new Pose()
                .Set("LThigh", thigh).Set("LCalf", -thigh)
                .Set("RThigh", thigh * 0.4f).Set("RCalf", -thigh * 1.2f)
                .Set("LUpperArm", -20f, 0f, -45f).Set("RUpperArm", -20f, 0f, 45f);
        }

        private static Pose HandsUp()
        {
            return new Pose()
                .Set("LUpperArm", 0f, 0f, -150f).Set("RUpperArm", 0f, 0f, 150f);
        }

        private static Pose Sit(float steering)
        {
            return new Pose()
                .Set("Spine", -8f)
                .Set("LThigh", -95f).Set("LCalf", 30f).Set("LFoot", 40f)
                .Set("RThigh", -95f).Set("RCalf", 30f).Set("RFoot", 40f)
                .Set("LUpperArm", -50f - steering).Set("RUpperArm", -50f + steering)
                .Set("LForeArm", -30f).Set("RForeArm", -30f);
        }

        private static AnimationClip CreateClip(string name, float length, Pose[] poses, FrameContainer frames)
        {
            var clip = new AnimationClip { name = name, legacy = true };

            foreach (string boneName in s_bones)
            {
                Frame bone = frames.GetByName(boneName, true);
                if (null == bone)
                    continue;

                var rotations = new Quaternion[poses.Length];
                for (int i = 0; i < poses.Length; i++)
                    rotations[i] = poses[i].Rotations.TryGetValue(boneName, out Vector3 eulers)
                        ? Quaternion.Euler(eulers)
                        : Quaternion.identity;

                string[] axes = { "x", "y", "z", "w" };
                for (int axis = 0; axis < 4; axis++)
                {
                    clip.SetCurve(bone.Path, typeof(Transform), "localRotation." + axes[axis],
                        CreateCurve(length, poses.Length, i => rotations[i][axis]));
                }
            }

            Frame root = frames.GetByName("Root", true);
            string[] vectorAxes = { "x", "y", "z" };
            for (int axis = 0; axis < 3; axis++)
            {
                clip.SetCurve(root.Path, typeof(Transform), "localPosition." + vectorAxes[axis],
                    CreateCurve(length, poses.Length, i => poses[i].RootPosition[axis]));
                // the engine takes movement speed from here
                clip.SetCurve(root.Path, typeof(Frame), "LocalVelocity." + vectorAxes[axis],
                    CreateCurve(length, poses.Length, i => poses[i].Velocity[axis]));
            }

            clip.wrapMode = WrapMode.Loop;
            clip.EnsureQuaternionContinuity();

            return clip;
        }

        private static AnimationCurve CreateCurve(float length, int numKeys, System.Func<int, float> getValue)
        {
            var keys = new Keyframe[numKeys];
            for (int i = 0; i < numKeys; i++)
                keys[i] = new Keyframe(length * i / (numKeys - 1), getValue(i));
            return new AnimationCurve(keys);
        }
    }
}
