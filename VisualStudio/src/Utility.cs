
namespace PastimeReading
{
    public class Utility
    {
        public const string unityExplorerAssemblyName = "UnityExplorer.ML.IL2CPP.net6preview.interop";
        public const string audioManagerAssemblyName = "AudioManager";

        public static bool unityExplorerPresent = false;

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

        public static bool IsAssemblyPresent(string assemblyName) => File.Exists(ReadMain.modsPath + assemblyName + ".dll");

        //public static bool IsUnityExplorerOverlayVisible() => UnityExplorer.UI.UIManager.ShowMenu;

        public static bool IsAnyOverlayActive()
        {

            if (InterfaceManager.IsOverlayActiveCached()) return true;

            if (uConsole.m_On) return true;

            /*
            if (unityExplorerPresent)
            {
                if (IsUnityExplorerOverlayVisible()) return true;
            }
            */
            

            return false;
        }



    }
}
