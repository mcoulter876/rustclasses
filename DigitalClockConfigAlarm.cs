using System;
using Rust.UI;
using UnityEngine;

// Token: 0x02000381 RID: 897
public class DigitalClockConfigAlarm : MonoBehaviour
{
	// Token: 0x170003C0 RID: 960
	// (get) Token: 0x0600353E RID: 13630 RVA: 0x00152AF4 File Offset: 0x00150CF4
	// (set) Token: 0x0600353F RID: 13631 RVA: 0x00152AFC File Offset: 0x00150CFC
	public bool Active { get; private set; }

	// Token: 0x04001FC7 RID: 8135
	public CanvasGroup canvasGroup;

	// Token: 0x04001FC8 RID: 8136
	public Rust.UI.ClockSlider slider;

	// Token: 0x04001FC9 RID: 8137
	public RustButton toggleButton;

	// Token: 0x04001FCA RID: 8138
	[Space]
	public GameObject deleteButton;

	// Token: 0x04001FCC RID: 8140
	private global::DigitalClockConfig owner;

	// Token: 0x04001FCD RID: 8141
	private bool deleteButtonHovered;
}
