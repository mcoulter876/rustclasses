using System;
using UnityEngine;

// Token: 0x02000F28 RID: 3880
[CreateAssetMenu(menuName = "Rust/Volume Clouds/Storm Layer Config")]
public class VolumeCloudsRadialWeatherLayerConfig : ScriptableObject
{
	// Token: 0x0600665A RID: 26202 RVA: 0x0024D970 File Offset: 0x0024BB70
	public void CopyFrom(global::VolumeCloudsRadialWeatherLayerConfig copy)
	{
		this.Enabled = copy.Enabled;
		this.Radius = copy.Radius;
		this.Offset = copy.Offset;
		this.Falloff = copy.Falloff;
		this.Blend = copy.Blend;
		this.FollowCamera = copy.FollowCamera;
	}

	// Token: 0x04005681 RID: 22145
	public global::VolumeCloudsWeatherLayerConfig Weather = new global::VolumeCloudsWeatherLayerConfig();

	// Token: 0x04005682 RID: 22146
	public bool Enabled;

	// Token: 0x04005683 RID: 22147
	public float Radius;

	// Token: 0x04005684 RID: 22148
	public Vector2 Offset;

	// Token: 0x04005685 RID: 22149
	public float Falloff;

	// Token: 0x04005686 RID: 22150
	public float Blend;

	// Token: 0x04005687 RID: 22151
	public bool FollowCamera;
}
