using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02001008 RID: 4104
public class EnumListUI : MonoBehaviour
{
	// Token: 0x06006A2C RID: 27180 RVA: 0x002694CC File Offset: 0x002676CC
	private void Awake()
	{
		this.Hide();
	}

	// Token: 0x06006A2D RID: 27181 RVA: 0x002694D4 File Offset: 0x002676D4
	public void Show(List<object> values, Action<object> clicked)
	{
		base.gameObject.SetActive(true);
		this.clickedAction = clicked;
		foreach (object obj in this.Container)
		{
			UnityEngine.Object.Destroy(((Transform)obj).gameObject);
		}
		foreach (object obj2 in values)
		{
			Transform transform = UnityEngine.Object.Instantiate<Transform>(this.PrefabItem);
			transform.SetParent(this.Container, false);
			transform.GetComponent<global::EnumListItemUI>().Init(obj2, obj2.ToString(), this);
		}
	}

	// Token: 0x06006A2E RID: 27182 RVA: 0x002695A4 File Offset: 0x002677A4
	public void ItemClicked(object value)
	{
		Action<object> action = this.clickedAction;
		if (action != null)
		{
			action(value);
		}
		this.Hide();
	}

	// Token: 0x06006A2F RID: 27183 RVA: 0x002695C0 File Offset: 0x002677C0
	public void Hide()
	{
		base.gameObject.SetActive(false);
	}

	// Token: 0x04005AEB RID: 23275
	public Transform PrefabItem;

	// Token: 0x04005AEC RID: 23276
	public Transform Container;

	// Token: 0x04005AED RID: 23277
	private Action<object> clickedAction;

	// Token: 0x04005AEE RID: 23278
	private CanvasScaler canvasScaler;
}
