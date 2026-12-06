using UnityEngine;

public class DropBau : MonoBehaviour
{
    public GameObject _prefabBau;
    public float _chance = 0.15f;

    public void TentarDropar()
    {
        if (_prefabBau == null) return;

        if (Random.value <= _chance)
        {
            Instantiate(_prefabBau, transform.position, Quaternion.identity);
        }
    }
}