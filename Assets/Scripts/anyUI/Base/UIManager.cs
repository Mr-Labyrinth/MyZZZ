using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    private static UIManager _instance;
    public static UIManager Instance
    {
        get
        {
            if (_instance == null)
            {
                var go = new GameObject("[UIManager]");
                _instance = go.AddComponent<UIManager>();
            }
            return _instance;
        }
    }

    [Header("基础设置")]
    // 关闭最上层弹窗的快捷键，默认是 Esc
    [SerializeField] private bool closeOnEscape = true;
    [SerializeField] private int mainCanvasOrder = 100;
    [SerializeField] private int hudCanvasOrder = -100;

    public Func<string, GameObject> PrefabLoader { get; set; }

    // UIManager 内部维护的几个数据结构
    private readonly Dictionary<string, ControllerBase> _controllers = new Dictionary<string, ControllerBase>();
    private readonly Dictionary<UILevel, RectTransform> _layers = new Dictionary<UILevel, RectTransform>();
    private readonly List<ControllerBase> _popupStack = new List<ControllerBase>();
    private readonly Dictionary<Type, UIFormAttribute> _attrCache = new Dictionary<Type, UIFormAttribute>();

    private Transform _hiddenRoot;
    private bool _inited;

    // Awake 方法确保 UIManager 是单例，并在场景中创建必要的 Canvas 和层级节点
    private void Awake()
    {
        if (_instance != null && _instance != this) { Destroy(gameObject); return; }
        _instance = this;
        DontDestroyOnLoad(gameObject);
        Init();
    }

    // OnDestroy 方法在 UIManager 被销毁时清理单例引用
    private void OnDestroy() { if (_instance == this) _instance = null; }

    // Update 方法监听 Esc 键，关闭最上层弹窗
    private void Update()
    {
        if (!closeOnEscape) return;
#if ENABLE_LEGACY_INPUT_MANAGER
        if (Input.GetKeyDown(KeyCode.Escape)) CloseTopPopup();
#endif
    }

    // Init 方法创建 MainCanvas、HUDCanvas 和各个 UI 层级节点，并确保场景中有 EventSystem
    private void Init()
    {
        if (_inited) return;
        _inited = true;

        if (PrefabLoader == null) PrefabLoader = path => Resources.Load<GameObject>(path);
        EnsureEventSystem();

        _hiddenRoot = new GameObject("[UIHidden]").transform;
        _hiddenRoot.SetParent(transform, false);
        _hiddenRoot.gameObject.SetActive(false);

        // 1. 创建平级的 MainCanvas
        var mainCanvasGo = CreateCanvasGo("MainCanvas", mainCanvasOrder);
        var mainCanvas = mainCanvasGo.GetComponent<Canvas>();

        // 2. 创建平级的 HUDCanvas
        var hudCanvasGo = CreateCanvasGo("HUDCanvas", hudCanvasOrder);
        var hudCanvas = hudCanvasGo.GetComponent<Canvas>();

        // 3. 根据枚举生成对应的层级容器
        foreach (UILevel level in Enum.GetValues(typeof(UILevel)))
        {
            if (level == UILevel.HUD)
            {
                _layers[level] = CreateLayerNode(level, hudCanvas.transform);
            }
            else
            {
                _layers[level] = CreateLayerNode(level, mainCanvas.transform);
            }
        }
    }

    // CreateCanvasGo 方法创建一个新的 Canvas GameObject，
    // 并设置其渲染模式、排序顺序和 CanvasScaler
    private GameObject CreateCanvasGo(string name, int sortingOrder)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        go.transform.SetParent(this.transform, false);

        var canvas = go.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = sortingOrder;

        var scaler = go.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;

        return go;
    }

    // CreateLayerNode 方法创建一个新的 RectTransform 作为指定 UILevel 的层级容器
    private RectTransform CreateLayerNode(UILevel level, Transform parent)
    {
        var go = new GameObject(level.ToString(), typeof(RectTransform));
        go.transform.SetParent(parent, false);
        var rt = (RectTransform)go.transform;
        rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
        rt.localScale = Vector3.one;
        return rt;
    }

    // EnsureEventSystem 方法确保场景中存在 EventSystem，如果不存在则创建一个新的
    private void EnsureEventSystem()
    {
        if (FindFirstObjectByType<EventSystem>() != null) return;
        var go = new GameObject("[EventSystem]");
        go.transform.SetParent(transform, false);
        go.AddComponent<EventSystem>();
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
        go.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
#else
        go.AddComponent<StandaloneInputModule>();
#endif
    }

    // Open 方法根据 Controller 类型打开对应的 UI 窗口，
    // 如果已经存在则激活它，否则实例化新的 Prefab
    public T Open<T>(object arg = null) where T : ControllerBase
    {
        var attr = GetAttr(typeof(T));
        if (attr == null) return null;
        return OpenByPath(attr.Path, attr.Level, arg) as T;
    }

    // OpenByPath 方法根据路径和 UILevel 打开对应的 UI 窗口，
    public ControllerBase OpenByPath(string path, UILevel level, object arg = null)
    {
        if (string.IsNullOrEmpty(path)) { Debug.LogError("[UIManager] path 为空"); return null; }

        if (_controllers.TryGetValue(path, out var ctrl) && ctrl != null)
        {
            if (ctrl.IsOpened) { ctrl.transform.SetAsLastSibling(); return ctrl; }
            Activate(ctrl, arg);
            return ctrl;
        }

        var prefab = PrefabLoader(path);
        if (prefab == null) { Debug.LogError($"[UIManager] 找不到 Prefab：{path}"); return null; }

        var go = Instantiate(prefab);
        ctrl = go.GetComponent<ControllerBase>();
        if (ctrl == null)
        {
            Debug.LogError($"[UIManager] Prefab 根节点没有挂 ControllerBase 子类：{path}");
            Destroy(go);
            return null;
        }

        ctrl.FormName = path;
        ctrl.Level = level;
        ctrl.Init(this);
        _controllers[path] = ctrl;

        Activate(ctrl, arg);
        return ctrl;
    }

    // Activate 方法将 Controller 激活并设置其父节点和层级，同时调用其 OpenInternal 方法
    private void Activate(ControllerBase ctrl, object arg)
    {
        ctrl.transform.SetParent(_layers[ctrl.Level], false);
        ctrl.transform.SetAsLastSibling();
        ctrl.gameObject.SetActive(true);
        ctrl.OpenInternal(arg);
        if (ctrl.Level == UILevel.Popup) PushPopup(ctrl);
    }

    // Close 方法关闭指定的 Controller，如果它是弹窗则从弹窗栈中移除，并将其移动到隐藏节点
    public void Close(ControllerBase ctrl)
    {
        if (ctrl == null || !ctrl.IsOpened) return;
        if (ctrl.Level == UILevel.Popup) _popupStack.Remove(ctrl);
        ctrl.CloseInternal();
        ctrl.transform.SetParent(_hiddenRoot, false);
        ctrl.gameObject.SetActive(false);
    }

    // CloseTopPopup 方法关闭最上层的弹窗，如果没有弹窗则不做任何操作
    public void CloseTopPopup()
    {
        for (int i = _popupStack.Count - 1; i >= 0; i--)
        {
            var ctrl = _popupStack[i];
            if (ctrl != null && ctrl.IsOpened) { Close(ctrl); return; }
            _popupStack.RemoveAt(i);
        }
    }

    // PushPopup 方法将指定的 Controller 移动到弹窗栈的顶部，如果已经存在则先移除再添加
    private void PushPopup(ControllerBase ctrl)
    {
        _popupStack.Remove(ctrl);
        _popupStack.Add(ctrl);
    }

    // ClearCache 方法清理所有已创建的 Controller，并回收它们的资源，同时清空弹窗栈
    public void ClearCache()
    {
        foreach (var kv in _controllers) if (kv.Value != null) kv.Value.Recycle();
        _controllers.Clear();
        _popupStack.Clear();
    }

    // GetAttr 方法获取指定类型的 UIFormAttribute，如果不存在则记录错误日志，并缓存结果
    private UIFormAttribute GetAttr(Type type)
    {
        if (_attrCache.TryGetValue(type, out var attr)) return attr;
        var attrs = type.GetCustomAttributes(typeof(UIFormAttribute), false);
        if (attrs.Length > 0) attr = (UIFormAttribute)attrs[0];
        else Debug.LogError($"[UIManager] {type.Name} 缺少 [UIForm] 特性");
        _attrCache[type] = attr;
        return attr;
    }
}