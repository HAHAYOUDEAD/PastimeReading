using ModSettings;
using static PastimeReading.PageManager;
using System.Reflection;

namespace PastimeReading
{
    internal static class Settings
    {
        public static void OnLoad()
        {
            options = new ReadSettings();
            options.AddToModSettings("Pastime Reading");
        }

        public static ReadSettings options;

        // ModSettings doesn't support changing slider range, so change values captured by its slider lambdas
        public static void UpdatePageSlider(int pageCount)
        {
            FieldInfo pageField = typeof(ReadSettings).GetField(nameof(ReadSettings.currentPageSettings));
            FieldInfo? refreshField = typeof(ModSettingsBase).GetField("refreshActions", BindingFlags.NonPublic | BindingFlags.Instance);

            if (refreshField?.GetValue(options) is not List<Action> refreshActions) return;

            foreach (Action action in refreshActions)
            {
                object? closure = action.Target;
                if (closure == null || !Equals(closure.GetType().GetField("field")?.GetValue(closure), pageField)) continue;

                FieldInfo? fromField = closure.GetType().GetField("from");
                FieldInfo? toField = closure.GetType().GetField("to");
                if (fromField == null || toField == null || closure.GetType().GetField("uiSlider")?.GetValue(closure) is not UISlider slider) return;

                // left page is always odd, so the slider goes 1, 3, 5... up to the last odd page
                float from = (float)fromField.GetValue(closure);
                int lastOdd = pageCount % 2 == 0 ? pageCount - 1 : pageCount;
                float to = Mathf.Max(lastOdd, from + 2f);

                toField.SetValue(closure, to);
                slider.numberOfSteps = (int)(to - from) / 2 + 1;
                slider.value = (options.currentPageSettings - from) / (to - from);

                return;
            }
        }
    }

    internal class ReadSettings : JsonModSettings
    {
        [Section("Text settings")]

        [Name("Current page")]
        [Description("Current page. Use to quickly navigate the book.")]
        [Slider(1f, 999f, 500)]
        public int currentPageSettings = 1;

        [Name("Font size")]
        [Description("Page font size. Default: 16")]
        [Slider(14f, 24f)]
        public int fontSize = 16;

        [Name("RTL language")]
        [Description("Enable right-to-left way of writing. \n\nThis option also enables Arabic diacritics and makes the book open to the right. \n\nSupports Farsi, Arabic and Hebrew. \n\nLTR languages break when turning this on. No fix for that.")]
        public bool enableRTL = false;

        [Name("Text alignment")]
        [Description("Default: Justified. \n\nOption is there in case your language looks bad with it. Or if you want to be fancy when reading poetry")]
        [Choice(new string[]
        {
            "Justified",
            "Left",
            "Right",
            "Centered"
        })]
        public int textAlignment;

        [Section("Controls")]

        [Name("Keybinding")]
        [Description("The key you press to take out the book. Press again to open it. Flip pages with left/right action(Q and E). Holster to close. \n\nDefault: 5")]
        public KeyCode openKeyCode = KeyCode.Alpha5;

        [Name("Tuck")]
        [Description("Hold to move the book down, clearing the view. \n\nDefault: Alt")]
        public KeyCode tuckKeyCode = KeyCode.LeftAlt;

        [Section("Custom preferences")]

        [Name("Book texture")]
        [Description("Book appearance. \n\nYou can modify textures yourself. They should be here ...Mods/pastimeReading/textures/")]
        [Choice(new string[]
        {
            "Simple Red",
            "Simple Blue",
            "Simple White",
            "Simple Yellow",
            "Detailed Grey",
            "Detailed Yellow",
            "Detailed Black",
        })]
        public int bookTexture;

        [Name("Skip looking at book cover")]
        [Description("Sometimes you just want to get straight into it. \n\nDefault: false")]
        public bool skipTitle = false;

        [Name("Disable interactions")]
        [Description("Disable interactions while reading. You can still interact while looking over the book. \n\nDoesn't work well with classic book tilt, since you can't really look over the book\n\nSince new tilt is enabled by default, Default: true")]
        public bool disableInteraction = true;

        [Name("Book tilt")]
        [Description("Change book tilt based on Y mouse movement. New behavior allows you to see more when looking forward.\n\nDefault: Classic")]
        [Choice(new string[]
        {
            "New",
            "Classic"
        })]
        public int bookTilt = 1;

        [Name("Enable sway")]
        [Description("Enables slight sway while walking, adds to immersion but takes away from comfort\n\n Default: false")]
        public bool enableSway = false;

        [Name("Take off gloves")]
        [Description("Visually take off gloves while using the book. Internally gloves stay on to keep you warm\n\nEnabling gloves might cause some clipping \n\nDefault: true")]
        public bool hideGloves = false;

        [Section("Reload")]

        [Name("Reload book from text file?")]
        [Description("Check this to reload book from file when pressing CONFIRM.")]
        public bool reloadBook;

        [Section("Cheats")]

        [Name("Time speed")]
        [Description("Slowdown time while reading, so you can immerse yourself better into the story. Doesn't affect wildlife. \n\nDefault: 1")]
        [Slider(0.1f, 1f, 10)]
        public float timeScale = 1f;

        [Name("Magic light intensity")]
        [Description("Illuminate your book with magic light. \n\nDefault: 0")]
        [Slider(0, 20)]
        public int magicLightIntensity = 0;

        [Section("Debug")]

        [Name("Enable debug messages")]
        [Description("")]
        public bool debugLog = false;

        public static bool settingsChanged;

        protected override void OnChange(FieldInfo field, object oldValue, object newValue)
        {
            if (field.Name == nameof(bookTilt))
            {
                base.OnConfirm();
            }
        }

        protected override void OnConfirm()
		{


            settingsChanged = true;

            base.OnConfirm();

            //if (ReadMain.importedRig == null) return;


            // reload stuff when pressin confirm


            // RTL switch
            if (currentlyRTL != Settings.options.enableRTL)
            {
                InitPages(BookSetupStage.RTLsetup);
                Settings.options.reloadBook = true;
            }

            // book reload
            if (Settings.options.reloadBook)
			{
                InitPages(BookSetupStage.FileRead);
                InitPages(BookSetupStage.SplitToPages);
                Settings.options.currentPageSettings = 1;
                InitPages(BookSetupStage.CleanUp);
                Settings.options.reloadBook = false;
            }

            // book texture

            if (currentBookTexture != Settings.options.bookTexture)
            {
                ReadInstance.UpdateBookTexture();
                InitPages(BookSetupStage.CleanUp);
            }

            // change page

            if (currentPage != Settings.options.currentPageSettings)
            {
                currentPage = Settings.options.currentPageSettings;
                InitPages(BookSetupStage.SetCurrentPage);
                InitPages(BookSetupStage.CleanUp);
            }


            // font change
            if (currentFontSize != (float)Settings.options.fontSize)
            {
                InitPages(BookSetupStage.FontSetup);
                InitPages(BookSetupStage.SplitToPages);
                InitPages(BookSetupStage.SetCurrentPage);
                InitPages(BookSetupStage.CleanUp);
            }

            if (currentAlignment != Settings.options.textAlignment)
            {
                InitPages(BookSetupStage.FontSetup);
            }


            ReadMain.magicLight.intensity = magicLightIntensity;

            
        }
	}
}
