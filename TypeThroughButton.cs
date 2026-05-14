using System;
using System.Collections;
using Rust;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Token: 0x020011FF RID: 4607
public class TypeThroughButton : Button, IUpdateSelectedHandler, IEventSystemHandler
{
	// Token: 0x06006D9D RID: 28061 RVA: 0x002725DC File Offset: 0x002707DC
	public void OnUpdateSelected(BaseEventData eventData)
	{
		if (this.typingTarget == null)
		{
			return;
		}
		while (Event.PopEvent(this._processingEvent))
		{
			if (this._processingEvent.rawType == EventType.KeyDown && this._processingEvent.character != '\0')
			{
				Event e = new Event(this._processingEvent);
				Global.Runner.StartCoroutine(this.DelayedActivateTextField(e));
				break;
			}
		}
		eventData.Use();
	}

	// Token: 0x06006D9E RID: 28062 RVA: 0x00272648 File Offset: 0x00270848
	private IEnumerator DelayedActivateTextField(Event e)
	{
		this.typingTarget.ActivateInputField();
		this.typingTarget.Select();
		if (e.character != ' ')
		{
			InputField inputField = this.typingTarget;
			inputField.text += " ";
		}
		this.typingTarget.MoveTextEnd(false);
		if (e.character != '\n' && e.character != '\t')
		{
			this.typingTarget.ProcessEvent(e);
		}
		yield return null;
		this.typingTarget.caretPosition = this.typingTarget.text.Length;
		this.typingTarget.ForceLabelUpdate();
		yield break;
	}

	// Token: 0x040066B0 RID: 26288
	public InputField typingTarget;

	// Token: 0x040066B1 RID: 26289
	private Event _processingEvent = new Event();
}
