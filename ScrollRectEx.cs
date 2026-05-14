using System;
using Rust;
using UnityEngine.Events;
using UnityEngine.EventSystems;

namespace UnityEngine.UI
{
	// Token: 0x020014F5 RID: 5365
	[RequireComponent(typeof(RectTransform))]
	[AddComponentMenu("UI/Scroll Rect Ex", 37)]
	[SelectionBase]
	[ExecuteInEditMode]
	public class ScrollRectEx : UIBehaviour, IInitializePotentialDragHandler, IEventSystemHandler, IBeginDragHandler, IEndDragHandler, IDragHandler, IScrollHandler, ICanvasElement, ILayoutGroup, ILayoutController
	{
		// Token: 0x170009A2 RID: 2466
		// (get) Token: 0x06007851 RID: 30801 RVA: 0x002A4F08 File Offset: 0x002A3108
		// (set) Token: 0x06007852 RID: 30802 RVA: 0x002A4F10 File Offset: 0x002A3110
		public RectTransform content
		{
			get
			{
				return this.m_Content;
			}
			set
			{
				this.m_Content = value;
			}
		}

		// Token: 0x170009A3 RID: 2467
		// (get) Token: 0x06007853 RID: 30803 RVA: 0x002A4F1C File Offset: 0x002A311C
		// (set) Token: 0x06007854 RID: 30804 RVA: 0x002A4F24 File Offset: 0x002A3124
		public bool horizontal
		{
			get
			{
				return this.m_Horizontal;
			}
			set
			{
				this.m_Horizontal = value;
			}
		}

		// Token: 0x170009A4 RID: 2468
		// (get) Token: 0x06007855 RID: 30805 RVA: 0x002A4F30 File Offset: 0x002A3130
		// (set) Token: 0x06007856 RID: 30806 RVA: 0x002A4F38 File Offset: 0x002A3138
		public bool vertical
		{
			get
			{
				return this.m_Vertical;
			}
			set
			{
				this.m_Vertical = value;
			}
		}

		// Token: 0x170009A5 RID: 2469
		// (get) Token: 0x06007857 RID: 30807 RVA: 0x002A4F44 File Offset: 0x002A3144
		// (set) Token: 0x06007858 RID: 30808 RVA: 0x002A4F4C File Offset: 0x002A314C
		public ScrollRectEx.MovementType movementType
		{
			get
			{
				return this.m_MovementType;
			}
			set
			{
				this.m_MovementType = value;
			}
		}

		// Token: 0x170009A6 RID: 2470
		// (get) Token: 0x06007859 RID: 30809 RVA: 0x002A4F58 File Offset: 0x002A3158
		// (set) Token: 0x0600785A RID: 30810 RVA: 0x002A4F60 File Offset: 0x002A3160
		public float elasticity
		{
			get
			{
				return this.m_Elasticity;
			}
			set
			{
				this.m_Elasticity = value;
			}
		}

		// Token: 0x170009A7 RID: 2471
		// (get) Token: 0x0600785B RID: 30811 RVA: 0x002A4F6C File Offset: 0x002A316C
		// (set) Token: 0x0600785C RID: 30812 RVA: 0x002A4F74 File Offset: 0x002A3174
		public bool inertia
		{
			get
			{
				return this.m_Inertia;
			}
			set
			{
				this.m_Inertia = value;
			}
		}

		// Token: 0x170009A8 RID: 2472
		// (get) Token: 0x0600785D RID: 30813 RVA: 0x002A4F80 File Offset: 0x002A3180
		// (set) Token: 0x0600785E RID: 30814 RVA: 0x002A4F88 File Offset: 0x002A3188
		public float decelerationRate
		{
			get
			{
				return this.m_DecelerationRate;
			}
			set
			{
				this.m_DecelerationRate = value;
			}
		}

		// Token: 0x170009A9 RID: 2473
		// (get) Token: 0x0600785F RID: 30815 RVA: 0x002A4F94 File Offset: 0x002A3194
		// (set) Token: 0x06007860 RID: 30816 RVA: 0x002A4F9C File Offset: 0x002A319C
		public float scrollSensitivity
		{
			get
			{
				return this.m_ScrollSensitivity;
			}
			set
			{
				this.m_ScrollSensitivity = value;
			}
		}

		// Token: 0x170009AA RID: 2474
		// (get) Token: 0x06007861 RID: 30817 RVA: 0x002A4FA8 File Offset: 0x002A31A8
		// (set) Token: 0x06007862 RID: 30818 RVA: 0x002A4FB0 File Offset: 0x002A31B0
		public RectTransform viewport
		{
			get
			{
				return this.m_Viewport;
			}
			set
			{
				this.m_Viewport = value;
				this.SetDirtyCaching();
			}
		}

		// Token: 0x170009AB RID: 2475
		// (get) Token: 0x06007863 RID: 30819 RVA: 0x002A4FC0 File Offset: 0x002A31C0
		// (set) Token: 0x06007864 RID: 30820 RVA: 0x002A4FC8 File Offset: 0x002A31C8
		public Scrollbar horizontalScrollbar
		{
			get
			{
				return this.m_HorizontalScrollbar;
			}
			set
			{
				if (this.m_HorizontalScrollbar)
				{
					this.m_HorizontalScrollbar.onValueChanged.RemoveListener(new UnityAction<float>(this.SetHorizontalNormalizedPosition));
				}
				this.m_HorizontalScrollbar = value;
				if (this.m_HorizontalScrollbar)
				{
					this.m_HorizontalScrollbar.onValueChanged.AddListener(new UnityAction<float>(this.SetHorizontalNormalizedPosition));
				}
				this.SetDirtyCaching();
			}
		}

		// Token: 0x170009AC RID: 2476
		// (get) Token: 0x06007865 RID: 30821 RVA: 0x002A5034 File Offset: 0x002A3234
		// (set) Token: 0x06007866 RID: 30822 RVA: 0x002A503C File Offset: 0x002A323C
		public Scrollbar verticalScrollbar
		{
			get
			{
				return this.m_VerticalScrollbar;
			}
			set
			{
				if (this.m_VerticalScrollbar)
				{
					this.m_VerticalScrollbar.onValueChanged.RemoveListener(new UnityAction<float>(this.SetVerticalNormalizedPosition));
				}
				this.m_VerticalScrollbar = value;
				if (this.m_VerticalScrollbar)
				{
					this.m_VerticalScrollbar.onValueChanged.AddListener(new UnityAction<float>(this.SetVerticalNormalizedPosition));
				}
				this.SetDirtyCaching();
			}
		}

		// Token: 0x170009AD RID: 2477
		// (get) Token: 0x06007867 RID: 30823 RVA: 0x002A50A8 File Offset: 0x002A32A8
		// (set) Token: 0x06007868 RID: 30824 RVA: 0x002A50B0 File Offset: 0x002A32B0
		public ScrollRectEx.ScrollbarVisibility horizontalScrollbarVisibility
		{
			get
			{
				return this.m_HorizontalScrollbarVisibility;
			}
			set
			{
				this.m_HorizontalScrollbarVisibility = value;
				this.SetDirtyCaching();
			}
		}

		// Token: 0x170009AE RID: 2478
		// (get) Token: 0x06007869 RID: 30825 RVA: 0x002A50C0 File Offset: 0x002A32C0
		// (set) Token: 0x0600786A RID: 30826 RVA: 0x002A50C8 File Offset: 0x002A32C8
		public ScrollRectEx.ScrollbarVisibility verticalScrollbarVisibility
		{
			get
			{
				return this.m_VerticalScrollbarVisibility;
			}
			set
			{
				this.m_VerticalScrollbarVisibility = value;
				this.SetDirtyCaching();
			}
		}

		// Token: 0x170009AF RID: 2479
		// (get) Token: 0x0600786B RID: 30827 RVA: 0x002A50D8 File Offset: 0x002A32D8
		// (set) Token: 0x0600786C RID: 30828 RVA: 0x002A50E0 File Offset: 0x002A32E0
		public float horizontalScrollbarSpacing
		{
			get
			{
				return this.m_HorizontalScrollbarSpacing;
			}
			set
			{
				this.m_HorizontalScrollbarSpacing = value;
				this.SetDirty();
			}
		}

		// Token: 0x170009B0 RID: 2480
		// (get) Token: 0x0600786D RID: 30829 RVA: 0x002A50F0 File Offset: 0x002A32F0
		// (set) Token: 0x0600786E RID: 30830 RVA: 0x002A50F8 File Offset: 0x002A32F8
		public float verticalScrollbarSpacing
		{
			get
			{
				return this.m_VerticalScrollbarSpacing;
			}
			set
			{
				this.m_VerticalScrollbarSpacing = value;
				this.SetDirty();
			}
		}

		// Token: 0x170009B1 RID: 2481
		// (get) Token: 0x0600786F RID: 30831 RVA: 0x002A5108 File Offset: 0x002A3308
		// (set) Token: 0x06007870 RID: 30832 RVA: 0x002A5110 File Offset: 0x002A3310
		public ScrollRectEx.ScrollRectEvent onValueChanged
		{
			get
			{
				return this.m_OnValueChanged;
			}
			set
			{
				this.m_OnValueChanged = value;
			}
		}

		// Token: 0x170009B2 RID: 2482
		// (get) Token: 0x06007871 RID: 30833 RVA: 0x002A511C File Offset: 0x002A331C
		protected RectTransform viewRect
		{
			get
			{
				if (this.m_ViewRect == null)
				{
					this.m_ViewRect = this.m_Viewport;
				}
				if (this.m_ViewRect == null)
				{
					this.m_ViewRect = (RectTransform)base.transform;
				}
				return this.m_ViewRect;
			}
		}

		// Token: 0x170009B3 RID: 2483
		// (get) Token: 0x06007872 RID: 30834 RVA: 0x002A5168 File Offset: 0x002A3368
		// (set) Token: 0x06007873 RID: 30835 RVA: 0x002A5170 File Offset: 0x002A3370
		public Vector2 velocity
		{
			get
			{
				return this.m_Velocity;
			}
			set
			{
				this.m_Velocity = value;
			}
		}

		// Token: 0x170009B4 RID: 2484
		// (get) Token: 0x06007874 RID: 30836 RVA: 0x002A517C File Offset: 0x002A337C
		private RectTransform rectTransform
		{
			get
			{
				if (this.m_Rect == null)
				{
					this.m_Rect = base.GetComponent<RectTransform>();
				}
				return this.m_Rect;
			}
		}

		// Token: 0x06007875 RID: 30837 RVA: 0x002A51A0 File Offset: 0x002A33A0
		protected ScrollRectEx()
		{
		}

		// Token: 0x06007876 RID: 30838 RVA: 0x002A5228 File Offset: 0x002A3428
		public virtual void Rebuild(CanvasUpdate executing)
		{
			if (executing == CanvasUpdate.Prelayout)
			{
				this.UpdateCachedData();
			}
			if (executing == CanvasUpdate.PostLayout)
			{
				this.UpdateBounds();
				this.UpdateScrollbars(Vector2.zero);
				this.UpdatePrevData();
				this.m_HasRebuiltLayout = true;
			}
		}

		// Token: 0x06007877 RID: 30839 RVA: 0x002A5258 File Offset: 0x002A3458
		private void UpdateCachedData()
		{
			Transform transform = base.transform;
			this.m_HorizontalScrollbarRect = ((this.m_HorizontalScrollbar == null) ? null : (this.m_HorizontalScrollbar.transform as RectTransform));
			this.m_VerticalScrollbarRect = ((this.m_VerticalScrollbar == null) ? null : (this.m_VerticalScrollbar.transform as RectTransform));
			bool flag = this.viewRect.parent == transform;
			bool flag2 = !this.m_HorizontalScrollbarRect || this.m_HorizontalScrollbarRect.parent == transform;
			bool flag3 = !this.m_VerticalScrollbarRect || this.m_VerticalScrollbarRect.parent == transform;
			bool flag4 = flag && flag2 && flag3;
			this.m_HSliderExpand = (flag4 && this.m_HorizontalScrollbarRect && this.horizontalScrollbarVisibility == ScrollRectEx.ScrollbarVisibility.AutoHideAndExpandViewport);
			this.m_VSliderExpand = (flag4 && this.m_VerticalScrollbarRect && this.verticalScrollbarVisibility == ScrollRectEx.ScrollbarVisibility.AutoHideAndExpandViewport);
			this.m_HSliderHeight = ((this.m_HorizontalScrollbarRect == null) ? 0f : this.m_HorizontalScrollbarRect.rect.height);
			this.m_VSliderWidth = ((this.m_VerticalScrollbarRect == null) ? 0f : this.m_VerticalScrollbarRect.rect.width);
		}

		// Token: 0x06007878 RID: 30840 RVA: 0x002A53B8 File Offset: 0x002A35B8
		protected override void OnEnable()
		{
			base.OnEnable();
			if (this.m_HorizontalScrollbar)
			{
				this.m_HorizontalScrollbar.onValueChanged.AddListener(new UnityAction<float>(this.SetHorizontalNormalizedPosition));
			}
			if (this.m_VerticalScrollbar)
			{
				this.m_VerticalScrollbar.onValueChanged.AddListener(new UnityAction<float>(this.SetVerticalNormalizedPosition));
			}
			CanvasUpdateRegistry.RegisterCanvasElementForLayoutRebuild(this);
		}

		// Token: 0x06007879 RID: 30841 RVA: 0x002A5424 File Offset: 0x002A3624
		protected override void OnDisable()
		{
			if (Application.isQuitting)
			{
				return;
			}
			CanvasUpdateRegistry.UnRegisterCanvasElementForRebuild(this);
			if (this.m_HorizontalScrollbar)
			{
				this.m_HorizontalScrollbar.onValueChanged.RemoveListener(new UnityAction<float>(this.SetHorizontalNormalizedPosition));
			}
			if (this.m_VerticalScrollbar)
			{
				this.m_VerticalScrollbar.onValueChanged.RemoveListener(new UnityAction<float>(this.SetVerticalNormalizedPosition));
			}
			this.m_HasRebuiltLayout = false;
			this.m_Tracker.Clear();
			LayoutRebuilder.MarkLayoutForRebuild(this.rectTransform);
			base.OnDisable();
		}

		// Token: 0x0600787A RID: 30842 RVA: 0x002A54B4 File Offset: 0x002A36B4
		public override bool IsActive()
		{
			return base.IsActive() && this.m_Content != null;
		}

		// Token: 0x0600787B RID: 30843 RVA: 0x002A54CC File Offset: 0x002A36CC
		private void EnsureLayoutHasRebuilt()
		{
			if (!this.m_HasRebuiltLayout && !CanvasUpdateRegistry.IsRebuildingLayout())
			{
				Canvas.ForceUpdateCanvases();
			}
		}

		// Token: 0x0600787C RID: 30844 RVA: 0x002A54E4 File Offset: 0x002A36E4
		public virtual void StopMovement()
		{
			this.m_Velocity = Vector2.zero;
		}

		// Token: 0x0600787D RID: 30845 RVA: 0x002A54F4 File Offset: 0x002A36F4
		public virtual void OnScroll(PointerEventData data)
		{
			if (!this.IsActive())
			{
				return;
			}
			this.EnsureLayoutHasRebuilt();
			this.UpdateBounds();
			Vector2 scrollDelta = data.scrollDelta;
			scrollDelta.y *= -1f;
			if (this.vertical && !this.horizontal)
			{
				if (Mathf.Abs(scrollDelta.x) > Mathf.Abs(scrollDelta.y))
				{
					scrollDelta.y = scrollDelta.x;
				}
				scrollDelta.x = 0f;
			}
			if (this.horizontal && !this.vertical)
			{
				if (Mathf.Abs(scrollDelta.y) > Mathf.Abs(scrollDelta.x))
				{
					scrollDelta.x = scrollDelta.y;
				}
				scrollDelta.y = 0f;
			}
			Vector2 vector = this.m_Content.anchoredPosition;
			vector += scrollDelta * this.m_ScrollSensitivity;
			if (this.m_MovementType == ScrollRectEx.MovementType.Clamped)
			{
				vector += this.CalculateOffset(vector - this.m_Content.anchoredPosition);
			}
			this.SetContentAnchoredPosition(vector);
			this.UpdateBounds();
		}

		// Token: 0x0600787E RID: 30846 RVA: 0x002A5604 File Offset: 0x002A3804
		public virtual void OnInitializePotentialDrag(PointerEventData eventData)
		{
			if (eventData.button != this.scrollButton && eventData.button != this.altScrollButton)
			{
				return;
			}
			this.m_Velocity = Vector2.zero;
		}

		// Token: 0x0600787F RID: 30847 RVA: 0x002A5630 File Offset: 0x002A3830
		public virtual void OnBeginDrag(PointerEventData eventData)
		{
			if (eventData.button != this.scrollButton && eventData.button != this.altScrollButton)
			{
				return;
			}
			if (!this.IsActive())
			{
				return;
			}
			this.UpdateBounds();
			this.m_PointerStartLocalCursor = Vector2.zero;
			RectTransformUtility.ScreenPointToLocalPointInRectangle(this.viewRect, eventData.position, eventData.pressEventCamera, out this.m_PointerStartLocalCursor);
			this.m_ContentStartPosition = this.m_Content.anchoredPosition;
			this.m_Dragging = true;
		}

		// Token: 0x06007880 RID: 30848 RVA: 0x002A56AC File Offset: 0x002A38AC
		public virtual void OnEndDrag(PointerEventData eventData)
		{
			if (eventData.button != this.scrollButton && eventData.button != this.altScrollButton)
			{
				return;
			}
			this.m_Dragging = false;
		}

		// Token: 0x06007881 RID: 30849 RVA: 0x002A56D4 File Offset: 0x002A38D4
		public virtual void OnDrag(PointerEventData eventData)
		{
			if (eventData.button != this.scrollButton && eventData.button != this.altScrollButton)
			{
				return;
			}
			if (!this.IsActive())
			{
				return;
			}
			Vector2 a;
			if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(this.viewRect, eventData.position, eventData.pressEventCamera, out a))
			{
				return;
			}
			this.UpdateBounds();
			Vector2 b = a - this.m_PointerStartLocalCursor;
			Vector2 vector = this.m_ContentStartPosition + b;
			Vector2 vector2 = this.CalculateOffset(vector - this.m_Content.anchoredPosition);
			vector += vector2;
			if (this.m_MovementType == ScrollRectEx.MovementType.Elastic)
			{
				if (vector2.x != 0f)
				{
					vector.x -= ScrollRectEx.RubberDelta(vector2.x, this.m_ViewBounds.size.x);
				}
				if (vector2.y != 0f)
				{
					vector.y -= ScrollRectEx.RubberDelta(vector2.y, this.m_ViewBounds.size.y);
				}
			}
			this.SetContentAnchoredPosition(vector);
		}

		// Token: 0x06007882 RID: 30850 RVA: 0x002A57E0 File Offset: 0x002A39E0
		protected virtual void SetContentAnchoredPosition(Vector2 position)
		{
			if (!this.m_Horizontal)
			{
				position.x = this.m_Content.anchoredPosition.x;
			}
			if (!this.m_Vertical)
			{
				position.y = this.m_Content.anchoredPosition.y;
			}
			if (position != this.m_Content.anchoredPosition)
			{
				this.m_Content.anchoredPosition = position;
				this.UpdateBounds();
			}
		}

		// Token: 0x06007883 RID: 30851 RVA: 0x002A5850 File Offset: 0x002A3A50
		protected virtual void LateUpdate()
		{
			if (!this.m_Content)
			{
				return;
			}
			this.EnsureLayoutHasRebuilt();
			this.UpdateScrollbarVisibility();
			this.UpdateBounds();
			float unscaledDeltaTime = Time.unscaledDeltaTime;
			Vector2 vector = this.CalculateOffset(Vector2.zero);
			if (!this.m_Dragging && (vector != Vector2.zero || this.m_Velocity != Vector2.zero))
			{
				Vector2 vector2 = this.m_Content.anchoredPosition;
				for (int i = 0; i < 2; i++)
				{
					if (this.m_MovementType == ScrollRectEx.MovementType.Elastic && vector[i] != 0f)
					{
						float value = this.m_Velocity[i];
						vector2[i] = Mathf.SmoothDamp(this.m_Content.anchoredPosition[i], this.m_Content.anchoredPosition[i] + vector[i], ref value, this.m_Elasticity, float.PositiveInfinity, unscaledDeltaTime);
						this.m_Velocity[i] = value;
					}
					else if (this.m_Inertia)
					{
						ref Vector2 ptr = ref this.m_Velocity;
						int index = i;
						ptr[index] *= Mathf.Pow(this.m_DecelerationRate, unscaledDeltaTime);
						if (Mathf.Abs(this.m_Velocity[i]) < 1f)
						{
							this.m_Velocity[i] = 0f;
						}
						ptr = ref vector2;
						index = i;
						ptr[index] += this.m_Velocity[i] * unscaledDeltaTime;
					}
					else
					{
						this.m_Velocity[i] = 0f;
					}
				}
				if (this.m_Velocity != Vector2.zero)
				{
					if (this.m_MovementType == ScrollRectEx.MovementType.Clamped)
					{
						vector = this.CalculateOffset(vector2 - this.m_Content.anchoredPosition);
						vector2 += vector;
					}
					this.SetContentAnchoredPosition(vector2);
				}
			}
			if (this.m_Dragging && this.m_Inertia)
			{
				Vector3 b = (this.m_Content.anchoredPosition - this.m_PrevPosition) / unscaledDeltaTime;
				this.m_Velocity = Vector3.Lerp(this.m_Velocity, b, unscaledDeltaTime * 10f);
			}
			if (this.m_ViewBounds != this.m_PrevViewBounds || this.m_ContentBounds != this.m_PrevContentBounds || this.m_Content.anchoredPosition != this.m_PrevPosition)
			{
				this.UpdateScrollbars(vector);
				this.m_OnValueChanged.Invoke(this.normalizedPosition);
				this.UpdatePrevData();
			}
		}

		// Token: 0x06007884 RID: 30852 RVA: 0x002A5AEC File Offset: 0x002A3CEC
		private void UpdatePrevData()
		{
			if (this.m_Content == null)
			{
				this.m_PrevPosition = Vector2.zero;
			}
			else
			{
				this.m_PrevPosition = this.m_Content.anchoredPosition;
			}
			this.m_PrevViewBounds = this.m_ViewBounds;
			this.m_PrevContentBounds = this.m_ContentBounds;
		}

		// Token: 0x06007885 RID: 30853 RVA: 0x002A5B40 File Offset: 0x002A3D40
		private void UpdateScrollbars(Vector2 offset)
		{
			if (this.m_HorizontalScrollbar)
			{
				if (this.m_ContentBounds.size.x > 0f)
				{
					this.m_HorizontalScrollbar.size = Mathf.Clamp01((this.m_ViewBounds.size.x - Mathf.Abs(offset.x)) / this.m_ContentBounds.size.x);
				}
				else
				{
					this.m_HorizontalScrollbar.size = 1f;
				}
				this.m_HorizontalScrollbar.value = this.horizontalNormalizedPosition;
			}
			if (this.m_VerticalScrollbar)
			{
				if (this.m_ContentBounds.size.y > 0f)
				{
					this.m_VerticalScrollbar.size = Mathf.Clamp01((this.m_ViewBounds.size.y - Mathf.Abs(offset.y)) / this.m_ContentBounds.size.y);
				}
				else
				{
					this.m_VerticalScrollbar.size = 1f;
				}
				this.m_VerticalScrollbar.value = this.verticalNormalizedPosition;
			}
		}

		// Token: 0x170009B5 RID: 2485
		// (get) Token: 0x06007886 RID: 30854 RVA: 0x002A5C58 File Offset: 0x002A3E58
		// (set) Token: 0x06007887 RID: 30855 RVA: 0x002A5C6C File Offset: 0x002A3E6C
		public Vector2 normalizedPosition
		{
			get
			{
				return new Vector2(this.horizontalNormalizedPosition, this.verticalNormalizedPosition);
			}
			set
			{
				this.SetNormalizedPosition(value.x, 0);
				this.SetNormalizedPosition(value.y, 1);
			}
		}

		// Token: 0x170009B6 RID: 2486
		// (get) Token: 0x06007888 RID: 30856 RVA: 0x002A5C88 File Offset: 0x002A3E88
		// (set) Token: 0x06007889 RID: 30857 RVA: 0x002A5D28 File Offset: 0x002A3F28
		public float horizontalNormalizedPosition
		{
			get
			{
				this.UpdateBounds();
				if (this.m_ContentBounds.size.x <= this.m_ViewBounds.size.x)
				{
					return (float)((this.m_ViewBounds.min.x > this.m_ContentBounds.min.x) ? 1 : 0);
				}
				return (this.m_ViewBounds.min.x - this.m_ContentBounds.min.x) / (this.m_ContentBounds.size.x - this.m_ViewBounds.size.x);
			}
			set
			{
				this.SetNormalizedPosition(value, 0);
			}
		}

		// Token: 0x170009B7 RID: 2487
		// (get) Token: 0x0600788A RID: 30858 RVA: 0x002A5D34 File Offset: 0x002A3F34
		// (set) Token: 0x0600788B RID: 30859 RVA: 0x002A5DD4 File Offset: 0x002A3FD4
		public float verticalNormalizedPosition
		{
			get
			{
				this.UpdateBounds();
				if (this.m_ContentBounds.size.y <= this.m_ViewBounds.size.y)
				{
					return (float)((this.m_ViewBounds.min.y > this.m_ContentBounds.min.y) ? 1 : 0);
				}
				return (this.m_ViewBounds.min.y - this.m_ContentBounds.min.y) / (this.m_ContentBounds.size.y - this.m_ViewBounds.size.y);
			}
			set
			{
				this.SetNormalizedPosition(value, 1);
			}
		}

		// Token: 0x0600788C RID: 30860 RVA: 0x002A5DE0 File Offset: 0x002A3FE0
		private void SetHorizontalNormalizedPosition(float value)
		{
			this.SetNormalizedPosition(value, 0);
		}

		// Token: 0x0600788D RID: 30861 RVA: 0x002A5DEC File Offset: 0x002A3FEC
		private void SetVerticalNormalizedPosition(float value)
		{
			this.SetNormalizedPosition(value, 1);
		}

		// Token: 0x0600788E RID: 30862 RVA: 0x002A5DF8 File Offset: 0x002A3FF8
		private void SetNormalizedPosition(float value, int axis)
		{
			this.EnsureLayoutHasRebuilt();
			this.UpdateBounds();
			float num = this.m_ContentBounds.size[axis] - this.m_ViewBounds.size[axis];
			float num2 = this.m_ViewBounds.min[axis] - value * num;
			float num3 = this.m_Content.localPosition[axis] + num2 - this.m_ContentBounds.min[axis];
			Vector3 localPosition = this.m_Content.localPosition;
			if (Mathf.Abs(localPosition[axis] - num3) > 0.01f)
			{
				localPosition[axis] = num3;
				this.m_Content.localPosition = localPosition;
				this.m_Velocity[axis] = 0f;
				this.UpdateBounds();
			}
		}

		// Token: 0x0600788F RID: 30863 RVA: 0x002A5ED4 File Offset: 0x002A40D4
		private static float RubberDelta(float overStretching, float viewSize)
		{
			return (1f - 1f / (Mathf.Abs(overStretching) * 0.55f / viewSize + 1f)) * viewSize * Mathf.Sign(overStretching);
		}

		// Token: 0x06007890 RID: 30864 RVA: 0x002A5F00 File Offset: 0x002A4100
		protected override void OnRectTransformDimensionsChange()
		{
			this.SetDirty();
		}

		// Token: 0x170009B8 RID: 2488
		// (get) Token: 0x06007891 RID: 30865 RVA: 0x002A5F08 File Offset: 0x002A4108
		private bool hScrollingNeeded
		{
			get
			{
				return !Application.isPlaying || this.m_ContentBounds.size.x > this.m_ViewBounds.size.x + 0.01f;
			}
		}

		// Token: 0x170009B9 RID: 2489
		// (get) Token: 0x06007892 RID: 30866 RVA: 0x002A5F3C File Offset: 0x002A413C
		private bool vScrollingNeeded
		{
			get
			{
				return !Application.isPlaying || this.m_ContentBounds.size.y > this.m_ViewBounds.size.y + 0.01f;
			}
		}

		// Token: 0x06007893 RID: 30867 RVA: 0x002A5F70 File Offset: 0x002A4170
		public virtual void SetLayoutHorizontal()
		{
			this.m_Tracker.Clear();
			if (this.m_HSliderExpand || this.m_VSliderExpand)
			{
				this.m_Tracker.Add(this, this.viewRect, DrivenTransformProperties.AnchoredPositionX | DrivenTransformProperties.AnchoredPositionY | DrivenTransformProperties.AnchorMinX | DrivenTransformProperties.AnchorMinY | DrivenTransformProperties.AnchorMaxX | DrivenTransformProperties.AnchorMaxY | DrivenTransformProperties.SizeDeltaX | DrivenTransformProperties.SizeDeltaY);
				this.viewRect.anchorMin = Vector2.zero;
				this.viewRect.anchorMax = Vector2.one;
				this.viewRect.sizeDelta = Vector2.zero;
				this.viewRect.anchoredPosition = Vector2.zero;
				LayoutRebuilder.ForceRebuildLayoutImmediate(this.content);
				this.m_ViewBounds = new Bounds(this.viewRect.rect.center, this.viewRect.rect.size);
				this.m_ContentBounds = this.GetBounds();
			}
			if (this.m_VSliderExpand && this.vScrollingNeeded)
			{
				this.viewRect.sizeDelta = new Vector2(-(this.m_VSliderWidth + this.m_VerticalScrollbarSpacing), this.viewRect.sizeDelta.y);
				LayoutRebuilder.ForceRebuildLayoutImmediate(this.content);
				this.m_ViewBounds = new Bounds(this.viewRect.rect.center, this.viewRect.rect.size);
				this.m_ContentBounds = this.GetBounds();
			}
			if (this.m_HSliderExpand && this.hScrollingNeeded)
			{
				this.viewRect.sizeDelta = new Vector2(this.viewRect.sizeDelta.x, -(this.m_HSliderHeight + this.m_HorizontalScrollbarSpacing));
				this.m_ViewBounds = new Bounds(this.viewRect.rect.center, this.viewRect.rect.size);
				this.m_ContentBounds = this.GetBounds();
			}
			if (this.m_VSliderExpand && this.vScrollingNeeded && this.viewRect.sizeDelta.x == 0f && this.viewRect.sizeDelta.y < 0f)
			{
				this.viewRect.sizeDelta = new Vector2(-(this.m_VSliderWidth + this.m_VerticalScrollbarSpacing), this.viewRect.sizeDelta.y);
			}
		}

		// Token: 0x06007894 RID: 30868 RVA: 0x002A61CC File Offset: 0x002A43CC
		public virtual void SetLayoutVertical()
		{
			this.UpdateScrollbarLayout();
			this.m_ViewBounds = new Bounds(this.viewRect.rect.center, this.viewRect.rect.size);
			this.m_ContentBounds = this.GetBounds();
		}

		// Token: 0x06007895 RID: 30869 RVA: 0x002A6228 File Offset: 0x002A4428
		private void UpdateScrollbarVisibility()
		{
			if (this.m_VerticalScrollbar && this.m_VerticalScrollbarVisibility != ScrollRectEx.ScrollbarVisibility.Permanent && this.m_VerticalScrollbar.gameObject.activeSelf != this.vScrollingNeeded)
			{
				this.m_VerticalScrollbar.gameObject.SetActive(this.vScrollingNeeded);
			}
			if (this.m_HorizontalScrollbar && this.m_HorizontalScrollbarVisibility != ScrollRectEx.ScrollbarVisibility.Permanent && this.m_HorizontalScrollbar.gameObject.activeSelf != this.hScrollingNeeded)
			{
				this.m_HorizontalScrollbar.gameObject.SetActive(this.hScrollingNeeded);
			}
		}

		// Token: 0x06007896 RID: 30870 RVA: 0x002A62BC File Offset: 0x002A44BC
		private void UpdateScrollbarLayout()
		{
			if (this.m_VSliderExpand && this.m_HorizontalScrollbar)
			{
				this.m_Tracker.Add(this, this.m_HorizontalScrollbarRect, DrivenTransformProperties.AnchoredPositionX | DrivenTransformProperties.AnchorMinX | DrivenTransformProperties.AnchorMaxX | DrivenTransformProperties.SizeDeltaX);
				this.m_HorizontalScrollbarRect.anchorMin = new Vector2(0f, this.m_HorizontalScrollbarRect.anchorMin.y);
				this.m_HorizontalScrollbarRect.anchorMax = new Vector2(1f, this.m_HorizontalScrollbarRect.anchorMax.y);
				this.m_HorizontalScrollbarRect.anchoredPosition = new Vector2(0f, this.m_HorizontalScrollbarRect.anchoredPosition.y);
				if (this.vScrollingNeeded)
				{
					this.m_HorizontalScrollbarRect.sizeDelta = new Vector2(-(this.m_VSliderWidth + this.m_VerticalScrollbarSpacing), this.m_HorizontalScrollbarRect.sizeDelta.y);
				}
				else
				{
					this.m_HorizontalScrollbarRect.sizeDelta = new Vector2(0f, this.m_HorizontalScrollbarRect.sizeDelta.y);
				}
			}
			if (this.m_HSliderExpand && this.m_VerticalScrollbar)
			{
				this.m_Tracker.Add(this, this.m_VerticalScrollbarRect, DrivenTransformProperties.AnchoredPositionY | DrivenTransformProperties.AnchorMinY | DrivenTransformProperties.AnchorMaxY | DrivenTransformProperties.SizeDeltaY);
				this.m_VerticalScrollbarRect.anchorMin = new Vector2(this.m_VerticalScrollbarRect.anchorMin.x, 0f);
				this.m_VerticalScrollbarRect.anchorMax = new Vector2(this.m_VerticalScrollbarRect.anchorMax.x, 1f);
				this.m_VerticalScrollbarRect.anchoredPosition = new Vector2(this.m_VerticalScrollbarRect.anchoredPosition.x, 0f);
				if (this.hScrollingNeeded)
				{
					this.m_VerticalScrollbarRect.sizeDelta = new Vector2(this.m_VerticalScrollbarRect.sizeDelta.x, -(this.m_HSliderHeight + this.m_HorizontalScrollbarSpacing));
					return;
				}
				this.m_VerticalScrollbarRect.sizeDelta = new Vector2(this.m_VerticalScrollbarRect.sizeDelta.x, 0f);
			}
		}

		// Token: 0x06007897 RID: 30871 RVA: 0x002A64C4 File Offset: 0x002A46C4
		private void UpdateBounds()
		{
			this.m_ViewBounds = new Bounds(this.viewRect.rect.center, this.viewRect.rect.size);
			this.m_ContentBounds = this.GetBounds();
			if (this.m_Content == null)
			{
				return;
			}
			Vector3 size = this.m_ContentBounds.size;
			Vector3 center = this.m_ContentBounds.center;
			Vector3 vector = this.m_ViewBounds.size - size;
			if (vector.x > 0f)
			{
				center.x -= vector.x * (this.m_Content.pivot.x - 0.5f);
				size.x = this.m_ViewBounds.size.x;
			}
			if (vector.y > 0f)
			{
				center.y -= vector.y * (this.m_Content.pivot.y - 0.5f);
				size.y = this.m_ViewBounds.size.y;
			}
			this.m_ContentBounds.size = size;
			this.m_ContentBounds.center = center;
		}

		// Token: 0x06007898 RID: 30872 RVA: 0x002A6604 File Offset: 0x002A4804
		private Bounds GetBounds()
		{
			if (this.m_Content == null)
			{
				return default(Bounds);
			}
			Vector3 vector = new Vector3(float.MaxValue, float.MaxValue, float.MaxValue);
			Vector3 vector2 = new Vector3(float.MinValue, float.MinValue, float.MinValue);
			Matrix4x4 worldToLocalMatrix = this.viewRect.worldToLocalMatrix;
			this.m_Content.GetWorldCorners(this.m_Corners);
			for (int i = 0; i < 4; i++)
			{
				Vector3 lhs = worldToLocalMatrix.MultiplyPoint3x4(this.m_Corners[i]);
				vector = Vector3.Min(lhs, vector);
				vector2 = Vector3.Max(lhs, vector2);
			}
			Bounds result = new Bounds(vector, Vector3.zero);
			result.Encapsulate(vector2);
			return result;
		}

		// Token: 0x06007899 RID: 30873 RVA: 0x002A66BC File Offset: 0x002A48BC
		private Vector2 CalculateOffset(Vector2 delta)
		{
			Vector2 zero = Vector2.zero;
			if (this.m_MovementType == ScrollRectEx.MovementType.Unrestricted)
			{
				return zero;
			}
			Vector2 vector = this.m_ContentBounds.min;
			Vector2 vector2 = this.m_ContentBounds.max;
			if (this.m_Horizontal)
			{
				vector.x += delta.x;
				vector2.x += delta.x;
				if (vector.x > this.m_ViewBounds.min.x)
				{
					zero.x = this.m_ViewBounds.min.x - vector.x;
				}
				else if (vector2.x < this.m_ViewBounds.max.x)
				{
					zero.x = this.m_ViewBounds.max.x - vector2.x;
				}
			}
			if (this.m_Vertical)
			{
				vector.y += delta.y;
				vector2.y += delta.y;
				if (vector2.y < this.m_ViewBounds.max.y)
				{
					zero.y = this.m_ViewBounds.max.y - vector2.y;
				}
				else if (vector.y > this.m_ViewBounds.min.y)
				{
					zero.y = this.m_ViewBounds.min.y - vector.y;
				}
			}
			return zero;
		}

		// Token: 0x0600789A RID: 30874 RVA: 0x002A6834 File Offset: 0x002A4A34
		protected void SetDirty()
		{
			if (!this.IsActive())
			{
				return;
			}
			LayoutRebuilder.MarkLayoutForRebuild(this.rectTransform);
		}

		// Token: 0x0600789B RID: 30875 RVA: 0x002A684C File Offset: 0x002A4A4C
		protected void SetDirtyCaching()
		{
			if (!this.IsActive())
			{
				return;
			}
			CanvasUpdateRegistry.RegisterCanvasElementForLayoutRebuild(this);
			LayoutRebuilder.MarkLayoutForRebuild(this.rectTransform);
		}

		// Token: 0x0600789C RID: 30876 RVA: 0x002A6868 File Offset: 0x002A4A68
		public void CenterOnPosition(Vector2 pos)
		{
			RectTransform rectTransform = base.transform as RectTransform;
			Vector2 vector = new Vector2(this.content.localScale.x, this.content.localScale.y);
			pos.x *= vector.x;
			pos.y *= vector.y;
			Vector2 vector2 = new Vector2(this.content.rect.width * vector.x - rectTransform.rect.width, this.content.rect.height * vector.y - rectTransform.rect.height);
			pos.x = pos.x / vector2.x + this.content.pivot.x;
			pos.y = pos.y / vector2.y + this.content.pivot.y;
			if (this.movementType != ScrollRectEx.MovementType.Unrestricted)
			{
				pos.x = Mathf.Clamp(pos.x, 0f, 1f);
				pos.y = Mathf.Clamp(pos.y, 0f, 1f);
			}
			this.normalizedPosition = pos;
		}

		// Token: 0x170009BA RID: 2490
		// (get) Token: 0x0600789D RID: 30877 RVA: 0x002A69B4 File Offset: 0x002A4BB4
		public Rect normalizedViewRect
		{
			get
			{
				this.UpdateBounds();
				Vector3 b = this.m_ContentBounds.size.Inverse();
				Vector3 v = Vector3.Scale((this.m_ContentBounds.center - this.m_ContentBounds.extents).Abs() + new Vector3(-this.m_ViewBounds.extents.x, this.m_ViewBounds.extents.y), b);
				Vector3 v2 = Vector3.Scale(this.m_ViewBounds.size, b);
				return new Rect(v, v2);
			}
		}

		// Token: 0x0600789E RID: 30878 RVA: 0x002A6A4C File Offset: 0x002A4C4C
		public void LayoutComplete()
		{
		}

		// Token: 0x0600789F RID: 30879 RVA: 0x002A6A50 File Offset: 0x002A4C50
		public void GraphicUpdateComplete()
		{
		}

		// Token: 0x060078A0 RID: 30880 RVA: 0x002A6A54 File Offset: 0x002A4C54
		Transform ICanvasElement.get_transform()
		{
			return base.transform;
		}

		// Token: 0x04007287 RID: 29319
		public PointerEventData.InputButton scrollButton;

		// Token: 0x04007288 RID: 29320
		public PointerEventData.InputButton altScrollButton;

		// Token: 0x04007289 RID: 29321
		[SerializeField]
		private RectTransform m_Content;

		// Token: 0x0400728A RID: 29322
		[SerializeField]
		private bool m_Horizontal = true;

		// Token: 0x0400728B RID: 29323
		[SerializeField]
		private bool m_Vertical = true;

		// Token: 0x0400728C RID: 29324
		[SerializeField]
		private ScrollRectEx.MovementType m_MovementType = ScrollRectEx.MovementType.Elastic;

		// Token: 0x0400728D RID: 29325
		[SerializeField]
		private float m_Elasticity = 0.1f;

		// Token: 0x0400728E RID: 29326
		[SerializeField]
		private bool m_Inertia = true;

		// Token: 0x0400728F RID: 29327
		[SerializeField]
		private float m_DecelerationRate = 0.135f;

		// Token: 0x04007290 RID: 29328
		[SerializeField]
		private float m_ScrollSensitivity = 1f;

		// Token: 0x04007291 RID: 29329
		[SerializeField]
		private RectTransform m_Viewport;

		// Token: 0x04007292 RID: 29330
		[SerializeField]
		private Scrollbar m_HorizontalScrollbar;

		// Token: 0x04007293 RID: 29331
		[SerializeField]
		private Scrollbar m_VerticalScrollbar;

		// Token: 0x04007294 RID: 29332
		[SerializeField]
		private ScrollRectEx.ScrollbarVisibility m_HorizontalScrollbarVisibility;

		// Token: 0x04007295 RID: 29333
		[SerializeField]
		private ScrollRectEx.ScrollbarVisibility m_VerticalScrollbarVisibility;

		// Token: 0x04007296 RID: 29334
		[SerializeField]
		private float m_HorizontalScrollbarSpacing;

		// Token: 0x04007297 RID: 29335
		[SerializeField]
		private float m_VerticalScrollbarSpacing;

		// Token: 0x04007298 RID: 29336
		[SerializeField]
		private ScrollRectEx.ScrollRectEvent m_OnValueChanged = new ScrollRectEx.ScrollRectEvent();

		// Token: 0x04007299 RID: 29337
		private Vector2 m_PointerStartLocalCursor = Vector2.zero;

		// Token: 0x0400729A RID: 29338
		private Vector2 m_ContentStartPosition = Vector2.zero;

		// Token: 0x0400729B RID: 29339
		private RectTransform m_ViewRect;

		// Token: 0x0400729C RID: 29340
		private Bounds m_ContentBounds;

		// Token: 0x0400729D RID: 29341
		private Bounds m_ViewBounds;

		// Token: 0x0400729E RID: 29342
		private Vector2 m_Velocity;

		// Token: 0x0400729F RID: 29343
		private bool m_Dragging;

		// Token: 0x040072A0 RID: 29344
		private Vector2 m_PrevPosition = Vector2.zero;

		// Token: 0x040072A1 RID: 29345
		private Bounds m_PrevContentBounds;

		// Token: 0x040072A2 RID: 29346
		private Bounds m_PrevViewBounds;

		// Token: 0x040072A3 RID: 29347
		[NonSerialized]
		private bool m_HasRebuiltLayout;

		// Token: 0x040072A4 RID: 29348
		private bool m_HSliderExpand;

		// Token: 0x040072A5 RID: 29349
		private bool m_VSliderExpand;

		// Token: 0x040072A6 RID: 29350
		private float m_HSliderHeight;

		// Token: 0x040072A7 RID: 29351
		private float m_VSliderWidth;

		// Token: 0x040072A8 RID: 29352
		[NonSerialized]
		private RectTransform m_Rect;

		// Token: 0x040072A9 RID: 29353
		private RectTransform m_HorizontalScrollbarRect;

		// Token: 0x040072AA RID: 29354
		private RectTransform m_VerticalScrollbarRect;

		// Token: 0x040072AB RID: 29355
		private DrivenRectTransformTracker m_Tracker;

		// Token: 0x040072AC RID: 29356
		private readonly Vector3[] m_Corners = new Vector3[4];

		// Token: 0x020014F6 RID: 5366
		public enum MovementType
		{
			// Token: 0x040072AE RID: 29358
			Unrestricted,
			// Token: 0x040072AF RID: 29359
			Elastic,
			// Token: 0x040072B0 RID: 29360
			Clamped
		}

		// Token: 0x020014F7 RID: 5367
		public enum ScrollbarVisibility
		{
			// Token: 0x040072B2 RID: 29362
			Permanent,
			// Token: 0x040072B3 RID: 29363
			AutoHide,
			// Token: 0x040072B4 RID: 29364
			AutoHideAndExpandViewport
		}

		// Token: 0x020014F8 RID: 5368
		[Serializable]
		public class ScrollRectEvent : UnityEvent<Vector2>
		{
		}
	}
}
