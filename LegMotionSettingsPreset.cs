using System;
using UnityEngine;

namespace FIMSpace.FProceduralAnimation
{
	// Token: 0x02001697 RID: 5783
	[CreateAssetMenu(fileName = "LA Leg Motion Settings", menuName = "FImpossible Creations/Legs Animator/Leg Motion Preset", order = 0)]
	public class LegMotionSettingsPreset : ScriptableObject
	{
		// Token: 0x06008314 RID: 33556 RVA: 0x002E3D14 File Offset: 0x002E1F14
		private void Reset()
		{
			this.Settings = new LegsAnimator.LegStepAnimatingParameters();
			this.Settings.RefreshDefaultCurves();
		}

		// Token: 0x04007C5C RID: 31836
		[Header("Settings for single leg - leg animation style")]
		public LegsAnimator.LegStepAnimatingParameters Settings;
	}
}
