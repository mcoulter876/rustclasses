using System;
using System.Runtime.InteropServices;
using UnityEngine;

// Token: 0x02001372 RID: 4978
public class OccludeeState : global::OcclusionCulling.SmartListValue
{
	// Token: 0x170008DC RID: 2268
	// (get) Token: 0x0600723A RID: 29242 RVA: 0x00284FC8 File Offset: 0x002831C8
	public bool isVisible
	{
		get
		{
			return this.states[this.slot].isVisible > 0;
		}
	}

	// Token: 0x0600723B RID: 29243 RVA: 0x00284FE4 File Offset: 0x002831E4
	public global::OccludeeState Initialize(global::OcclusionCulling.SimpleList<global::OccludeeState.State> states, global::OcclusionCulling.BufferSet set, int slot, Vector4 sphereBounds, bool isVisible, float minTimeVisible, bool isStatic, int layer, global::OcclusionCulling.OnVisibilityChanged onVisibilityChanged)
	{
		states[slot] = new global::OccludeeState.State
		{
			sphereBounds = sphereBounds,
			minTimeVisible = minTimeVisible,
			waitTime = (isVisible ? (Time.time + minTimeVisible) : 0f),
			waitFrame = (uint)(Time.frameCount + 1),
			isVisible = (isVisible ? 1 : 0),
			active = 1,
			callback = ((onVisibilityChanged != null) ? 1 : 0)
		};
		this.slot = slot;
		this.isStatic = isStatic;
		this.layer = layer;
		this.onVisibilityChanged = onVisibilityChanged;
		this.cell = null;
		this.states = states;
		return this;
	}

	// Token: 0x0600723C RID: 29244 RVA: 0x00285090 File Offset: 0x00283290
	public void Invalidate()
	{
		this.states[this.slot] = global::OccludeeState.State.Unused;
		this.slot = -1;
		this.onVisibilityChanged = null;
		this.cell = null;
	}

	// Token: 0x0600723D RID: 29245 RVA: 0x002850C0 File Offset: 0x002832C0
	public void MakeVisible()
	{
		this.states.array[this.slot].waitTime = Time.time + this.states[this.slot].minTimeVisible;
		this.states.array[this.slot].isVisible = 1;
		if (this.onVisibilityChanged != null)
		{
			this.onVisibilityChanged(true);
		}
	}

	// Token: 0x04006BBC RID: 27580
	public int slot;

	// Token: 0x04006BBD RID: 27581
	public bool isStatic;

	// Token: 0x04006BBE RID: 27582
	public int layer;

	// Token: 0x04006BBF RID: 27583
	public global::OcclusionCulling.OnVisibilityChanged onVisibilityChanged;

	// Token: 0x04006BC0 RID: 27584
	public global::OcclusionCulling.Cell cell;

	// Token: 0x04006BC1 RID: 27585
	public global::OcclusionCulling.SimpleList<global::OccludeeState.State> states;

	// Token: 0x02001373 RID: 4979
	[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 32)]
	public struct State
	{
		// Token: 0x04006BC2 RID: 27586
		[FieldOffset(0)]
		public Vector4 sphereBounds;

		// Token: 0x04006BC3 RID: 27587
		[FieldOffset(16)]
		public float minTimeVisible;

		// Token: 0x04006BC4 RID: 27588
		[FieldOffset(20)]
		public float waitTime;

		// Token: 0x04006BC5 RID: 27589
		[FieldOffset(24)]
		public uint waitFrame;

		// Token: 0x04006BC6 RID: 27590
		[FieldOffset(28)]
		public byte isVisible;

		// Token: 0x04006BC7 RID: 27591
		[FieldOffset(29)]
		public byte active;

		// Token: 0x04006BC8 RID: 27592
		[FieldOffset(30)]
		public byte callback;

		// Token: 0x04006BC9 RID: 27593
		[FieldOffset(31)]
		public byte pad1;

		// Token: 0x04006BCA RID: 27594
		public static global::OccludeeState.State Unused = new global::OccludeeState.State
		{
			active = 0
		};
	}
}
