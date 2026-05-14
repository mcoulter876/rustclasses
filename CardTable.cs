using System;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02000881 RID: 2177
public class CardTable : global::BaseCardGameEntity
{
	// Token: 0x06004A0E RID: 18958 RVA: 0x001B0450 File Offset: 0x001AE650
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
	}

	// Token: 0x17000594 RID: 1428
	// (get) Token: 0x06004A0F RID: 18959 RVA: 0x001B045C File Offset: 0x001AE65C
	protected override float MaxStorageInteractionDist
	{
		get
		{
			return 1f;
		}
	}

	// Token: 0x04003685 RID: 13957
	[Header("Card Table")]
	[SerializeField]
	private global::ViewModel viewModel;

	// Token: 0x04003686 RID: 13958
	[SerializeField]
	private global::CardGameUI.PlayingCardImage[] tableCards;

	// Token: 0x04003687 RID: 13959
	[SerializeField]
	private Renderer[] tableCardBackings;

	// Token: 0x04003688 RID: 13960
	[SerializeField]
	private Canvas cardUICanvas;

	// Token: 0x04003689 RID: 13961
	[SerializeField]
	private Image[] tableCardImages;

	// Token: 0x0400368A RID: 13962
	[SerializeField]
	private Sprite blankCard;

	// Token: 0x0400368B RID: 13963
	[SerializeField]
	private global::CardTable.ChipStack[] chipStacks;

	// Token: 0x0400368C RID: 13964
	[SerializeField]
	private global::CardTable.ChipStack[] fillerStacks;

	// Token: 0x02000882 RID: 2178
	[Serializable]
	public class ChipStack : IComparable<global::CardTable.ChipStack>
	{
		// Token: 0x06004A11 RID: 18961 RVA: 0x001B046C File Offset: 0x001AE66C
		public int CompareTo(global::CardTable.ChipStack other)
		{
			if (other == null)
			{
				return 1;
			}
			return this.chipValue.CompareTo(other.chipValue);
		}

		// Token: 0x0400368D RID: 13965
		public int chipValue;

		// Token: 0x0400368E RID: 13966
		public GameObject[] chips;
	}
}
