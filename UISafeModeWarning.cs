using System;
using Rust.UI;
using UnityEngine;

// Token: 0x020011B1 RID: 4529
public class UISafeModeWarning : MonoBehaviour, IClientComponent
{
	// Token: 0x04006511 RID: 25873
	public RustButton ApplyButton;

	// Token: 0x04006512 RID: 25874
	public RustSlider TimeSlider;

	// Token: 0x04006513 RID: 25875
	public float TimeToWait = 5f;
}
