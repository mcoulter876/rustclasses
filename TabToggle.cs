using System;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x020011ED RID: 4589
public class TabToggle : MonoBehaviour
{
	// Token: 0x06006D69 RID: 28009 RVA: 0x00271CE8 File Offset: 0x0026FEE8
	public void Awake()
	{
		if (this.TabHolder)
		{
			for (int i = 0; i < this.TabHolder.childCount; i++)
			{
				Button c = this.TabHolder.GetChild(i).GetComponent<Button>();
				if (c)
				{
					c.onClick.AddListener(delegate()
					{
						this.SwitchTo(c);
					});
				}
			}
		}
	}

	// Token: 0x06006D6A RID: 28010 RVA: 0x00271D68 File Offset: 0x0026FF68
	public void SwitchTo(Button sourceTab)
	{
		string name = sourceTab.transform.name;
		if (this.TabHolder)
		{
			for (int i = 0; i < this.TabHolder.childCount; i++)
			{
				Button component = this.TabHolder.GetChild(i).GetComponent<Button>();
				if (component)
				{
					component.interactable = (component.name != name);
				}
			}
		}
		if (this.ContentHolder)
		{
			for (int j = 0; j < this.ContentHolder.childCount; j++)
			{
				Transform child = this.ContentHolder.GetChild(j);
				if (child.name == name)
				{
					this.Show(child.gameObject);
				}
				else
				{
					this.Hide(child.gameObject);
				}
			}
		}
	}

	// Token: 0x06006D6B RID: 28011 RVA: 0x00271E2C File Offset: 0x0027002C
	private void Hide(GameObject go)
	{
		if (!go.activeSelf)
		{
			return;
		}
		CanvasGroup canvasGroup;
		if (this.FadeOut && go.TryGetComponent<CanvasGroup>(out canvasGroup))
		{
			LeanTween.alphaCanvas(canvasGroup, 0f, 0.1f).setOnComplete(delegate()
			{
				go.SetActive(false);
			});
			return;
		}
		go.SetActive(false);
	}

	// Token: 0x06006D6C RID: 28012 RVA: 0x00271E9C File Offset: 0x0027009C
	private void Show(GameObject go)
	{
		if (go.activeSelf)
		{
			return;
		}
		CanvasGroup canvasGroup;
		if (this.FadeIn && go.TryGetComponent<CanvasGroup>(out canvasGroup))
		{
			canvasGroup.alpha = 0f;
			LeanTween.alphaCanvas(canvasGroup, 1f, 0.1f);
		}
		go.SetActive(true);
	}

	// Token: 0x04006666 RID: 26214
	public Transform TabHolder;

	// Token: 0x04006667 RID: 26215
	public Transform ContentHolder;

	// Token: 0x04006668 RID: 26216
	public bool FadeIn;

	// Token: 0x04006669 RID: 26217
	public bool FadeOut;
}
