using System;
using System.Collections;
using UnityEngine;

// Token: 0x0200136D RID: 4973
internal class ExplosionsSpriteSheetAnimation : MonoBehaviour
{
	// Token: 0x06007222 RID: 29218 RVA: 0x00284944 File Offset: 0x00282B44
	private void Start()
	{
		this.currentRenderer = base.GetComponent<Renderer>();
		this.InitDefaultVariables();
		this.isInizialised = true;
		this.isVisible = true;
		this.Play();
	}

	// Token: 0x06007223 RID: 29219 RVA: 0x0028496C File Offset: 0x00282B6C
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
		this.animationStoped = false;
		this.animationLifeTime = (float)(this.TilesX * this.TilesY) / this.AnimationFPS;
		this.count = this.TilesY * this.TilesX;
		this.index = this.TilesX - 1;
		Vector3 zero = Vector3.zero;
		this.StartFrameOffset -= this.StartFrameOffset / this.count * this.count;
		Vector2 value = new Vector2(1f / (float)this.TilesX, 1f / (float)this.TilesY);
		if (this.currentRenderer != null)
		{
			this.instanceMaterial = this.currentRenderer.material;
			this.instanceMaterial.SetTextureScale("_MainTex", value);
			this.instanceMaterial.SetTextureOffset("_MainTex", zero);
		}
	}

	// Token: 0x06007224 RID: 29220 RVA: 0x00284A90 File Offset: 0x00282C90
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

	// Token: 0x06007225 RID: 29221 RVA: 0x00284AD0 File Offset: 0x00282CD0
	private void PlayDelay()
	{
		base.StartCoroutine(this.UpdateCorutine());
	}

	// Token: 0x06007226 RID: 29222 RVA: 0x00284AE0 File Offset: 0x00282CE0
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

	// Token: 0x06007227 RID: 29223 RVA: 0x00284B00 File Offset: 0x00282D00
	private void OnDisable()
	{
		this.isCorutineStarted = false;
		this.isVisible = false;
		base.StopAllCoroutines();
		base.CancelInvoke("PlayDelay");
	}

	// Token: 0x06007228 RID: 29224 RVA: 0x00284B24 File Offset: 0x00282D24
	private IEnumerator UpdateCorutine()
	{
		this.animationStartTime = Time.time;
		while (this.isVisible && (this.IsLoop || !this.animationStoped))
		{
			this.UpdateFrame();
			if (!this.IsLoop && this.animationStoped)
			{
				break;
			}
			float value = (Time.time - this.animationStartTime) / this.animationLifeTime;
			float num = this.FrameOverTime.Evaluate(Mathf.Clamp01(value));
			yield return new WaitForSeconds(1f / (this.AnimationFPS * num));
		}
		this.isCorutineStarted = false;
		this.currentRenderer.enabled = false;
		yield break;
	}

	// Token: 0x06007229 RID: 29225 RVA: 0x00284B34 File Offset: 0x00282D34
	private void UpdateFrame()
	{
		this.allCount++;
		this.index++;
		if (this.index >= this.count)
		{
			this.index = 0;
		}
		if (this.count == this.allCount)
		{
			this.animationStartTime = Time.time;
			this.allCount = 0;
			this.animationStoped = true;
		}
		Vector2 value = new Vector2((float)this.index / (float)this.TilesX - (float)(this.index / this.TilesX), 1f - (float)(this.index / this.TilesX) / (float)this.TilesY);
		if (this.currentRenderer != null)
		{
			this.instanceMaterial.SetTextureOffset("_MainTex", value);
		}
		if (this.IsInterpolateFrames)
		{
			this.currentInterpolatedTime = 0f;
		}
	}

	// Token: 0x0600722A RID: 29226 RVA: 0x00284C0C File Offset: 0x00282E0C
	private void Update()
	{
		if (!this.IsInterpolateFrames)
		{
			return;
		}
		this.currentInterpolatedTime += Time.deltaTime;
		int num = this.index + 1;
		if (this.allCount == 0)
		{
			num = this.index;
		}
		Vector4 value = new Vector4(1f / (float)this.TilesX, 1f / (float)this.TilesY, (float)num / (float)this.TilesX - (float)(num / this.TilesX), 1f - (float)(num / this.TilesX) / (float)this.TilesY);
		if (this.currentRenderer != null)
		{
			this.instanceMaterial.SetVector("_MainTex_NextFrame", value);
			float value2 = (Time.time - this.animationStartTime) / this.animationLifeTime;
			float num2 = this.FrameOverTime.Evaluate(Mathf.Clamp01(value2));
			this.instanceMaterial.SetFloat("InterpolationValue", Mathf.Clamp01(this.currentInterpolatedTime * this.AnimationFPS * num2));
		}
	}

	// Token: 0x0600722B RID: 29227 RVA: 0x00284D04 File Offset: 0x00282F04
	private void OnDestroy()
	{
		if (this.instanceMaterial != null)
		{
			UnityEngine.Object.Destroy(this.instanceMaterial);
			this.instanceMaterial = null;
		}
	}

	// Token: 0x04006B98 RID: 27544
	public int TilesX = 4;

	// Token: 0x04006B99 RID: 27545
	public int TilesY = 4;

	// Token: 0x04006B9A RID: 27546
	public float AnimationFPS = 30f;

	// Token: 0x04006B9B RID: 27547
	public bool IsInterpolateFrames;

	// Token: 0x04006B9C RID: 27548
	public int StartFrameOffset;

	// Token: 0x04006B9D RID: 27549
	public bool IsLoop = true;

	// Token: 0x04006B9E RID: 27550
	public float StartDelay;

	// Token: 0x04006B9F RID: 27551
	public AnimationCurve FrameOverTime = AnimationCurve.Linear(0f, 1f, 1f, 1f);

	// Token: 0x04006BA0 RID: 27552
	private bool isInizialised;

	// Token: 0x04006BA1 RID: 27553
	private int index;

	// Token: 0x04006BA2 RID: 27554
	private int count;

	// Token: 0x04006BA3 RID: 27555
	private int allCount;

	// Token: 0x04006BA4 RID: 27556
	private float animationLifeTime;

	// Token: 0x04006BA5 RID: 27557
	private bool isVisible;

	// Token: 0x04006BA6 RID: 27558
	private bool isCorutineStarted;

	// Token: 0x04006BA7 RID: 27559
	private Renderer currentRenderer;

	// Token: 0x04006BA8 RID: 27560
	private Material instanceMaterial;

	// Token: 0x04006BA9 RID: 27561
	private float currentInterpolatedTime;

	// Token: 0x04006BAA RID: 27562
	private float animationStartTime;

	// Token: 0x04006BAB RID: 27563
	private bool animationStoped;
}
