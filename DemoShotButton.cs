using System;
using Rust.UI;
using UnityEngine.EventSystems;

// Token: 0x02001067 RID: 4199
public class DemoShotButton : RustButton, IPointerClickHandler, IEventSystemHandler
{
	// Token: 0x06006AC4 RID: 27332 RVA: 0x0026AB40 File Offset: 0x00268D40
	public override void OnPointerDown(PointerEventData eventData)
	{
		if (this.FireEventOnClicked)
		{
			return;
		}
		base.OnPointerDown(eventData);
	}

	// Token: 0x06006AC5 RID: 27333 RVA: 0x0026AB54 File Offset: 0x00268D54
	public override void OnPointerUp(PointerEventData eventData)
	{
		if (this.FireEventOnClicked)
		{
			return;
		}
		base.OnPointerUp(eventData);
	}

	// Token: 0x06006AC6 RID: 27334 RVA: 0x0026AB68 File Offset: 0x00268D68
	public new void OnPointerClick(PointerEventData eventData)
	{
		if (this.FireEventOnClicked)
		{
			base.Press();
		}
	}

	// Token: 0x04005CA3 RID: 23715
	public bool FireEventOnClicked;
}
