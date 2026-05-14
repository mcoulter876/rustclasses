using System;
using UnityEngine;

// Token: 0x020003A5 RID: 933
public class InstrumentViewmodel : MonoBehaviour
{
	// Token: 0x060035B0 RID: 13744 RVA: 0x00154940 File Offset: 0x00152B40
	public void UpdateSlots(global::InstrumentKeyController.AnimationSlot currentSlot, bool recentlyPlayed, bool playedNoteThisFrame)
	{
		if (this.ViewAnimator == null)
		{
			return;
		}
		if (this.UpdateA)
		{
			this.UpdateState(this.note_a, currentSlot == global::InstrumentKeyController.AnimationSlot.One);
		}
		if (this.UpdateB)
		{
			this.UpdateState(this.note_b, currentSlot == global::InstrumentKeyController.AnimationSlot.Two);
		}
		if (this.UpdateC)
		{
			this.UpdateState(this.note_c, currentSlot == global::InstrumentKeyController.AnimationSlot.Three);
		}
		if (this.UpdateD)
		{
			this.UpdateState(this.note_d, currentSlot == global::InstrumentKeyController.AnimationSlot.Four);
		}
		if (this.UpdateE)
		{
			this.UpdateState(this.note_e, currentSlot == global::InstrumentKeyController.AnimationSlot.Five);
		}
		if (this.UpdateF)
		{
			this.UpdateState(this.note_f, currentSlot == global::InstrumentKeyController.AnimationSlot.Six);
		}
		if (this.UpdateG)
		{
			this.UpdateState(this.note_g, currentSlot == global::InstrumentKeyController.AnimationSlot.Seven);
		}
		if (this.UpdateRecentlyPlayed)
		{
			this.ViewAnimator.SetBool(this.recentlyPlayedHash, recentlyPlayed);
		}
		if (this.UpdatePlayedNoteTrigger && playedNoteThisFrame)
		{
			this.ViewAnimator.SetTrigger(this.playedNoteHash);
		}
	}

	// Token: 0x060035B1 RID: 13745 RVA: 0x00154A3C File Offset: 0x00152C3C
	private void UpdateState(int param, bool state)
	{
		if (!this.UseTriggers)
		{
			this.ViewAnimator.SetBool(param, state);
			return;
		}
		if (state)
		{
			this.ViewAnimator.SetTrigger(param);
		}
	}

	// Token: 0x0400209E RID: 8350
	public Animator ViewAnimator;

	// Token: 0x0400209F RID: 8351
	public bool UpdateA = true;

	// Token: 0x040020A0 RID: 8352
	public bool UpdateB = true;

	// Token: 0x040020A1 RID: 8353
	public bool UpdateC = true;

	// Token: 0x040020A2 RID: 8354
	public bool UpdateD = true;

	// Token: 0x040020A3 RID: 8355
	public bool UpdateE = true;

	// Token: 0x040020A4 RID: 8356
	public bool UpdateF = true;

	// Token: 0x040020A5 RID: 8357
	public bool UpdateG = true;

	// Token: 0x040020A6 RID: 8358
	public bool UpdateRecentlyPlayed = true;

	// Token: 0x040020A7 RID: 8359
	public bool UpdatePlayedNoteTrigger;

	// Token: 0x040020A8 RID: 8360
	public bool UseTriggers;

	// Token: 0x040020A9 RID: 8361
	private readonly int note_a = Animator.StringToHash("play_A");

	// Token: 0x040020AA RID: 8362
	private readonly int note_b = Animator.StringToHash("play_B");

	// Token: 0x040020AB RID: 8363
	private readonly int note_c = Animator.StringToHash("play_C");

	// Token: 0x040020AC RID: 8364
	private readonly int note_d = Animator.StringToHash("play_D");

	// Token: 0x040020AD RID: 8365
	private readonly int note_e = Animator.StringToHash("play_E");

	// Token: 0x040020AE RID: 8366
	private readonly int note_f = Animator.StringToHash("play_F");

	// Token: 0x040020AF RID: 8367
	private readonly int note_g = Animator.StringToHash("play_G");

	// Token: 0x040020B0 RID: 8368
	private readonly int recentlyPlayedHash = Animator.StringToHash("recentlyPlayed");

	// Token: 0x040020B1 RID: 8369
	private readonly int playedNoteHash = Animator.StringToHash("playedNote");
}
