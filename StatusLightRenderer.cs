using System;
using UnityEngine;

// Token: 0x0200068F RID: 1679
public class StatusLightRenderer : MonoBehaviour, IClientComponent
{
	// Token: 0x0600414D RID: 16717 RVA: 0x00189660 File Offset: 0x00187860
	protected void Awake()
	{
		this.propertyBlock = new MaterialPropertyBlock();
		this.targetRenderer = base.GetComponent<Renderer>();
		this.targetLight = base.GetComponent<Light>();
		this.colorID = Shader.PropertyToID("_Color");
		this.emissionID = Shader.PropertyToID("_EmissionColor");
	}

	// Token: 0x0600414E RID: 16718 RVA: 0x001896B0 File Offset: 0x001878B0
	public void SetOff()
	{
		if (this.targetRenderer)
		{
			this.targetRenderer.sharedMaterial = this.offMaterial;
			this.targetRenderer.SetPropertyBlock(null);
		}
		if (this.targetLight)
		{
			this.targetLight.color = Color.clear;
		}
	}

	// Token: 0x0600414F RID: 16719 RVA: 0x00189704 File Offset: 0x00187904
	public void SetOn()
	{
		if (this.targetRenderer)
		{
			this.targetRenderer.sharedMaterial = this.onMaterial;
			this.targetRenderer.SetPropertyBlock(this.propertyBlock);
		}
		if (this.targetLight)
		{
			this.targetLight.color = this.lightColor;
		}
	}

	// Token: 0x06004150 RID: 16720 RVA: 0x00189760 File Offset: 0x00187960
	public void SetRed()
	{
		this.propertyBlock.Clear();
		this.propertyBlock.SetColor(this.colorID, this.GetColor(197, 46, 0, byte.MaxValue));
		this.propertyBlock.SetColor(this.emissionID, this.GetColor(191, 0, 2, byte.MaxValue, 2.916925f));
		this.lightColor = this.GetColor(byte.MaxValue, 111, 102, byte.MaxValue);
		this.SetOn();
	}

	// Token: 0x06004151 RID: 16721 RVA: 0x001897E4 File Offset: 0x001879E4
	public void SetGreen()
	{
		this.propertyBlock.Clear();
		this.propertyBlock.SetColor(this.colorID, this.GetColor(19, 191, 13, byte.MaxValue));
		this.propertyBlock.SetColor(this.emissionID, this.GetColor(19, 191, 13, byte.MaxValue, 2.5f));
		this.lightColor = this.GetColor(156, byte.MaxValue, 102, byte.MaxValue);
		this.SetOn();
	}

	// Token: 0x06004152 RID: 16722 RVA: 0x00189870 File Offset: 0x00187A70
	private Color GetColor(byte r, byte g, byte b, byte a)
	{
		return new Color32(r, g, b, a);
	}

	// Token: 0x06004153 RID: 16723 RVA: 0x00189884 File Offset: 0x00187A84
	private Color GetColor(byte r, byte g, byte b, byte a, float intensity)
	{
		return new Color32(r, g, b, a) * intensity;
	}

	// Token: 0x04002EC2 RID: 11970
	public Material offMaterial;

	// Token: 0x04002EC3 RID: 11971
	public Material onMaterial;

	// Token: 0x04002EC4 RID: 11972
	private MaterialPropertyBlock propertyBlock;

	// Token: 0x04002EC5 RID: 11973
	private Renderer targetRenderer;

	// Token: 0x04002EC6 RID: 11974
	private Color lightColor;

	// Token: 0x04002EC7 RID: 11975
	private Light targetLight;

	// Token: 0x04002EC8 RID: 11976
	private int colorID;

	// Token: 0x04002EC9 RID: 11977
	private int emissionID;
}
