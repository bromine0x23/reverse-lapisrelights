// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  FGTouchInputProvider
//  来源：dump_model.json + IDA ARM64
// =============================================================================

using UnityEngine;

public class FGTouchInputProvider : FGInputProvider
{
    public int maxTouches;                      // 0x18
    public bool fixAndroidTouchIdBug;           // 0x1c
    private int touchIdOffset;                  // 0x20
    private Touch nullTouch;                    // 0x24
    private int[] finger2touchMap;              // 0x68

    // RVA: 0x1753A94
    private void Start()
    {
        finger2touchMap = new int[maxTouches];
    }

    // RVA: 0x1753AEC
    private void Update()
    {
        UpdateFingerTouchMap();
    }

    // RVA: 0x1753AF0
    private void UpdateFingerTouchMap()
    {
        for (int i = 0; i < finger2touchMap.Length; i++)
        {
            finger2touchMap[i] = -1;
        }
        if (fixAndroidTouchIdBug && Input.touchCount >= 1 &&
            Input.touches[0].phase == TouchPhase.Began)
        {
            touchIdOffset = Input.touches[0].fingerId;
        }
        if (Input.touchCount >= 1)
        {
            for (int i = 0; i < Input.touchCount; i++)
            {
                int idx = Input.touches[i].fingerId - touchIdOffset;
                if (idx >= 0 && idx < finger2touchMap.Length)
                {
                    finger2touchMap[idx] = i;
                }
            }
        }
    }

    // RVA: 0x1753C40
    private bool HasValidTouch(int fingerIndex)
    {
        return finger2touchMap[fingerIndex] != -1;
    }

    // RVA: 0x1753C84
    private Touch GetTouch(int fingerIndex)
    {
        int idx = finger2touchMap[fingerIndex];
        if (idx == -1)
        {
            return nullTouch;
        }
        return Input.touches[idx];
    }

    public override int MaxSimultaneousFingers
    {
        // RVA: 0x1753D08
        get
        {
            return maxTouches;
        }
    }

    // RVA: 0x1753D10
    public override void GetInputState(int fingerIndex, out bool down, out Vector2 position)
    {
        down = false;
        position = Vector2.zero;
        if (HasValidTouch(fingerIndex))
        {
            Touch touch = GetTouch(fingerIndex);
            if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled)
            {
                down = false;
            }
            else
            {
                down = true;
                position = touch.position;
            }
        }
    }

    // RVA: 0x1753E1C
    public FGTouchInputProvider() : base()
    {
        maxTouches = 5;
    }
}
