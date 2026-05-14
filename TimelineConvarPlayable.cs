using System;
using UnityEngine.Playables;

// Token: 0x02000FF7 RID: 4087
[Serializable]
public class TimelineConvarPlayable : PlayableBehaviour
{
	// Token: 0x06006A17 RID: 27159 RVA: 0x0026940C File Offset: 0x0026760C
	public override void ProcessFrame(Playable playable, FrameData info, object playerData)
	{
	}

	// Token: 0x04005AB0 RID: 23216
	[NonSerialized]
	public string convar;

	// Token: 0x04005AB1 RID: 23217
	public float ConvarValue;
}
