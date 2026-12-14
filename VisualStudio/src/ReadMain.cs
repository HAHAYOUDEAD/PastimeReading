using System.Collections;
using Il2Cpp;
using Il2CppNodeCanvas.BehaviourTrees;
using MelonLoader.Utils;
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

        private static bool interrupted;


        public static bool lockInteraction;

        public static bool gameStarted;

        public static bool shouldCloseBook;

        public static float weaponCameraFOV = 28f;//34.834f;


        public static bool CR_ManageBook_isRunning;
        public static bool CR_WaitForUnequipAndUseBook_isRunning;

        //public static bool activateAnimator = false;

        public static readonly string mainAssetName = "vanillaRigWithBook";


        public override void OnInitializeMelon()
		{
            // Get Mods folder path
            modsPath = MelonEnvironment.ModsDirectory;

            // Load main asset
            loadBundle = AssetBundle.LoadFromFile(modsPath + "/pastimeReading/pastimeReadingAssets.ass");
			if (loadBundle == null)
			{
				MelonLogger.Error("Failed to load " + modsPath + "/pastimeReading/pastimeReadingAssets.ass");
				return;
			}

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
            RemoveSlowdown();
        }

        // Timescale: slowdown is a multiplier on top of whatever time speed the game or other mods set
        private static float slowdownAmount; // 0 = normal speed, 1 = fully slowed down
        private static float appliedSlowdown = 1f; // multiplier currently applied
        private static float lastTimeScale;
        private static float lastGlobalTimeScale;
        private static bool fastRestore;

        public static bool IsTimeSlowed() => appliedSlowdown != 1f;

        private static void UpdateTimeScale()
        {
            if (Time.timeScale == 0f) return; // paused, wait

            bool slow = usingBook && currentState == BookState.Opened && Settings.options.timeScale != 1f;

            if (interrupted) fastRestore = true; // go faster if interrupted
            float duration = !slow && fastRestore ? 0.3f : 2f;

            slowdownAmount = Mathf.MoveTowards(slowdownAmount, slow ? 1f : 0f, Time.unscaledDeltaTime / duration);
            if (slowdownAmount == 0f) fastRestore = false;

            SetSlowdown(Mathf.Lerp(1f, Settings.options.timeScale, slowdownAmount));
        }

        private static void SetSlowdown(float multiplier)
        {
            if (multiplier == appliedSlowdown) return;

            Time.timeScale = Time.timeScale / appliedSlowdown * multiplier;
            GameManager.m_GlobalTimeScale = GameManager.m_GlobalTimeScale / appliedSlowdown * multiplier;
            appliedSlowdown = multiplier;

            lastTimeScale = Time.timeScale;
            lastGlobalTimeScale = GameManager.m_GlobalTimeScale;

            // book animation keeps normal speed while time is slowed
            if (AA.currentAnimator != null) AA.currentAnimator.updateMode = multiplier == 1f ? AnimatorUpdateMode.Normal : AnimatorUpdateMode.UnscaledTime;
        }

        // instant, for scene change. Only undo values that are still ours, loading might have reset them already
        private static void RemoveSlowdown()
        {
            if (appliedSlowdown != 1f)
            {
                if (Time.timeScale == lastTimeScale) Time.timeScale = Time.timeScale / appliedSlowdown;
                if (GameManager.m_GlobalTimeScale == lastGlobalTimeScale) GameManager.m_GlobalTimeScale = GameManager.m_GlobalTimeScale / appliedSlowdown;
            }

            appliedSlowdown = 1f;
            slowdownAmount = 0f;
            fastRestore = false;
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
                PageManager.RestoreArms();
                interrupted = false;
                
            }
        }


        public static bool IsBookClosing() => AA.currentAnimator.IsInState(new string[] { "close_book", "remove_book", "remove_book_from_opened" });

        public static IEnumerator ManageBook()
        {
            CR_ManageBook_isRunning = true;

            while (usingBook)
            {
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
                if (AA.currentAnimator == null)
                {
                    Stop();
                    AA.DestroyOnMainMenu();
                    lockInteraction = false;
                    CR_ManageBook_isRunning = false;
                    Utility.Log(CC.Cyan, "destroy");
                    yield break;
                }

                // disabled (fly mode turns off the hands), just put the book away, animator stays registered for next time
                if (!AA.currentAnimator.isActiveAndEnabled)
                {
                    Stop();
                    lockInteraction = false;
                    CR_ManageBook_isRunning = false;
                    Utility.Log(CC.Cyan, "disabled");
                    yield break;
                }

                if (weaponCamera != null) weaponCamera.GetComponent<Camera>().fieldOfView = weaponCameraFOV;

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
            if (AA.activationPrevented || !AA.animatorRegistered || AA.currentAnimator == null) // activation can also fail silently if animator isn't registered
            {
                CR_WaitForUnequipAndUseBook_isRunning = false;
                yield break;
            }

            AA.ActivateTool(AA.ToolPoint.Torso, true);
            PageManager.MirrorArms(Settings.options.enableRTL);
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


		public override void OnUpdate()
		{
            if (!gameStarted) return;

            UpdateTimeScale();

            // DEBUG


            if (Settings.options.debugLog)
            {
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
