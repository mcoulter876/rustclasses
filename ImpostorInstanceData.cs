using System;
using UnityEngine;

// Token: 0x02000EFB RID: 3835
public class ImpostorInstanceData
{
	// Token: 0x170007E3 RID: 2019
	// (get) Token: 0x060065D3 RID: 26067 RVA: 0x0024A5E0 File Offset: 0x002487E0
	// (set) Token: 0x060065D2 RID: 26066 RVA: 0x0024A5D4 File Offset: 0x002487D4
	public Renderer Renderer { get; private set; }

	// Token: 0x170007E4 RID: 2020
	// (get) Token: 0x060065D5 RID: 26069 RVA: 0x0024A5F4 File Offset: 0x002487F4
	// (set) Token: 0x060065D4 RID: 26068 RVA: 0x0024A5E8 File Offset: 0x002487E8
	public Mesh Mesh { get; private set; }

	// Token: 0x170007E5 RID: 2021
	// (get) Token: 0x060065D7 RID: 26071 RVA: 0x0024A608 File Offset: 0x00248808
	// (set) Token: 0x060065D6 RID: 26070 RVA: 0x0024A5FC File Offset: 0x002487FC
	public Material Material { get; private set; }

	// Token: 0x170007E6 RID: 2022
	// (get) Token: 0x060065D8 RID: 26072 RVA: 0x0024A610 File Offset: 0x00248810
	// (set) Token: 0x060065D9 RID: 26073 RVA: 0x0024A618 File Offset: 0x00248818
	public bool DeepSea { get; private set; }

	// Token: 0x060065DA RID: 26074 RVA: 0x0024A624 File Offset: 0x00248824
	public ImpostorInstanceData(Renderer renderer, Mesh mesh, Material material)
	{
		this.Renderer = renderer;
		this.Mesh = mesh;
		this.Material = material;
		this.hash = this.GenerateHashCode();
		this.Update();
	}

	// Token: 0x060065DB RID: 26075 RVA: 0x0024A660 File Offset: 0x00248860
	public ImpostorInstanceData(Vector3 position, Vector3 scale, Mesh mesh, Material material)
	{
		this.positionAndScale = new Vector4(position.x, position.y, position.z, scale.x);
		this.Mesh = mesh;
		this.Material = material;
		this.hash = this.GenerateHashCode();
		this.Update();
	}

	// Token: 0x060065DC RID: 26076 RVA: 0x0024A6C4 File Offset: 0x002488C4
	private int GenerateHashCode()
	{
		return ((17 * 31 + this.Material.GetHashCode()) * 31 + this.Mesh.GetHashCode()) * 31 + this.DeepSea.GetHashCode();
	}

	// Token: 0x060065DD RID: 26077 RVA: 0x0024A704 File Offset: 0x00248904
	public override bool Equals(object obj)
	{
		global::ImpostorInstanceData impostorInstanceData = obj as global::ImpostorInstanceData;
		return impostorInstanceData.Material == this.Material && impostorInstanceData.Mesh == this.Mesh && impostorInstanceData.DeepSea == this.DeepSea;
	}

	// Token: 0x060065DE RID: 26078 RVA: 0x0024A750 File Offset: 0x00248950
	public override int GetHashCode()
	{
		return this.hash;
	}

	// Token: 0x060065DF RID: 26079 RVA: 0x0024A758 File Offset: 0x00248958
	public Vector4 PositionAndScale()
	{
		if (this.Renderer != null)
		{
			Transform transform = this.Renderer.transform;
			Vector3 position = transform.position;
			Vector3 lossyScale = transform.lossyScale;
			float w = this.Renderer.enabled ? lossyScale.x : (-lossyScale.x);
			this.positionAndScale = new Vector4(position.x, position.y, position.z, w);
		}
		return this.positionAndScale;
	}

	// Token: 0x060065E0 RID: 26080 RVA: 0x0024A7CC File Offset: 0x002489CC
	public void Update()
	{
		Vector4 vector = this.PositionAndScale();
		if (this.Batch != null)
		{
			this.Batch.Positions[this.BatchIndex] = vector;
			this.Batch.IsDirty = true;
		}
		Vector3 position = new Vector3(vector.x, vector.y, vector.z);
		this.DeepSea = global::DeepSeaManager.IsInsideDeepSea(position);
	}

	// Token: 0x04005535 RID: 21813
	public global::ImpostorBatch Batch;

	// Token: 0x04005536 RID: 21814
	public int BatchIndex;

	// Token: 0x04005537 RID: 21815
	private int hash;

	// Token: 0x04005538 RID: 21816
	private Vector4 positionAndScale = Vector4.zero;
}
