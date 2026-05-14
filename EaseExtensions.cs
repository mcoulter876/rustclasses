using System;
using UnityEngine;

// Token: 0x02001232 RID: 4658
public static class EaseExtensions
{
	// Token: 0x04006755 RID: 26453
	public static AnimationCurve FadeInFadeOutCurve = new AnimationCurve(new Keyframe[]
	{
		new Keyframe(0f, 0f),
		new Keyframe(0.5f, 1f),
		new Keyframe(1f, 0f)
	});
}
