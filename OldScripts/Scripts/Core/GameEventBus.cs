using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 游戏事件总线 - 改进版事件系统，支持类型安全
/// </summary>
public class GameEventBus : MonoBehaviour
{
    private static GameEventBus _instance;
    public static GameEventBus Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindObjectOfType<GameEventBus>();
                if (_instance == null)
                {
                    GameObject go = new GameObject("GameEventBus");
                    _instance = go.AddComponent<GameEventBus>();
                    DontDestroyOnLoad(go);
                }
            }
            return _instance;
        }
    }
    
    // 使用字典存储事件处理器，key为事件类型
    private Dictionary<Type, List<object>> _eventHandlers = new Dictionary<Type, List<object>>();
    
    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }
        _instance = this;
        DontDestroyOnLoad(gameObject);
    }
    
    /// <summary>
    /// 订阅事件（类型安全版本）
    /// </summary>
    /// <typeparam name="T">事件类型，必须实现IGameEvent</typeparam>
    /// <param name="handler">事件处理器</param>
    public void Subscribe<T>(Action<T> handler) where T : IGameEvent
    {
        Type eventType = typeof(T);
        
        if (!_eventHandlers.ContainsKey(eventType))
        {
            _eventHandlers[eventType] = new List<object>();
        }
        
        // 避免重复订阅
        if (!_eventHandlers[eventType].Contains(handler))
        {
            _eventHandlers[eventType].Add(handler);
        }
    }
    
    /// <summary>
    /// 取消订阅事件
    /// </summary>
    /// <typeparam name="T">事件类型</typeparam>
    /// <param name="handler">事件处理器</param>
    public void Unsubscribe<T>(Action<T> handler) where T : IGameEvent
    {
        Type eventType = typeof(T);
        
        if (_eventHandlers.ContainsKey(eventType))
        {
            _eventHandlers[eventType].Remove(handler);
        }
    }
    
    /// <summary>
    /// 发布事件（类型安全版本）
    /// </summary>
    /// <typeparam name="T">事件类型</typeparam>
    /// <param name="eventData">事件数据</param>
    public void Publish<T>(T eventData) where T : IGameEvent
    {
        Type eventType = typeof(T);
        
        if (_eventHandlers.ContainsKey(eventType))
        {
            // 创建副本以避免在迭代时修改列表
            var handlers = new List<object>(_eventHandlers[eventType]);
            
            foreach (var handlerObj in handlers)
            {
                try
                {
                    var handler = handlerObj as Action<T>;
                    handler?.Invoke(eventData);
                }
                catch (Exception e)
                {
                    Debug.LogError($"Error invoking event handler for {eventType.Name}: {e}");
                }
            }
        }
    }
    
    /// <summary>
    /// 发布空事件（不需要传递数据的事件）
    /// </summary>
    /// <typeparam name="T">事件类型</typeparam>
    public void Publish<T>() where T : IGameEvent, new()
    {
        Publish(new T());
    }
    
    /// <summary>
    /// 清除所有事件订阅（用于场景切换）
    /// </summary>
    public void Clear()
    {
        _eventHandlers.Clear();
    }
    
    /// <summary>
    /// 获取指定事件类型的订阅数量（用于调试）
    /// </summary>
    public int GetSubscriberCount<T>() where T : IGameEvent
    {
        Type eventType = typeof(T);
        return _eventHandlers.ContainsKey(eventType) ? _eventHandlers[eventType].Count : 0;
    }
}
