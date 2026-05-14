using System;
using System.Text;

// Token: 0x02000F27 RID: 3879
[Serializable]
public class VolumeCloudsWeatherLayerConfig
{
	// Token: 0x06006657 RID: 26199 RVA: 0x0024D864 File Offset: 0x0024BA64
	public void CopyFrom(global::VolumeCloudsWeatherLayerConfig copy)
	{
		this.Instability.CopyFrom(copy.Instability);
		this.CoverageBase.CopyFrom(copy.CoverageBase);
		this.CoverageDetailPerlin.CopyFrom(copy.CoverageDetailPerlin);
		this.CoverageDetailWorley.CopyFrom(copy.CoverageDetailWorley);
		this.Curl.CopyFrom(copy.Curl);
	}

	// Token: 0x06006658 RID: 26200 RVA: 0x0024D8C8 File Offset: 0x0024BAC8
	public void Output(StringBuilder sb, global::VolumeClouds.NoiseOffsets ofs)
	{
		sb.AppendLine("Cov base:");
		this.CoverageBase.Output(sb, ofs.CoverageBase);
		sb.AppendLine("Cov dp:");
		this.CoverageDetailPerlin.Output(sb, ofs.CoverageDetailPerlin);
		sb.AppendLine("Cov dw:");
		this.CoverageDetailWorley.Output(sb, ofs.CoverageDetailWorley);
	}

	// Token: 0x0400567C RID: 22140
	public global::VolumeCloudsNoiseLayerConfig Instability = new global::VolumeCloudsNoiseLayerConfig();

	// Token: 0x0400567D RID: 22141
	public global::VolumeCloudsNoiseLayerConfig CoverageBase = new global::VolumeCloudsNoiseLayerConfig();

	// Token: 0x0400567E RID: 22142
	public global::VolumeCloudsNoiseLayerConfig CoverageDetailPerlin = new global::VolumeCloudsNoiseLayerConfig();

	// Token: 0x0400567F RID: 22143
	public global::VolumeCloudsNoiseLayerConfig CoverageDetailWorley = new global::VolumeCloudsNoiseLayerConfig();

	// Token: 0x04005680 RID: 22144
	public global::VolumeCloudsCurlNoiseConfig Curl = new global::VolumeCloudsCurlNoiseConfig();
}
