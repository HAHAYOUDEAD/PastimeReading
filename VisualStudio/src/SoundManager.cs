// AudioManager is disabled until its author updates it for the current game
//using AudioMgr;

namespace PastimeReading
{
	public static class SoundManager
	{
		private static string? stateLast;
		public static bool audioEnabled = false;
		//public static bool audioInitiated = false;

        //public static ClipManager? clipManagerBundle;
        //public static Shot? soundSource;

        public static void AnimatorStateDJ(string animState, string clip, int random)
		{
			if (AA.currentAnimator.GetCurrentAnimatorStateInfo(0).IsName(animState))
			{
				if (stateLast != animState)
				{
					if (random > 1)
					{
						var r = new System.Random();
						int c = r.Next(1, random);
						PlayAudioClip(clip + "_" + c);                       
					}
					else PlayAudioClip(clip);

                }
				stateLast = animState;
				return;
			}
			if (stateLast == animState)
			{
				stateLast = null;
			}
            Utility.Log(CC.Cyan, "animator state DJ");
        }


		public static void PrepareAudio()
		{
            //clipManagerBundle = AudioMaster.NewClipManager();
            //clipManagerBundle.LoadAllClipsFromBundle(ReadMain.loadBundle);
            //soundSource = AudioMaster.CreatePlayerShot(AudioMaster.SourceType.SFX);
        }

		public static void PlayAudioClip(string clipName) { } //=> soundSource.Play(clipManagerBundle.GetClip(clipName));

	}
}
