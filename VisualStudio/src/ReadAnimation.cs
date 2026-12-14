using Il2Cpp;
using MelonLoader;
using System.Collections;
using static PastimeReading.PageManager;

namespace PastimeReading
{
    public class ReadAnimation
    {
        public static readonly float iteractionAllowanceAngle = 27f;

        // offset of the arms from the camera, same as the old hands position
        public static float positionOffsetY = 0.16f;
        public static float positionOffsetZ = 0.07f;

        // vanilla Aiming joint values before the tilt was applied, restored every frame so the tilt doesn't stack
        private static Quaternion jointRotationBase;
        private static Vector3 jointPositionBase;
        public static bool tiltApplied;


        public static bool CR_ControlTilt_isRunning;
        public static bool CR_IdleManager_isRunning;

        public static IEnumerator ControlTilt()
        {
            CR_ControlTilt_isRunning = true;

            // book follows the camera through vanilla Aiming mode, the tilt itself is added in CameraTilt patch
            AA.objectToAppendTo.transform.localPosition = Vector3.zero;
            AA.objectToAppendTo.transform.localRotation = Quaternion.identity;
            GameManager.GetPlayerAnimationComponent().m_CameraBasedHandPositioningMode = PlayerAnimation.CameraBasedHandPositioningMode.Aiming;

            while (ReadMain.usingBook || (AA.currentAnimator != null && AA.currentAnimator.isActiveAndEnabled))
            {
                if (GetLookDownAngle() < iteractionAllowanceAngle) ReadMain.lockInteraction = false;
                else if (ReadMain.currentState == BookState.Opened) ReadMain.lockInteraction = true;

                yield return new WaitForEndOfFrame();
            }

            //reset
            RemoveTilt();
            if (AA.cameraPositioning != null)
            {
                GameManager.GetPlayerAnimationComponent().FullResetAimingModes();
            }

            CR_ControlTilt_isRunning = false;
        }

        // 0 is looking straight ahead (or up), 90 is looking straight down
        public static float GetLookDownAngle() => Mathf.Clamp(-GameManager.GetVpFPSCamera().m_CurrentPitch, 0f, 90f);

        public static void ApplyTilt(Transform joint)
        {
            jointRotationBase = joint.localRotation;
            jointPositionBase = joint.localPosition;

            float x = GetLookDownAngle();

            float y = (10f / Mathf.Pow(1f + x / 55f, 1.7f) - 23f) / 100f + positionOffsetY;

            float rX;
            if (Settings.options.bookTilt == 0)
            {
                rX = 50f / Mathf.Pow(1f + (x - 8f) / 50f, 1.2f) - 50f; // new
            }
            else
            {
                rX = 40f / Mathf.Pow(1f + x / 45f, 2f) - 40f; // classic
            }

            // same as old hands parented to camera: offset in camera space, then tilt around the arms
            joint.localPosition = jointPositionBase + jointRotationBase * new Vector3(0f, y, positionOffsetZ);
            joint.localRotation = jointRotationBase * Quaternion.Euler(rX, 0f, 0f);

            tiltApplied = true;
        }

        public static void RemoveTilt()
        {
            if (!tiltApplied || AA.cameraPositioning == null) return;

            Transform joint = AA.cameraPositioning.m_Joint.transform;
            joint.localRotation = jointRotationBase;
            joint.localPosition = jointPositionBase;

            tiltApplied = false;
        }

        // Idle randomizer
        public static IEnumerator IdleManager()
        {
            CR_IdleManager_isRunning = true;

            float last = 0f;
            float next = 0f;

            float speedAnimCurrentValue = 0f;
            float idleAnimCurrentValue = 0f;

            float lerp = 0f;
            float lerp2 = 0f;

            float rareTimer = 0f;

            while (ReadMain.usingBook || (AA.currentAnimator != null && AA.currentAnimator.isActiveAndEnabled))
            {

                float speed = GameManager.m_vpFPSPlayer.Controller.Velocity.magnitude;
                bool walking = speed > 1f;

                if (walking && Settings.options.enableSway)
                {
                    AA.currentAnimator.SetFloat("speed", speed / 8f);

                    if (lerp2 < 1f)
                    {
                        speedAnimCurrentValue = Mathf.Lerp(idleAnimCurrentValue, 2f, lerp2 += Time.deltaTime);
                        AA.currentAnimator.SetFloat("idle_random", speedAnimCurrentValue);
                    }
                    last = speedAnimCurrentValue;
                    lerp = 0f;
                    yield return null;

                    continue;
                }


                else
                {
                    AA.currentAnimator.SetFloat("speed", 1f);
                    idleAnimCurrentValue = Mathf.Lerp(last, next, lerp += Time.deltaTime / 3f);
                    AA.currentAnimator.SetFloat("idle_random", idleAnimCurrentValue);

                    if (lerp >= 1f)
                    {
                        lerp = 0f;
                        last = next;
                        next = UnityEngine.Random.Range(0f, 1f);
                    }

                    lerp2 = 0f;
                }


                rareTimer += Time.deltaTime;

                if (rareTimer > 150f) // 2min
                {
                    if (Utils.RollChance(1f)) // random idle variation
                    {
                        AA.currentAnimator.SetTrigger("scratch_ear");
                        rareTimer = 0f;
                    }
                }

                yield return null;
            }

            CR_IdleManager_isRunning = false;
        }
    }
}
