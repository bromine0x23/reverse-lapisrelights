// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  SqlLiteThreadMgr
//  以后台线程执行 SQLite 延迟任务：AddLazyFunc 入栈请求，Update 在活动线程数
//  未满时启动后台线程计算回调，完成后回主线程执行成功回调。
// =============================================================================

using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

public class SqlLiteThreadMgr : MonoBehaviour
{
    private class ThreadObject
    {
        public Action callbackSuceed;
        public Action<string> callbackFailed;
        public string errorMsg;
        public Thread thread;
        public bool isComplete;

        // RVA: 0x1D76950
        public ThreadObject()
        {
        }
    }

    private class ThreadRequest
    {
        public Func<Action> callbackReq;
        public Action<string> callbackFailed;

        // RVA: 0x1D76958
        public ThreadRequest()
        {
        }
    }

    private const int NUM_THREAD = 8;
    private static SqlLiteThreadMgr _instance;
    private Stack<SqlLiteThreadMgr.ThreadRequest> _lazyActions;
    private List<SqlLiteThreadMgr.ThreadObject> _threadObjects;

    public static SqlLiteThreadMgr Instance
    {
        // RVA: 0x1D74398
        get
        {
            if (_instance == null)
            {
                GameObject go = new GameObject("SqlLiteThreadMgr");
                UnityEngine.Object.DontDestroyOnLoad(go);
                _instance = go.AddComponent<SqlLiteThreadMgr>();
            }
            return _instance;
        }
    }

    // RVA: 0x1D76700
    public void Abort()
    {
        if (_threadObjects != null)
        {
            foreach (ThreadObject threadObject in _threadObjects)
            {
                if (threadObject.thread != null)
                {
                    threadObject.thread.Abort();
                }
            }
            _threadObjects.Clear();
        }
        _lazyActions.Clear();
    }

    // RVA: 0x1D7683C
    private void OnDestroy()
    {
        Abort();
    }

    // RVA: 0x1D76840
    private void StartLazyFunc(SqlLiteThreadMgr.ThreadRequest req)
    {
        ThreadObject threadObject = new ThreadObject();
        Thread thread = new Thread(delegate(object obj)
        {
            ThreadObject target = obj as ThreadObject;
            try
            {
                target.callbackSuceed = req.callbackReq();
                target.isComplete = true;
            }
            catch (Exception e)
            {
                target.callbackFailed = req.callbackFailed;
                target.errorMsg = e.Message;
            }
        });
        thread.Start(threadObject);
        _threadObjects.Add(threadObject);
    }

    // RVA: 0x1D744A4
    public void AddLazyFunc(Func<Action> act, Action<string> failed)
    {
        ThreadRequest request = new ThreadRequest
        {
            callbackReq = act,
            callbackFailed = failed,
        };
        _lazyActions.Push(request);
    }

    // RVA: 0x1D76960
    private void Update()
    {
        for (int i = _threadObjects.Count - 1; i >= 0; i--)
        {
            ThreadObject threadObject = _threadObjects[i];
            if (threadObject.isComplete)
            {
                try
                {
                    threadObject.callbackSuceed();
                }
                catch (Exception e)
                {
                    Debug.LogError(e.Message);
                }
                _threadObjects.RemoveAt(i);
            }
        }
        if (_threadObjects.Count <= NUM_THREAD - 1 && _lazyActions.Count > 0)
        {
            ThreadRequest request = _lazyActions.Pop();
            StartLazyFunc(request);
        }
    }

    // RVA: 0x1D76C24
    public SqlLiteThreadMgr()
    {
        _lazyActions = new Stack<ThreadRequest>();
        _threadObjects = new List<ThreadObject>();
    }
}
