using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Token: 0x020006C4 RID: 1732
public class ItemButtonTools : MonoBehaviour, IBeginDragHandler, IEventSystemHandler, IDragHandler, IEndDragHandler, IScrollHandler
{
	// Token: 0x060042A5 RID: 17061 RVA: 0x00191434 File Offset: 0x0018F634
	public void GiveSelf(int amount)
	{
		this.DebugLog();
		ConsoleSystem.Run(ConsoleSystem.Option.Client, "inventory.giveid", new object[]
		{
			this.itemDef.itemid,
			amount
		});
	}

	// Token: 0x060042A6 RID: 17062 RVA: 0x00191470 File Offset: 0x0018F670
	public void GiveArmed()
	{
		this.DebugLog();
		ConsoleSystem.Run(ConsoleSystem.Option.Client, "inventory.givearm", new object[]
		{
			this.itemDef.itemid
		});
	}

	// Token: 0x060042A7 RID: 17063 RVA: 0x001914A4 File Offset: 0x0018F6A4
	public void GiveStack()
	{
		this.DebugLog();
		ConsoleSystem.Run(ConsoleSystem.Option.Client, "inventory.giveid", new object[]
		{
			this.itemDef.itemid,
			this.itemDef.stackable
		});
	}

	// Token: 0x060042A8 RID: 17064 RVA: 0x001914F4 File Offset: 0x0018F6F4
	public void GiveBlueprint()
	{
	}

	// Token: 0x060042A9 RID: 17065 RVA: 0x001914F8 File Offset: 0x0018F6F8
	private void DebugLog()
	{
		if (Input.GetKey(KeyCode.LeftAlt))
		{
			Debug.Log(this.itemDef.gameObject.name, this.itemDef.gameObject);
		}
	}

	// Token: 0x060042AA RID: 17066 RVA: 0x00191528 File Offset: 0x0018F728
	public void OnBeginDrag(PointerEventData eventData)
	{
		this.MainScroll.OnBeginDrag(eventData);
	}

	// Token: 0x060042AB RID: 17067 RVA: 0x00191538 File Offset: 0x0018F738
	public void OnDrag(PointerEventData eventData)
	{
		this.MainScroll.OnDrag(eventData);
	}

	// Token: 0x060042AC RID: 17068 RVA: 0x00191548 File Offset: 0x0018F748
	public void OnEndDrag(PointerEventData eventData)
	{
		this.MainScroll.OnEndDrag(eventData);
	}

	// Token: 0x060042AD RID: 17069 RVA: 0x00191558 File Offset: 0x0018F758
	public void OnScroll(PointerEventData data)
	{
		this.MainScroll.OnScroll(data);
	}

	// Token: 0x04002F96 RID: 12182
	public ScrollRect MainScroll;

	// Token: 0x04002F97 RID: 12183
	public Image image;

	// Token: 0x04002F98 RID: 12184
	public Image backgroundImage;

	// Token: 0x04002F99 RID: 12185
	public global::ItemDefinition itemDef;
}
