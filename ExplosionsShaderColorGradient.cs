using System;
using UnityEngine;

// Token: 0x0200136A RID: 4970
public class ExplosionsShaderColorGradient : MonoBehaviour
{
	// Token: 0x06007216 RID: 29206 RVA: 0x0028461C File Offset: 0x0028281C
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
		this.oldColor = this.matInstance.GetColor(this.propertyID);
	}

	// Token: 0x06007217 RID: 29207 RVA: 0x002846B0 File Offset: 0x002828B0
	private void OnEnable()
	{
		this.startTime = Time.time;
		this.canUpdate = true;
	}

	// Token: 0x06007218 RID: 29208 RVA: 0x002846C4 File Offset: 0x002828C4
	private void Update()
	{
		float num = Time.time - this.startTime;
		if (this.canUpdate)
		{
			Color a = this.Color.Evaluate(num / this.TimeMultiplier);
			this.matInstance.SetColor(this.propertyID, a * this.oldColor);
		}
		if (num >= this.TimeMultiplier)
		{
			this.canUpdate = false;
		}
	}

	// Token: 0x04006B84 RID: 27524
	public string ShaderProperty = "_TintColor";

	// Token: 0x04006B85 RID: 27525
	public int MaterialID;

	// Token: 0x04006B86 RID: 27526
	public Gradient Color = new Gradient();

	// Token: 0x04006B87 RID: 27527
	public float TimeMultiplier = 1f;

	// Token: 0x04006B88 RID: 27528
	private bool canUpdate;

	// Token: 0x04006B89 RID: 27529
	private Material matInstance;

	// Token: 0x04006B8A RID: 27530
	private int propertyID;

	// Token: 0x04006B8B RID: 27531
	private float startTime;

	// Token: 0x04006B8C RID: 27532
	private Color oldColor;
}
