using System;
using Rust.Instruments;
using UnityEngine;

// Token: 0x0200085C RID: 2140
public class InstrumentDebugInput : MonoBehaviour
{
	// Token: 0x0400359B RID: 13723
	public global::InstrumentKeyController KeyController;

	// Token: 0x0400359C RID: 13724
	public global::InstrumentKeyController.KeySet Note = new global::InstrumentKeyController.KeySet
	{
		Note = Rust.Instruments.Notes.A,
		NoteType = global::InstrumentKeyController.NoteType.Regular,
		OctaveShift = 3
	};

	// Token: 0x0400359D RID: 13725
	public float Frequency = 0.75f;

	// Token: 0x0400359E RID: 13726
	public float StopAfter = 0.1f;

	// Token: 0x0400359F RID: 13727
	public global::SoundDefinition OverrideDefinition;
}
