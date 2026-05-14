using System;
using System.Runtime.CompilerServices;
using Rust.UI;
using UnityEngine;
using UnityEngine.Serialization;

// Token: 0x020011B9 RID: 4537
public class MissionsHUDToDo : global::BaseMonoBehaviour
{
	// Token: 0x0400653F RID: 25919
	[TupleElementNames(new string[]
	{
		"Current",
		"Target"
	})]
	private static readonly Memoized<string, ValueTuple<float, float>> FormatProgres = new Memoized<string, ValueTuple<float, float>>(delegate([TupleElementNames(new string[]
	{
		"Current",
		"Target"
	})] ValueTuple<float, float> d)
	{
		float num = Mathf.Min(d.Item1, d.Item2);
		return string.Format(" ({0:0.#}/{1:0.#})", num, d.Item2);
	});

	// Token: 0x04006540 RID: 25920
	public RustText text;

	// Token: 0x04006541 RID: 25921
	public RectTransform checkIcon;

	// Token: 0x04006542 RID: 25922
	public RectTransform checkBox;

	// Token: 0x04006543 RID: 25923
	public CanvasGroup group;

	// Token: 0x04006544 RID: 25924
	[FormerlySerializedAs("AliveColor")]
	public Color DefaultColor;

	// Token: 0x04006545 RID: 25925
	[FormerlySerializedAs("DeadColor")]
	public Color CompletedColor;

	// Token: 0x04006546 RID: 25926
	[FormerlySerializedAs("HighlightColor")]
	public Color CompletedHighlightColor;

	// Token: 0x04006547 RID: 25927
	public Color FailedColor;

	// Token: 0x04006548 RID: 25928
	public Color FailedHighlightColor;

	// Token: 0x04006549 RID: 25929
	public global::PingWidget PingWidget;
}
