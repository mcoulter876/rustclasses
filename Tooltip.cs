using System;
using Rust.Localization;
using UnityEngine;

// Token: 0x020011F8 RID: 4600
public class Tooltip : global::BaseMonoBehaviour, IClientComponent, ILocalize
{
	// Token: 0x1700087B RID: 2171
	// (get) Token: 0x06006D94 RID: 28052 RVA: 0x0027255C File Offset: 0x0027075C
	// (set) Token: 0x06006D95 RID: 28053 RVA: 0x0027256C File Offset: 0x0027076C
	public string Text
	{
		get
		{
			return this.phrase.english;
		}
		set
		{
			this.phrase.english = value;
		}
	}

	// Token: 0x1700087C RID: 2172
	// (get) Token: 0x06006D96 RID: 28054 RVA: 0x0027257C File Offset: 0x0027077C
	public string LanguageToken
	{
		get
		{
			return this.phrase.token;
		}
	}

	// Token: 0x1700087D RID: 2173
	// (get) Token: 0x06006D97 RID: 28055 RVA: 0x0027258C File Offset: 0x0027078C
	public string LanguageEnglish
	{
		get
		{
			return this.phrase.english;
		}
	}

	// Token: 0x04006691 RID: 26257
	public static global::TooltipContainer Current;

	// Token: 0x04006692 RID: 26258
	public GameObject TooltipObject;

	// Token: 0x04006693 RID: 26259
	public Translate.Phrase phrase;

	// Token: 0x04006694 RID: 26260
	[Space(10f)]
	[Tooltip("Delay timing before the tooltip appears. Short is 0.15 seconds, Long is 0.5 seconds.")]
	[Header("Additional Settings - Delay")]
	public global::Tooltip.DelayType delayBeforeAppearing;

	// Token: 0x04006695 RID: 26261
	[Tooltip("What position relative to the object that the tooltip should be spawned on.")]
	[Space(10f)]
	[Header("Advanced Settings - Position")]
	public global::TooltipContainer.PositionMode positionMode;

	// Token: 0x04006696 RID: 26262
	[Tooltip("Spawn the tooltip relative to the mouse position rather than the objects.")]
	public bool useMousePosition;

	// Token: 0x04006697 RID: 26263
	[Tooltip("Anchor tooltip at the centre of the object rather than a specific side.")]
	public bool useCentre;

	// Token: 0x04006698 RID: 26264
	[Tooltip("Use percentage of source width/Height for horizontal offset in Left/Right or Up/Down mode.")]
	public bool usePercentageOffset;

	// Token: 0x04006699 RID: 26265
	[Tooltip("Percentage of the source rect width to offset (0.0 - 1.0).")]
	public float offsetPercent;

	// Token: 0x0400669A RID: 26266
	[Tooltip("How far to spawn from the objects position")]
	public Vector2 offset = new Vector2(8f, 8f);

	// Token: 0x0400669B RID: 26267
	private object[] localizationArguments;

	// Token: 0x020011F9 RID: 4601
	public enum DelayType
	{
		// Token: 0x0400669D RID: 26269
		Short,
		// Token: 0x0400669E RID: 26270
		Long
	}
}
