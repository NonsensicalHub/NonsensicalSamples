using System.Reflection;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;
using CineShot.Core;
#if UNITY_EDITOR
using NaughtyAttributes;
using UnityEditor;
using UnityEditor.SceneManagement;
#endif
#if CM_V3_OR_NEWER
using Unity.Cinemachine;
#elif CM_2_8_OR_NEWER
using Cinemachine;
#endif

namespace CineShot.Samples
{
    /// <summary>
    /// Demo_RigGallery 场景的 Cinemachine 智能初始化器。
    ///
    /// 这个场景没有把 Cinemachine 锁死在某个版本：
    ///   - CM2（com.unity.cinemachine 2.x）：运镜输出相机用 CinemachineVirtualCamera，主相机用 CinemachineBrain；
    ///   - CM3（com.unity.cinemachine 3.x）：运镜输出相机用 CinemachineCamera，主相机用 CinemachineBrain（脚本 GUID 与 CM2 相同，可直接兼容）。
    ///
    /// 两个版本互不兼容的部分只有运镜输出相机上的虚拟相机组件（CM2 与 CM3 的组件 GUID 不同），
    /// 以及场景里引用它到 CineShotRig / Timeline CinemachineShot 的那几处连线。
    ///
    /// 本组件按“工程当前实际引用的 CM 包版本”补齐并配置缺失/错误的组件、重新连线：
    ///   1. 主相机：CinemachineBrain（SmartUpdate / LateUpdate / EaseInOut 2s，取自当前场景配置）；
    ///   2. 运镜输出相机：当前 CM 版本的虚拟相机（Priority 10、Lens FOV 40 / Near 0.1 / Far 1000、GateFit 2、SensorSize 1x1）；
    ///   3. CineShotRig.m_OutputVcam 指向输出相机组件；
    ///   4. PlayableDirector 中 CinemachineShot.VirtualCamera 的 ExposedReference 指向输出相机组件；
    ///   5. PlayableDirector 中 CinemachineTrack 的绑定指向主相机 CinemachineBrain。
    ///
    /// 运行时 Awake 会自动兜底执行一次；在编辑器里选中本组件，点 Inspector 上的按钮即可把场景初始化/修正到当前 CM 版本。
    /// </summary>
    [DefaultExecutionOrder(-1000)]
    public sealed class CineDemoCinemachineInitializer : MonoBehaviour
    {
        const string k_LogPrefix = "[CineDemo 智能初始化] ";

        [Header("场景引用（默认已指向当前场景中的对象）")]
        [SerializeField] PlayableDirector m_Director;
        [SerializeField] CineShotRig m_Rig;
        [SerializeField] Camera m_MainCamera;
        [SerializeField] Transform m_OutputCamera;
        [Tooltip("Timeline 中 CinemachineShot.VirtualCamera 的 ExposedReference 名称；用于把输出相机重新挂回 CinemachineShot")]
        [SerializeField] string m_ExposedVcamKey = "f15c7d8c299e1fc4fad16c1a5a9a24c5";

        [Header("运镜输出相机配置（取自当前场景）")]
        [SerializeField] int m_VcamPriority = 10;
        [SerializeField] float m_FieldOfView = 40f;
        [SerializeField] float m_OrthographicSize = 10f;
        [SerializeField] float m_NearClipPlane = 0.1f;
        [SerializeField] float m_FarClipPlane = 1000f;
        [SerializeField] float m_Dutch = 0f;
        [SerializeField] Vector2 m_LensShift = Vector2.zero;
        [SerializeField] Camera.GateFitMode m_GateFit = (Camera.GateFitMode)2;
        [SerializeField] Vector2 m_SensorSize = Vector2.one;

        [Header("主相机 CinemachineBrain 配置（取自当前场景）")]
        [SerializeField] bool m_ShowDebugText = false;
        [SerializeField] bool m_ShowCameraFrustum = true;
        [SerializeField] bool m_IgnoreTimeScale = false;
        [SerializeField] float m_DefaultBlendTime = 2f;

        void Awake()
        {
            Initialize(false);
        }

#if UNITY_EDITOR
        [Button("按当前 CM 包版本初始化本场景")]
        void InitializeInEditor()
        {
            Initialize(true);
        }
#endif

        void Initialize(bool editorMode)
        {
            if (!ResolveReferences())
            {
                Debug.LogWarning(k_LogPrefix + "场景引用不完整（Director / Rig / 主相机 / 运镜输出相机），已跳过初始化。", this);
                return;
            }

#if CM_V3_OR_NEWER || CM_2_8_OR_NEWER
            InitializeImpl(editorMode);
#else
            Debug.Log(k_LogPrefix + "未检测到 Cinemachine 包（com.unity.cinemachine），CineShot 将使用空输出，场景无需初始化。", this);
#endif
        }

        bool ResolveReferences()
        {
            if (m_Director == null)
                m_Director = GetComponent<PlayableDirector>();
            if (m_Rig == null)
                m_Rig = GetComponent<CineShotRig>();
            if (m_MainCamera == null)
                m_MainCamera = Camera.main;
            if (m_OutputCamera == null && m_Rig != null && m_Rig.OutputVcam != null)
                m_OutputCamera = m_Rig.OutputVcam.transform;
            if (m_OutputCamera == null)
            {
                var outputGo = GameObject.Find("运镜输出相机");
                if (outputGo != null)
                    m_OutputCamera = outputGo.transform;
            }
            return m_Director != null && m_Rig != null && m_MainCamera != null && m_OutputCamera != null;
        }

#if CM_V3_OR_NEWER || CM_2_8_OR_NEWER
        void InitializeImpl(bool editorMode)
        {
            var mainGo = m_MainCamera.gameObject;
            var outputGo = m_OutputCamera.gameObject;

            var brain = EnsureBrain(mainGo, editorMode, out bool brainAdded);
            ConfigureBrain(brain, editorMode);

            var vcam = EnsureOutputCamera(outputGo, editorMode, out bool vcamAdded);
            ConfigureOutputCamera(vcam, editorMode);

            bool changed = brainAdded || vcamAdded;
            changed |= WireDirector(brain, vcam, editorMode);
            changed |= WireRig(vcam, editorMode);

#if UNITY_EDITOR
            if (editorMode)
            {
                EditorUtility.SetDirty(brain);
                EditorUtility.SetDirty(vcam);
                EditorUtility.SetDirty(m_Director);
                EditorUtility.SetDirty(m_Rig);
                EditorSceneManager.MarkSceneDirty(gameObject.scene);
            }
#endif
            // 运行时兜底：场景是用另一个 CM 版本保存的，刚补好组件/连线，需要让 Timeline 用新的引用重建一次图
            if (!editorMode && changed)
                m_Director.RebuildGraph();

            Debug.Log(k_LogPrefix + "已完成初始化，工程当前 CM 包：" + GetCinemachineVersionLabel()
                      + "；主相机 Brain=" + brain.name + "，输出相机虚拟相机=" + vcam.GetType().Name + "。", this);
        }

        // ------------------------------------------------------------------
        // 主相机：CinemachineBrain（CM2 / CM3 的 Brain 脚本 GUID 相同，组件可直接复用）
        // ------------------------------------------------------------------

        static CinemachineBrain EnsureBrain(GameObject host, bool editorMode, out bool added)
        {
            var brain = host.GetComponent<CinemachineBrain>();
            added = brain == null;
            if (added)
                brain = AddComponent<CinemachineBrain>(host, editorMode);
            return brain;
        }

        void ConfigureBrain(CinemachineBrain brain, bool editorMode)
        {
#if UNITY_EDITOR
            if (editorMode)
                Undo.RecordObject(brain, "Initialize Cinemachine Brain");
#endif
#if CM_V3_OR_NEWER
            brain.ShowDebugText = m_ShowDebugText;
            brain.ShowCameraFrustum = m_ShowCameraFrustum;
            brain.IgnoreTimeScale = m_IgnoreTimeScale;
            brain.UpdateMethod = CinemachineBrain.UpdateMethods.SmartUpdate;
            brain.BlendUpdateMethod = CinemachineBrain.BrainUpdateMethods.LateUpdate;
            brain.DefaultBlend = new CinemachineBlendDefinition(CinemachineBlendDefinition.Styles.EaseInOut, m_DefaultBlendTime);
#else
            brain.m_ShowDebugText = m_ShowDebugText;
            brain.m_ShowCameraFrustum = m_ShowCameraFrustum;
            brain.m_IgnoreTimeScale = m_IgnoreTimeScale;
            brain.m_UpdateMethod = CinemachineBrain.UpdateMethod.SmartUpdate;
            brain.m_BlendUpdateMethod = CinemachineBrain.BrainUpdateMethod.LateUpdate;
            brain.m_DefaultBlend = new CinemachineBlendDefinition(CinemachineBlendDefinition.Style.EaseInOut, m_DefaultBlendTime);
#endif
        }

        // ------------------------------------------------------------------
        // 运镜输出相机：按 CM 版本创建对应虚拟相机并写入当前场景的配置
        // ------------------------------------------------------------------

#if CM_V3_OR_NEWER
        static CinemachineCamera EnsureOutputCamera(GameObject host, bool editorMode, out bool added)
        {
            var cam = host.GetComponent<CinemachineCamera>();
            added = cam == null;
            if (added)
            {
                cam = AddComponent<CinemachineCamera>(host, editorMode);
                // 与当前场景一致：输出相机默认关闭，由 Timeline 的 CinemachineShot / CineShot 接管后再激活
                cam.enabled = false;
            }
            return cam;
        }

        void ConfigureOutputCamera(CinemachineCamera cam, bool editorMode)
        {
#if UNITY_EDITOR
            if (editorMode)
                Undo.RecordObject(cam, "Initialize Cinemachine Camera");
#endif
            cam.Priority = m_VcamPriority;
            cam.OutputChannel = OutputChannels.Default;
            cam.StandbyUpdate = CinemachineVirtualCameraBase.StandbyUpdateMode.RoundRobin;

            var target = cam.Target;
            target.TrackingTarget = null;
            target.LookAtTarget = null;
            target.CustomLookAtTarget = false;
            cam.Target = target;

            var lens = cam.Lens;
            lens.FieldOfView = m_FieldOfView;
            lens.OrthographicSize = m_OrthographicSize;
            lens.NearClipPlane = m_NearClipPlane;
            lens.FarClipPlane = m_FarClipPlane;
            lens.Dutch = m_Dutch;
            lens.ModeOverride = LensSettings.OverrideModes.None;
            lens.PhysicalProperties.GateFit = m_GateFit;
            lens.PhysicalProperties.SensorSize = m_SensorSize;
            lens.PhysicalProperties.LensShift = m_LensShift;
            cam.Lens = lens;
        }
#else
        static CinemachineVirtualCamera EnsureOutputCamera(GameObject host, bool editorMode, out bool added)
        {
            var cam = host.GetComponent<CinemachineVirtualCamera>();
            added = cam == null;
            if (added)
            {
                cam = AddComponent<CinemachineVirtualCamera>(host, editorMode);
                // 与当前场景一致：输出相机默认关闭，由 Timeline 的 CinemachineShot / CineShot 接管后再激活
                cam.enabled = false;
            }
            return cam;
        }

        void ConfigureOutputCamera(CinemachineVirtualCamera cam, bool editorMode)
        {
#if UNITY_EDITOR
            if (editorMode)
                Undo.RecordObject(cam, "Initialize Cinemachine Virtual Camera");
#endif
            cam.m_Priority = m_VcamPriority;
            cam.m_StandbyUpdate = CinemachineVirtualCameraBase.StandbyUpdateMode.RoundRobin;
            cam.m_LookAt = null;
            cam.m_Follow = null;

            var lens = cam.m_Lens;
            lens.FieldOfView = m_FieldOfView;
            lens.OrthographicSize = m_OrthographicSize;
            lens.NearClipPlane = m_NearClipPlane;
            lens.FarClipPlane = m_FarClipPlane;
            lens.Dutch = m_Dutch;
            lens.ModeOverride = LensSettings.OverrideModes.None;
            lens.LensShift = m_LensShift;
            lens.GateFit = m_GateFit;
            lens.SensorSize = m_SensorSize;
            cam.m_Lens = lens;

            // CM2 的虚拟相机需要隐藏子物体 "cm"（CinemachinePipeline）来承载管线组件，与当前场景保持一致
            cam.GetComponentOwner();
        }
#endif

        // ------------------------------------------------------------------
        // 连线
        // ------------------------------------------------------------------

        bool WireDirector(CinemachineBrain brain, Component vcam, bool editorMode)
        {
            bool changed = false;

            // Timeline 的 CinemachineShot.VirtualCamera → 输出相机组件
            if (!string.IsNullOrEmpty(m_ExposedVcamKey))
            {
                var current = m_Director.GetReferenceValue(m_ExposedVcamKey, out bool idValid);
                if (!idValid || current != vcam)
                {
                    m_Director.SetReferenceValue(m_ExposedVcamKey, vcam);
                    changed = true;
                }
            }

            // Timeline 的 CinemachineTrack → 主相机 CinemachineBrain
            var timeline = m_Director.playableAsset as TimelineAsset;
            if (timeline != null)
            {
                foreach (var track in timeline.GetOutputTracks())
                {
                    if (track == null || track.GetType().Name != "CinemachineTrack")
                        continue;
                    if (m_Director.GetGenericBinding(track) != brain)
                    {
                        m_Director.SetGenericBinding(track, brain);
                        changed = true;
                    }
                }
            }
            return changed;
        }

        bool WireRig(Component vcam, bool editorMode)
        {
            if (m_Rig.OutputVcam == vcam)
                return false;

#if UNITY_EDITOR
            if (editorMode)
            {
                var so = new SerializedObject(m_Rig);
                var prop = so.FindProperty("m_OutputVcam");
                if (prop != null)
                {
                    prop.objectReferenceValue = vcam;
                    so.ApplyModifiedProperties();
                }
            }
            else
#endif
            {
                // CineShotRig 只暴露 getter，运行时兜底用反射写入序列化字段
                var field = typeof(CineShotRig).GetField("m_OutputVcam", BindingFlags.Instance | BindingFlags.NonPublic);
                if (field == null)
                    return false;
                field.SetValue(m_Rig, vcam);
            }
            m_Rig.RebuildOutputs();
            return true;
        }

        // ------------------------------------------------------------------
        // 工具
        // ------------------------------------------------------------------

        static T AddComponent<T>(GameObject host, bool editorMode) where T : Component
        {
#if UNITY_EDITOR
            if (editorMode)
                return Undo.AddComponent<T>(host);
#endif
            return host.AddComponent<T>();
        }

        static string GetCinemachineVersionLabel()
        {
#if CM_V3_OR_NEWER || CM_2_8_OR_NEWER
            string version = null;
#if UNITY_EDITOR
            var info = UnityEditor.PackageManager.PackageInfo.FindForAssembly(typeof(CinemachineBrain).Assembly);
            if (info != null)
                version = info.version;
#endif
            if (string.IsNullOrEmpty(version))
                version = CineShot.Compat.CineCapabilityProbe.Current.Version;
#if CM_V3_OR_NEWER
            return "Cinemachine 3.x / Unity.Cinemachine " + version;
#else
            return "Cinemachine 2.x / Cinemachine " + version;
#endif
#else
            return "未检测到";
#endif
        }
#endif
    }
}
