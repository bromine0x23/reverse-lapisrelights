// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AkBankManager（Wwise Bank 生命周期管理，全局命名空间）
//  来源：Il2CppDumper 元数据 + IDA 反汇编（逐指令还原）
//  已还原：DoUnloadBanks(0x1FC6B58)、Reset(0x1FC6C7C)、
//          LoadInitBank(0x1FC6D18)、UnloadInitBank(0x1FC6E38)、
//          LoadBank(0x1FC6EA8)、LoadBankAsync(0x1FC758C)、
//          UnloadBank(0x1FC77CC)、cctor(0x1FC79B0)，
//          以及 BankHandle / DecodableBankHandle / AsyncBankHandle。
//  依赖：AkSoundEngine（按需子集）、AkBasePathGetter。
// =============================================================================

using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public static class AkBankManager
{
    private static readonly Dictionary<string, BankHandle> m_BankHandles;   // 0x0
    private static readonly List<BankHandle> BanksToUnload;                 // 0x8

    // RVA: 0x1FC6B58
    internal static void DoUnloadBanks()
    {
        int count = BanksToUnload.Count;               // 0x1FC6BBC
        for (int i = 0; i < count; i++)
        {
            BanksToUnload[i].UnloadBank();             // 0x1FC6C20（虚调用 slot 5）
        }

        BanksToUnload.Clear();                         // 0x1FC6C74
    }

    // RVA: 0x1FC6C7C
    internal static void Reset()
    {
        m_BankHandles.Clear();                         // 0x1FC6CE8
        BanksToUnload.Clear();                         // 0x1FC6D10
    }

    // RVA: 0x1FC6D18
    public static void LoadInitBank(bool doReset = true)
    {
        if (doReset)
        {
            Reset();                                   // 0x1FC6D78
        }

        uint bankID;
        AKRESULT result = AkSoundEngine.LoadBank("Init.bnk", out bankID);   // 0x1FC6DB0

        if (result != AKRESULT.AK_Success)             // 0x1FC6DB4
        {
            Debug.LogError("WwiseUnity: Failed load Init.bnk with result:" + result);   // 0x1FC6E24
        }
    }

    // RVA: 0x1FC6E38
    public static void UnloadInitBank()
    {
        AkSoundEngine.UnloadBank("Init.bnk", IntPtr.Zero);   // 0x1FC6EA4
    }

    // RVA: 0x1FC6EA8
    public static void LoadBank(string name, bool decodeBank, bool saveDecodedBank)
    {
        BankHandle handle;
        bool isNew;

        lock (m_BankHandles)                           // 0x1FC6F3C
        {
            if (m_BankHandles.TryGetValue(name, out handle))   // 0x1FC6F7C
            {
                handle.IncRef();                       // 0x1FC6F8C
                isNew = false;                         // 0x1FC6F90（状态标记 0x5A）
            }
            else
            {
                handle = decodeBank
                    ? (BankHandle)new DecodableBankHandle(name, saveDecodedBank)   // 0x1FC6FB8
                    : new BankHandle(name);            // 0x1FC6FDC
                m_BankHandles.Add(name, handle);       // 0x1FC7020
                isNew = true;                          // 0x1FC7024（状态标记 0x54）
            }
        }

        if (isNew)                                     // 0x1FC7058
        {
            handle.LoadBank();                         // 0x1FC7068
        }
    }

    // RVA: 0x1FC758C
    public static void LoadBankAsync(string name, AkCallbackManager.BankCallback callback = null)
    {
        BankHandle handle;
        bool isNew;

        lock (m_BankHandles)
        {
            if (m_BankHandles.TryGetValue(name, out handle))
            {
                handle.IncRef();
                isNew = false;                         // 0x1FC7670（状态标记 0x4F）
            }
            else
            {
                handle = new AsyncBankHandle(name, callback);   // 0x1FC7690
                m_BankHandles.Add(name, handle);       // 0x1FC76DC
                isNew = true;                          // 0x1FC76E0（状态标记 0x49）
            }
        }

        if (isNew)
        {
            handle.LoadBank();                         // 0x1FC7724
        }
    }

    // RVA: 0x1FC77CC
    public static void UnloadBank(string name)
    {
        lock (m_BankHandles)                           // 0x1FC784C
        {
            BankHandle handle;
            if (m_BankHandles.TryGetValue(name, out handle))   // 0x1FC7890
            {
                handle.DecRef();                       // 0x1FC78A0
            }
        }
    }

    // RVA: 0x1FC79B0
    static AkBankManager()
    {
        m_BankHandles = new Dictionary<string, BankHandle>();
        BanksToUnload = new List<BankHandle>();
    }

    // -------------------------------------------------------------------------
    //  嵌套：Bank 句柄
    // -------------------------------------------------------------------------
    public class BankHandle
    {
        public readonly string bankName;   // 0x10
        protected uint m_BankID;           // 0x18
        private int _refCount;             // 0x1C

        public int RefCount
        {
            // RVA: 0x1FC8180
            get { return _refCount; }
            // RVA: 0x1FC8188
            private set { _refCount = value; }
        }

        // RVA: 0x1FC7178
        public BankHandle(string name)
        {
            bankName = name;
        }

        // RVA: 0x1FC74D8
        public void LoadBank()
        {
            if (RefCount == 0)                             // 0x1FC7510
            {
                if (!BanksToUnload.Remove(this))           // 0x1FC7558
                {
                    LogLoadResult(DoLoadBank());           // 0x1FC7574
                }
            }

            IncRef();                                      // 0x1FC7584
        }

        // RVA: 0x1FC8190（虚方法 slot 4）
        public virtual AKRESULT DoLoadBank()
        {
            return AkSoundEngine.LoadBank(bankName, out m_BankID);   // 0x1FC8200
        }

        // RVA: 0x1FC8204（虚方法 slot 5）
        public virtual void UnloadBank()
        {
            AkSoundEngine.UnloadBank(m_BankID, IntPtr.Zero, null, null);   // 0x1FC8278

            lock (m_BankHandles)                           // 0x1FC82B8
            {
                m_BankHandles.Remove(bankName);            // 0x1FC82F4
            }
        }

        // RVA: 0x1FC70DC
        public void IncRef()
        {
            if (RefCount == 0)                             // 0x1FC7110
            {
                BanksToUnload.Remove(this);                // 0x1FC7158
            }

            RefCount++;                                    // 0x1FC7160
        }

        // RVA: 0x1FC7910
        public void DecRef()
        {
            RefCount--;                                    // 0x1FC7948

            if (RefCount == 0)                             // 0x1FC7950
            {
                BanksToUnload.Add(this);                   // 0x1FC79A8
            }
        }

        // RVA: 0x1FC7C04
        protected void LogLoadResult(AKRESULT result)
        {
            if (result == AKRESULT.AK_Success)             // 0x1FC7C44
            {
                return;
            }

            if (!AkSoundEngine.IsInitialized())            // 0x1FC7C70
            {
                return;
            }

            Debug.LogWarning("WwiseUnity: Bank" + bankName + " failed to load (" + result + ")");   // 0x1FC7DD4
        }
    }

    // -------------------------------------------------------------------------
    //  嵌套：可解码 Bank 句柄
    // -------------------------------------------------------------------------
    private class DecodableBankHandle : BankHandle
    {
        private readonly bool decodeBank;          // 0x20
        private readonly string decodedBankPath;   // 0x28
        private readonly bool saveDecodedBank;     // 0x30

        // RVA: 0x1FC71A4
        public DecodableBankHandle(string name, bool save)
            : base(name)
        {
            decodeBank = true;                     // 0x1FC71F4
            saveDecodedBank = save;                // 0x1FC7204

            string bankFileName = name + ".bnk";   // 0x1FC721C
            string language = AkSoundEngine.GetCurrentLanguage();   // 0x1FC724C

            string basePath = AkBasePathGetter.DecodedBankFullPath; // 0x1FC72C8
            decodedBankPath = Path.Combine(basePath, language);     // 0x1FC72F0

            string decodedPath = Path.Combine(decodedBankPath, bankFileName);   // 0x1FC7300

            if (!File.Exists(decodedPath))         // 0x1FC730C
            {
                decodedBankPath = basePath;        // 0x1FC7314
                decodedPath = Path.Combine(decodedBankPath, bankFileName);      // 0x1FC733C

                if (!File.Exists(decodedPath))     // 0x1FC7348
                {
                    return;
                }
            }

            DateTime decodedTime = File.GetLastWriteTime(decodedPath);          // 0x1FC7358
            DateTime sourceTime = File.GetLastWriteTime(
                Path.Combine(AkBasePathGetter.SoundBankBasePath, bankFileName));   // 0x1FC73F0

            decodeBank = decodedTime <= sourceTime;   // 0x1FC7424
        }

        // RVA: 0x1FC8354（override slot 4）
        public override AKRESULT DoLoadBank()
        {
            if (decodeBank)                        // 0x1FC838C
            {
                return AkSoundEngine.LoadAndDecodeBank(bankName, saveDecodedBank, out m_BankID);   // 0x1FC83E0
            }

            if (string.IsNullOrEmpty(decodedBankPath))   // 0x1FC83EC
            {
                return AkSoundEngine.LoadBank(bankName, out m_BankID);   // 0x1FC8434
            }

            AKRESULT result = AkSoundEngine.SetBasePath(decodedBankPath);   // 0x1FC8464
            if (result == AKRESULT.AK_Success)     // 0x1FC846C
            {
                result = AkSoundEngine.LoadBank(bankName, out m_BankID);    // 0x1FC84A0
                AkSoundEngine.SetBasePath(AkBasePathGetter.SoundBankBasePath);   // 0x1FC8518
            }

            return result;
        }

        // RVA: 0x1FC8530（override slot 5）
        public override void UnloadBank()
        {
            if (!decodeBank || !saveDecodedBank)    // 0x1FC8564
            {
                base.UnloadBank();
                return;
            }

            AkSoundEngine.PrepareBank(AkPreparationType.Preparation_Unload, m_BankID);   // 0x1FC85BC
        }
    }

    // -------------------------------------------------------------------------
    //  嵌套：异步 Bank 句柄
    // -------------------------------------------------------------------------
    private class AsyncBankHandle : BankHandle
    {
        private readonly AkCallbackManager.BankCallback bankCallback;   // 0x20

        // RVA: 0x1FC7790
        public AsyncBankHandle(string name, AkCallbackManager.BankCallback callback)
            : base(name)
        {
            bankCallback = callback;
        }

        // RVA: 0x1FC7A54
        private static void GlobalBankCallback(
            uint in_bankID,
            IntPtr in_pInMemoryBankPtr,
            AKRESULT in_eLoadResult,
            object in_Cookie)
        {
            AsyncBankHandle handle = (AsyncBankHandle)in_Cookie;
            AkCallbackManager.BankCallback callback = handle.bankCallback;

            if (in_eLoadResult != AKRESULT.AK_Success)   // 0x1FC7AE0
            {
                handle.LogLoadResult(in_eLoadResult);    // 0x1FC7AF0

                if (in_eLoadResult != AKRESULT.AK_BankAlreadyLoaded)   // 0x1FC7AF8
                {
                    lock (m_BankHandles)                 // 0x1FC7B38
                    {
                        m_BankHandles.Remove(handle.bankName);   // 0x1FC7B74
                    }
                }
            }

            if (callback != null)                        // 0x1FC7B94
            {
                callback(in_bankID, in_pInMemoryBankPtr, in_eLoadResult, null);   // 0x1FC7BAC
            }
        }

        // RVA: 0x1FC80C0（override slot 4）
        public override AKRESULT DoLoadBank()
        {
            return AkSoundEngine.LoadBank(bankName, GlobalBankCallback, this, out m_BankID);   // 0x1FC816C
        }
    }
}
