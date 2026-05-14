using System;
using System.Collections.Generic;

namespace UnityEngine.Rendering.PostProcessing
{
	// Token: 0x0200151A RID: 5402
	public class PostProcessRenderContext
	{
		// Token: 0x060079A5 RID: 31141 RVA: 0x002ADD20 File Offset: 0x002ABF20
		public void Resize(int width, int height, bool dlssEnabled)
		{
			this.screenWidth = width;
			this.width = width;
			this.screenHeight = height;
			this.height = height;
			this.dlssEnabled = dlssEnabled;
			this.m_sourceDescriptor.width = width;
			this.m_sourceDescriptor.height = height;
		}

		// Token: 0x170009F4 RID: 2548
		// (get) Token: 0x060079A6 RID: 31142 RVA: 0x002ADD6C File Offset: 0x002ABF6C
		// (set) Token: 0x060079A7 RID: 31143 RVA: 0x002ADD74 File Offset: 0x002ABF74
		public Camera camera
		{
			get
			{
				return this.m_Camera;
			}
			set
			{
				this.m_Camera = value;
				if (!this.m_Camera.stereoEnabled)
				{
					this.width = this.m_Camera.pixelWidth;
					this.height = this.m_Camera.pixelHeight;
					this.m_sourceDescriptor.width = this.width;
					this.m_sourceDescriptor.height = this.height;
					this.screenWidth = this.width;
					this.screenHeight = this.height;
					this.stereoActive = false;
					this.numberOfEyes = 1;
				}
			}
		}

		// Token: 0x170009F5 RID: 2549
		// (get) Token: 0x060079A8 RID: 31144 RVA: 0x002ADE00 File Offset: 0x002AC000
		// (set) Token: 0x060079A9 RID: 31145 RVA: 0x002ADE08 File Offset: 0x002AC008
		public CommandBuffer command { get; set; }

		// Token: 0x170009F6 RID: 2550
		// (get) Token: 0x060079AA RID: 31146 RVA: 0x002ADE14 File Offset: 0x002AC014
		// (set) Token: 0x060079AB RID: 31147 RVA: 0x002ADE1C File Offset: 0x002AC01C
		public RenderTargetIdentifier source { get; set; }

		// Token: 0x170009F7 RID: 2551
		// (get) Token: 0x060079AC RID: 31148 RVA: 0x002ADE28 File Offset: 0x002AC028
		// (set) Token: 0x060079AD RID: 31149 RVA: 0x002ADE30 File Offset: 0x002AC030
		public RenderTargetIdentifier destination { get; set; }

		// Token: 0x170009F8 RID: 2552
		// (get) Token: 0x060079AE RID: 31150 RVA: 0x002ADE3C File Offset: 0x002AC03C
		// (set) Token: 0x060079AF RID: 31151 RVA: 0x002ADE44 File Offset: 0x002AC044
		public RenderTextureFormat sourceFormat { get; set; }

		// Token: 0x170009F9 RID: 2553
		// (get) Token: 0x060079B0 RID: 31152 RVA: 0x002ADE50 File Offset: 0x002AC050
		// (set) Token: 0x060079B1 RID: 31153 RVA: 0x002ADE58 File Offset: 0x002AC058
		public bool flip { get; set; }

		// Token: 0x170009FA RID: 2554
		// (get) Token: 0x060079B2 RID: 31154 RVA: 0x002ADE64 File Offset: 0x002AC064
		// (set) Token: 0x060079B3 RID: 31155 RVA: 0x002ADE6C File Offset: 0x002AC06C
		public PostProcessResources resources { get; internal set; }

		// Token: 0x170009FB RID: 2555
		// (get) Token: 0x060079B4 RID: 31156 RVA: 0x002ADE78 File Offset: 0x002AC078
		// (set) Token: 0x060079B5 RID: 31157 RVA: 0x002ADE80 File Offset: 0x002AC080
		public PropertySheetFactory propertySheets { get; internal set; }

		// Token: 0x170009FC RID: 2556
		// (get) Token: 0x060079B6 RID: 31158 RVA: 0x002ADE8C File Offset: 0x002AC08C
		// (set) Token: 0x060079B7 RID: 31159 RVA: 0x002ADE94 File Offset: 0x002AC094
		public Dictionary<string, object> userData { get; private set; }

		// Token: 0x170009FD RID: 2557
		// (get) Token: 0x060079B8 RID: 31160 RVA: 0x002ADEA0 File Offset: 0x002AC0A0
		// (set) Token: 0x060079B9 RID: 31161 RVA: 0x002ADEA8 File Offset: 0x002AC0A8
		public PostProcessDebugLayer debugLayer { get; internal set; }

		// Token: 0x170009FE RID: 2558
		// (get) Token: 0x060079BA RID: 31162 RVA: 0x002ADEB4 File Offset: 0x002AC0B4
		// (set) Token: 0x060079BB RID: 31163 RVA: 0x002ADEBC File Offset: 0x002AC0BC
		public int width { get; set; }

		// Token: 0x170009FF RID: 2559
		// (get) Token: 0x060079BC RID: 31164 RVA: 0x002ADEC8 File Offset: 0x002AC0C8
		// (set) Token: 0x060079BD RID: 31165 RVA: 0x002ADED0 File Offset: 0x002AC0D0
		public int height { get; set; }

		// Token: 0x17000A00 RID: 2560
		// (get) Token: 0x060079BE RID: 31166 RVA: 0x002ADEDC File Offset: 0x002AC0DC
		// (set) Token: 0x060079BF RID: 31167 RVA: 0x002ADEE4 File Offset: 0x002AC0E4
		public bool stereoActive { get; private set; }

		// Token: 0x17000A01 RID: 2561
		// (get) Token: 0x060079C0 RID: 31168 RVA: 0x002ADEF0 File Offset: 0x002AC0F0
		// (set) Token: 0x060079C1 RID: 31169 RVA: 0x002ADEF8 File Offset: 0x002AC0F8
		public int xrActiveEye { get; private set; }

		// Token: 0x17000A02 RID: 2562
		// (get) Token: 0x060079C2 RID: 31170 RVA: 0x002ADF04 File Offset: 0x002AC104
		// (set) Token: 0x060079C3 RID: 31171 RVA: 0x002ADF0C File Offset: 0x002AC10C
		public int numberOfEyes { get; private set; }

		// Token: 0x17000A03 RID: 2563
		// (get) Token: 0x060079C4 RID: 31172 RVA: 0x002ADF18 File Offset: 0x002AC118
		// (set) Token: 0x060079C5 RID: 31173 RVA: 0x002ADF20 File Offset: 0x002AC120
		public PostProcessRenderContext.StereoRenderingMode stereoRenderingMode { get; private set; }

		// Token: 0x17000A04 RID: 2564
		// (get) Token: 0x060079C6 RID: 31174 RVA: 0x002ADF2C File Offset: 0x002AC12C
		// (set) Token: 0x060079C7 RID: 31175 RVA: 0x002ADF34 File Offset: 0x002AC134
		public int screenWidth { get; set; }

		// Token: 0x17000A05 RID: 2565
		// (get) Token: 0x060079C8 RID: 31176 RVA: 0x002ADF40 File Offset: 0x002AC140
		// (set) Token: 0x060079C9 RID: 31177 RVA: 0x002ADF48 File Offset: 0x002AC148
		public int screenHeight { get; set; }

		// Token: 0x17000A06 RID: 2566
		// (get) Token: 0x060079CA RID: 31178 RVA: 0x002ADF54 File Offset: 0x002AC154
		// (set) Token: 0x060079CB RID: 31179 RVA: 0x002ADF5C File Offset: 0x002AC15C
		public bool isSceneView { get; internal set; }

		// Token: 0x17000A07 RID: 2567
		// (get) Token: 0x060079CC RID: 31180 RVA: 0x002ADF68 File Offset: 0x002AC168
		// (set) Token: 0x060079CD RID: 31181 RVA: 0x002ADF70 File Offset: 0x002AC170
		public PostProcessLayer.Antialiasing antialiasing { get; internal set; }

		// Token: 0x17000A08 RID: 2568
		// (get) Token: 0x060079CE RID: 31182 RVA: 0x002ADF7C File Offset: 0x002AC17C
		// (set) Token: 0x060079CF RID: 31183 RVA: 0x002ADF84 File Offset: 0x002AC184
		public TemporalAntialiasing temporalAntialiasing { get; internal set; }

		// Token: 0x060079D0 RID: 31184 RVA: 0x002ADF90 File Offset: 0x002AC190
		public void Reset()
		{
			this.m_Camera = null;
			this.width = 0;
			this.height = 0;
			this.dlssEnabled = false;
			this.m_sourceDescriptor = new RenderTextureDescriptor(0, 0);
			this.physicalCamera = false;
			this.stereoActive = false;
			this.xrActiveEye = 0;
			this.screenWidth = 0;
			this.screenHeight = 0;
			this.command = null;
			this.source = 0;
			this.destination = 0;
			this.sourceFormat = RenderTextureFormat.ARGB32;
			this.flip = false;
			this.resources = null;
			this.propertySheets = null;
			this.debugLayer = null;
			this.isSceneView = false;
			this.antialiasing = PostProcessLayer.Antialiasing.None;
			this.temporalAntialiasing = null;
			this.uberSheet = null;
			this.autoExposureTexture = null;
			this.logLut = null;
			this.autoExposure = null;
			this.bloomBufferNameID = -1;
			if (this.userData == null)
			{
				this.userData = new Dictionary<string, object>();
			}
			this.userData.Clear();
		}

		// Token: 0x060079D1 RID: 31185 RVA: 0x002AE084 File Offset: 0x002AC284
		public bool IsTemporalAntialiasingActive()
		{
			return false;
		}

		// Token: 0x060079D2 RID: 31186 RVA: 0x002AE088 File Offset: 0x002AC288
		public bool IsDebugOverlayEnabled(DebugOverlay overlay)
		{
			return this.debugLayer.debugOverlay == overlay;
		}

		// Token: 0x060079D3 RID: 31187 RVA: 0x002AE098 File Offset: 0x002AC298
		public void PushDebugOverlay(CommandBuffer cmd, RenderTargetIdentifier source, PropertySheet sheet, int pass)
		{
			this.debugLayer.PushDebugOverlay(cmd, source, sheet, pass);
		}

		// Token: 0x060079D4 RID: 31188 RVA: 0x002AE0AC File Offset: 0x002AC2AC
		private RenderTextureDescriptor GetDescriptor(int depthBufferBits = 0, RenderTextureFormat colorFormat = RenderTextureFormat.Default, RenderTextureReadWrite readWrite = RenderTextureReadWrite.Default)
		{
			RenderTextureDescriptor result = new RenderTextureDescriptor(this.m_sourceDescriptor.width, this.m_sourceDescriptor.height, this.m_sourceDescriptor.colorFormat, depthBufferBits);
			result.dimension = this.m_sourceDescriptor.dimension;
			result.volumeDepth = this.m_sourceDescriptor.volumeDepth;
			result.vrUsage = this.m_sourceDescriptor.vrUsage;
			result.msaaSamples = this.m_sourceDescriptor.msaaSamples;
			result.memoryless = this.m_sourceDescriptor.memoryless;
			result.useMipMap = this.m_sourceDescriptor.useMipMap;
			result.autoGenerateMips = this.m_sourceDescriptor.autoGenerateMips;
			result.enableRandomWrite = this.m_sourceDescriptor.enableRandomWrite;
			result.shadowSamplingMode = this.m_sourceDescriptor.shadowSamplingMode;
			if (colorFormat != RenderTextureFormat.Default)
			{
				result.colorFormat = colorFormat;
			}
			if (readWrite == RenderTextureReadWrite.sRGB)
			{
				result.sRGB = true;
			}
			else if (readWrite == RenderTextureReadWrite.Linear)
			{
				result.sRGB = false;
			}
			else if (readWrite == RenderTextureReadWrite.Default)
			{
				result.sRGB = (QualitySettings.activeColorSpace > ColorSpace.Gamma);
			}
			return result;
		}

		// Token: 0x060079D5 RID: 31189 RVA: 0x002AE1C0 File Offset: 0x002AC3C0
		public void GetScreenSpaceTemporaryRT(CommandBuffer cmd, int nameID, int depthBufferBits = 0, RenderTextureFormat colorFormat = RenderTextureFormat.Default, RenderTextureReadWrite readWrite = RenderTextureReadWrite.Default, FilterMode filter = FilterMode.Bilinear, int widthOverride = 0, int heightOverride = 0)
		{
			RenderTextureDescriptor descriptor = this.GetDescriptor(depthBufferBits, colorFormat, readWrite);
			if (widthOverride > 0)
			{
				descriptor.width = widthOverride;
			}
			if (heightOverride > 0)
			{
				descriptor.height = heightOverride;
			}
			if (this.stereoActive && descriptor.dimension == TextureDimension.Tex2DArray)
			{
				descriptor.dimension = TextureDimension.Tex2D;
			}
			cmd.GetTemporaryRT(nameID, descriptor, filter);
		}

		// Token: 0x060079D6 RID: 31190 RVA: 0x002AE21C File Offset: 0x002AC41C
		public RenderTexture GetScreenSpaceTemporaryRT(int depthBufferBits = 0, RenderTextureFormat colorFormat = RenderTextureFormat.Default, RenderTextureReadWrite readWrite = RenderTextureReadWrite.Default, int widthOverride = 0, int heightOverride = 0)
		{
			RenderTextureDescriptor descriptor = this.GetDescriptor(depthBufferBits, colorFormat, readWrite);
			if (widthOverride > 0)
			{
				descriptor.width = widthOverride;
			}
			if (heightOverride > 0)
			{
				descriptor.height = heightOverride;
			}
			return RenderTexture.GetTemporary(descriptor);
		}

		// Token: 0x0400738F RID: 29583
		public bool dlssEnabled;

		// Token: 0x04007390 RID: 29584
		private Camera m_Camera;

		// Token: 0x040073A5 RID: 29605
		internal PropertySheet uberSheet;

		// Token: 0x040073A6 RID: 29606
		internal Texture autoExposureTexture;

		// Token: 0x040073A7 RID: 29607
		internal LogHistogram logHistogram;

		// Token: 0x040073A8 RID: 29608
		internal Texture logLut;

		// Token: 0x040073A9 RID: 29609
		internal AutoExposure autoExposure;

		// Token: 0x040073AA RID: 29610
		internal int bloomBufferNameID;

		// Token: 0x040073AB RID: 29611
		internal bool physicalCamera;

		// Token: 0x040073AC RID: 29612
		private RenderTextureDescriptor m_sourceDescriptor;

		// Token: 0x0200151B RID: 5403
		public enum StereoRenderingMode
		{
			// Token: 0x040073AE RID: 29614
			MultiPass,
			// Token: 0x040073AF RID: 29615
			SinglePass,
			// Token: 0x040073B0 RID: 29616
			SinglePassInstanced,
			// Token: 0x040073B1 RID: 29617
			SinglePassMultiview
		}
	}
}
