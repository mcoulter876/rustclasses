using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

// Token: 0x02000FF6 RID: 4086
[Serializable]
public class TimelineConvarController : PlayableAsset, ITimelineClipAsset
{
	// Token: 0x06006A14 RID: 27156 RVA: 0x002693B4 File Offset: 0x002675B4
	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		ScriptPlayable<global::TimelineConvarPlayable> playable = ScriptPlayable<global::TimelineConvarPlayable>.Create(graph, this.template, 0);
		playable.GetBehaviour().convar = this.convarName;
		return playable;
	}

	// Token: 0x1700084B RID: 2123
	// (get) Token: 0x06006A15 RID: 27157 RVA: 0x002693E8 File Offset: 0x002675E8
	public ClipCaps clipCaps
	{
		get
		{
			return ClipCaps.Extrapolation;
		}
	}

	// Token: 0x04005AAE RID: 23214
	public string convarName = string.Empty;

	// Token: 0x04005AAF RID: 23215
	public global::TimelineConvarPlayable template = new global::TimelineConvarPlayable();
}
