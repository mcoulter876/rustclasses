using System;
using System.Collections.Generic;
using Facepunch.Flexbox;
using ProtoBuf;
using Rust.UI;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x020010E0 RID: 4320
public class SingleVendor : FacepunchBehaviour, IComparable<global::SingleVendor>
{
	// Token: 0x06006B90 RID: 27536 RVA: 0x0026CD24 File Offset: 0x0026AF24
	public int CompareTo(global::SingleVendor other)
	{
		ProtoBuf.VendingMachine.SellOrderContainer sellOrdersContainer = this.SellOrdersContainer;
		bool flag = sellOrdersContainer != null && sellOrdersContainer.sellOrders.Count >= 5;
		ProtoBuf.VendingMachine.SellOrderContainer sellOrdersContainer2 = other.SellOrdersContainer;
		bool flag2 = sellOrdersContainer2 != null && sellOrdersContainer2.sellOrders.Count >= 5;
		if (flag && !flag2)
		{
			return 1;
		}
		if (!flag && flag2)
		{
			return -1;
		}
		ProtoBuf.VendingMachine.SellOrderContainer sellOrdersContainer3 = this.SellOrdersContainer;
		if (sellOrdersContainer3 != null && sellOrdersContainer3.sellOrders.Count == 0)
		{
			ProtoBuf.VendingMachine.SellOrderContainer sellOrdersContainer4 = other.SellOrdersContainer;
			if (sellOrdersContainer4 != null && sellOrdersContainer4.sellOrders.Count > 0)
			{
				return -1;
			}
		}
		ProtoBuf.VendingMachine.SellOrderContainer sellOrdersContainer5 = this.SellOrdersContainer;
		if (sellOrdersContainer5 != null && sellOrdersContainer5.sellOrders.Count > 0)
		{
			ProtoBuf.VendingMachine.SellOrderContainer sellOrdersContainer6 = other.SellOrdersContainer;
			if (sellOrdersContainer6 != null && sellOrdersContainer6.sellOrders.Count == 0)
			{
				return 1;
			}
		}
		return 0;
	}

	// Token: 0x0400602C RID: 24620
	public RustText VendorName;

	// Token: 0x0400602D RID: 24621
	public global::TmProEmojiRedirector emojiRedirector;

	// Token: 0x0400602E RID: 24622
	public Transform ListingsParent;

	// Token: 0x0400602F RID: 24623
	public Transform AccordionRow;

	// Token: 0x04006030 RID: 24624
	public Transform AccordionChevron;

	// Token: 0x04006031 RID: 24625
	public Image[] AccordionImages = new Image[3];

	// Token: 0x04006032 RID: 24626
	public global::GameObjectRef VendorListingPrefab;

	// Token: 0x04006033 RID: 24627
	[Header("References")]
	public GameObject NoListings;

	// Token: 0x04006034 RID: 24628
	public FlexTransition VendorListingsTransition;

	// Token: 0x04006035 RID: 24629
	public Image OwnerImage;

	// Token: 0x04006036 RID: 24630
	public RustText OwnerName;

	// Token: 0x04006037 RID: 24631
	public GameObject DroneIcon;

	// Token: 0x04006038 RID: 24632
	public ProtoBuf.VendingMachine.SellOrderContainer SellOrdersContainer;

	// Token: 0x04006039 RID: 24633
	private List<global::VendorListing> listings;

	// Token: 0x0400603A RID: 24634
	public const int COUNT_FOR_ACCORDION = 5;
}
