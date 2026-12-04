using UnityEngine;

public class LogoPulse : MonoBehaviour
{
    public float speed = 2f;
    public float scaleAmount = 0.06f;

    private Vector3 initialScale;

    void Start()
    {
        //現在のスケールの大きさを保存する
        initialScale = transform.localScale;
    }

    void Update()
    {
        //周期的に変化するサイン波にscaleAmountで制限をかけて、０以下にならないよう１を足す
        float pulse = 1f + Mathf.Sin(Time.time * speed) * scaleAmount;

        transform.localScale = initialScale * pulse;
    }
}