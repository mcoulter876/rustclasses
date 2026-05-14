using System;
using UnityEngine;
using UnityEngine.Events;

// Token: 0x0200120D RID: 4621
public class UIEscapeCapture : ListComponent<global::UIEscapeCapture>
{
	// Token: 0x06006DBD RID: 28093 RVA: 0x00272ABC File Offset: 0x00270CBC
	public override void Setup()
	{
		if (!ListComponent<global::UIEscapeCapture>.InstanceList.Contains(this))
		{
			if (this.insertAtTop && ListComponent<global::UIEscapeCapture>.InstanceList.Count > 0)
			{
				ListComponent<global::UIEscapeCapture>.InstanceList.Insert(0, this);
				return;
			}
			ListComponent<global::UIEscapeCapture>.InstanceList.Add(this);
		}
	}

	// Token: 0x06006DBE RID: 28094 RVA: 0x00272AF8 File Offset: 0x00270CF8
	public static bool EscapePressed()
	{
		foreach (global::UIEscapeCapture uiescapeCapture in ListComponent<global::UIEscapeCapture>.InstanceList)
		{
			if (global::UIEscapeCapture.debug)
			{
				Debug.Log("Escape key pressed by: " + uiescapeCapture.GetType().Name + " - " + uiescapeCapture.name);
			}
			uiescapeCapture.onEscape.Invoke();
			if (uiescapeCapture.blockOtherCallbacks)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x04006701 RID: 26369
	public UnityEvent onEscape = new UnityEvent();

	// Token: 0x04006702 RID: 26370
	[Tooltip("If true, pressing escape will call only this callback and not any others.")]
	public bool blockOtherCallbacks = true;

	// Token: 0x04006703 RID: 26371
	[Tooltip("Set this to true if you want this EscapeCapture to take priority over any older EscapeCapture when enabled. Surely this should be default?")]
	public bool insertAtTop = true;

	// Token: 0x04006704 RID: 26372
	[ClientVar(ClientAdmin = true)]
	public static bool debug;
}
