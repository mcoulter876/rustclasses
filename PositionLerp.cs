using System;
using Development.Attributes;
using Facepunch;
using Rust.Interpolation;
using UnityEngine;

// Token: 0x0200067B RID: 1659
[Development.Attributes.ResetStaticFields]
public class PositionLerp : Pool.IPooled
{
	// Token: 0x170004B8 RID: 1208
	// (get) Token: 0x0600411D RID: 16669 RVA: 0x00188808 File Offset: 0x00186A08
	// (set) Token: 0x0600411E RID: 16670 RVA: 0x00188810 File Offset: 0x00186A10
	public bool Enabled
	{
		get
		{
			return this.enabled;
		}
		set
		{
			this.enabled = value;
			if (this.enabled)
			{
				this.OnEnable();
				return;
			}
			this.OnDisable();
		}
	}

	// Token: 0x170004B9 RID: 1209
	// (get) Token: 0x0600411F RID: 16671 RVA: 0x00188830 File Offset: 0x00186A30
	public static float LerpTime
	{
		get
		{
			return Time.time;
		}
	}

	// Token: 0x06004120 RID: 16672 RVA: 0x00188838 File Offset: 0x00186A38
	private void OnEnable()
	{
		global::PositionLerp.InstanceList.Add(this);
		this.enabledTime = global::PositionLerp.LerpTime;
	}

	// Token: 0x06004121 RID: 16673 RVA: 0x00188850 File Offset: 0x00186A50
	private void OnDisable()
	{
		global::PositionLerp.InstanceList.Remove(this);
	}

	// Token: 0x06004122 RID: 16674 RVA: 0x00188860 File Offset: 0x00186A60
	public void Initialize(global::IPosLerpTarget target)
	{
		this.target = target;
		this.Enabled = true;
	}

	// Token: 0x06004123 RID: 16675 RVA: 0x00188870 File Offset: 0x00186A70
	public void Snapshot(Vector3 position, Quaternion rotation, float serverTime)
	{
		float interpolationDelay = this.target.GetInterpolationDelay(global::ILerpInfo.LerpType.Position);
		float interpolationSmoothing = this.target.GetInterpolationSmoothing();
		float num = interpolationDelay + interpolationSmoothing + 1f;
		float num2 = global::PositionLerp.LerpTime;
		this.timeOffset0 = Mathf.Min(this.timeOffset0, num2 - serverTime);
		this.timeOffsetCount++;
		if (this.timeOffsetCount >= global::PositionLerp.TimeOffsetInterval / 4)
		{
			this.timeOffset3 = this.timeOffset2;
			this.timeOffset2 = this.timeOffset1;
			this.timeOffset1 = this.timeOffset0;
			this.timeOffset0 = float.MaxValue;
			this.timeOffsetCount = 0;
		}
		global::PositionLerp.TimeOffset = Mathx.Min(this.timeOffset0, this.timeOffset1, this.timeOffset2, this.timeOffset3);
		num2 = serverTime + global::PositionLerp.TimeOffset;
		if (global::PositionLerp.DebugLog && this.interpolator.list.Count > 0 && serverTime < this.lastServerTime)
		{
			Debug.LogWarning(string.Concat(new string[]
			{
				this.target.ToString(),
				" adding tick from the past: server time ",
				serverTime.ToString(),
				" < ",
				this.lastServerTime.ToString()
			}));
		}
		else if (global::PositionLerp.DebugLog && this.interpolator.list.Count > 0 && num2 < this.lastClientTime)
		{
			Debug.LogWarning(string.Concat(new string[]
			{
				this.target.ToString(),
				" adding tick from the past: client time ",
				num2.ToString(),
				" < ",
				this.lastClientTime.ToString()
			}));
		}
		else
		{
			this.lastClientTime = num2;
			this.lastServerTime = serverTime;
			this.interpolator.Add(new Rust.Interpolation.TransformSnapshot(num2, position, rotation));
		}
		this.interpolator.Cull(num2 - num);
	}

	// Token: 0x06004124 RID: 16676 RVA: 0x00188A40 File Offset: 0x00186C40
	public void Snapshot(Vector3 position, Quaternion rotation)
	{
		this.Snapshot(position, rotation, global::PositionLerp.LerpTime - global::PositionLerp.TimeOffset);
	}

	// Token: 0x06004125 RID: 16677 RVA: 0x00188A58 File Offset: 0x00186C58
	public void SnapTo(Vector3 position, Quaternion rotation, float serverTime)
	{
		this.interpolator.Clear();
		this.Snapshot(position, rotation, serverTime);
		this.target.SetNetworkPosition(position);
		this.target.SetNetworkRotation(rotation);
	}

	// Token: 0x06004126 RID: 16678 RVA: 0x00188A88 File Offset: 0x00186C88
	public void SnapTo(Vector3 position, Quaternion rotation)
	{
		this.interpolator.last = new Rust.Interpolation.TransformSnapshot(global::PositionLerp.LerpTime, position, rotation);
		this.Wipe();
	}

	// Token: 0x06004127 RID: 16679 RVA: 0x00188AA8 File Offset: 0x00186CA8
	public void SnapToEnd()
	{
		float interpolationDelay = this.target.GetInterpolationDelay(global::ILerpInfo.LerpType.Position);
		Rust.Interpolation.Interpolator<Rust.Interpolation.TransformSnapshot>.Segment segment = this.interpolator.Query(global::PositionLerp.LerpTime, interpolationDelay, 0f, 0f, ref global::PositionLerp.snapshotPrototype);
		this.target.SetNetworkPosition(segment.tick.pos);
		this.target.SetNetworkRotation(segment.tick.rot);
		this.Wipe();
	}

	// Token: 0x06004128 RID: 16680 RVA: 0x00188B18 File Offset: 0x00186D18
	public void Wipe()
	{
		this.interpolator.Clear();
		this.timeOffsetCount = 0;
		this.timeOffset0 = float.MaxValue;
		this.timeOffset1 = float.MaxValue;
		this.timeOffset2 = float.MaxValue;
		this.timeOffset3 = float.MaxValue;
	}

	// Token: 0x06004129 RID: 16681 RVA: 0x00188B58 File Offset: 0x00186D58
	public static void WipeAll()
	{
		foreach (global::PositionLerp positionLerp in global::PositionLerp.InstanceList)
		{
			positionLerp.Wipe();
		}
	}

	// Token: 0x0600412A RID: 16682 RVA: 0x00188BA8 File Offset: 0x00186DA8
	protected void DoCycle()
	{
		if (this.target == null)
		{
			return;
		}
		float interpolationInertia = this.target.GetInterpolationInertia();
		float num = (interpolationInertia > 0f) ? Mathf.InverseLerp(0f, interpolationInertia, global::PositionLerp.LerpTime - this.enabledTime) : 1f;
		float extrapolationTime = this.target.GetExtrapolationTime();
		float interpolation = this.target.GetInterpolationDelay(global::ILerpInfo.LerpType.Position) * num;
		float num2 = this.target.GetInterpolationSmoothing() * num;
		Rust.Interpolation.Interpolator<Rust.Interpolation.TransformSnapshot>.Segment segment = this.interpolator.Query(global::PositionLerp.LerpTime, interpolation, extrapolationTime, num2, ref global::PositionLerp.snapshotPrototype);
		if (segment.next.Time >= this.interpolator.last.Time)
		{
			this.extrapolatedTime = Mathf.Min(this.extrapolatedTime + Time.deltaTime, extrapolationTime);
		}
		else
		{
			this.extrapolatedTime = Mathf.Max(this.extrapolatedTime - Time.deltaTime, 0f);
		}
		if (this.extrapolatedTime > 0f && extrapolationTime > 0f && num2 > 0f)
		{
			float t = Time.deltaTime / (this.extrapolatedTime / extrapolationTime * num2);
			segment.tick.pos = Vector3.Lerp(this.target.GetNetworkPosition(), segment.tick.pos, t);
			segment.tick.rot = Quaternion.Slerp(this.target.GetNetworkRotation(), segment.tick.rot, t);
		}
		this.target.SetNetworkPosition(segment.tick.pos);
		this.target.SetNetworkRotation(segment.tick.rot);
		if (global::PositionLerp.DebugDraw)
		{
			this.target.DrawInterpolationState(segment, this.interpolator.list);
		}
		if (global::PositionLerp.LerpTime - this.lastClientTime > 10f)
		{
			if (this.idleDisable == null)
			{
				this.idleDisable = new Action(this.target.LerpIdleDisable);
			}
			InvokeHandler.Invoke(this.target as Behaviour, this.idleDisable, 0f);
		}
	}

	// Token: 0x0600412B RID: 16683 RVA: 0x00188DAC File Offset: 0x00186FAC
	public void TransformEntries(Matrix4x4 matrix)
	{
		Quaternion rotation = matrix.rotation;
		for (int i = 0; i < this.interpolator.list.Count; i++)
		{
			Rust.Interpolation.TransformSnapshot transformSnapshot = this.interpolator.list[i];
			transformSnapshot.pos = matrix.MultiplyPoint3x4(transformSnapshot.pos);
			transformSnapshot.rot = rotation * transformSnapshot.rot;
			this.interpolator.list[i] = transformSnapshot;
		}
		this.interpolator.last.pos = matrix.MultiplyPoint3x4(this.interpolator.last.pos);
		this.interpolator.last.rot = rotation * this.interpolator.last.rot;
	}

	// Token: 0x0600412C RID: 16684 RVA: 0x00188E74 File Offset: 0x00187074
	public Quaternion GetEstimatedAngularVelocity()
	{
		if (this.target == null)
		{
			return Quaternion.identity;
		}
		float extrapolationTime = this.target.GetExtrapolationTime();
		float interpolationDelay = this.target.GetInterpolationDelay(global::ILerpInfo.LerpType.Position);
		float interpolationSmoothing = this.target.GetInterpolationSmoothing();
		Rust.Interpolation.Interpolator<Rust.Interpolation.TransformSnapshot>.Segment segment = this.interpolator.Query(global::PositionLerp.LerpTime, interpolationDelay, extrapolationTime, interpolationSmoothing, ref global::PositionLerp.snapshotPrototype);
		Rust.Interpolation.TransformSnapshot next = segment.next;
		Rust.Interpolation.TransformSnapshot prev = segment.prev;
		if (next.Time == prev.Time)
		{
			return Quaternion.identity;
		}
		return Quaternion.Euler((prev.rot.eulerAngles - next.rot.eulerAngles) / (prev.Time - next.Time));
	}

	// Token: 0x0600412D RID: 16685 RVA: 0x00188F28 File Offset: 0x00187128
	public Vector3 GetEstimatedVelocity()
	{
		if (this.target == null)
		{
			return Vector3.zero;
		}
		float extrapolationTime = this.target.GetExtrapolationTime();
		float interpolationDelay = this.target.GetInterpolationDelay(global::ILerpInfo.LerpType.Position);
		float interpolationSmoothing = this.target.GetInterpolationSmoothing();
		Rust.Interpolation.Interpolator<Rust.Interpolation.TransformSnapshot>.Segment segment = this.interpolator.Query(global::PositionLerp.LerpTime, interpolationDelay, extrapolationTime, interpolationSmoothing, ref global::PositionLerp.snapshotPrototype);
		Rust.Interpolation.TransformSnapshot next = segment.next;
		Rust.Interpolation.TransformSnapshot prev = segment.prev;
		if (next.Time == prev.Time)
		{
			return Vector3.zero;
		}
		return (prev.pos - next.pos) / (prev.Time - next.Time);
	}

	// Token: 0x0600412E RID: 16686 RVA: 0x00188FCC File Offset: 0x001871CC
	void Pool.IPooled.EnterPool()
	{
		this.target = null;
		this.idleDisable = null;
		this.interpolator.Clear();
		this.timeOffset0 = float.MaxValue;
		this.timeOffset1 = float.MaxValue;
		this.timeOffset2 = float.MaxValue;
		this.timeOffset3 = float.MaxValue;
		this.lastClientTime = 0f;
		this.lastServerTime = 0f;
		this.extrapolatedTime = 0f;
		this.timeOffsetCount = 0;
		this.Enabled = false;
	}

	// Token: 0x0600412F RID: 16687 RVA: 0x00189050 File Offset: 0x00187250
	void Pool.IPooled.LeavePool()
	{
	}

	// Token: 0x06004130 RID: 16688 RVA: 0x00189054 File Offset: 0x00187254
	public static void Clear()
	{
		global::PositionLerp.InstanceList.Clear();
	}

	// Token: 0x06004131 RID: 16689 RVA: 0x00189060 File Offset: 0x00187260
	public static void Cycle()
	{
		global::PositionLerp[] buffer = global::PositionLerp.InstanceList.Values.Buffer;
		int count = global::PositionLerp.InstanceList.Count;
		for (int i = 0; i < count; i++)
		{
			buffer[i].DoCycle();
		}
	}

	// Token: 0x04002E32 RID: 11826
	private static ListHashSet<global::PositionLerp> InstanceList = new ListHashSet<global::PositionLerp>();

	// Token: 0x04002E33 RID: 11827
	public static bool DebugLog = false;

	// Token: 0x04002E34 RID: 11828
	public static bool DebugDraw = false;

	// Token: 0x04002E35 RID: 11829
	public static int TimeOffsetInterval = 16;

	// Token: 0x04002E36 RID: 11830
	public static float TimeOffset = 0f;

	// Token: 0x04002E37 RID: 11831
	public const int TimeOffsetIntervalMin = 4;

	// Token: 0x04002E38 RID: 11832
	public const int TimeOffsetIntervalMax = 64;

	// Token: 0x04002E39 RID: 11833
	private bool enabled = true;

	// Token: 0x04002E3A RID: 11834
	private Action idleDisable;

	// Token: 0x04002E3B RID: 11835
	private readonly Rust.Interpolation.Interpolator<Rust.Interpolation.TransformSnapshot> interpolator = new Rust.Interpolation.Interpolator<Rust.Interpolation.TransformSnapshot>(32);

	// Token: 0x04002E3C RID: 11836
	private global::IPosLerpTarget target;

	// Token: 0x04002E3D RID: 11837
	private static Rust.Interpolation.TransformSnapshot snapshotPrototype = default(Rust.Interpolation.TransformSnapshot);

	// Token: 0x04002E3E RID: 11838
	private float timeOffset0 = float.MaxValue;

	// Token: 0x04002E3F RID: 11839
	private float timeOffset1 = float.MaxValue;

	// Token: 0x04002E40 RID: 11840
	private float timeOffset2 = float.MaxValue;

	// Token: 0x04002E41 RID: 11841
	private float timeOffset3 = float.MaxValue;

	// Token: 0x04002E42 RID: 11842
	private int timeOffsetCount;

	// Token: 0x04002E43 RID: 11843
	private float lastClientTime;

	// Token: 0x04002E44 RID: 11844
	private float lastServerTime;

	// Token: 0x04002E45 RID: 11845
	private float extrapolatedTime;

	// Token: 0x04002E46 RID: 11846
	private float enabledTime;
}
