using System.Collections;
using UnityEngine;

public class SpawnerInimigos : MonoBehaviour
{
    public GameObject _prefabInimigo;
    public int _quantidade = 3;
    public float _intervaloMin = 3f;
    public float _intervaloMax = 8f;
    public float _raioMin = 4f;
    public float _raioMax = 7f;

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
            yield return new WaitForSeconds(Random.Range(_intervaloMin, _intervaloMax));

            if (_player == null) yield break;

            for (int _i = 0; _i < _quantidade; _i++)
            {
                Vector2 _offset = Random.insideUnitCircle.normalized * Random.Range(_raioMin, _raioMax);
                Vector3 _posicao = _player.position + (Vector3)_offset;
                Instantiate(_prefabInimigo, _posicao, Quaternion.identity);
            }
        }
    }
}
