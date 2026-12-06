using System.Collections;
using UnityEngine;

public class SpawnerBoss : MonoBehaviour
{
    public GameObject _prefabBoss;
    public int _quantidade = 1;
    public int _aumentoPorSpawn = 1;
    public float _intervalo = 60f;
    public float _raioMin = 5f;
    public float _raioMax = 8f;

    private Transform _player;

    void Start()
    {
        _player = GameObject.FindGameObjectWithTag("Player").GetComponent<Transform>();
        StartCoroutine(LoopSpawn());
    }

    IEnumerator LoopSpawn()
    {
        while (true)
        {
            yield return new WaitForSeconds(_intervalo);

            if (_player == null) yield break;

            for (int _i = 0; _i < _quantidade; _i++)
            {
                Vector2 _offset = Random.insideUnitCircle.normalized * Random.Range(_raioMin, _raioMax);
                Vector3 _posicao = _player.position + (Vector3)_offset;
                Instantiate(_prefabBoss, _posicao, Quaternion.identity);
            }

            _quantidade += _aumentoPorSpawn;
        }
    }
}