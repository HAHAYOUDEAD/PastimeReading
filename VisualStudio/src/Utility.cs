global using Il2Cpp;
global using Il2CppTMPro;
global using MelonLoader;
global using System.Collections;
global using UnityEngine;
global using static PastimeReading.Utility;
global using CC = System.ConsoleColor;

namespace PastimeReading
{
    public class Utility
    {
        public const string modVersion = "2.0.0";
        public const string modName = "PastimeReading";
        public const string modAuthor = "Waltz";

        public const string audioManagerAssemblyName = "AudioManager";

        public static bool IsScenePlayable()
        {
            return !(string.IsNullOrEmpty(GameManager.m_ActiveScene) || GameManager.m_ActiveScene.Contains("MainMenu") || GameManager.m_ActiveScene == "Boot" || GameManager.m_ActiveScene == "Empty");
        }

        public static bool IsScenePlayable(string scene)
        {
            return !(string.IsNullOrEmpty(scene) || scene.Contains("MainMenu") || scene == "Boot" || scene == "Empty");
        }
        public static bool IsMainMenu(string scene)
        {
            return !string.IsNullOrEmpty(scene) && scene.Contains("MainMenu");
        }

        public static void Log(ConsoleColor color, string message)
        {
            if (Settings.options.debugLog)
            {
                MelonLogger.Msg(color, message);
            }
        }

        public static bool IsAssemblyPresent(string assemblyName) => File.Exists(ReadMain.modsPath + "/" + assemblyName + ".dll");

        public static bool GetKeyHeld(KeyCode key) => InputManager.HasContext(InputManager.m_CurrentContext) && Input.GetKey(key);

        public static bool IsAnyOverlayActive()
        {

            if (InterfaceManager.IsOverlayActiveCached()) return true;

            if (uConsole.m_On) return true;

            return false;
        }



    }
}
