using UnityEngine;

public class ChangingColor : MonoBehaviour
{
    private Material runtimeMaterial;

    void Start()
    {
        Renderer renderer = GetComponent<Renderer>();
        runtimeMaterial = Instantiate(renderer.material);
        renderer.material = runtimeMaterial;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.X))
        {
            Color blueColor = Color.blue;
            runtimeMaterial.SetColor("_color1", blueColor);
        }
    }
}
