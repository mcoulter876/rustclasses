using System;
using System.Collections.Generic;
using Facepunch;
using UnityEngine;

// Token: 0x02000EFC RID: 3836
public class ImpostorBatch : Pool.IPooled
{
	// Token: 0x170007E7 RID: 2023
	// (get) Token: 0x060065E2 RID: 26082 RVA: 0x0024A83C File Offset: 0x00248A3C
	// (set) Token: 0x060065E1 RID: 26081 RVA: 0x0024A830 File Offset: 0x00248A30
	public Mesh Mesh { get; private set; }

	// Token: 0x170007E8 RID: 2024
	// (get) Token: 0x060065E4 RID: 26084 RVA: 0x0024A850 File Offset: 0x00248A50
	// (set) Token: 0x060065E3 RID: 26083 RVA: 0x0024A844 File Offset: 0x00248A44
	public Material Material { get; private set; }

	// Token: 0x170007E9 RID: 2025
	// (get) Token: 0x060065E6 RID: 26086 RVA: 0x0024A864 File Offset: 0x00248A64
	// (set) Token: 0x060065E5 RID: 26085 RVA: 0x0024A858 File Offset: 0x00248A58
	public ComputeBuffer PositionBuffer { get; private set; }

	// Token: 0x170007EA RID: 2026
	// (get) Token: 0x060065E8 RID: 26088 RVA: 0x0024A878 File Offset: 0x00248A78
	// (set) Token: 0x060065E7 RID: 26087 RVA: 0x0024A86C File Offset: 0x00248A6C
	public ComputeBuffer ArgsBuffer { get; private set; }

	// Token: 0x170007EB RID: 2027
	// (get) Token: 0x060065E9 RID: 26089 RVA: 0x0024A880 File Offset: 0x00248A80
	// (set) Token: 0x060065EA RID: 26090 RVA: 0x0024A888 File Offset: 0x00248A88
	public bool IsDirty { get; set; }

	// Token: 0x170007EC RID: 2028
	// (get) Token: 0x060065EB RID: 26091 RVA: 0x0024A894 File Offset: 0x00248A94
	public int Count
	{
		get
		{
			return this.Positions.Count;
		}
	}

	// Token: 0x170007ED RID: 2029
	// (get) Token: 0x060065EC RID: 26092 RVA: 0x0024A8A4 File Offset: 0x00248AA4
	public bool Visible
	{
		get
		{
			return this.Positions.Count - this.recycle.Count > 0;
		}
	}

	// Token: 0x060065ED RID: 26093 RVA: 0x0024A8C0 File Offset: 0x00248AC0
	private ComputeBuffer SafeRelease(ComputeBuffer buffer)
	{
		if (buffer != null)
		{
			buffer.Release();
		}
		return null;
	}

	// Token: 0x060065EE RID: 26094 RVA: 0x0024A8CC File Offset: 0x00248ACC
	public void Initialize(Mesh mesh, Material material)
	{
		this.Mesh = mesh;
		this.Material = material;
		this.args[0] = this.Mesh.GetIndexCount(0);
		this.args[2] = this.Mesh.GetIndexStart(0);
		this.args[3] = this.Mesh.GetBaseVertex(0);
	}

	// Token: 0x060065EF RID: 26095 RVA: 0x0024A930 File Offset: 0x00248B30
	void Pool.IPooled.LeavePool()
	{
		this.Positions = Pool.Get<Facepunch.FPNativeList<Vector4>>();
		this.args = Pool.Get<Facepunch.FPNativeList<uint>>();
		this.args.Resize(5);
		this.ArgsBuffer = new ComputeBuffer(1, this.args.Count * 4, ComputeBufferType.DrawIndirect);
	}

	// Token: 0x060065F0 RID: 26096 RVA: 0x0024A980 File Offset: 0x00248B80
	void Pool.IPooled.EnterPool()
	{
		this.recycle.Clear();
		Pool.Free<Facepunch.FPNativeList<Vector4>>(ref this.Positions);
		Pool.Free<Facepunch.FPNativeList<uint>>(ref this.args);
		this.PositionBuffer = this.SafeRelease(this.PositionBuffer);
		this.ArgsBuffer.Release();
		this.ArgsBuffer = null;
	}

	// Token: 0x060065F1 RID: 26097 RVA: 0x0024A9D4 File Offset: 0x00248BD4
	public void AddInstance(global::ImpostorInstanceData data)
	{
		data.Batch = this;
		if (this.recycle.Count > 0)
		{
			data.BatchIndex = this.recycle.Dequeue();
			this.Positions[data.BatchIndex] = data.PositionAndScale();
		}
		else
		{
			data.BatchIndex = this.Positions.Count;
			this.Positions.Add(data.PositionAndScale());
		}
		this.IsDirty = true;
	}

	// Token: 0x060065F2 RID: 26098 RVA: 0x0024AA4C File Offset: 0x00248C4C
	public void RemoveInstance(global::ImpostorInstanceData data)
	{
		this.Positions[data.BatchIndex] = new Vector4(0f, 0f, 0f, -1f);
		this.recycle.Enqueue(data.BatchIndex);
		data.BatchIndex = 0;
		data.Batch = null;
		this.IsDirty = true;
	}

	// Token: 0x060065F3 RID: 26099 RVA: 0x0024AAAC File Offset: 0x00248CAC
	public void UpdateBuffers()
	{
		if (!this.IsDirty)
		{
			return;
		}
		bool flag = false;
		if (this.PositionBuffer == null || this.PositionBuffer.count != this.Positions.Count)
		{
			this.PositionBuffer = this.SafeRelease(this.PositionBuffer);
			this.PositionBuffer = new ComputeBuffer(this.Positions.Count, 16);
			flag = true;
		}
		this.PositionBuffer.SetData<Vector4>(this.Positions.Array, 0, 0, this.Positions.Count);
		if (flag)
		{
			this.args[1] = (uint)this.Positions.Count;
			this.ArgsBuffer.SetData<uint>(this.args.Array, 0, 0, this.args.Count);
		}
		this.IsDirty = false;
	}

	// Token: 0x0400553C RID: 21820
	public Facepunch.FPNativeList<Vector4> Positions;

	// Token: 0x0400553E RID: 21822
	private Facepunch.FPNativeList<uint> args;

	// Token: 0x04005540 RID: 21824
	private Queue<int> recycle = new Queue<int>(32);
}
