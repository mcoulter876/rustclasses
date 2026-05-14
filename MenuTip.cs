using System;
using Facepunch.Extend;
using Rust.UI;
using UnityEngine;

// Token: 0x020010E3 RID: 4323
public class MenuTip : MonoBehaviour
{
	// Token: 0x06006B95 RID: 27541 RVA: 0x0026CE78 File Offset: 0x0026B078
	public void OnEnable()
	{
		this.disabled = false;
		this.icon.SetIcon(Icons.InfoCircle);
		this.currentTipIndex = UnityEngine.Random.Range(0, global::MenuTip.MenuTips.Length);
	}

	// Token: 0x06006B96 RID: 27542 RVA: 0x0026CEA4 File Offset: 0x0026B0A4
	public void Update()
	{
		if (!global::LoadingScreen.isOpen)
		{
			return;
		}
		if (this.disabled)
		{
			return;
		}
		if (Time.realtimeSinceStartup < this.nextTipTime)
		{
			return;
		}
		this.currentTipIndex++;
		if (this.currentTipIndex >= global::MenuTip.MenuTips.Length)
		{
			this.currentTipIndex = 0;
		}
		this.nextTipTime = Time.realtimeSinceStartup + 6f;
		this.UpdateTip();
	}

	// Token: 0x06006B97 RID: 27543 RVA: 0x0026CF0C File Offset: 0x0026B10C
	public void SetCustomTip(string iconString, string tip)
	{
		Icons icons;
		if (!Enum.TryParse<Icons>(iconString, true, out icons))
		{
			icons = Icons.Info;
		}
		this.icon.SetIcon(icons);
		this.text.SetText(tip.FilterRichText(true, new string[]
		{
			"color",
			"u",
			"b",
			"i"
		}).Truncate(400, null));
		this.disabled = true;
	}

	// Token: 0x06006B98 RID: 27544 RVA: 0x0026CF80 File Offset: 0x0026B180
	public void UpdateTip()
	{
		this.text.SetPhrase(global::MenuTip.MenuTips[this.currentTipIndex], Array.Empty<object>());
	}

	// Token: 0x04006052 RID: 24658
	public RustText text;

	// Token: 0x04006053 RID: 24659
	public RustIcon icon;

	// Token: 0x04006054 RID: 24660
	public global::LoadingScreen screen;

	// Token: 0x04006055 RID: 24661
	public static Translate.Phrase[] MenuTips = new Translate.Phrase[]
	{
		new global::TokenisedPhrase("menutip_bag", "Don't forget to create a sleeping bag! You can pick which one to respawn at on the death screen."),
		new global::TokenisedPhrase("menutip_baggive", "You can give a sleeping bag to a Steam friend."),
		new global::TokenisedPhrase("menutip_sneakanimal", "Some animals have blind spots. Sneak up from behind to get close enough to make the kill."),
		new global::TokenisedPhrase("menutip_humanmeat", "Human meat will severely dehydrate you."),
		new global::TokenisedPhrase("menutip_hammerpickup", "You can use the Hammer tool to pick up objects. Providing they are unlocked and/or opened."),
		new global::TokenisedPhrase("menutip_seedsun", "Ensure seeds are placed in full sunlight for faster growth."),
		new global::TokenisedPhrase("menutip_lakeriverdrink", "You can drink from lakes and rivers to recover a portion of your health."),
		new global::TokenisedPhrase("menutip_cookmeat", "Cook meat in a campfire to increase its healing abilities."),
		new global::TokenisedPhrase("menutip_rotatedeployables", "Rotate deployables before placing them by pressing [R]"),
		new global::TokenisedPhrase("menutip_repairblocked", "You cannot repair or upgrade building parts for 30 seconds after they've been damaged."),
		new global::TokenisedPhrase("menutip_hammerrepair", "Hit objects with your hammer to repair them, providing you have the necessary resources."),
		new global::TokenisedPhrase("menutip_altlook", "Hold [+altlook] to check your surroundings."),
		new global::TokenisedPhrase("menutip_upkeepwarning", "The larger you expand your base the more it'll cost to upkeep"),
		new global::TokenisedPhrase("menutip_report", "If you wish to report any in-game issues try pressing F7"),
		new global::TokenisedPhrase("menutip_radwash", "Submerge yourself in water and slosh around to remove radiation"),
		new global::TokenisedPhrase("menutip_riverplants", "Edible plants are commonly found on river sides."),
		new global::TokenisedPhrase("menutip_buildwarnmonument", "Building near monuments may attract unwanted attention."),
		new global::TokenisedPhrase("menutip_vending", "Sell your unwanted items safely by crafting a vending machine."),
		new global::TokenisedPhrase("menutip_switchammo", "Switch between ammo types by holding the [+reload] key."),
		new global::TokenisedPhrase("menutip_oretip", "Stone and Ore Nodes are most commonly found around cliffs, mountains and other rock formations."),
		new global::TokenisedPhrase("menutip_crouchwalk", "Crouching allows you to move silently."),
		new global::TokenisedPhrase("menutip_accuracy", "Standing still or crouching while shooting increases accuracy."),
		new global::TokenisedPhrase("menutip_crashharvest", "You can harvest metal from helicopter and apc crash sites."),
		new global::TokenisedPhrase("menutip_canmelt", "You can melt Empty Cans in a campfire to receive Metal Fragments."),
		new global::TokenisedPhrase("menutip_stacksplit", "You can split a stack of items in half by holding [Middle Mouse] and dragging"),
		new global::TokenisedPhrase("menutip_divesite", "Floating Buoys on the ocean indicate a potential dive site, You may find treasure below"),
		new global::TokenisedPhrase("menutip_craftingqueue", "You can move crafting items to the front of the crafting queue by right clicking on the item in the crafting queue"),
		new global::TokenisedPhrase("menutip_thirdsplit", "You can split stacks of items into a third by holding Shift and [Middle Mouse] dragging"),
		new global::TokenisedPhrase("menutip_removeitemquickcraft", "You can cancel crafting an item by right clicking the item in the quick craft menu"),
		new global::TokenisedPhrase("menutip_quickcraftmulti", "[Middle Mouse] an item in quick craft menu will add 5x to your crafting queue"),
		new global::TokenisedPhrase("menutip_inputsplit", "You can split items by the exact amount by right clicking the split bar"),
		new global::TokenisedPhrase("menutip_gestures", "Cheer on your friends by pressing [+gestures] to open the gesture menu"),
		new global::TokenisedPhrase("menutip_horsesharperturns", "Hold [+duck] while riding to make your horse take sharper turns"),
		new global::TokenisedPhrase("menutip_horseskid", "Pressing [+duck] while galloping will make your horse skid and stop faster")
	};

	// Token: 0x04006056 RID: 24662
	private int currentTipIndex;

	// Token: 0x04006057 RID: 24663
	private float nextTipTime;

	// Token: 0x04006058 RID: 24664
	private bool disabled;
}
