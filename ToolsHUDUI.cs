using System;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x020011F7 RID: 4599
public class ToolsHUDUI : MonoBehaviour
{
	// Token: 0x06006D8E RID: 28046 RVA: 0x002723BC File Offset: 0x002705BC
	protected void OnEnable()
	{
		this.Init();
	}

	// Token: 0x06006D8F RID: 28047 RVA: 0x002723C4 File Offset: 0x002705C4
	private void Init()
	{
		if (this.initialised)
		{
			return;
		}
		global::UIHUD instance = SingletonComponent<global::UIHUD>.Instance;
		if (instance == null)
		{
			return;
		}
		this.initialised = true;
		foreach (Transform transform in instance.GetComponentsInChildren<Transform>())
		{
			string name = transform.name;
			if (name.ToLower().StartsWith("gameui.hud."))
			{
				if (name.ToLower() == "gameui.hud.crosshair")
				{
					foreach (object obj in transform)
					{
						Transform transform2 = (Transform)obj;
						this.AddToggleObj(transform2.name, "<color=yellow>Crosshair sub:</color> " + transform2.name);
					}
				}
				this.AddToggleObj(name, name.Substring(11));
			}
		}
	}

	// Token: 0x06006D90 RID: 28048 RVA: 0x002724B8 File Offset: 0x002706B8
	private void AddToggleObj(string trName, string labelText)
	{
		GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.prefab, Vector3.zero, Quaternion.identity, this.parent);
		gameObject.name = trName;
		global::ToggleHUDLayer component = gameObject.GetComponent<global::ToggleHUDLayer>();
		component.hudComponentName = trName;
		component.textControl.text = labelText;
	}

	// Token: 0x06006D91 RID: 28049 RVA: 0x002724F4 File Offset: 0x002706F4
	public void SelectAll()
	{
		Toggle[] componentsInChildren = this.parent.GetComponentsInChildren<Toggle>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].isOn = true;
		}
	}

	// Token: 0x06006D92 RID: 28050 RVA: 0x00272524 File Offset: 0x00270724
	public void SelectNone()
	{
		Toggle[] componentsInChildren = this.parent.GetComponentsInChildren<Toggle>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].isOn = false;
		}
	}

	// Token: 0x0400668E RID: 26254
	[SerializeField]
	private GameObject prefab;

	// Token: 0x0400668F RID: 26255
	[SerializeField]
	private Transform parent;

	// Token: 0x04006690 RID: 26256
	private bool initialised;
}
