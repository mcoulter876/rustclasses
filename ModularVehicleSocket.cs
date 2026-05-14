using System;
using UnityEngine;

namespace Rust.Modular
{
	// Token: 0x0200181D RID: 6173
	[Serializable]
	public class ModularVehicleSocket
	{
		// Token: 0x17000D65 RID: 3429
		// (get) Token: 0x06008F3E RID: 36670 RVA: 0x0032DBFC File Offset: 0x0032BDFC
		public Vector3 WorldPosition
		{
			get
			{
				return this.socketTransform.position;
			}
		}

		// Token: 0x17000D66 RID: 3430
		// (get) Token: 0x06008F3F RID: 36671 RVA: 0x0032DC0C File Offset: 0x0032BE0C
		public Quaternion WorldRotation
		{
			get
			{
				return this.socketTransform.rotation;
			}
		}

		// Token: 0x17000D67 RID: 3431
		// (get) Token: 0x06008F40 RID: 36672 RVA: 0x0032DC1C File Offset: 0x0032BE1C
		public ModularVehicleSocket.SocketWheelType WheelType
		{
			get
			{
				return this.wheelType;
			}
		}

		// Token: 0x17000D68 RID: 3432
		// (get) Token: 0x06008F41 RID: 36673 RVA: 0x0032DC24 File Offset: 0x0032BE24
		public ModularVehicleSocket.SocketLocationType LocationType
		{
			get
			{
				return this.locationType;
			}
		}

		// Token: 0x06008F42 RID: 36674 RVA: 0x0032DC2C File Offset: 0x0032BE2C
		public bool ShouldBeActive(ConditionalSocketSettings modelSettings)
		{
			bool flag = true;
			if (modelSettings.restrictOnLocation)
			{
				ConditionalSocketSettings.LocationCondition locationRestriction = modelSettings.locationRestriction;
				switch (this.LocationType)
				{
				case ModularVehicleSocket.SocketLocationType.Middle:
					flag = (locationRestriction == ConditionalSocketSettings.LocationCondition.Middle || locationRestriction == ConditionalSocketSettings.LocationCondition.NotFront || locationRestriction == ConditionalSocketSettings.LocationCondition.NotBack);
					break;
				case ModularVehicleSocket.SocketLocationType.Front:
					flag = (locationRestriction == ConditionalSocketSettings.LocationCondition.Front || locationRestriction == ConditionalSocketSettings.LocationCondition.NotBack || locationRestriction == ConditionalSocketSettings.LocationCondition.NotMiddle);
					break;
				case ModularVehicleSocket.SocketLocationType.Back:
					flag = (locationRestriction == ConditionalSocketSettings.LocationCondition.Back || locationRestriction == ConditionalSocketSettings.LocationCondition.NotFront || locationRestriction == ConditionalSocketSettings.LocationCondition.NotMiddle);
					break;
				}
			}
			if (flag && modelSettings.restrictOnWheel)
			{
				flag = (this.WheelType == modelSettings.wheelRestriction);
			}
			return flag;
		}

		// Token: 0x0400891C RID: 35100
		[SerializeField]
		private Transform socketTransform;

		// Token: 0x0400891D RID: 35101
		[SerializeField]
		private ModularVehicleSocket.SocketWheelType wheelType;

		// Token: 0x0400891E RID: 35102
		[SerializeField]
		private ModularVehicleSocket.SocketLocationType locationType;

		// Token: 0x0200181E RID: 6174
		public enum SocketWheelType
		{
			// Token: 0x04008920 RID: 35104
			NoWheel,
			// Token: 0x04008921 RID: 35105
			ForwardWheel,
			// Token: 0x04008922 RID: 35106
			BackWheel
		}

		// Token: 0x0200181F RID: 6175
		public enum SocketLocationType
		{
			// Token: 0x04008924 RID: 35108
			Middle,
			// Token: 0x04008925 RID: 35109
			Front,
			// Token: 0x04008926 RID: 35110
			Back
		}
	}
}
