using Il2Cpp;
using MelonLoader;
using System.Collections;
using static PastimeReading.PageManager;

namespace PastimeReading
{
    public class ReadAnimation
    {
        public static float iteractionAllowanceAngle = 27f;

        private static readonly float pitchLimit = 85f;

        //new tilt
        public static float verticalMovementMin = -0.4f; //(Y looking forward)
        public static float verticalMovementMid = -0.3f; //(Y looking at threshold)
        public static float verticalMovementMax = -0.12f; //(Y looking down)

        public static float horizontalMovementMin = 0.2f; //(Z looking forward)
        public static float horizontalMovementMid = 0.1f; //(Z looking at threshold)
        public static float horizontalMovementMax = -0.11f; //(Z looking down)

        public static float centerAngleSubtractor = 36f;
        public static float centerAngleDivider = 12f;

        public static float newTiltThreshold = 30f;

        //classic tilt
        /*
        public static float tiltPositionYMax = 0.07f; // pitch 85
        public static float tiltPositionYMid = 0.07f; // threshold
        public static float tiltPositionYMin = 0.03f; // pitch 0 // -0.025f

        public static float tiltPositionZMax = 0.57f;
        public static float tiltPositionZMid = 0.6f;
        public static float tiltPositionZMin = 0.07f; // 0

        public static float tiltRotationXMax = 342;
        public static float tiltRotationXMid = 342f;
        public static float tiltRotationXMin = 360f;

        public static float oldTiltThreshold = 40f;
        */

        public static float tiltPositionYMax = 0.07f; // pitch 85
        public static float tiltPositionYMid = 0.07f; // threshold
        public static float tiltPositionYMin = 0.03f; // pitch 0 

        public static float tiltPositionZMax = 0.57f;
        public static float tiltPositionZMid = 0.57f;
        public static float tiltPositionZMin = 0.07f; 

        public static float tiltRotationXMax = 342;
        public static float tiltRotationXMid = 342f;
        public static float tiltRotationXMin = 360f;

        public static float oldTiltThreshold = 75f;


        public static bool CR_ControlTilt_isRunning;
        public static bool CR_IdleManager_isRunning;

        public static bool tiltChangedMidReading = true;

        public static IEnumerator ControlTilt()
        {

            CR_ControlTilt_isRunning = true;
            
            bool justStarted = true;

            while (ReadMain.usingBook || (AA.currentAnimator != null && AA.currentAnimator.isActiveAndEnabled))
            {
                
                if (tiltChangedMidReading || justStarted)
                {
                    switch (Settings.options.bookTilt)  
                    {
                        case 0: // new
                        {
                            iteractionAllowanceAngle = 25f;

                            AA.cameraPositioning.m_Camera_MaxAngle = pitchLimit;
                            AA.cameraPositioning.m_Joint_MaxAngle = 70f;
                        
                            AA.objectToAppendTo.transform.localPosition = new Vector3(0f, 0.085f, 0.38f); // (0f, 0f, 0.45f)
                            AA.objectToAppendTo.transform.localRotation = Quaternion.Euler(342f, 0f, 0f); // (340f, 0f, 0f)

                            GameManager.GetPlayerAnimationComponent().m_CameraBasedHandPositioningMode = PlayerAnimation.CameraBasedHandPositioningMode.Standard;
                            break;
                        }
                        case 1: // classic
                        {
                            iteractionAllowanceAngle = 22f;
                            AA.objectToAppendTo.transform.localRotation = Quaternion.identity;
                            AA.objectToAppendTo.transform.localPosition = Vector3.zero;
                            GameManager.GetPlayerAnimationComponent().m_CameraBasedHandPositioningMode = PlayerAnimation.CameraBasedHandPositioningMode.Aiming;
                            break;
                        }
                            /*
                        case 2: // disabled
                        {
                            AA.objectToAppendTo.transform.localRotation = Quaternion.Euler(342f, 0f, 0f);
                            AA.objectToAppendTo.transform.localPosition = new Vector3(0f, 0.085f, 0.38f); 
                            GameManager.GetPlayerAnimationComponent().m_CameraBasedHandPositioningMode = PlayerAnimation.CameraBasedHandPositioningMode.Aiming;

                            break;
                        }
                            */
                    }
                    tiltChangedMidReading = false;
                    justStarted = false;
                }


                float x = GameManager.GetVpFPSCamera().m_CurrentPitch;
                if (x > 0f || x > pitchLimit) x = 0f;
                x = Mathf.Abs(x);

                ReadMain.DEBUG_currentPitch = x;

                switch (Settings.options.bookTilt)
                {
                    case 0: // new
                    {
                        if (x < iteractionAllowanceAngle) ReadMain.lockInteraction = false;
                        else if (ReadMain.currentState == BookState.Opened) ReadMain.lockInteraction = true;


                        float angle = Mathf.Pow(2f, -(x - centerAngleSubtractor) / centerAngleDivider);

                        float normalizedLerp1 = Mathf.InverseLerp(0f, newTiltThreshold, x);
                        float normalizedLerp2 = Mathf.InverseLerp(newTiltThreshold, pitchLimit, x);

                        float y;
                        float z;

                        if (x < newTiltThreshold)
                        {
                            y = Mathf.Lerp(verticalMovementMin, verticalMovementMid, normalizedLerp1);
                            z = Mathf.Lerp(horizontalMovementMin, horizontalMovementMid, normalizedLerp1);
                        }
                        else
                        {
                            y = Mathf.Lerp(verticalMovementMid, verticalMovementMax, normalizedLerp2);
                            z = Mathf.Lerp(horizontalMovementMid, horizontalMovementMax, normalizedLerp2);
                        }

                        AA.cameraPositioning.m_Joint_CenterAngle = angle;
                        AA.cameraPositioning.m_JointPositionAtStart = new Vector3(0f, y, z);

                        break;
                    }
                    case 1: // classic
                    {
                        //AA.cameraPositioning.m_ApplyCameraMotionToJoint = false;

                        if (x < iteractionAllowanceAngle) ReadMain.lockInteraction = false;
                        else if (ReadMain.currentState == BookState.Opened) ReadMain.lockInteraction = true;

                        //rotation
                        float rX;
                        float rT = oldTiltThreshold; // pitch threshold

                        if (x > rT)
                        {
                            float t = Mathf.InverseLerp(pitchLimit, rT, x);
                            rX = Mathf.SmoothStep(tiltRotationXMax, tiltRotationXMid, t);
                            //rX = ReadMain.DEBUG_tiltCorrection_rotX90;
                        }
                        else
                        {
                            float t = Mathf.InverseLerp(rT, 0f, x);
                            rX = Mathf.SmoothStep(tiltRotationXMid, tiltRotationXMin, t);
                        }

                        //positiom
                        float pY;
                        float pZ;
                        float pT = oldTiltThreshold; // pitch threshold
                        if (x > pT)
                        {
                            float t = Mathf.InverseLerp(pitchLimit, pT, x);
                            float tR1 = 1f - Mathf.Sqrt(1f - Mathf.Pow(t, 2f)); // down quarter cirle
                            //float tR2 = Mathf.Sqrt(1f - Mathf.Pow(t - 1f, 2f)); // up quarter cirle
                            t = Mathf.Lerp(t, tR1, 0.1f);
                            pY = Mathf.Lerp(tiltPositionYMax, tiltPositionYMid, t);
                            pZ = Mathf.Lerp(tiltPositionZMax, tiltPositionZMid, t);
                        }
                        else
                        {
                            float t = Mathf.InverseLerp(pT, 0f, x);
                            pY = Mathf.SmoothStep(tiltPositionYMid, tiltPositionYMin, t);
                            pZ = Mathf.SmoothStep(tiltPositionZMid, tiltPositionZMin, t);
                        }


                        ReadMain.DEBUG_tiltPY = pY;
                        ReadMain.DEBUG_tiltRX = rX;
                        ReadMain.DEBUG_tiltPZ = pZ;
                        

                        AA.objectToAppendTo.transform.localRotation = Quaternion.Euler(rX, 0f, 0f);
                        AA.objectToAppendTo.transform.localPosition = new Vector3(0f, pY, pZ);

                        break;
                    }
                        /*
                    case 2: // disabled
                    {
                        break;
                    }
                        */
                }
                /*
                //повернул ебучий скелет чтобы не переделывать всю анимацию и теперь он поворачивается обратно когда садишься:)
                Vector3 save = AA.propPointTorso.transform.parent.parent.position;
                save.z = 0f;
                AA.propPointTorso.transform.parent.parent.position = save;

                save = AA.propPointTorso.transform.parent.parent.localPosition;
                save.z = 0f;
                AA.propPointTorso.transform.parent.parent.localPosition = save;
                */
                yield return new WaitForEndOfFrame();
            }

            
            //reset
            if (AA.cameraPositioning != null)
            {
                GameManager.GetPlayerAnimationComponent().FullResetAimingModes();
                //AA.cameraPositioning.m_Camera_MaxAngle = 90f;
                //AA.cameraPositioning.m_Joint_MaxAngle = 80f;
                //AA.cameraPositioning.m_Joint_CenterAngle = 0f;
                //AA.cameraPositioning.m_JointPositionAtStart = new Vector3(0f, -0.1431f, 0f);
            }
            

            CR_ControlTilt_isRunning = false;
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
