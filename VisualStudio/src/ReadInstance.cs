namespace PastimeReading
{
	public static class ReadInstance
	{
        public static readonly int playerHandsLayer = LayerMask.NameToLayer("Weapon");

        //public static readonly Shader vanillaSkinShader = Shader.Find("Shader Forge/TLD_StandardSkinned");
        //public static readonly Shader vanillaDefaultShader = Shader.Find("Shader Forge/TLD_StandardDiffuse");

        public static void ReadInstanceLoad()
		{
			ReadMain.pCamAsset = ReadMain.loadBundle.LoadAsset<GameObject>("p1-2Cam");
			ReadMain.hCamAsset = ReadMain.loadBundle.LoadAsset<GameObject>("h1-2Cam");
			ReadMain.cCamAsset = ReadMain.loadBundle.LoadAsset<GameObject>("coverCam");

            if (ReadMain.pCam == null)
            {
                ReadMain.pCam = UnityEngine.Object.Instantiate(ReadMain.pCamAsset);
                UnityEngine.Object.DontDestroyOnLoad(ReadMain.pCam);
            }

            if (ReadMain.hCam == null)
            {
                ReadMain.hCam = UnityEngine.Object.Instantiate(ReadMain.hCamAsset);
                UnityEngine.Object.DontDestroyOnLoad(ReadMain.hCam);
            }

            if (ReadMain.cCam == null)
            {
                ReadMain.cCam = UnityEngine.Object.Instantiate(ReadMain.cCamAsset);
                UnityEngine.Object.DontDestroyOnLoad(ReadMain.cCam);
            }

            Utility.Log(CC.Gray, "ReadInstanceLoad - Instantiated");

            // Setup animator
            AA.Register(ReadMain.loadBundle, ReadMain.mainAssetName);
            AA.AppendTool(ReadMain.loadBundle, "daBook", "book_link", AA.ToolPoint.Torso);


            // Get vanilla camera
            ReadMain.weaponCamera = GameManager.GetWeaponCamera().gameObject;

            // Get Pages
            ReadMain.turnpage = AA.toolTorso.transform.Find("readingBook_turnpage").gameObject;
			ReadMain.p1 = AA.toolTorso.transform.Find("readingBook_textField_p1").gameObject;
			ReadMain.p2 = AA.toolTorso.transform.Find("readingBook_textField_p2").gameObject;
			ReadMain.h1 = AA.toolTorso.transform.Find("readingBook_textField_h1").gameObject;
			ReadMain.h2 = AA.toolTorso.transform.Find("readingBook_textField_h2").gameObject;

            ReadMain.magicLight = AA.toolTorso.transform.Find("bookLight").GetComponent<Light>();
            ReadMain.magicLight.intensity = Settings.options.magicLightIntensity;

            // Get text fields
            ReadMain.titleText = ReadMain.cCam.transform.GetChild(0).GetComponent<TMP_Text>();
			ReadMain.authorText = ReadMain.cCam.transform.GetChild(1).GetComponent<TMP_Text>();

			ReadMain.p1Text = ReadMain.pCam.transform.GetChild(0).GetComponent<TMP_Text>();
			ReadMain.p2Text = ReadMain.pCam.transform.GetChild(1).GetComponent<TMP_Text>();
			ReadMain.p1PageText = ReadMain.pCam.transform.GetChild(2).GetComponent<TMP_Text>();
			ReadMain.p2PageText = ReadMain.pCam.transform.GetChild(3).GetComponent<TMP_Text>();

			ReadMain.h1Text = ReadMain.hCam.transform.GetChild(0).GetComponent<TMP_Text>();
			ReadMain.h2Text = ReadMain.hCam.transform.GetChild(1).GetComponent<TMP_Text>();
			ReadMain.h1PageText = ReadMain.hCam.transform.GetChild(2).GetComponent<TMP_Text>();
			ReadMain.h2PageText = ReadMain.hCam.transform.GetChild(3).GetComponent<TMP_Text>();
            Utility.Log(CC.Gray, "ReadInstanceLoad - Book loaded");
            


            // Assign book texture
            UpdateBookTexture();
            Utility.Log(CC.Gray, "ReadInstanceLoad - Book texture update");

        }

        public static void UpdateBookTexture()
        {
            
            string texPath = null;
            switch (Settings.options.bookTexture)
            {
                case 0:
                    texPath = ReadMain.modsPath + "/pastimeReading/textures/simpleRed.png";
                    break;
                case 1:
                    texPath = ReadMain.modsPath + "/pastimeReading/textures/simpleBlue.png";
                    break;
                case 2:
                    texPath = ReadMain.modsPath + "/pastimeReading/textures/simpleWhite.png";
                    break;
                case 3:
                    texPath = ReadMain.modsPath + "/pastimeReading/textures/simpleYellow.png";
                    break;
                case 4:
                    texPath = ReadMain.modsPath + "/pastimeReading/textures/detailGray.png";
                    break;
                case 5:
                    texPath = ReadMain.modsPath + "/pastimeReading/textures/detailYellow.png";
                    break;
                case 6:
                    texPath = ReadMain.modsPath + "/pastimeReading/textures/detailBlack.png";
                    break;
            }
            if (File.Exists(texPath))
            {
                Texture2D bookTex = new Texture2D(2, 2);
                GameObject bookMesh = AA.toolTorso.transform.Find("readingBook").gameObject;
                ImageConversion.LoadImage(bookTex, File.ReadAllBytes(texPath));
                bookMesh.GetComponent<SkinnedMeshRenderer>().material.mainTexture = bookTex;
                ReadMain.turnpage.GetComponent<SkinnedMeshRenderer>().material.mainTexture = bookTex;
                //bookMesh.GetComponent<SkinnedMeshRenderer>().sharedMaterial.shader = vanillaSkinShader;

                PageManager.bookTitleColor = bookTex.GetPixel(1, 0);
                PageManager.bookAuthorColor = bookTex.GetPixel(5, 0);

                PageManager.currentBookTexture = Settings.options.bookTexture;
            }
            else
            {
                Utility.Log(CC.Red, "Book texture is missing");
                Settings.options.bookTexture = PageManager.currentBookTexture;

            }
            

        }
    }
}
