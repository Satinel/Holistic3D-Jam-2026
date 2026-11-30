using UnityEngine;

public class TigeyText : MonoBehaviour
{
    [SerializeField] float _speed = 1.25f, _destroyTime = 1f;
    [SerializeField] Transform _scrollingObject;

    void Start()
    {
        Destroy(gameObject, _destroyTime);
    }

    void Update()
    {
        _scrollingObject.Translate(_speed * Time.deltaTime * Vector3.up, Space.World);
    }
}
