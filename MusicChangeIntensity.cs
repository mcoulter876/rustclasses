using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200057C RID: 1404
public class MusicChangeIntensity : MonoBehaviour
{
	// Token: 0x040029CF RID: 10703
	public float raiseTo;

	// Token: 0x040029D0 RID: 10704
	public List<global::MusicChangeIntensity.DistanceIntensity> distanceIntensities = new List<global::MusicChangeIntensity.DistanceIntensity>();

	// Token: 0x040029D1 RID: 10705
	public float tickInterval = 0.2f;

	// Token: 0x0200057D RID: 1405
	[Serializable]
	public class DistanceIntensity
	{
		// Token: 0x040029D2 RID: 10706
		public float distance = 60f;

		// Token: 0x040029D3 RID: 10707
		public float raiseTo;

		// Token: 0x040029D4 RID: 10708
		public bool forceStartMusicInSuppressedMusicZones;
	}
}
