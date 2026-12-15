// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  UniWebViewLogger
//  UniWebView 统一日志器：按级别过滤，Critical 输出 LogError。
//  来源：dump_model.json + IDA ARM64。
// =============================================================================

using UnityEngine;

public class UniWebViewLogger
{
    public enum Level
    {
        Verbose = 0,
        Debug = 10,
        Info = 20,
        Critical = 80,
        Off = 99
    }

    private static UniWebViewLogger instance;
    private Level level;

    public Level LogLevel
    {
        // RVA: 0x18A9664
        get { return level; }
        // RVA: 0x18A966C
        set
        {
            Log(Level.Off, "Setting UniWebView logger level to: " + value);
            level = value;
            UniWebViewInterface.SetLogLevel((int)value);
        }
    }

    public static UniWebViewLogger Instance
    {
        // RVA: 0x189DF20
        get
        {
            if (instance == null)
            {
                instance = new UniWebViewLogger(Level.Critical);
            }
            return instance;
        }
    }

    // RVA: 0x18A9810
    private UniWebViewLogger(Level level)
    {
        this.level = level;
    }

    // RVA: 0x18A983C
    public void Verbose(string message)
    {
        Log(Level.Verbose, message);
    }

    // RVA: 0x18A9848
    public void Debug(string message)
    {
        Log(Level.Debug, message);
    }

    // RVA: 0x189DFA8
    public void Info(string message)
    {
        Log(Level.Info, message);
    }

    // RVA: 0x189DFB4
    public void Critical(string message)
    {
        Log(Level.Critical, message);
    }

    // RVA: 0x18A9728
    private void Log(Level level, string message)
    {
        if (this.level > level)
        {
            return;
        }

        string line = "<UniWebView> " + message;
        if (level == Level.Critical)
        {
            UnityEngine.Debug.LogError(line);
        }
        else
        {
            UnityEngine.Debug.Log(line);
        }
    }
}
