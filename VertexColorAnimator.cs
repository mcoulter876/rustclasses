using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02001387 RID: 4999
public class VertexColorAnimator : MonoBehaviour
{
	// Token: 0x060072D8 RID: 29400 RVA: 0x00289244 File Offset: 0x00287444
	public void initLists()
	{
		this.animationMeshes = new List<global::MeshHolder>();
		this.animationKeyframes = new List<float>();
	}

	// Token: 0x060072D9 RID: 29401 RVA: 0x0028925C File Offset: 0x0028745C
	public void addMesh(Mesh mesh, float atPosition)
	{
		global::MeshHolder meshHolder = new global::MeshHolder();
		meshHolder.setAnimationData(mesh);
		this.animationMeshes.Add(meshHolder);
		this.animationKeyframes.Add(atPosition);
	}

	// Token: 0x060072DA RID: 29402 RVA: 0x00289290 File Offset: 0x00287490
	private void Start()
	{
		this.elapsedTime = 0f;
	}

	// Token: 0x060072DB RID: 29403 RVA: 0x002892A0 File Offset: 0x002874A0
	public void replaceKeyframe(int frameIndex, Mesh mesh)
	{
		this.animationMeshes[frameIndex].setAnimationData(mesh);
	}

	// Token: 0x060072DC RID: 29404 RVA: 0x002892B4 File Offset: 0x002874B4
	public void deleteKeyframe(int frameIndex)
	{
		this.animationMeshes.RemoveAt(frameIndex);
		this.animationKeyframes.RemoveAt(frameIndex);
	}

	// Token: 0x060072DD RID: 29405 RVA: 0x002892D0 File Offset: 0x002874D0
	public void scrobble(float scrobblePos)
	{
		if (this.animationMeshes.Count == 0)
		{
			return;
		}
		Color[] array = new Color[base.GetComponent<MeshFilter>().sharedMesh.colors.Length];
		int num = 0;
		for (int i = 0; i < this.animationKeyframes.Count; i++)
		{
			if (scrobblePos >= this.animationKeyframes[i])
			{
				num = i;
			}
		}
		if (num >= this.animationKeyframes.Count - 1)
		{
			base.GetComponent<global::VertexColorStream>().setColors(this.animationMeshes[num]._colors);
			return;
		}
		float num2 = this.animationKeyframes[num + 1] - this.animationKeyframes[num];
		float num3 = this.animationKeyframes[num];
		float t = (scrobblePos - num3) / num2;
		for (int j = 0; j < array.Length; j++)
		{
			array[j] = Color.Lerp(this.animationMeshes[num]._colors[j], this.animationMeshes[num + 1]._colors[j], t);
		}
		base.GetComponent<global::VertexColorStream>().setColors(array);
	}

	// Token: 0x060072DE RID: 29406 RVA: 0x002893F0 File Offset: 0x002875F0
	private void Update()
	{
		if (this.mode == 0)
		{
			this.elapsedTime += Time.fixedDeltaTime / this.timeScale;
		}
		else if (this.mode == 1)
		{
			this.elapsedTime += Time.fixedDeltaTime / this.timeScale;
			if (this.elapsedTime > 1f)
			{
				this.elapsedTime = 0f;
			}
		}
		else if (this.mode == 2)
		{
			if (Mathf.FloorToInt(Time.fixedTime / this.timeScale) % 2 == 0)
			{
				this.elapsedTime += Time.fixedDeltaTime / this.timeScale;
			}
			else
			{
				this.elapsedTime -= Time.fixedDeltaTime / this.timeScale;
			}
		}
		Color[] array = new Color[base.GetComponent<MeshFilter>().sharedMesh.colors.Length];
		int num = 0;
		for (int i = 0; i < this.animationKeyframes.Count; i++)
		{
			if (this.elapsedTime >= this.animationKeyframes[i])
			{
				num = i;
			}
		}
		if (num < this.animationKeyframes.Count - 1)
		{
			float num2 = this.animationKeyframes[num + 1] - this.animationKeyframes[num];
			float num3 = this.animationKeyframes[num];
			float t = (this.elapsedTime - num3) / num2;
			for (int j = 0; j < array.Length; j++)
			{
				array[j] = Color.Lerp(this.animationMeshes[num]._colors[j], this.animationMeshes[num + 1]._colors[j], t);
			}
		}
		else
		{
			array = this.animationMeshes[num]._colors;
		}
		base.GetComponent<global::VertexColorStream>().setColors(array);
	}

	// Token: 0x04006C77 RID: 27767
	public List<global::MeshHolder> animationMeshes;

	// Token: 0x04006C78 RID: 27768
	public List<float> animationKeyframes;

	// Token: 0x04006C79 RID: 27769
	public float timeScale = 2f;

	// Token: 0x04006C7A RID: 27770
	public int mode;

	// Token: 0x04006C7B RID: 27771
	private float elapsedTime;
}
