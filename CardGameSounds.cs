using System;
using UnityEngine;

// Token: 0x0200087F RID: 2175
public class CardGameSounds : global::PrefabAttribute
{
	// Token: 0x06004A0B RID: 18955 RVA: 0x001B02BC File Offset: 0x001AE4BC
	protected override Type GetIndexedType()
	{
		return typeof(global::CardGameSounds);
	}

	// Token: 0x06004A0C RID: 18956 RVA: 0x001B02C8 File Offset: 0x001AE4C8
	public void PlaySound(global::CardGameSounds.SoundType sound, GameObject forGameObject)
	{
		switch (sound)
		{
		case global::CardGameSounds.SoundType.Chips:
			this.ChipsSfx.Play(forGameObject);
			return;
		case global::CardGameSounds.SoundType.Draw:
			this.DrawSfx.Play(forGameObject);
			return;
		case global::CardGameSounds.SoundType.Play:
			this.PlaySfx.Play(forGameObject);
			return;
		case global::CardGameSounds.SoundType.Shuffle:
			this.ShuffleSfx.Play(forGameObject);
			return;
		case global::CardGameSounds.SoundType.Win:
			this.WinSfx.Play(forGameObject);
			return;
		case global::CardGameSounds.SoundType.YourTurn:
			this.YourTurnSfx.Play(forGameObject);
			return;
		case global::CardGameSounds.SoundType.Check:
			this.CheckSfx.Play(forGameObject);
			return;
		case global::CardGameSounds.SoundType.Hit:
			this.HitSfx.Play(forGameObject);
			return;
		case global::CardGameSounds.SoundType.Stand:
			this.StandSfx.Play(forGameObject);
			return;
		case global::CardGameSounds.SoundType.Bet:
			this.BetSfx.Play(forGameObject);
			return;
		case global::CardGameSounds.SoundType.IncreaseBet:
			this.IncreaseBetSfx.Play(forGameObject);
			return;
		case global::CardGameSounds.SoundType.DecreaseBet:
			this.DecreaseBetSfx.Play(forGameObject);
			return;
		case global::CardGameSounds.SoundType.AllIn:
			this.AllInSfx.Play(forGameObject);
			return;
		case global::CardGameSounds.SoundType.UIInteract:
			this.UIInteractSfx.Play(forGameObject);
			return;
		case global::CardGameSounds.SoundType.DealerCool:
			this.DealerCoolSfx.Play(forGameObject);
			return;
		case global::CardGameSounds.SoundType.DealerHappy:
			this.DealerHappySfx.Play(forGameObject);
			return;
		case global::CardGameSounds.SoundType.DealerLove:
			this.DealerLoveSfx.Play(forGameObject);
			return;
		case global::CardGameSounds.SoundType.DealerSad:
			this.DealerSadSfx.Play(forGameObject);
			return;
		case global::CardGameSounds.SoundType.DealerShocked:
			this.DealerShockedSfx.Play(forGameObject);
			return;
		default:
			throw new ArgumentOutOfRangeException("sound", sound, null);
		}
	}

	// Token: 0x0400365D RID: 13917
	public global::SoundDefinition ChipsSfx;

	// Token: 0x0400365E RID: 13918
	public global::SoundDefinition DrawSfx;

	// Token: 0x0400365F RID: 13919
	public global::SoundDefinition PlaySfx;

	// Token: 0x04003660 RID: 13920
	public global::SoundDefinition ShuffleSfx;

	// Token: 0x04003661 RID: 13921
	public global::SoundDefinition WinSfx;

	// Token: 0x04003662 RID: 13922
	public global::SoundDefinition LoseSfx;

	// Token: 0x04003663 RID: 13923
	public global::SoundDefinition YourTurnSfx;

	// Token: 0x04003664 RID: 13924
	public global::SoundDefinition CheckSfx;

	// Token: 0x04003665 RID: 13925
	public global::SoundDefinition HitSfx;

	// Token: 0x04003666 RID: 13926
	public global::SoundDefinition StandSfx;

	// Token: 0x04003667 RID: 13927
	public global::SoundDefinition BetSfx;

	// Token: 0x04003668 RID: 13928
	public global::SoundDefinition IncreaseBetSfx;

	// Token: 0x04003669 RID: 13929
	public global::SoundDefinition DecreaseBetSfx;

	// Token: 0x0400366A RID: 13930
	public global::SoundDefinition AllInSfx;

	// Token: 0x0400366B RID: 13931
	public global::SoundDefinition UIInteractSfx;

	// Token: 0x0400366C RID: 13932
	[Header("Dealer Reactions")]
	public global::SoundDefinition DealerCoolSfx;

	// Token: 0x0400366D RID: 13933
	public global::SoundDefinition DealerHappySfx;

	// Token: 0x0400366E RID: 13934
	public global::SoundDefinition DealerLoveSfx;

	// Token: 0x0400366F RID: 13935
	public global::SoundDefinition DealerSadSfx;

	// Token: 0x04003670 RID: 13936
	public global::SoundDefinition DealerShockedSfx;

	// Token: 0x02000880 RID: 2176
	public enum SoundType
	{
		// Token: 0x04003672 RID: 13938
		Chips,
		// Token: 0x04003673 RID: 13939
		Draw,
		// Token: 0x04003674 RID: 13940
		Play,
		// Token: 0x04003675 RID: 13941
		Shuffle,
		// Token: 0x04003676 RID: 13942
		Win,
		// Token: 0x04003677 RID: 13943
		YourTurn,
		// Token: 0x04003678 RID: 13944
		Check,
		// Token: 0x04003679 RID: 13945
		Hit,
		// Token: 0x0400367A RID: 13946
		Stand,
		// Token: 0x0400367B RID: 13947
		Bet,
		// Token: 0x0400367C RID: 13948
		IncreaseBet,
		// Token: 0x0400367D RID: 13949
		DecreaseBet,
		// Token: 0x0400367E RID: 13950
		AllIn,
		// Token: 0x0400367F RID: 13951
		UIInteract,
		// Token: 0x04003680 RID: 13952
		DealerCool,
		// Token: 0x04003681 RID: 13953
		DealerHappy,
		// Token: 0x04003682 RID: 13954
		DealerLove,
		// Token: 0x04003683 RID: 13955
		DealerSad,
		// Token: 0x04003684 RID: 13956
		DealerShocked
	}
}
