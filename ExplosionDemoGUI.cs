using System;
using UnityEngine;

// Token: 0x02001361 RID: 4961
public class ExplosionDemoGUI : MonoBehaviour
{
	// Token: 0x060071F3 RID: 29171 RVA: 0x00283C24 File Offset: 0x00281E24
	private void Start()
	{
		if (Screen.dpi < 1f)
		{
			this.dpiScale = 1f;
		}
		if (Screen.dpi < 200f)
		{
			this.dpiScale = 1f;
		}
		else
		{
			this.dpiScale = Screen.dpi / 200f;
		}
		this.guiStyleHeader.fontSize = (int)(15f * this.dpiScale);
		this.guiStyleHeader.normal.textColor = new Color(0.15f, 0.15f, 0.15f);
		this.currentInstance = UnityEngine.Object.Instantiate<GameObject>(this.Prefabs[this.currentNomber], base.transform.position, default(Quaternion));
		this.currentInstance.AddComponent<global::ExplosionDemoReactivator>().TimeDelayToReactivate = this.reactivateTime;
		this.sunIntensity = this.Sun.intensity;
	}

	// Token: 0x060071F4 RID: 29172 RVA: 0x00283D04 File Offset: 0x00281F04
	private void OnGUI()
	{
		if (GUI.Button(new Rect(10f * this.dpiScale, 15f * this.dpiScale, 135f * this.dpiScale, 37f * this.dpiScale), "PREVIOUS EFFECT"))
		{
			this.ChangeCurrent(-1);
		}
		if (GUI.Button(new Rect(160f * this.dpiScale, 15f * this.dpiScale, 135f * this.dpiScale, 37f * this.dpiScale), "NEXT EFFECT"))
		{
			this.ChangeCurrent(1);
		}
		this.sunIntensity = GUI.HorizontalSlider(new Rect(10f * this.dpiScale, 70f * this.dpiScale, 285f * this.dpiScale, 15f * this.dpiScale), this.sunIntensity, 0f, 0.6f);
		this.Sun.intensity = this.sunIntensity;
		GUI.Label(new Rect(300f * this.dpiScale, 70f * this.dpiScale, 30f * this.dpiScale, 30f * this.dpiScale), "SUN INTENSITY", this.guiStyleHeader);
		GUI.Label(new Rect(400f * this.dpiScale, 15f * this.dpiScale, 100f * this.dpiScale, 20f * this.dpiScale), "Prefab name is \"" + this.Prefabs[this.currentNomber].name + "\"  \r\nHold any mouse button that would move the camera", this.guiStyleHeader);
	}

	// Token: 0x060071F5 RID: 29173 RVA: 0x00283EA8 File Offset: 0x002820A8
	private void ChangeCurrent(int delta)
	{
		this.currentNomber += delta;
		if (this.currentNomber > this.Prefabs.Length - 1)
		{
			this.currentNomber = 0;
		}
		else if (this.currentNomber < 0)
		{
			this.currentNomber = this.Prefabs.Length - 1;
		}
		if (this.currentInstance != null)
		{
			UnityEngine.Object.Destroy(this.currentInstance);
		}
		this.currentInstance = UnityEngine.Object.Instantiate<GameObject>(this.Prefabs[this.currentNomber], base.transform.position, default(Quaternion));
		this.currentInstance.AddComponent<global::ExplosionDemoReactivator>().TimeDelayToReactivate = this.reactivateTime;
	}

	// Token: 0x04006B56 RID: 27478
	public GameObject[] Prefabs;

	// Token: 0x04006B57 RID: 27479
	public float reactivateTime = 4f;

	// Token: 0x04006B58 RID: 27480
	public Light Sun;

	// Token: 0x04006B59 RID: 27481
	private int currentNomber;

	// Token: 0x04006B5A RID: 27482
	private GameObject currentInstance;

	// Token: 0x04006B5B RID: 27483
	private GUIStyle guiStyleHeader = new GUIStyle();

	// Token: 0x04006B5C RID: 27484
	private float sunIntensity;

	// Token: 0x04006B5D RID: 27485
	private float dpiScale;
}
