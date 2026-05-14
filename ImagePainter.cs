using System;
using Painting;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

// Token: 0x020010BE RID: 4286
public class ImagePainter : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler, IBeginDragHandler, IEndDragHandler, IDragHandler, IInitializePotentialDragHandler
{
	// Token: 0x17000858 RID: 2136
	// (get) Token: 0x06006B3C RID: 27452 RVA: 0x0026B9D4 File Offset: 0x00269BD4
	public RectTransform rectTransform
	{
		get
		{
			return base.transform as RectTransform;
		}
	}

	// Token: 0x06006B3D RID: 27453 RVA: 0x0026B9E4 File Offset: 0x00269BE4
	public virtual void OnPointerDown(PointerEventData eventData)
	{
		if (eventData.button == PointerEventData.InputButton.Right)
		{
			return;
		}
		Vector2 position;
		RectTransformUtility.ScreenPointToLocalPointInRectangle(this.rectTransform, eventData.position, eventData.pressEventCamera, out position);
		this.DrawAt(position, eventData.button);
		this.pointerState[(int)eventData.button].isDown = true;
	}

	// Token: 0x06006B3E RID: 27454 RVA: 0x0026BA38 File Offset: 0x00269C38
	public virtual void OnPointerUp(PointerEventData eventData)
	{
		this.pointerState[(int)eventData.button].isDown = false;
	}

	// Token: 0x06006B3F RID: 27455 RVA: 0x0026BA50 File Offset: 0x00269C50
	public virtual void OnDrag(PointerEventData eventData)
	{
		if (eventData.button == PointerEventData.InputButton.Right)
		{
			if (this.redirectRightClick)
			{
				this.redirectRightClick.SendMessage("OnDrag", eventData);
			}
			return;
		}
		Vector2 position;
		RectTransformUtility.ScreenPointToLocalPointInRectangle(this.rectTransform, eventData.position, eventData.pressEventCamera, out position);
		this.DrawAt(position, eventData.button);
	}

	// Token: 0x06006B40 RID: 27456 RVA: 0x0026BAAC File Offset: 0x00269CAC
	public virtual void OnBeginDrag(PointerEventData eventData)
	{
		if (eventData.button == PointerEventData.InputButton.Right)
		{
			if (this.redirectRightClick)
			{
				this.redirectRightClick.SendMessage("OnBeginDrag", eventData);
			}
			return;
		}
	}

	// Token: 0x06006B41 RID: 27457 RVA: 0x0026BAD8 File Offset: 0x00269CD8
	public virtual void OnEndDrag(PointerEventData eventData)
	{
		if (eventData.button == PointerEventData.InputButton.Right)
		{
			if (this.redirectRightClick)
			{
				this.redirectRightClick.SendMessage("OnEndDrag", eventData);
			}
			return;
		}
	}

	// Token: 0x06006B42 RID: 27458 RVA: 0x0026BB04 File Offset: 0x00269D04
	public virtual void OnInitializePotentialDrag(PointerEventData eventData)
	{
		if (eventData.button == PointerEventData.InputButton.Right)
		{
			if (this.redirectRightClick)
			{
				this.redirectRightClick.SendMessage("OnInitializePotentialDrag", eventData);
			}
			return;
		}
	}

	// Token: 0x06006B43 RID: 27459 RVA: 0x0026BB30 File Offset: 0x00269D30
	private void DrawAt(Vector2 position, PointerEventData.InputButton button)
	{
		if (this.brush == null)
		{
			return;
		}
		global::ImagePainter.PointerState pointerState = this.pointerState[(int)button];
		Vector2 vector = this.rectTransform.Unpivot(position);
		if (pointerState.isDown)
		{
			Vector2 vector2 = pointerState.lastPos - vector;
			Vector2 normalized = vector2.normalized;
			for (float num = 0f; num < vector2.magnitude; num += Mathf.Max(this.brush.spacing, 1f) * Mathf.Max(this.spacingScale, 0.1f))
			{
				this.onDrawing.Invoke(vector + num * normalized, this.brush);
			}
			pointerState.lastPos = vector;
			return;
		}
		this.onDrawing.Invoke(vector, this.brush);
		pointerState.lastPos = vector;
	}

	// Token: 0x06006B44 RID: 27460 RVA: 0x0026BBF8 File Offset: 0x00269DF8
	private void Start()
	{
	}

	// Token: 0x06006B45 RID: 27461 RVA: 0x0026BBFC File Offset: 0x00269DFC
	public void UpdateBrush(Painting.Brush brush)
	{
		this.brush = brush;
	}

	// Token: 0x04005F43 RID: 24387
	public global::ImagePainter.OnDrawingEvent onDrawing = new global::ImagePainter.OnDrawingEvent();

	// Token: 0x04005F44 RID: 24388
	public MonoBehaviour redirectRightClick;

	// Token: 0x04005F45 RID: 24389
	[Tooltip("Spacing scale will depend on your texel size, tweak to what's right.")]
	public float spacingScale = 1f;

	// Token: 0x04005F46 RID: 24390
	internal Painting.Brush brush;

	// Token: 0x04005F47 RID: 24391
	internal global::ImagePainter.PointerState[] pointerState = new global::ImagePainter.PointerState[]
	{
		new global::ImagePainter.PointerState(),
		new global::ImagePainter.PointerState(),
		new global::ImagePainter.PointerState()
	};

	// Token: 0x020010BF RID: 4287
	[Serializable]
	public class OnDrawingEvent : UnityEvent<Vector2, Painting.Brush>
	{
	}

	// Token: 0x020010C0 RID: 4288
	internal class PointerState
	{
		// Token: 0x04005F48 RID: 24392
		public Vector2 lastPos;

		// Token: 0x04005F49 RID: 24393
		public bool isDown;
	}
}
