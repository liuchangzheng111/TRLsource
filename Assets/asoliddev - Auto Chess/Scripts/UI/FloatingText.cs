using UnityEngine;
using TMPro;

/// <summary>
/// 伤害类型枚举
/// </summary>
public enum DamageType 
{ 
    Physical,   // 物理伤害
    Magical,    // 魔法伤害
    Real        // 真实伤害
}

/// <summary>
/// 浮动文本系统 - 显示伤害、治疗等数值的浮动文本
/// </summary>
public class FloatingText : MonoBehaviour
{
    [Header("组件引用")]
    [SerializeField] private CanvasGroup _canvasGroup;
    [SerializeField] private TextMeshPro _textMesh;
    
    [Header("移动设置")]
    [Tooltip("文本移动速度")]
    [SerializeField] private float _speed = 3f;
    
    [Tooltip("文本淡出时间")]
    [SerializeField] private float _fadeOutTime = 1f;
    
    [Header("显示设置")]
    [Tooltip("普通伤害字体大小")]
    [SerializeField] private float _normalFontSize = 25f;
    
    [Tooltip("暴击伤害字体大小")]
    [SerializeField] private float _criticalFontSize = 60f;
    
    [Header("颜色设置")]
    [Tooltip("物理伤害颜色")]
    [SerializeField] private Color32 _physicalColor = new Color32(234, 159, 73, 255);
    
    [Tooltip("魔法伤害颜色")]
    [SerializeField] private Color32 _magicalColor = new Color32(86, 143, 245, 255);
    
    [Tooltip("真实伤害颜色")]
    [SerializeField] private Color32 _realColor = new Color32(255, 255, 255, 255);
    
    [Tooltip("治疗颜色")]
    [SerializeField] private Color32 _healColor = new Color32(0, 255, 0, 255);
    
    private Vector3 _moveDirection;
    private float _timer = 0f;
    private bool _isInitialized = false;
    
    private void Awake()
    {
        _canvasGroup = GetComponent<CanvasGroup>();
        if (_canvasGroup == null)
        {
            _canvasGroup = gameObject.AddComponent<CanvasGroup>();
        }
        
        _textMesh = GetComponent<TextMeshPro>();
        if (_textMesh == null)
        {
            _textMesh = gameObject.AddComponent<TextMeshPro>();
        }
    }
    
    private void Update()
    {
        if (!_isInitialized) return;
        
        // 移动文本
        transform.position += _moveDirection * _speed * Time.deltaTime;
        
        // 更新淡出效果
        _timer += Time.deltaTime;
        float fade = Mathf.Clamp01((_fadeOutTime - _timer) / _fadeOutTime);
        
        if (_canvasGroup != null)
        {
            _canvasGroup.alpha = fade;
        }
        
        // 淡出完成后销毁
        if (fade <= 0)
        {
            Destroy(gameObject);
        }
    }
    
    /// <summary>
    /// 初始化浮动文本（伤害）
    /// </summary>
    /// <param name="startPosition">起始位置（世界坐标）</param>
    /// <param name="damage">伤害值</param>
    /// <param name="damageType">伤害类型</param>
    /// <param name="isCritical">是否暴击</param>
    public void InitDamage(Vector3 startPosition, float damage, DamageType damageType, bool isCritical = false)
    {
        Init(startPosition, Mathf.RoundToInt(damage).ToString(), damageType, isCritical);
    }
    
    /// <summary>
    /// 初始化浮动文本（治疗）
    /// </summary>
    /// <param name="startPosition">起始位置（世界坐标）</param>
    /// <param name="healAmount">治疗量</param>
    public void InitHeal(Vector3 startPosition, float healAmount)
    {
        Init(startPosition, $"+{Mathf.RoundToInt(healAmount)}", DamageType.Real, false, true);
    }
    
    /// <summary>
    /// 初始化浮动文本（通用）
    /// </summary>
    /// <param name="startPosition">起始位置（世界坐标）</param>
    /// <param name="text">显示文本</param>
    /// <param name="damageType">伤害类型</param>
    /// <param name="isCritical">是否暴击</param>
    /// <param name="isHeal">是否为治疗</param>
    private void Init(Vector3 startPosition, string text, DamageType damageType, bool isCritical, bool isHeal = false)
    {
        // 设置位置
        // 对于World Space Canvas，直接使用世界坐标
        // 对于Screen Space Canvas，需要转换为屏幕坐标
        if (WorldCanvasManager.Instance != null && WorldCanvasManager.Instance.WorldCanvas != null)
        {
            Canvas canvas = WorldCanvasManager.Instance.WorldCanvas;
            if (canvas.renderMode == RenderMode.WorldSpace)
            {
                // World Space Canvas：直接使用世界坐标
                transform.position = startPosition;
            }
            else
            {
                // Screen Space Canvas：需要转换为屏幕坐标
                Camera camera = canvas.worldCamera != null ? canvas.worldCamera : Camera.main;
                if (camera != null)
                {
                    transform.position = camera.WorldToScreenPoint(startPosition);
                }
                else
                {
                    transform.position = startPosition;
                }
            }
        }
        else
        {
            transform.position = startPosition;
        }
        
        // 设置文本
        if (_textMesh != null)
        {
            _textMesh.text = text;
            
            // 设置颜色
            if (isHeal)
            {
                _textMesh.color = _healColor;
            }
            else
            {
                switch (damageType)
                {
                    case DamageType.Physical:
                        _textMesh.color = _physicalColor;
                        break;
                    case DamageType.Magical:
                        _textMesh.color = _magicalColor;
                        break;
                    case DamageType.Real:
                        _textMesh.color = _realColor;
                        break;
                }
            }
            
            // 设置字体样式
            if (isCritical)
            {
                _textMesh.fontStyle = FontStyles.Bold;
                _textMesh.fontSize = _criticalFontSize;
            }
            else
            {
                _textMesh.fontStyle = FontStyles.Normal;
                _textMesh.fontSize = _normalFontSize;
            }
        }
        
        // 设置移动方向（随机向上）
        _moveDirection = new Vector3(
            Random.Range(-0.5f, 0.5f), 
            1f, 
            Random.Range(-0.5f, 0.5f)
        ).normalized;
        
        // 重置计时器
        _timer = 0f;
        _isInitialized = true;
        
        // 设置初始透明度
        if (_canvasGroup != null)
        {
            _canvasGroup.alpha = 1f;
        }
    }
}
