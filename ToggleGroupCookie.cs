using System;
using System.Linq;
using Rust;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

// Token: 0x020011F5 RID: 4597
public class ToggleGroupCookie : MonoBehaviour
{
	// Token: 0x1700087A RID: 2170
	// (get) Token: 0x06006D83 RID: 28035 RVA: 0x0027216C File Offset: 0x0027036C
	public ToggleGroup group
	{
		get
		{
			return base.GetComponent<ToggleGroup>();
		}
	}

	// Token: 0x06006D84 RID: 28036 RVA: 0x00272174 File Offset: 0x00270374
	private void OnEnable()
	{
		string @string = PlayerPrefs.GetString("ToggleGroupCookie_" + base.name);
		if (!string.IsNullOrEmpty(@string))
		{
			Transform transform = global::ToggleGroupCookie.FindChild(base.transform, @string);
			if (transform)
			{
				Toggle component = transform.GetComponent<Toggle>();
				if (component)
				{
					Toggle[] componentsInChildren = base.GetComponentsInChildren<Toggle>(true);
					for (int i = 0; i < componentsInChildren.Length; i++)
					{
						componentsInChildren[i].isOn = false;
					}
					component.isOn = false;
					component.isOn = true;
					this.SetupListeners();
					return;
				}
			}
		}
		Toggle toggle = this.group.ActiveToggles().FirstOrDefault((Toggle x) => x.isOn);
		if (toggle)
		{
			toggle.isOn = false;
			toggle.isOn = true;
		}
		this.SetupListeners();
	}

	// Token: 0x06006D85 RID: 28037 RVA: 0x0027224C File Offset: 0x0027044C
	private void OnDisable()
	{
		if (Rust.Application.isQuitting)
		{
			return;
		}
		Toggle[] componentsInChildren = base.GetComponentsInChildren<Toggle>(true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].onValueChanged.RemoveListener(new UnityAction<bool>(this.OnToggleChanged));
		}
	}

	// Token: 0x06006D86 RID: 28038 RVA: 0x00272290 File Offset: 0x00270490
	private void SetupListeners()
	{
		Toggle[] componentsInChildren = base.GetComponentsInChildren<Toggle>(true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].onValueChanged.AddListener(new UnityAction<bool>(this.OnToggleChanged));
		}
	}

	// Token: 0x06006D87 RID: 28039 RVA: 0x002722CC File Offset: 0x002704CC
	private void OnToggleChanged(bool b)
	{
		Toggle toggle = base.GetComponentsInChildren<Toggle>().FirstOrDefault((Toggle x) => x.isOn);
		if (toggle)
		{
			PlayerPrefs.SetString("ToggleGroupCookie_" + base.name, toggle.gameObject.name);
		}
	}

	// Token: 0x06006D88 RID: 28040 RVA: 0x0027232C File Offset: 0x0027052C
	private static Transform FindChild(Transform parent, string name)
	{
		foreach (object obj in parent)
		{
			Transform transform = (Transform)obj;
			if (transform.name == name)
			{
				return transform;
			}
		}
		return null;
	}
}
