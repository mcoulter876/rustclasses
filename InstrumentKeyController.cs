using System;
using Rust.Instruments;
using UnityEngine;

// Token: 0x0200085F RID: 2143
public class InstrumentKeyController : MonoBehaviour
{
	// Token: 0x17000590 RID: 1424
	// (get) Token: 0x060049A8 RID: 18856 RVA: 0x001AE5DC File Offset: 0x001AC7DC
	// (set) Token: 0x060049A9 RID: 18857 RVA: 0x001AE5E4 File Offset: 0x001AC7E4
	public bool PlayedNoteThisFrame { get; private set; }

	// Token: 0x060049AA RID: 18858 RVA: 0x001AE5F0 File Offset: 0x001AC7F0
	public void ProcessServerPlayedNote(global::BasePlayer forPlayer)
	{
		if (forPlayer == null)
		{
			return;
		}
		forPlayer.stats.Add(this.Bindings.NotePlayedStatName, 1, (global::Stats)5);
		forPlayer.stats.Add("played_notes", 1, (global::Stats)5);
	}

	// Token: 0x040035B0 RID: 13744
	public const float DEFAULT_NOTE_VELOCITY = 1f;

	// Token: 0x040035B1 RID: 13745
	public global::NoteBindingCollection Bindings;

	// Token: 0x040035B2 RID: 13746
	public global::InstrumentKeyController.NoteBinding[] NoteBindings = new global::InstrumentKeyController.NoteBinding[0];

	// Token: 0x040035B3 RID: 13747
	public Transform[] NoteSoundPositions;

	// Token: 0x040035B4 RID: 13748
	public global::InstrumentIKController IKController;

	// Token: 0x040035B5 RID: 13749
	public Transform LeftHandProp;

	// Token: 0x040035B6 RID: 13750
	public Transform RightHandProp;

	// Token: 0x040035B7 RID: 13751
	public Animator InstrumentAnimator;

	// Token: 0x040035B8 RID: 13752
	public global::BaseEntity RPCHandler;

	// Token: 0x040035B9 RID: 13753
	public uint overrideAchievementId;

	// Token: 0x040035BB RID: 13755
	private const string ALL_NOTES_STATNAME = "played_notes";

	// Token: 0x02000860 RID: 2144
	public enum IKType
	{
		// Token: 0x040035BD RID: 13757
		LeftHand,
		// Token: 0x040035BE RID: 13758
		RightHand,
		// Token: 0x040035BF RID: 13759
		RightFoot
	}

	// Token: 0x02000861 RID: 2145
	public enum NoteType
	{
		// Token: 0x040035C1 RID: 13761
		Regular,
		// Token: 0x040035C2 RID: 13762
		Sharp
	}

	// Token: 0x02000862 RID: 2146
	public enum InstrumentType
	{
		// Token: 0x040035C4 RID: 13764
		Note,
		// Token: 0x040035C5 RID: 13765
		Hold
	}

	// Token: 0x02000863 RID: 2147
	public enum AnimationSlot
	{
		// Token: 0x040035C7 RID: 13767
		None,
		// Token: 0x040035C8 RID: 13768
		One,
		// Token: 0x040035C9 RID: 13769
		Two,
		// Token: 0x040035CA RID: 13770
		Three,
		// Token: 0x040035CB RID: 13771
		Four,
		// Token: 0x040035CC RID: 13772
		Five,
		// Token: 0x040035CD RID: 13773
		Six,
		// Token: 0x040035CE RID: 13774
		Seven
	}

	// Token: 0x02000864 RID: 2148
	[Serializable]
	public struct KeySet
	{
		// Token: 0x060049AC RID: 18860 RVA: 0x001AE63C File Offset: 0x001AC83C
		public override string ToString()
		{
			return string.Format("{0}{1}{2}", this.Note, (this.NoteType == global::InstrumentKeyController.NoteType.Sharp) ? "#" : string.Empty, this.OctaveShift);
		}

		// Token: 0x040035CF RID: 13775
		public Rust.Instruments.Notes Note;

		// Token: 0x040035D0 RID: 13776
		public global::InstrumentKeyController.NoteType NoteType;

		// Token: 0x040035D1 RID: 13777
		public int OctaveShift;
	}

	// Token: 0x02000865 RID: 2149
	public struct NoteOverride
	{
		// Token: 0x040035D2 RID: 13778
		public bool Override;

		// Token: 0x040035D3 RID: 13779
		public global::InstrumentKeyController.KeySet Note;
	}

	// Token: 0x02000866 RID: 2150
	[Serializable]
	public struct IKNoteTarget
	{
		// Token: 0x040035D4 RID: 13780
		public global::InstrumentKeyController.IKType TargetType;

		// Token: 0x040035D5 RID: 13781
		public int IkIndex;
	}

	// Token: 0x02000867 RID: 2151
	public struct NoteBinding
	{
	}
}
