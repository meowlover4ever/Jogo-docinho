using System.Collections;
using UnityEngine;

public class AtiradorInimigo : MonoBehaviour
{
    public GameObject _prefabBala;
    public float _intervalo = 3f;

    private Transform _meuTransform;

    void Start()
    {
        _meuTransform = GetComponent<Transform>();
        StartCoroutine(LoopTiro());
    }

    IEnumerator LoopTiro()
    {
        while (true)
        {
            yield return new WaitForSeconds(_intervalo);

            Transform _alvo = BuscarPlayerMaisProximo();

            if (_alvo == null) continue;

            Vector2 _direcao = (_alvo.position - _meuTransform.position).normalized;
            GameObject _bala = Instantiate(_prefabBala, _meuTransform.position, Quaternion.identity);
            _bala.GetComponent<BalaInimiga>().Definir(_direcao);
        }
    }

    Transform BuscarPlayerMaisProximo()
    {
        GameObject[] _players = GameObject.FindGameObjectsWithTag("Player");
        Transform _maisProximo = null;
        float _menorDistancia = Mathf.Infinity;

        foreach (GameObject _player in _players)
        {
            float _distancia = Vector2.Distance(_meuTransform.position, _player.transform.position);

            if (_distancia < _menorDistancia)
            {
                _menorDistancia = _distancia;
                _maisProximo = _player.transform;
            }
        }

        return _maisProximo;
    }
}