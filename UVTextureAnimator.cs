using System;
using System.Collections;
using UnityEngine;

// Token: 0x02001338 RID: 4920
internal class UVTextureAnimator : MonoBehaviour
{
	// Token: 0x06007173 RID: 29043 RVA: 0x00281058 File Offset: 0x0027F258
	private void Start()
	{
		this.currentRenderer = base.GetComponent<Renderer>();
		this.InitDefaultVariables();
		this.isInizialised = true;
		this.isVisible = true;
		this.Play();
	}

	// Token: 0x06007174 RID: 29044 RVA: 0x00281080 File Offset: 0x0027F280
	private void InitDefaultVariables()
	{
		this.currentRenderer = base.GetComponent<Renderer>();
		if (this.currentRenderer == null)
		{
			throw new Exception("UvTextureAnimator can't get renderer");
		}
		if (!this.currentRenderer.enabled)
		{
			this.currentRenderer.enabled = true;
		}
		this.allCount = 0;
		this.deltaFps = 1f / this.Fps;
		this.count = this.Rows * this.Columns;
		this.index = this.Columns - 1;
		Vector3 zero = Vector3.zero;
		this.OffsetMat -= this.OffsetMat / this.count * this.count;
		Vector2 value = new Vector2(1f / (float)this.Columns, 1f / (float)this.Rows);
		if (this.currentRenderer != null)
		{
			this.instanceMaterial = this.currentRenderer.material;
			this.instanceMaterial.SetTextureScale("_MainTex", value);
			this.instanceMaterial.SetTextureOffset("_MainTex", zero);
		}
	}

	// Token: 0x06007175 RID: 29045 RVA: 0x00281194 File Offset: 0x0027F394
	private void Play()
	{
		if (this.isCorutineStarted)
		{
			return;
		}
		if (this.StartDelay > 0.0001f)
		{
			base.Invoke("PlayDelay", this.StartDelay);
		}
		else
		{
			base.StartCoroutine(this.UpdateCorutine());
		}
		this.isCorutineStarted = true;
	}

	// Token: 0x06007176 RID: 29046 RVA: 0x002811D4 File Offset: 0x0027F3D4
	private void PlayDelay()
	{
		base.StartCoroutine(this.UpdateCorutine());
	}

	// Token: 0x06007177 RID: 29047 RVA: 0x002811E4 File Offset: 0x0027F3E4
	private void OnEnable()
	{
		if (!this.isInizialised)
		{
			return;
		}
		this.InitDefaultVariables();
		this.isVisible = true;
		this.Play();
	}

	// Token: 0x06007178 RID: 29048 RVA: 0x00281204 File Offset: 0x0027F404
	private void OnDisable()
	{
		this.isCorutineStarted = false;
		this.isVisible = false;
		base.StopAllCoroutines();
		base.CancelInvoke("PlayDelay");
	}

	// Token: 0x06007179 RID: 29049 RVA: 0x00281228 File Offset: 0x0027F428
	private IEnumerator UpdateCorutine()
	{
		while (this.isVisible && (this.IsLoop || this.allCount != this.count))
		{
			this.UpdateCorutineFrame();
			if (!this.IsLoop && this.allCount == this.count)
			{
				break;
			}
			yield return new WaitForSeconds(this.deltaFps);
		}
		this.isCorutineStarted = false;
		this.currentRenderer.enabled = false;
		yield break;
	}

	// Token: 0x0600717A RID: 29050 RVA: 0x00281238 File Offset: 0x0027F438
	private void UpdateCorutineFrame()
	{
		this.allCount++;
		this.index++;
		if (this.index >= this.count)
		{
			this.index = 0;
		}
		Vector2 value = new Vector2((float)this.index / (float)this.Columns - (float)(this.index / this.Columns), 1f - (float)(this.index / this.Columns) / (float)this.Rows);
		if (this.currentRenderer != null)
		{
			this.instanceMaterial.SetTextureOffset("_MainTex", value);
		}
	}

	// Token: 0x0600717B RID: 29051 RVA: 0x002812D8 File Offset: 0x0027F4D8
	private void OnDestroy()
	{
		if (this.instanceMaterial != null)
		{
			UnityEngine.Object.Destroy(this.instanceMaterial);
			this.instanceMaterial = null;
		}
	}

	// Token: 0x04006A88 RID: 27272
	public int Rows = 4;

	// Token: 0x04006A89 RID: 27273
	public int Columns = 4;

	// Token: 0x04006A8A RID: 27274
	public float Fps = 20f;

	// Token: 0x04006A8B RID: 27275
	public int OffsetMat;

	// Token: 0x04006A8C RID: 27276
	public bool IsLoop = true;

	// Token: 0x04006A8D RID: 27277
	public float StartDelay;

	// Token: 0x04006A8E RID: 27278
	private bool isInizialised;

	// Token: 0x04006A8F RID: 27279
	private int index;

	// Token: 0x04006A90 RID: 27280
	private int count;

	// Token: 0x04006A91 RID: 27281
	private int allCount;

	// Token: 0x04006A92 RID: 27282
	private float deltaFps;

	// Token: 0x04006A93 RID: 27283
	private bool isVisible;

	// Token: 0x04006A94 RID: 27284
	private bool isCorutineStarted;

	// Token: 0x04006A95 RID: 27285
	private Renderer currentRenderer;

	// Token: 0x04006A96 RID: 27286
	private Material instanceMaterial;
}
