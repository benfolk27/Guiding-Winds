using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    public Slider slider;
    public float max = 5f;
    public RespawnTimer respawnTimer;
    
    void Start()
    {
        slider.maxValue = max;
        slider.value = max;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void change(float value)
    {
        slider.value += value;
        if (this.gameObject.layer == LayerMask.NameToLayer("Enemy") && slider.value <= 0f)
        {
            respawnTimer.TriggerRespawn(this.gameObject);
        }
    }
}
