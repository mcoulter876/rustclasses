using System;
using System.Collections.Generic;
using Rust.UI;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

// Token: 0x02001187 RID: 4487
public class NewsParagraph : MonoBehaviour, IPointerClickHandler, IEventSystemHandler
{
	// Token: 0x06006C96 RID: 27798 RVA: 0x0026F3F4 File Offset: 0x0026D5F4
	public void OnPointerClick(PointerEventData eventData)
	{
		if (this.Text == null || this.Links == null || eventData.button != PointerEventData.InputButton.Left)
		{
			return;
		}
		int num = TMP_TextUtilities.FindIntersectingLink(this.Text, eventData.position, eventData.pressEventCamera);
		if (num < 0 || num >= this.Text.textInfo.linkCount)
		{
			return;
		}
		TMP_LinkInfo tmp_LinkInfo = this.Text.textInfo.linkInfo[num];
		int num2;
		if (!int.TryParse(tmp_LinkInfo.GetLinkID(), out num2) || num2 < 0 || num2 >= this.Links.Count)
		{
			return;
		}
		string text = this.Links[num2];
		if (text.StartsWith("http", StringComparison.InvariantCultureIgnoreCase))
		{
			Application.OpenURL(text);
		}
	}

	// Token: 0x0400645D RID: 25693
	public RustText Text;

	// Token: 0x0400645E RID: 25694
	public List<string> Links;
}
