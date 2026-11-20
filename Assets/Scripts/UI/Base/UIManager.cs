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

    [SerializeField] private Canvas rootCanvas;
    [SerializeField] private bool closeOnEscape = true;

    public Func<string, GameObject> PrefabLoader { get; set; }

    private readonly Dictionary<string, ControllerBase> _controllers = new Dictionary<string, ControllerBase>();
    private readonly Dictionary<UILevel, RectTransform> _layers = new Dictionary<UILevel, RectTransform>();
    private readonly List<ControllerBase> _popupStack = new List<ControllerBase>();
    private readonly Dictionary<Type, UIFormAttribute> _attrCache = new Dictionary<Type, UIFormAttribute>();

    private Transform _hiddenRoot;
    private bool _inited;

    private void Awake()
    {
        if (_instance != null && _instance != this) { Destroy(gameObject); return; }
        _instance = this;
        DontDestroyOnLoad(gameObject);
        Init();
    }

    private void OnDestroy() { if (_instance == this) _instance = null; }

    private void Update()
    {
        if (!closeOnEscape) return;
#if ENABLE_LEGACY_INPUT_MANAGER
        if (Input.GetKeyDown(KeyCode.Escape)) CloseTopPopup();
#endif
    }

    private void Init()
    {
        if (_inited) return;
        _inited = true;

        if (PrefabLoader == null) PrefabLoader = path => Resources.Load<GameObject>(path);
        if (rootCanvas == null) rootCanvas = CreateCanvas();
        EnsureEventSystem();

        _hiddenRoot = new GameObject("[UIHidden]").transform;
        _hiddenRoot.SetParent(transform, false);
        _hiddenRoot.gameObject.SetActive(false);

        foreach (UILevel level in Enum.GetValues(typeof(UILevel)))
            _layers[level] = CreateLayer(level);
    }

    private Canvas CreateCanvas()
    {
        var go = new GameObject("[UICanvas]", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        go.transform.SetParent(transform, false);
        var canvas = go.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;
        var scaler = go.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;
        return canvas;
    }

    private RectTransform CreateLayer(UILevel level)
    {
        var go = new GameObject(level.ToString(), typeof(RectTransform));
        go.transform.SetParent(rootCanvas.transform, false);
        var rt = (RectTransform)go.transform;
        rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
        rt.localScale = Vector3.one;
        return rt;
    }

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

    public T Open<T>(object arg = null) where T : ControllerBase
    {
        var attr = GetAttr(typeof(T));
        if (attr == null) return null;
        return OpenByPath(attr.Path, attr.Level, arg) as T;
    }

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

    private void Activate(ControllerBase ctrl, object arg)
    {
        ctrl.transform.SetParent(_layers[ctrl.Level], false);
        ctrl.transform.SetAsLastSibling();
        ctrl.gameObject.SetActive(true);
        ctrl.OpenInternal(arg);
        if (ctrl.Level == UILevel.Popup) PushPopup(ctrl);
    }

    public void Close(ControllerBase ctrl)
    {
        if (ctrl == null || !ctrl.IsOpened) return;
        if (ctrl.Level == UILevel.Popup) _popupStack.Remove(ctrl);
        ctrl.CloseInternal();
        ctrl.transform.SetParent(_hiddenRoot, false);
        ctrl.gameObject.SetActive(false);
    }

    public void Close(string path)
    {
        if (_controllers.TryGetValue(path, out var ctrl)) Close(ctrl);
    }

    public void CloseTopPopup()
    {
        for (int i = _popupStack.Count - 1; i >= 0; i--)
        {
            var ctrl = _popupStack[i];
            if (ctrl != null && ctrl.IsOpened) { Close(ctrl); return; }
            _popupStack.RemoveAt(i);
        }
    }

    private void PushPopup(ControllerBase ctrl)
    {
        _popupStack.Remove(ctrl);
        _popupStack.Add(ctrl);
    }

    public void ClearCache()
    {
        foreach (var kv in _controllers) if (kv.Value != null) kv.Value.Recycle();
        _controllers.Clear();
        _popupStack.Clear();
    }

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