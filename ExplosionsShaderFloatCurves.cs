using System;
using UnityEngine;

// Token: 0x0200136B RID: 4971
public class ExplosionsShaderFloatCurves : MonoBehaviour
{
	// Token: 0x0600721A RID: 29210 RVA: 0x00284754 File Offset: 0x00282954
	private void Start()
	{
		Material[] materials = base.GetComponent<Renderer>().materials;
		if (this.MaterialID >= materials.Length)
		{
			Debug.Log("ShaderColorGradient: Material ID more than shader materials count.");
		}
		this.matInstance = materials[this.MaterialID];
		if (!this.matInstance.HasProperty(this.ShaderProperty))
		{
			Debug.Log("ShaderColorGradient: Shader not have \"" + this.ShaderProperty + "\" property");
		}
		this.propertyID = Shader.PropertyToID(this.ShaderProperty);
	}

	// Token: 0x0600721B RID: 29211 RVA: 0x002847D0 File Offset: 0x002829D0
	private void OnEnable()
	{
		this.startTime = Time.time;
		this.canUpdate = true;
	}

	// Token: 0x0600721C RID: 29212 RVA: 0x002847E4 File Offset: 0x002829E4
	private void Update()
	{
		float num = Time.time - this.startTime;
		if (this.canUpdate)
		{
			float value = this.FloatPropertyCurve.Evaluate(num / this.GraphTimeMultiplier) * this.GraphScaleMultiplier;
			this.matInstance.SetFloat(this.propertyID, value);
		}
		if (num >= this.GraphTimeMultiplier)
		{
			this.canUpdate = false;
		}
	}

	// Token: 0x04006B8D RID: 27533
	public string ShaderProperty = "_BumpAmt";

	// Token: 0x04006B8E RID: 27534
	public int MaterialID;

	// Token: 0x04006B8F RID: 27535
	public AnimationCurve FloatPropertyCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

	// Token: 0x04006B90 RID: 27536
	public float GraphTimeMultiplier = 1f;

	// Token: 0x04006B91 RID: 27537
	public float GraphScaleMultiplier = 1f;

	// Token: 0x04006B92 RID: 27538
	private bool canUpdate;

	// Token: 0x04006B93 RID: 27539
	private Material matInstance;

	// Token: 0x04006B94 RID: 27540
	private int propertyID;

	// Token: 0x04006B95 RID: 27541
	private float startTime;
}
