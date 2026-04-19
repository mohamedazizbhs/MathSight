using UnityEngine;

public class CustomFunctionProvider : MonoBehaviour
{
    public enum Term
    {
        X, Z,
        X2, Z2,
        AbsX, AbsZ,
        SinX, CosX,
        SinZ, CosZ,
        SinXCosZ,
        Radius2,        // x^2 + z^2
        Gaussian        // exp(-k*(x^2+z^2))
    }

    public enum Op { Add, Sub, Mul }

    [Header("Builder Selection")]
    public Term termA = Term.X2;
    public Op op = Op.Add;
    public Term termB = Term.Z2;

    [Header("Extra")]
    [Tooltip("Utilisé par Gaussian (plus grand = plus serré)")]
    public float gaussianK = 8f;

    [Tooltip("Fréquence pour sin/cos")]
    public float trigFreq = 6.28318f; // 2*pi

    public float ComputeRaw(float nx, float nz)
    {
        float A = EvalTerm(termA, nx, nz);
        float B = EvalTerm(termB, nx, nz);

        return op switch
        {
            Op.Add => A + B,
            Op.Sub => A - B,
            Op.Mul => A * B,
            _ => A + B
        };
    }

    float EvalTerm(Term t, float x, float z)
    {
        switch (t)
        {
            case Term.X: return x;
            case Term.Z: return z;

            case Term.X2: return x * x;
            case Term.Z2: return z * z;

            case Term.AbsX: return Mathf.Abs(x);
            case Term.AbsZ: return Mathf.Abs(z);

            case Term.SinX: return Mathf.Sin(trigFreq * x);
            case Term.CosX: return Mathf.Cos(trigFreq * x);

            case Term.SinZ: return Mathf.Sin(trigFreq * z);
            case Term.CosZ: return Mathf.Cos(trigFreq * z);

            case Term.SinXCosZ: return Mathf.Sin(trigFreq * x) * Mathf.Cos(trigFreq * z);

            case Term.Radius2: return (x * x + z * z);

            case Term.Gaussian:
                return Mathf.Exp(-gaussianK * (x * x + z * z));

            default:
                return 0f;
        }
    }
}