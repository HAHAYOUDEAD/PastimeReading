//using UnityExplorer;
using System.Collections;
using Il2Cpp;
using Il2CppNodeCanvas.BehaviourTrees;
using static PastimeReading.PageManager;

namespace PastimeReading
{
	public class ReadMain : MelonMod
	{
        // Main assets
        public static AssetBundle loadBundle;

        // Pages and text
        public static GameObject? pCamAsset; //main page camera (cameras needed to transfer text to texture)
        public static GameObject? hCamAsset; //turnpage camera
        public static GameObject? cCamAsset; //title camera
        public static GameObject? pCam = null;
        public static GameObject? hCam = null;
        public static GameObject? cCam = null;
                                
        public static Light? magicLight = null;
                                
        public static GameObject? turnpage;
        public static GameObject? p1; //main page left (object that holds text)
        public static GameObject? p2; //main page right
        public static GameObject? h1; //turnpage right side
        public static GameObject? h2; //turnpage left side

        public static TMP_Text? titleText; //text fields
        public static TMP_Text? authorText;
        public static TMP_Text? p1Text;
        public static TMP_Text? p2Text;
        public static TMP_Text? h1Text;
        public static TMP_Text? h2Text;
        public static TMP_Text? p1PageText; //page numbers
        public static TMP_Text? p2PageText;
        public static TMP_Text? h1PageText;
        public static TMP_Text? h2PageText;

        // Misc parameters
        public static GameObject weaponCamera; //vanilla camera

        public static string modsPath;

        public static bool usingBook = false;
        //public static bool bookIsOpened = false;
        //private static bool bookClosing = false;
        public static BookState currentState = BookState.Unused;
        //private static string currentCharacter;

        private static float slowdownLerp;
        private static bool interrupted;

        private static bool timescaleReset;

        public static bool lockInteraction;

        public static bool gameStarted;

        public static bool shouldCloseBook;

        public static float weaponCameraFOV = 30f;//34.834f;


        public static bool CR_ManageBook_isRunning;
        public static bool CR_WaitForUnequipAndUseBook_isRunning;

        //public static bool activateAnimator = false;

        public static readonly string mainAssetName = "vanillaRigWithBook";



        public static float DEBUG_tiltRX;
        public static float DEBUG_tiltPY;
        public static float DEBUG_tiltPZ;
        public static float DEBUG_currentPitch;
        public static bool DEBUG_toggleTilt;




        /*
        public float FloatSlider(Rect screenRect, string label, float min, float max, int mult, float val)
        {
            float n = min / mult;
            Rect labelRect = screenRect;
            labelRect.width = 100;
            screenRect.x += labelRect.width;
            GUI.Box(labelRect, label);
            return GUI.HorizontalSlider(screenRect, val / mult, min, max) * mult;
        }
        public override void OnGUI()
        {
            
            GUI.Box(new Rect(10, 10, 150, 200), "Current pitch\n" + DEBUG_currentPitch 
                + "\n\ntilt rX\n" + DEBUG_tiltRX + "\n\ntilt pY\n" + DEBUG_tiltPY + "\n\ntilt pZ\n" + DEBUG_tiltPZ);

            GUI.Box(new Rect(300, 10, 150, 200), "CR_ControlTilt_isRunning\n" + ReadAnimation.CR_ControlTilt_isRunning
    + "\n\nCR_ManageBook_isRunning\n" + ReadMain.CR_ManageBook_isRunning + "\n\nCameraPositioning\n" + GameManager.GetPlayerAnimationComponent().m_CameraBasedHandPositioningMode
    + "\n\nFOV\n" + GameManager.GetVpFPSCamera().m_WeaponCamera.GetComponent<Camera>().fieldOfView);

            if (GUI.Button(new Rect(160, 30, 80, 20), "Reset values"))
            {
                ReadAnimation.oldTiltThreshold = 40f;
                ReadAnimation.tiltPositionYMax = 0.07f;
                ReadAnimation.tiltPositionYMid = 0.07f;
                ReadAnimation.tiltPositionYMin = 0.03f; // -0.025f
                ReadAnimation.tiltPositionZMax = 0.57f;
                ReadAnimation.tiltPositionZMid = 0.6f;
                ReadAnimation.tiltPositionZMin = 0.07f; // 0
                ReadAnimation.tiltRotationXMax = 342;
                ReadAnimation.tiltRotationXMid = 342f;
                ReadAnimation.tiltRotationXMin = 360f;
             }

            ReadAnimation.tiltPositionYMax = FloatSlider(new Rect(10, 220, 150, 20), "pY90 | " + ReadAnimation.tiltPositionYMax, -0.1f, 0.1f, 1, ReadAnimation.tiltPositionYMax);
            ReadAnimation.tiltPositionYMid = FloatSlider(new Rect(10, 240, 150, 20), "pYt | " + ReadAnimation.tiltPositionYMid, -0.1f, 0.1f, 1, ReadAnimation.tiltPositionYMid);
            ReadAnimation.tiltPositionYMin = FloatSlider(new Rect(10, 260, 150, 20), "pY0 | " + ReadAnimation.tiltPositionYMin, -0.1f, 0.1f, 1, ReadAnimation.tiltPositionYMin);

            ReadAnimation.tiltPositionZMax = FloatSlider(new Rect(10, 290, 150, 20), "pZ90 | " + ReadAnimation.tiltPositionZMax, 0f, 1f, 1, ReadAnimation.tiltPositionZMax);
            ReadAnimation.tiltPositionZMid = FloatSlider(new Rect(10, 310, 150, 20), "pZt | " + ReadAnimation.tiltPositionZMid, 0f, 1f, 1, ReadAnimation.tiltPositionZMid);
            ReadAnimation.tiltPositionZMin = FloatSlider(new Rect(10, 330, 150, 20), "pZ0 | " + ReadAnimation.tiltPositionZMin, 0f, 1f, 1, ReadAnimation.tiltPositionZMin);

            ReadAnimation.tiltRotationXMax = Mathf.RoundToInt(FloatSlider(new Rect(10, 360, 150, 20), "rZ90 | " + ReadAnimation.tiltRotationXMax, 0.3f, 0.5f, 1000, ReadAnimation.tiltRotationXMax));
            ReadAnimation.tiltRotationXMid = Mathf.RoundToInt(FloatSlider(new Rect(10, 380, 150, 20), "rZt | " + ReadAnimation.tiltRotationXMid, 0.3f, 0.5f, 1000, ReadAnimation.tiltRotationXMid));
            ReadAnimation.tiltRotationXMin = Mathf.RoundToInt(FloatSlider(new Rect(10, 400, 150, 20), "rZ0 | " + ReadAnimation.tiltRotationXMin, 0.3f, 0.5f, 1000, ReadAnimation.tiltRotationXMin));

            ReadAnimation.oldTiltThreshold = Mathf.RoundToInt(FloatSlider(new Rect(10, 430, 150, 20), "Thr | " + ReadAnimation.oldTiltThreshold, 0f, 0.85f, 100, ReadAnimation.oldTiltThreshold));

            weaponCameraFOV = FloatSlider(new Rect(10, 460, 150, 20), "FOV | " + weaponCameraFOV, 15f, 60f, 1, weaponCameraFOV);
            

           
            if (GUI.Button(new Rect(160, 10, 80, 20), "Tilt Aiming"))
            {
                GameManager.GetPlayerAnimationComponent().m_CameraBasedHandPositioningMode = PlayerAnimation.CameraBasedHandPositioningMode.Aiming;
            }
            
            if (GUI.Button(new Rect(160, 30, 80, 20), "Tilt None"))
            {
                GameManager.GetPlayerAnimationComponent().m_CameraBasedHandPositioningMode = PlayerAnimation.CameraBasedHandPositioningMode.None;
            }

            if (GUI.Button(new Rect(160, 50, 80, 20), "Tilt Timeline"))
            {
                GameManager.GetPlayerAnimationComponent().m_CameraBasedHandPositioningMode = PlayerAnimation.CameraBasedHandPositioningMode.Timeline;
            }
            if (GUI.Button(new Rect(160, 70, 80, 20), "Tilt Standard"))
            {
                GameManager.GetPlayerAnimationComponent().m_CameraBasedHandPositioningMode = PlayerAnimation.CameraBasedHandPositioningMode.Standard;
            }
            if (GUI.Button(new Rect(160, 90, 80, 20), "Tilt Frozem"))
            {
                GameManager.GetPlayerAnimationComponent().m_CameraBasedHandPositioningMode = PlayerAnimation.CameraBasedHandPositioningMode.Frozen;

                    GameManager.GetPlayerAnimationComponent().m_FrozenPosition = GameManager.GetPlayerAnimationComponent().transform.position;
                    GameManager.GetPlayerAnimationComponent().m_FrozenRotation = GameManager.GetPlayerAnimationComponent().transform.rotation;

            }
            
        }

        */
        public override void OnInitializeMelon()
		{
            // Load main asset
            loadBundle = AssetBundle.LoadFromFile("Mods/pastimeReading/pastimeReadingAssets.ass");
			if (loadBundle == null)
			{
				Utility.Log(CC.Red, "Failed to load Mods/pastimeReading/pastimeReadingAssets.ass");
				return;
			}

            // Get Mods folder path
            modsPath = Path.GetFullPath(typeof(MelonMod).Assembly.Location + "/../../../Mods/");

            // Load settings
            Settings.OnLoad();

            // Check if soft dependencies present
            // AudioManager is disabled until its author updates it for the current game
            /*
            if (Utility.IsAssemblyPresent(Utility.audioManagerAssemblyName))
            {
                SoundManager.audioEnabled = true;
            }
            */

            if (Utility.IsAssemblyPresent(Utility.unityExplorerAssemblyName))
            {
                Utility.unityExplorerPresent = true;
            }
            
        }

		public override void OnSceneWasLoaded(int level, string name)
		{
            if (Utility.IsScenePlayable() && AA.animatorHolder == null)
            {

            }

            if (Utility.IsMainMenu(name))
            {
                //Stop();
                AA.DestroyOnMainMenu();
            }
        }



        public override void OnSceneWasUnloaded(int level, string name) // reset the book on scene unload
        {
            Stop();
        }

        private static void Stop()
        {
            if (usingBook)
            {
                currentState = BookState.Unused;
                usingBook = false;
                shouldCloseBook = false;
                AA.Done();
                AA.ActivateTool(AA.ToolPoint.Torso, false);
                interrupted = false;
                
            }
        }


        public static bool IsBookClosing() => AA.currentAnimator.IsInState(new string[] { "close_book", "remove_book", "remove_book_from_opened" });

        public static IEnumerator ManageBook()
        {
            CR_ManageBook_isRunning = true;

            while (usingBook)
            {
                weaponCamera.GetComponent<Camera>().fieldOfView = weaponCameraFOV;

                // change page content
                if (currentTurn == "next")
                {
                    AnimatorStateSifter("next_page", 0.6f, 0.75f);
                }
                if (currentTurn == "prev")
                {
                    AnimatorStateSifter("prev_page", 0.35f, 0.65f);
                }

                
                // disgusting sound management
                /*
                if (SoundManager.audioEnabled)
                {
                    SoundManager.AnimatorStateDJ("book_open_idle_4", "scratch", 3);
                    SoundManager.AnimatorStateDJ("open_book", "open_book", 1);
                    SoundManager.AnimatorStateDJ("close_book", "close_book", 1);
                    SoundManager.AnimatorStateDJ("bring_book", "bring_book", 1);
                    SoundManager.AnimatorStateDJ("next_page", "next_page", 3);
                    SoundManager.AnimatorStateDJ("prev_page", "prev_page", 3);
                    
                }
                */

                // destroyed
                bool destroyFlag = AA.currentAnimator == null ||
                !AA.currentAnimator.isActiveAndEnabled;

                if (destroyFlag)
                {
                    Stop();
                    AA.DestroyOnMainMenu();
                    lockInteraction = false;
                    CR_ManageBook_isRunning = false;
                    Utility.Log(CC.Cyan, "destroy");
                    yield break;
                }

                // interrupt 
                bool interruptFlag = InputManager.HasInteractedThisFrame() || // interaction
                    GameManager.GetPlayerStruggleComponent().InStruggle() || // struggle
                    GameManager.GetPlayerManagerComponent().PlayerIsSprinting() || // sprinting
                    GameManager.GetPlayerManagerComponent().m_SceneTransitionStarted || // walking into loading screen
                    AA.currentAnimator.IsAccessed() == true || // other mod animation starts
                    shouldCloseBook;

                if (interruptFlag && currentState != BookState.Unused)
                {
                    Holster(false, true);
                    Utility.Log(CC.Cyan, "interrupt");
                }

                
                // Timescale
                if (currentState == BookState.Opened)
                {
                    if (Settings.options.timeScale != 1f && Time.timeScale != Settings.options.timeScale)
                    {
                        if (Mathf.Approximately(1f, Time.timeScale))
                        {
                            slowdownLerp = 0f;
                        }

                        Time.timeScale = GameManager.m_GlobalTimeScale = Mathf.Lerp(1f, Settings.options.timeScale, slowdownLerp += Time.unscaledDeltaTime / 2f);

                        if (AA.currentAnimator.updateMode != AnimatorUpdateMode.UnscaledTime)
                        {
                            AA.currentAnimator.updateMode = AnimatorUpdateMode.UnscaledTime;
                            timescaleReset = false;
                        }

                        //Utility.Log(CC.Cyan, "AA.Activate");
                        //MelonLogger.Msg("opened " + Time.timeScale);
                    }
                }
                else
                {
                    if (timescaleReset) yield return null;

                    if (!Mathf.Approximately(1f, Time.timeScale))
                    {
                        if (Time.timeScale == Settings.options.timeScale)
                        {
                            slowdownLerp = 0f;
                        }

                        float coeff = 2f;

                        if (interrupted) // go faster if interrupted
                        {
                            coeff = 0.3f;
                        }

                        Time.timeScale = GameManager.m_GlobalTimeScale = Mathf.Lerp(Settings.options.timeScale, 1f, slowdownLerp += Time.unscaledDeltaTime / coeff);

                        //MelonLogger.Msg("closed " + Time.timeScale);

                    }
                    else if (AA.currentAnimator.updateMode != AnimatorUpdateMode.Normal) // reset animator to normal state when timescale = 1
                    {
                        AA.currentAnimator.updateMode = AnimatorUpdateMode.Normal;
                        timescaleReset = true;
                    }
                }

                



                // stop book after animation finished
                //StopOnBookClose();

                if (IsBookClosing())
                {
                    while (IsBookClosing() && AA.currentAnimator.isActiveAndEnabled)
                    {
                        yield return new WaitForEndOfFrame();
                    }

                    Stop();
                    continue;
                }



                yield return new WaitForEndOfFrame();
            }


            lockInteraction = false;

            CR_ManageBook_isRunning = false; 
        }

        public static IEnumerator WaitForUnequipAndUseBook(bool fast)
        {
            CR_WaitForUnequipAndUseBook_isRunning = true;

            GameManager.GetPlayerManagerComponent().UnequipItemInHands();

            while (!GameManager.GetPlayerManagerComponent().IsReadyToEquip())
            {
                yield return new WaitForEndOfFrame();
            }
            MelonCoroutines.Start(AA.Activate());
            while (AA.CR_Activate_isRunning)
            {
                yield return new WaitForEndOfFrame();
            }
            if (AA.activationPrevented)
            {
                CR_WaitForUnequipAndUseBook_isRunning = false;
                yield break;
            }

            AA.ActivateTool(AA.ToolPoint.Torso, true);
            usingBook = true;
            MelonCoroutines.Start(ManageBook());
            MelonCoroutines.Start(ReadAnimation.ControlTilt());
            MelonCoroutines.Start(ReadAnimation.IdleManager());
            





            if (fast)
            {
                AA.SendTrigger(true, "skip_title_open");
                currentState = BookState.Opened;
            }
            else
            {
                AA.SendTrigger(true, "bring_book");
                currentState = BookState.Cover;
            }

            CR_WaitForUnequipAndUseBook_isRunning = false;
        }



        public static void TakeOutBook(bool isUnused, bool fast = false)
        {

            if (isUnused)
            {
                if (!AA.CR_Activate_isRunning && !CR_WaitForUnequipAndUseBook_isRunning && !usingBook)
                {
                    if (fast) MelonCoroutines.Start(WaitForUnequipAndUseBook(true));
                    else MelonCoroutines.Start(WaitForUnequipAndUseBook(false));
                }
            }

            if (!isUnused)
            {
                AA.SendTrigger(true, "open_book");
                currentState = BookState.Opened;
                //bookIsOpened = true;
                
                Utility.Log(CC.Cyan, "current state title");
            }
        }


        public static void TurnPage(bool next)
        {
            if (next)
            {
                currentTurn = "next";
                AA.SendTrigger(true, "next_page");
            }
            else
            {
                currentTurn = "prev";
                AA.SendTrigger(true, "prev_page");
            }
        }

        public static void Holster(bool isOpened, bool interrupt = false)
        {
            if (isOpened)
            {
                AA.SendTrigger(true, "close_book");
            }

            if (!isOpened || interrupt)
            {
                AA.SendTrigger(true, "remove_book");
                if (interrupt) interrupted = true;
            }
        }

        /*
        public static void DebugUEInspect()
        {
            UnityExplorer.InspectorManager.Inspect(AA.objectToAppendTo.transform.GetParent().gameObject);
            UnityExplorer.InspectorManager.Inspect(AA.cameraPositioning);
            UnityExplorer.InspectorManager.Inspect(AA.toolTorso);
        }
        */



		public override void OnUpdate()
		{
            if (!gameStarted) return;

            // DEBUG


            if (Settings.options.debugLog)
            {
                /*
                if (Utility.unityExplorerPresent && InputManager.GetKeyDown(InputManager.m_CurrentContext, KeyCode.J))
                {
                    DebugUEInspect();
                }
                */
                
                if (InputManager.GetKeyDown(InputManager.m_CurrentContext, KeyCode.K))
                {
                    Utility.Log(CC.DarkGray, "Coroutine state:");
                    Utility.Log(CC.Gray, "ManageBook " + CR_ManageBook_isRunning);
                    Utility.Log(CC.Gray, "WaitForUnequipAndUseBook " + CR_WaitForUnequipAndUseBook_isRunning);
                    Utility.Log(CC.Gray, "Activate " + AA.CR_Activate_isRunning);
                    Utility.Log(CC.Gray, "ControlTilt " + ReadAnimation.CR_ControlTilt_isRunning);
                    Utility.Log(CC.Gray, "IdleManager " + ReadAnimation.CR_IdleManager_isRunning);

                }
            }

            // DEBUG


            bool keyOpen = InputManager.GetKeyDown(InputManager.m_CurrentContext, Settings.options.openKeyCode);
            bool keyHolster = InputManager.GetHolsterPressed(InputManager.m_CurrentContext);
            bool keyNext = InputManager.GetRotateClockwiseHeld(InputManager.m_CurrentContext);
            bool keyPrev = InputManager.GetRotateCounterClockwiseHeld(InputManager.m_CurrentContext);

            bool interfaceOpen = Utility.IsAnyOverlayActive();
            bool flagGeneral = string.IsNullOrEmpty(GameManager.m_ActiveScene) || GameManager.GetPlayerManagerComponent() == null || GameManager.GetPlayerManagerComponent().IsInPlacementMode();

            if (keyOpen && !flagGeneral && !interfaceOpen)
			{

                if (Settings.options.skipTitle)
                {
                    TakeOutBook(true, true);
                }
                else
                {
                    TakeOutBook(currentState == BookState.Unused);
                }

            }


            if (usingBook)
            {
                // HOLSTER
                if (keyHolster && !interfaceOpen)
                {
                    if (currentState == BookState.Opened) Holster(true);

                    if (currentState == BookState.Cover) Holster(false);

                }

                // NEXT page
                if (keyNext && !interfaceOpen)
                {
                    bool flag = currentState != BookState.Opened ||
                        currentPage + 1 >= splitPages.Length ||
                        currentTurn != null;

                    if (flag) return;

                    TurnPage(true);
                }

                // PREVIOUS page
                if (keyPrev && !interfaceOpen)
                {
                    bool flag = currentState != BookState.Opened ||
                        currentPage - 1 < 1 ||
                        currentTurn != null;

                    if (flag) return;

                    TurnPage(false);
                }
            }
		}
	}
}
