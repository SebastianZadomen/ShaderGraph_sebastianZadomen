using UnityEngine;

public class DissolveController : MonoBehaviour
{
    public Material dsMaterial;
    public float speed = 0.5f;

    private float dSValue = 0f;
    private bool dissolving = true;

    void Update()
    {
        if (dissolving)
        {
            dSValue += Time.deltaTime * speed;
            if (dSValue >= 1f) dissolving = false;
        }
        else
        {
            dSValue -= Time.deltaTime * speed;
            if (dSValue <= 0f) dissolving = true;
        }

        dsMaterial.SetFloat("_DissolveAmount", dSValue);
    }
}
