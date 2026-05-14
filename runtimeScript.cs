using System;
using EasyRoads3Dv3;
using UnityEngine;

// Token: 0x02001345 RID: 4933
public class runtimeScript : MonoBehaviour
{
	// Token: 0x060071A3 RID: 29091 RVA: 0x002825D4 File Offset: 0x002807D4
	private void Start()
	{
		Debug.Log("Please read the comments at the top of the runtime script (/Assets/EasyRoads3D/Scripts/runtimeScript) before using the runtime API!");
		this.roadNetwork = new ERRoadNetwork();
		ERRoadType erroadType = new ERRoadType();
		erroadType.roadWidth = 6f;
		erroadType.roadMaterial = (Resources.Load("Materials/roads/road material") as Material);
		erroadType.layer = 1;
		erroadType.tag = "Untagged";
		Vector3[] markers = new Vector3[]
		{
			new Vector3(200f, 5f, 200f),
			new Vector3(250f, 5f, 200f),
			new Vector3(250f, 5f, 250f),
			new Vector3(300f, 5f, 250f)
		};
		this.road = this.roadNetwork.CreateRoad("road 1", erroadType, markers);
		this.road.AddMarker(new Vector3(300f, 5f, 300f));
		this.road.InsertMarker(new Vector3(275f, 5f, 235f));
		this.road.DeleteMarker(2);
		this.roadNetwork.BuildRoadNetwork();
		this.go = GameObject.CreatePrimitive(PrimitiveType.Cube);
	}

	// Token: 0x060071A4 RID: 29092 RVA: 0x0028271C File Offset: 0x0028091C
	private void Update()
	{
		if (this.roadNetwork != null)
		{
			float num = Time.deltaTime * this.speed;
			this.distance += num;
			Vector3 position = this.road.GetPosition(this.distance, ref this.currentElement);
			position.y += 1f;
			this.go.transform.position = position;
			this.go.transform.forward = this.road.GetLookatSmooth(this.distance, this.currentElement);
		}
	}

	// Token: 0x060071A5 RID: 29093 RVA: 0x002827AC File Offset: 0x002809AC
	private void OnDestroy()
	{
		if (this.roadNetwork != null && this.roadNetwork.isInBuildMode)
		{
			this.roadNetwork.RestoreRoadNetwork();
			Debug.Log("Restore Road Network");
		}
	}

	// Token: 0x04006AF4 RID: 27380
	public ERRoadNetwork roadNetwork;

	// Token: 0x04006AF5 RID: 27381
	public ERRoad road;

	// Token: 0x04006AF6 RID: 27382
	public GameObject go;

	// Token: 0x04006AF7 RID: 27383
	public int currentElement;

	// Token: 0x04006AF8 RID: 27384
	public float distance;

	// Token: 0x04006AF9 RID: 27385
	public float speed = 5f;
}
