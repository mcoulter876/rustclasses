using System;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x020011C4 RID: 4548
public class UIParticle : global::BaseMonoBehaviour
{
	// Token: 0x06006D1F RID: 27935 RVA: 0x00270EB4 File Offset: 0x0026F0B4
	public static void Add(global::UIParticle particleSource, RectTransform spawnPosition, RectTransform particleCanvas)
	{
		GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(particleSource.gameObject);
		gameObject.transform.SetParent(spawnPosition, false);
		gameObject.transform.localPosition = new Vector3(UnityEngine.Random.Range(0f, spawnPosition.rect.width) - spawnPosition.rect.width * spawnPosition.pivot.x, UnityEngine.Random.Range(0f, spawnPosition.rect.height) - spawnPosition.rect.height * spawnPosition.pivot.y, 0f);
		gameObject.transform.SetParent(particleCanvas, true);
		gameObject.transform.localScale = Vector3.one;
		gameObject.transform.localRotation = Quaternion.identity;
	}

	// Token: 0x06006D20 RID: 27936 RVA: 0x00270F80 File Offset: 0x0026F180
	private void Start()
	{
		base.transform.localScale *= UnityEngine.Random.Range(this.InitialScale.x, this.InitialScale.y);
		this.velocity.x = UnityEngine.Random.Range(this.InitialX.x, this.InitialX.y);
		this.velocity.y = UnityEngine.Random.Range(this.InitialY.x, this.InitialY.y);
		this.gravity = UnityEngine.Random.Range(this.Gravity.x, this.Gravity.y);
		this.scaleVelocity = UnityEngine.Random.Range(this.ScaleVelocity.x, this.ScaleVelocity.y);
		Image component = base.GetComponent<Image>();
		if (component)
		{
			component.color = this.InitialColor.Evaluate(UnityEngine.Random.Range(0f, 1f));
		}
		this.lifetime = UnityEngine.Random.Range(this.InitialDelay.x, this.InitialDelay.y) * -1f;
		if (this.lifetime < 0f)
		{
			base.GetComponent<CanvasGroup>().alpha = 0f;
		}
		base.Invoke(new Action(this.Die), UnityEngine.Random.Range(this.LifeTime.x, this.LifeTime.y) + this.lifetime * -1f);
	}

	// Token: 0x06006D21 RID: 27937 RVA: 0x002710FC File Offset: 0x0026F2FC
	private void Update()
	{
		if (this.lifetime < 0f)
		{
			this.lifetime += Time.deltaTime;
			if (this.lifetime < 0f)
			{
				return;
			}
			base.GetComponent<CanvasGroup>().alpha = 1f;
		}
		else
		{
			this.lifetime += Time.deltaTime;
		}
		Vector3 position = base.transform.position;
		Vector3 vector = base.transform.localScale;
		this.velocity.y = this.velocity.y - this.gravity * Time.deltaTime;
		position.x += this.velocity.x * Time.deltaTime;
		position.y += this.velocity.y * Time.deltaTime;
		vector += Vector3.one * this.scaleVelocity * Time.deltaTime;
		if (vector.x <= 0f || vector.y <= 0f)
		{
			this.Die();
			return;
		}
		base.transform.position = position;
		base.transform.localScale = vector;
	}

	// Token: 0x06006D22 RID: 27938 RVA: 0x00271220 File Offset: 0x0026F420
	private void Die()
	{
		UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x04006569 RID: 25961
	public Vector2 LifeTime;

	// Token: 0x0400656A RID: 25962
	public Vector2 Gravity = new Vector2(1000f, 1000f);

	// Token: 0x0400656B RID: 25963
	public Vector2 InitialX;

	// Token: 0x0400656C RID: 25964
	public Vector2 InitialY;

	// Token: 0x0400656D RID: 25965
	public Vector2 InitialScale = Vector2.one;

	// Token: 0x0400656E RID: 25966
	public Vector2 InitialDelay;

	// Token: 0x0400656F RID: 25967
	public Vector2 ScaleVelocity;

	// Token: 0x04006570 RID: 25968
	public Gradient InitialColor;

	// Token: 0x04006571 RID: 25969
	private float lifetime;

	// Token: 0x04006572 RID: 25970
	private float gravity;

	// Token: 0x04006573 RID: 25971
	private Vector2 velocity;

	// Token: 0x04006574 RID: 25972
	private float scaleVelocity;
}
