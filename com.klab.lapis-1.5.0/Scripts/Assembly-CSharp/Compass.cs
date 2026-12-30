// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  Compass / Compass.CompassData（全局命名空间）
//  来源：dump_model.json + IDA ARM64（compass.json）
// =============================================================================

using UnityEngine;

public class Compass : MonoBehaviour
{
    [System.Serializable] public class CompassData
    {
        public float headingAccuracy;    // 0x10
        public float magneticHeading;    // 0x14
        public Vector3 rawVector;        // 0x18
        public double timestamp;         // 0x28
        public float trueHeading;        // 0x30

        // RVA: 0x21E3F0C
        public CompassData() : base() { }
    }

    public CompassData LastData;   // 0x18

    // RVA: 0x21E3DAC
    public CompassData GetData()
    {
        if (!Input.compass.enabled) Input.compass.enabled = true;

        CompassData data = LastData;
        data.headingAccuracy = Input.compass.headingAccuracy;
        data.magneticHeading = Input.compass.magneticHeading;
        data.rawVector = Input.compass.rawVector;
        data.timestamp = Input.compass.timestamp;
        data.trueHeading = Input.compass.trueHeading;
        return data;
    }

    // RVA: 0x21E3EA4
    public Compass() : base()
    {
        LastData = new CompassData();
    }
}
