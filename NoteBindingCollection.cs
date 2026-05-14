using System;
using Rust.Instruments;
using UnityEngine;

// Token: 0x02000868 RID: 2152
[CreateAssetMenu]
public class NoteBindingCollection : ScriptableObject
{
	// Token: 0x060049AD RID: 18861 RVA: 0x001AE674 File Offset: 0x001AC874
	public bool FindNoteData(Rust.Instruments.Notes note, int octave, global::InstrumentKeyController.NoteType type, out global::NoteBindingCollection.NoteData data, out int noteIndex)
	{
		for (int i = 0; i < this.BaseBindings.Length; i++)
		{
			global::NoteBindingCollection.NoteData noteData = this.BaseBindings[i];
			if (noteData.Note == note && noteData.Type == type && noteData.NoteOctave == octave)
			{
				data = noteData;
				noteIndex = i;
				return true;
			}
		}
		data = default(global::NoteBindingCollection.NoteData);
		noteIndex = -1;
		return false;
	}

	// Token: 0x060049AE RID: 18862 RVA: 0x001AE6D8 File Offset: 0x001AC8D8
	public bool FindNoteDataIndex(Rust.Instruments.Notes note, int octave, global::InstrumentKeyController.NoteType type, out int noteIndex)
	{
		for (int i = 0; i < this.BaseBindings.Length; i++)
		{
			global::NoteBindingCollection.NoteData noteData = this.BaseBindings[i];
			if (noteData.Note == note && noteData.Type == type && noteData.NoteOctave == octave)
			{
				noteIndex = i;
				return true;
			}
		}
		noteIndex = -1;
		return false;
	}

	// Token: 0x060049AF RID: 18863 RVA: 0x001AE72C File Offset: 0x001AC92C
	public global::NoteBindingCollection.NoteData CreateMidiBinding(global::NoteBindingCollection.NoteData basedOn, int octave, int midiCode)
	{
		global::NoteBindingCollection.NoteData result = basedOn;
		result.NoteOctave = octave;
		result.MidiNoteNumber = midiCode;
		int num = octave - basedOn.NoteOctave;
		if (octave > basedOn.NoteOctave)
		{
			result.PitchOffset = (float)num * 2f;
		}
		else
		{
			result.PitchOffset = 1f - Mathf.Abs((float)num * 0.1f);
		}
		return result;
	}

	// Token: 0x040035D6 RID: 13782
	public global::NoteBindingCollection.NoteData[] BaseBindings;

	// Token: 0x040035D7 RID: 13783
	public float MinimumNoteTime;

	// Token: 0x040035D8 RID: 13784
	public float MaximumNoteLength;

	// Token: 0x040035D9 RID: 13785
	public bool AllowAutoplay = true;

	// Token: 0x040035DA RID: 13786
	public float AutoplayLoopDelay = 0.25f;

	// Token: 0x040035DB RID: 13787
	public string NotePlayedStatName;

	// Token: 0x040035DC RID: 13788
	public string KeyMidiMapShortname = "";

	// Token: 0x040035DD RID: 13789
	public bool AllowSustain;

	// Token: 0x040035DE RID: 13790
	public bool AllowFullKeyboardInput = true;

	// Token: 0x040035DF RID: 13791
	public string InstrumentShortName = "";

	// Token: 0x040035E0 RID: 13792
	public global::InstrumentKeyController.InstrumentType NotePlayType;

	// Token: 0x040035E1 RID: 13793
	public int MaxConcurrentNotes = 3;

	// Token: 0x040035E2 RID: 13794
	public bool LoopSounds;

	// Token: 0x040035E3 RID: 13795
	public float SoundFadeInTime;

	// Token: 0x040035E4 RID: 13796
	public float minimumSoundFadeOutTime = 0.1f;

	// Token: 0x040035E5 RID: 13797
	public global::InstrumentKeyController.KeySet PrimaryClickNote;

	// Token: 0x040035E6 RID: 13798
	public global::InstrumentKeyController.KeySet SecondaryClickNote = new global::InstrumentKeyController.KeySet
	{
		Note = Rust.Instruments.Notes.B
	};

	// Token: 0x040035E7 RID: 13799
	public bool RunInstrumentAnimationController;

	// Token: 0x040035E8 RID: 13800
	public bool PlayRepeatAnimations = true;

	// Token: 0x040035E9 RID: 13801
	public float AnimationDeadTime = 1f;

	// Token: 0x040035EA RID: 13802
	public float AnimationResetDelay;

	// Token: 0x040035EB RID: 13803
	public float RecentlyPlayedThreshold = 1f;

	// Token: 0x040035EC RID: 13804
	[Range(0f, 1f)]
	public float CrossfadeNormalizedAnimationTarget;

	// Token: 0x040035ED RID: 13805
	public float AnimationCrossfadeDuration = 0.15f;

	// Token: 0x040035EE RID: 13806
	public float CrossfadePlayerSpeedMulti = 1f;

	// Token: 0x040035EF RID: 13807
	public int DefaultOctave;

	// Token: 0x040035F0 RID: 13808
	public int ShiftedOctave = 1;

	// Token: 0x040035F1 RID: 13809
	public bool UseClosestMidiNote = true;

	// Token: 0x040035F2 RID: 13810
	private const float MidiNoteUpOctaveShift = 2f;

	// Token: 0x040035F3 RID: 13811
	private const float MidiNoteDownOctaveShift = 0.1f;

	// Token: 0x02000869 RID: 2153
	[Serializable]
	public struct NoteData
	{
		// Token: 0x060049B1 RID: 18865 RVA: 0x001AE838 File Offset: 0x001ACA38
		public bool MatchMidiCode(int code)
		{
			if (this.MidiNoteNumber == code)
			{
				return true;
			}
			if (this.AdditionalMidiTargets != null)
			{
				int[] additionalMidiTargets = this.AdditionalMidiTargets;
				for (int i = 0; i < additionalMidiTargets.Length; i++)
				{
					if (additionalMidiTargets[i] == code)
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x060049B2 RID: 18866 RVA: 0x001AE878 File Offset: 0x001ACA78
		public string ToNoteString()
		{
			return string.Format("{0}{1}{2}", this.Note, (this.Type == global::InstrumentKeyController.NoteType.Sharp) ? "#" : string.Empty, this.NoteOctave);
		}

		// Token: 0x040035F4 RID: 13812
		public global::SoundDefinition NoteSound;

		// Token: 0x040035F5 RID: 13813
		public global::SoundDefinition NoteStartSound;

		// Token: 0x040035F6 RID: 13814
		public Rust.Instruments.Notes Note;

		// Token: 0x040035F7 RID: 13815
		public global::InstrumentKeyController.NoteType Type;

		// Token: 0x040035F8 RID: 13816
		public int MidiNoteNumber;

		// Token: 0x040035F9 RID: 13817
		public int NoteOctave;

		// Token: 0x040035FA RID: 13818
		[global::InstrumentIKTarget]
		public global::InstrumentKeyController.IKNoteTarget NoteIKTarget;

		// Token: 0x040035FB RID: 13819
		public global::InstrumentKeyController.AnimationSlot AnimationSlot;

		// Token: 0x040035FC RID: 13820
		public int NoteSoundPositionTarget;

		// Token: 0x040035FD RID: 13821
		public int[] AdditionalMidiTargets;

		// Token: 0x040035FE RID: 13822
		public float PitchOffset;
	}
}
