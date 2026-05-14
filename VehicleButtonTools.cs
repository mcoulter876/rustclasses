using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Token: 0x020006D7 RID: 1751
public class VehicleButtonTools : MonoBehaviour, IBeginDragHandler, IEventSystemHandler, IDragHandler, IEndDragHandler, IScrollHandler
{
	// Token: 0x060042EF RID: 17135 RVA: 0x00192ED4 File Offset: 0x001910D4
	public void Spawn()
	{
		this.DebugLog();
		string text = this.itemDef.shortname;
		global::ItemModEntityReference component = this.itemDef.GetComponent<global::ItemModEntityReference>();
		if (component)
		{
			text = component.entityPrefab.Get().name;
		}
		ConsoleSystem.Run(ConsoleSystem.Option.Client, "spawn", new object[]
		{
			text
		});
	}

	// Token: 0x060042F0 RID: 17136 RVA: 0x00192F34 File Offset: 0x00191134
	private void DebugLog()
	{
		if (Input.GetKey(KeyCode.LeftAlt))
		{
			Debug.Log(this.itemDef.gameObject.name, this.itemDef.gameObject);
		}
	}

	// Token: 0x060042F1 RID: 17137 RVA: 0x00192F64 File Offset: 0x00191164
	public void OnBeginDrag(PointerEventData eventData)
	{
		this.MainScroll.OnBeginDrag(eventData);
	}

	// Token: 0x060042F2 RID: 17138 RVA: 0x00192F74 File Offset: 0x00191174
	public void OnDrag(PointerEventData eventData)
	{
		this.MainScroll.OnDrag(eventData);
	}

	// Token: 0x060042F3 RID: 17139 RVA: 0x00192F84 File Offset: 0x00191184
	public void OnEndDrag(PointerEventData eventData)
	{
		this.MainScroll.OnEndDrag(eventData);
	}

	// Token: 0x060042F4 RID: 17140 RVA: 0x00192F94 File Offset: 0x00191194
	public void OnScroll(PointerEventData data)
	{
		this.MainScroll.OnScroll(data);
	}

	// Token: 0x04002FDD RID: 12253
	public ScrollRect MainScroll;

	// Token: 0x04002FDE RID: 12254
	public Image image;

	// Token: 0x04002FDF RID: 12255
	public Image backgroundImage;

	// Token: 0x04002FE0 RID: 12256
	public global::ItemDefinition itemDef;
}
