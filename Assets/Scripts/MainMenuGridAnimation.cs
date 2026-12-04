using UnityEngine;

public class MainMenuGridAnimation : MonoBehaviour
{
    public float offset = -3f;
    public float speed = 2f;
    public float timer = 0f;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        timer += Time.unscaledDeltaTime;
        transform.position = new Vector3(-3.25f, offset + 0.3f * Mathf.Sin(timer * speed), 0f);
    }
}
