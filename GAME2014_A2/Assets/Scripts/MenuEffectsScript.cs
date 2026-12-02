using UnityEngine;
using UnityEngine.UI;

public class MenuEffectsScript : MonoBehaviour
{
    [SerializeField] float speed = 0.02f;
    RawImage img;
    RectTransform rect;
    float offset;

    void Awake()
    {
        img = GetComponent<RawImage>();
        rect = (RectTransform)transform;
    }

    void Update()
    {
        offset = Mathf.Repeat(offset + speed * Time.deltaTime, 1f);

        Rect r = rect.rect;
        float tileAspect = (float)img.texture.width / img.texture.height;
        float tilesVisible = r.width / (r.height * tileAspect);

        img.uvRect = new Rect(offset, 0f, tilesVisible, 1f);
    }
}
