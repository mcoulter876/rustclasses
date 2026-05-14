using System;
using UnityEngine;

// Token: 0x02001261 RID: 4705
public class MeshToggle : MonoBehaviour
{
	// Token: 0x06006E80 RID: 28288 RVA: 0x00274C14 File Offset: 0x00272E14
	public void SwitchRenderer(int index)
	{
		if (this.RendererMeshes.Length == 0)
		{
			return;
		}
		MeshFilter component = base.GetComponent<MeshFilter>();
		if (!component)
		{
			return;
		}
		component.sharedMesh = this.RendererMeshes[Mathf.Clamp(index, 0, this.RendererMeshes.Length - 1)];
	}

	// Token: 0x06006E81 RID: 28289 RVA: 0x00274C5C File Offset: 0x00272E5C
	public void SwitchRenderer(float factor)
	{
		int index = Mathf.RoundToInt(factor * (float)this.RendererMeshes.Length);
		this.SwitchRenderer(index);
	}

	// Token: 0x06006E82 RID: 28290 RVA: 0x00274C84 File Offset: 0x00272E84
	public void SwitchCollider(int index)
	{
		if (this.ColliderMeshes.Length == 0)
		{
			return;
		}
		MeshCollider component = base.GetComponent<MeshCollider>();
		if (!component)
		{
			return;
		}
		component.sharedMesh = this.ColliderMeshes[Mathf.Clamp(index, 0, this.ColliderMeshes.Length - 1)];
	}

	// Token: 0x06006E83 RID: 28291 RVA: 0x00274CCC File Offset: 0x00272ECC
	public void SwitchCollider(float factor)
	{
		int index = Mathf.RoundToInt(factor * (float)this.ColliderMeshes.Length);
		this.SwitchCollider(index);
	}

	// Token: 0x06006E84 RID: 28292 RVA: 0x00274CF4 File Offset: 0x00272EF4
	public void SwitchAll(int index)
	{
		this.SwitchRenderer(index);
		this.SwitchCollider(index);
	}

	// Token: 0x06006E85 RID: 28293 RVA: 0x00274D04 File Offset: 0x00272F04
	public void SwitchAll(float factor)
	{
		this.SwitchRenderer(factor);
		this.SwitchCollider(factor);
	}

	// Token: 0x040067EF RID: 26607
	public Mesh[] RendererMeshes;

	// Token: 0x040067F0 RID: 26608
	public Mesh[] ColliderMeshes;
}
