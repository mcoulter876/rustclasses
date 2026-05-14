using System;
using Rust.UI;
using UnityEngine;
using UnityEngine.EventSystems;

// Token: 0x0200109D RID: 4253
public class DynamicMouseCursor : MonoBehaviour
{
	// Token: 0x06006B08 RID: 27400 RVA: 0x0026AFA8 File Offset: 0x002691A8
	private void LateUpdate()
	{
		if (!Cursor.visible)
		{
			return;
		}
		GameObject gameObject = this.CurrentlyHoveredItem();
		if (gameObject != null)
		{
			using (TimeWarning.New("RustControl", 0))
			{
				RustControl componentInParent = gameObject.GetComponentInParent<RustControl>();
				if (componentInParent != null && componentInParent.IsDisabled)
				{
					this.UpdateCursor(this.RegularCursor, this.RegularCursorPos);
					return;
				}
			}
			using (TimeWarning.New("ISubmitHandler", 0))
			{
				if (gameObject.GetComponentInParent<ISubmitHandler>() != null)
				{
					this.UpdateCursor(this.HoverCursor, this.HoverCursorPos);
					return;
				}
			}
			using (TimeWarning.New("IPointerDownHandler", 0))
			{
				if (gameObject.GetComponentInParent<IPointerDownHandler>() != null)
				{
					this.UpdateCursor(this.HoverCursor, this.HoverCursorPos);
					return;
				}
			}
		}
		using (TimeWarning.New("UpdateCursor", 0))
		{
			this.UpdateCursor(this.RegularCursor, this.RegularCursorPos);
		}
	}

	// Token: 0x06006B09 RID: 27401 RVA: 0x0026B0E0 File Offset: 0x002692E0
	private void UpdateCursor(Texture2D cursor, Vector2 offs)
	{
		if (this.current == cursor)
		{
			return;
		}
		this.current = cursor;
		Cursor.SetCursor(cursor, offs, CursorMode.Auto);
	}

	// Token: 0x06006B0A RID: 27402 RVA: 0x0026B100 File Offset: 0x00269300
	private GameObject CurrentlyHoveredItem()
	{
		global::FpStandaloneInputModule fpStandaloneInputModule = EventSystem.current.currentInputModule as global::FpStandaloneInputModule;
		if (fpStandaloneInputModule == null)
		{
			return null;
		}
		return fpStandaloneInputModule.CurrentData.pointerCurrentRaycast.gameObject;
	}

	// Token: 0x04005E6D RID: 24173
	public Texture2D RegularCursor;

	// Token: 0x04005E6E RID: 24174
	public Vector2 RegularCursorPos;

	// Token: 0x04005E6F RID: 24175
	public Texture2D HoverCursor;

	// Token: 0x04005E70 RID: 24176
	public Vector2 HoverCursorPos;

	// Token: 0x04005E71 RID: 24177
	private Texture2D current;
}
