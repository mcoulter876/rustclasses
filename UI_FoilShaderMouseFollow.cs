using System;
using UnityEngine;
using UnityEngine.UI;

namespace Rust.UI.MainMenu
{
	// Token: 0x02001944 RID: 6468
	[RequireComponent(typeof(RectTransform))]
	public class UI_FoilShaderMouseFollow : MonoBehaviour
	{
		// Token: 0x04008E63 RID: 36451
		[Header("Foil Shader Settings")]
		[SerializeField]
		private RawImage _rawImage;

		// Token: 0x04008E64 RID: 36452
		[SerializeField]
		private Image _image;

		// Token: 0x04008E65 RID: 36453
		[SerializeField]
		private float _rotationSpeed = 10f;

		// Token: 0x04008E66 RID: 36454
		[SerializeField]
		private float _tiltSensitivity = 3f;

		// Token: 0x04008E67 RID: 36455
		[SerializeField]
		private float _maxTilt = 10f;

		// Token: 0x04008E68 RID: 36456
		[SerializeField]
		[Header("Global Settings")]
		private bool _useGlobal;

		// Token: 0x04008E69 RID: 36457
		[Range(0f, 1f)]
		[SerializeField]
		private float _normalisedMaxGlobalDistance;
	}
}
