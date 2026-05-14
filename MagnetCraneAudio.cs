using System;
using UnityEngine;

// Token: 0x020009A0 RID: 2464
public class MagnetCraneAudio : MonoBehaviour
{
	// Token: 0x04003DE9 RID: 15849
	public global::MagnetCrane crane;

	// Token: 0x04003DEA RID: 15850
	[Header("Sound defs")]
	public global::SoundDefinition engineStartSoundDef;

	// Token: 0x04003DEB RID: 15851
	public global::SoundDefinition engineStopSoundDef;

	// Token: 0x04003DEC RID: 15852
	public global::BlendedLoopEngineSound engineLoops;

	// Token: 0x04003DED RID: 15853
	public global::SoundDefinition cabinRotationStartDef;

	// Token: 0x04003DEE RID: 15854
	public global::SoundDefinition cabinRotationStopDef;

	// Token: 0x04003DEF RID: 15855
	public global::SoundDefinition cabinRotationLoopDef;

	// Token: 0x04003DF0 RID: 15856
	private global::Sound cabinRotationLoop;

	// Token: 0x04003DF1 RID: 15857
	public global::SoundDefinition turningLoopDef;

	// Token: 0x04003DF2 RID: 15858
	private global::Sound turningLoop;

	// Token: 0x04003DF3 RID: 15859
	public global::SoundDefinition trackMovementLoopDef;

	// Token: 0x04003DF4 RID: 15860
	private global::Sound trackMovementLoop;

	// Token: 0x04003DF5 RID: 15861
	private global::SoundModulation.Modulator trackGainMod;

	// Token: 0x04003DF6 RID: 15862
	private global::SoundModulation.Modulator trackPitchMod;

	// Token: 0x04003DF7 RID: 15863
	public global::SoundDefinition armMovementLoopDef;

	// Token: 0x04003DF8 RID: 15864
	public global::SoundDefinition armMovementStartDef;

	// Token: 0x04003DF9 RID: 15865
	public global::SoundDefinition armMovementStopDef;

	// Token: 0x04003DFA RID: 15866
	private global::Sound armMovementLoop01;

	// Token: 0x04003DFB RID: 15867
	private global::SoundModulation.Modulator armMovementLoop01PitchMod;

	// Token: 0x04003DFC RID: 15868
	public GameObject arm01SoundPosition;

	// Token: 0x04003DFD RID: 15869
	public GameObject arm02SoundPosition;

	// Token: 0x04003DFE RID: 15870
	private global::Sound armMovementLoop02;

	// Token: 0x04003DFF RID: 15871
	private global::SoundModulation.Modulator armMovementLoop02PitchMod;
}
