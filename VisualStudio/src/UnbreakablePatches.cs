using HarmonyLib;
using UnityEngine.Analytics;
using static PastimeReading.PageManager;

namespace PastimeReading
{
    [HarmonyPatch(typeof(PlayerManager), nameof(PlayerManager.Start))]
    public class Start
    {

        private static void Postfix()
        {
            if (!Utility.IsScenePlayable() || AA.animatorRegistered) return;

            ReadInstance.ReadInstanceLoad();
            Utility.Log(CC.Gray, "OnSceneWasInitialized - Instance done");

            InitPages(BookSetupStage.FontSetup);
            Utility.Log(CC.Gray, "OnSceneWasInitialized - Font done");
            InitPages(BookSetupStage.RTLsetup);
            Utility.Log(CC.Gray, "OnSceneWasInitialized - RTL done");


            if (bookContents == null || ReadSettings.settingsChanged == true)  // if text is not yet loaded or settings were changed in main menu
            {
                InitPages(BookSetupStage.FileRead);
                Utility.Log(CC.Gray, "OnSceneWasInitialized - Read done");
                InitPages(BookSetupStage.SplitToPages);
                Utility.Log(CC.Gray, "OnSceneWasInitialized - Split done");
                InitPages(BookSetupStage.SetCurrentPage);
                Utility.Log(CC.Gray, "OnSceneWasInitialized - Page done");
                ReadSettings.settingsChanged = false;
                Settings.options.reloadBook = false;
            }

            InitPages(BookSetupStage.CleanUp);
            Utility.Log(CC.Gray, "OnSceneWasInitialized - Setup done");

            // Initialize sound
            if (SoundManager.audioEnabled) SoundManager.PrepareAudio();
            Utility.Log(CC.Gray, "OnSceneWasInitialized - Audio done");


            Utility.Log(CC.Gray, "OnSceneWasInitialized - Done");


            ReadMain.gameStarted = true;
        }
    }


    


    [HarmonyPatch(typeof(LightingManager), nameof(LightingManager.OnLevelLoadComplete))]
    public class PissOffWithYourStupidLightTracking
    {

        private static void Postfix()
        {
            if (ReadMain.magicLight == null) return;
            LightTracking comp = ReadMain.magicLight.GetComponent<LightTracking>();
            if (comp != null) GameObject.Destroy(comp);
        }
    }

    [HarmonyPatch(typeof(PlayerManager), nameof(PlayerManager.ShouldSuppressCrosshairs))]
    public class HideCrosshairWhileUsingBook
    {

        private static void Postfix(ref bool __result)
        {
            //if (ReadMain.lockInteraction) __result = true;
            __result = __result || (ReadMain.lockInteraction && Settings.options.disableInteraction);
        }
    }


    [HarmonyPatch(typeof(PlayerManager), nameof(PlayerManager.IsReadyToEquip))]
    public class DelayToolSwitchWhileHoldingBook
    {
        private static void Postfix(ref bool __result)
        {
            if (ReadMain.usingBook) __result = false;
        }
    }

    [HarmonyPatch(typeof(PlayerManager), nameof(PlayerManager.EquipItem))]
    public class HideBookWhenEquippingVanillaTool
    {
        private static void Prefix()
        {
            if (ReadMain.usingBook) ReadMain.shouldCloseBook = true;
        }
    }




    /*
    [HarmonyPatch(typeof(InputManager), "ExecuteInteractAction")]
    public class DisableInteractionsWhenUsingBook
    {

        private static bool Prefix()
        {
            if (ReadMain.lockInteraction && Settings.options.disableInteraction)
            {
                return false;
            }
            return true;
        }
    }
    /*
    [HarmonyPatch(typeof(PlayerManager), "UpdateHUDText")]
    public class DisableHoverTextWhenUsingBook
    {

        private static void Prefix()
        {
            if (ReadMain.lockInteraction && Settings.options.disableInteraction)
            {
                if (InterfaceManager.GetPanel<Panel_HUD>().m_HoverTextObject.activeSelf)
                {
                    InterfaceManager.GetPanel<Panel_HUD>().m_HoverTextObject.SetActive(false);
                }
                //return true;
            }
            //return true;
        }
    }
    */


    [HarmonyPatch(typeof(BaseAi), "Update")]
    public class ResetWildLifeAnimatorsWhileSlowdown
    {

        private static void Postfix(BaseAi __instance)
        {
            if (ReadMain.currentState == BookState.Opened) // only while actually reading, intended
            {
                if (__instance.m_Animator.updateMode != AnimatorUpdateMode.UnscaledTime)
                {
                    __instance.m_Animator.updateMode = AnimatorUpdateMode.UnscaledTime;
                }
            }
            else
            {
                if (__instance.m_Animator.updateMode != AnimatorUpdateMode.Normal)
                {
                    __instance.m_Animator.updateMode = AnimatorUpdateMode.Normal;
                }
            }
        }
    }

    


    [HarmonyPatch(typeof(CameraBasedJointPositioning), nameof(CameraBasedJointPositioning.UpdateJoint))]
    public class CameraTilt
    {
        // remove last frame's tilt first, in case the game skips updating the joint this frame
        private static void Prefix(CameraBasedJointPositioning __instance)
        {
            if (__instance != AA.cameraPositioning) return;

            ReadAnimation.RemoveTilt();
        }

        private static void Postfix(CameraBasedJointPositioning __instance)
        {
            if (!ReadMain.usingBook || __instance != AA.cameraPositioning || !__instance.m_Enabled) return;

            ReadAnimation.ApplyTilt(__instance.m_Joint.transform);
        }
    }


    [HarmonyPatch(typeof(ClothingSpawner), nameof(ClothingSpawner.Update))]
    public class HideGlovesWhileUsingBook
    {
        // force bare hands only for this update, then give the flag back to the game
        private static void Prefix(ClothingSpawner __instance, out bool __state)
        {
            __state = __instance.m_ForceDefaultHands;

            if (ReadMain.usingBook && Settings.options.hideGloves) __instance.m_ForceDefaultHands = true;
        }

        private static void Postfix(ClothingSpawner __instance, bool __state)
        {
            __instance.m_ForceDefaultHands = __state;
        }
    }
}
