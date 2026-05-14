using System;
using Rust;
using UnityEngine;

// Token: 0x020012B4 RID: 4788
public abstract class MeshBatch : MonoBehaviour
{
	// Token: 0x17000899 RID: 2201
	// (get) Token: 0x06006F97 RID: 28567 RVA: 0x00279AEC File Offset: 0x00277CEC
	// (set) Token: 0x06006F98 RID: 28568 RVA: 0x00279AF4 File Offset: 0x00277CF4
	public bool NeedsRefresh { get; private set; }

	// Token: 0x1700089A RID: 2202
	// (get) Token: 0x06006F99 RID: 28569 RVA: 0x00279B00 File Offset: 0x00277D00
	// (set) Token: 0x06006F9A RID: 28570 RVA: 0x00279B08 File Offset: 0x00277D08
	public int Count { get; private set; }

	// Token: 0x1700089B RID: 2203
	// (get) Token: 0x06006F9B RID: 28571 RVA: 0x00279B14 File Offset: 0x00277D14
	// (set) Token: 0x06006F9C RID: 28572 RVA: 0x00279B1C File Offset: 0x00277D1C
	public int BatchedCount { get; private set; }

	// Token: 0x1700089C RID: 2204
	// (get) Token: 0x06006F9D RID: 28573 RVA: 0x00279B28 File Offset: 0x00277D28
	// (set) Token: 0x06006F9E RID: 28574 RVA: 0x00279B30 File Offset: 0x00277D30
	public int VertexCount { get; private set; }

	// Token: 0x06006F9F RID: 28575
	protected abstract void AllocMemory();

	// Token: 0x06006FA0 RID: 28576
	protected abstract void FreeMemory();

	// Token: 0x06006FA1 RID: 28577
	protected abstract void RefreshMesh();

	// Token: 0x06006FA2 RID: 28578
	protected abstract void ApplyMesh();

	// Token: 0x06006FA3 RID: 28579
	protected abstract void ToggleMesh(bool state);

	// Token: 0x06006FA4 RID: 28580
	protected abstract void OnPooled();

	// Token: 0x1700089D RID: 2205
	// (get) Token: 0x06006FA5 RID: 28581
	public abstract int VertexCapacity { get; }

	// Token: 0x1700089E RID: 2206
	// (get) Token: 0x06006FA6 RID: 28582
	public abstract int VertexCutoff { get; }

	// Token: 0x1700089F RID: 2207
	// (get) Token: 0x06006FA7 RID: 28583 RVA: 0x00279B3C File Offset: 0x00277D3C
	public int AvailableVertices
	{
		get
		{
			return Mathf.Clamp(this.VertexCapacity, this.VertexCutoff, 65534) - this.VertexCount;
		}
	}

	// Token: 0x06006FA8 RID: 28584 RVA: 0x00279B5C File Offset: 0x00277D5C
	public void Alloc()
	{
		this.AllocMemory();
	}

	// Token: 0x06006FA9 RID: 28585 RVA: 0x00279B64 File Offset: 0x00277D64
	public void Free()
	{
		this.FreeMemory();
	}

	// Token: 0x06006FAA RID: 28586 RVA: 0x00279B6C File Offset: 0x00277D6C
	public void Refresh()
	{
		this.RefreshMesh();
	}

	// Token: 0x06006FAB RID: 28587 RVA: 0x00279B74 File Offset: 0x00277D74
	public void Apply()
	{
		this.NeedsRefresh = false;
		this.ApplyMesh();
	}

	// Token: 0x06006FAC RID: 28588 RVA: 0x00279B84 File Offset: 0x00277D84
	public void Display()
	{
		this.ToggleMesh(true);
		this.BatchedCount = this.Count;
	}

	// Token: 0x06006FAD RID: 28589 RVA: 0x00279B9C File Offset: 0x00277D9C
	public void Invalidate()
	{
		this.ToggleMesh(false);
		this.BatchedCount = 0;
	}

	// Token: 0x06006FAE RID: 28590 RVA: 0x00279BAC File Offset: 0x00277DAC
	protected void AddVertices(int vertices)
	{
		this.NeedsRefresh = true;
		int count = this.Count;
		this.Count = count + 1;
		this.VertexCount += vertices;
	}

	// Token: 0x06006FAF RID: 28591 RVA: 0x00279BE0 File Offset: 0x00277DE0
	protected void OnEnable()
	{
		this.NeedsRefresh = false;
		this.Count = 0;
		this.BatchedCount = 0;
		this.VertexCount = 0;
	}

	// Token: 0x06006FB0 RID: 28592 RVA: 0x00279C00 File Offset: 0x00277E00
	protected void OnDisable()
	{
		if (Rust.Application.isQuitting)
		{
			return;
		}
		this.NeedsRefresh = false;
		this.Count = 0;
		this.BatchedCount = 0;
		this.VertexCount = 0;
		this.OnPooled();
	}
}
