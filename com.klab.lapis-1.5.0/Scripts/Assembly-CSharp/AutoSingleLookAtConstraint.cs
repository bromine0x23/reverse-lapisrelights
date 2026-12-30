// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AutoSingleLookAtConstraint
//  自动为 LookAtConstraint 绑定单个观察目标。
//  来源：dump_model.json + IDA ARM64。
// =============================================================================

using Oz.GameFramework.Runtime;
using UnityEngine;
using UnityEngine.Animations;

public class AutoSingleLookAtConstraint : MonoBehaviour
{
    [UnityEngine.SerializeField] private LookAtConstraint _lookAtConstraint;
    public int positionIndex;
    public string lookAtName;

    public LookAtConstraint LookAtConstraint
    {
        // RVA: 0x198C684
        get
        {
            if (_lookAtConstraint == null)
            {
                _lookAtConstraint = GetComponent<LookAtConstraint>();
            }
            return _lookAtConstraint;
        }

        // RVA: 0x198C71C
        private set { _lookAtConstraint = value; }
    }

    // RVA: 0x198C724
    private void Awake()
    {
        if (LookAtConstraint.sourceCount >= 1)
        {
            LookAtConstraint.RemoveSource(0);
        }
    }

    // RVA: 0x198C77C
    private void Start()
    {
        DoLookAt();
    }

    // RVA: 0x198C780
    public void DoLookAt()
    {
        if (positionIndex >= 0)
        {
            GameObject gameObject = GameObject.Find("[Predeploy]/ActorLocation");
            if (gameObject != null)
            {
                Transform transform = gameObject.transform.Find(positionIndex.ToString());
                if (transform != null)
                {
                    // RVA: 0x198CA54 (compiler-generated <DoLookAt>b__8_0)
                    Transform source = TransformExtentions.RecursiveFind(
                        transform, t => t.name.Equals(lookAtName));
                    if (source != null)
                    {
                        ConstraintSource constraintSource = new ConstraintSource
                        {
                            sourceTransform = source,
                            weight = 1f,
                        };
                        if (LookAtConstraint.sourceCount >= 1)
                        {
                            LookAtConstraint.SetSource(0, constraintSource);
                        }
                        else
                        {
                            LookAtConstraint.AddSource(constraintSource);
                        }
                    }
                }
            }
        }
        else if (!string.IsNullOrEmpty(lookAtName))
        {
            GameObject gameObject = GameObject.Find(lookAtName);
            if (gameObject != null)
            {
                ConstraintSource constraintSource = new ConstraintSource
                {
                    sourceTransform = gameObject.transform,
                    weight = 1f,
                };
                if (LookAtConstraint.sourceCount >= 1)
                {
                    LookAtConstraint.SetSource(0, constraintSource);
                }
                else
                {
                    LookAtConstraint.AddSource(constraintSource);
                }
            }
        }
    }

    // RVA: 0x198CA44
    public AutoSingleLookAtConstraint()
    {
        positionIndex = -1;
    }
}
