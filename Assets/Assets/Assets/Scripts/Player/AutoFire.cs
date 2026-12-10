using System.Collections;
using UnityEngine;

public class AtiradorAutomatico : MonoBehaviour
{
    public GameObject _prefabBala;
    public float _intervalo = 4f;
    public float _intervaloMinimo = 0.5f;
    public float _bonusDano = 0f;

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

            Transform _alvo = BuscarInimigoMaisProximo();

            if (_alvo == null) continue;

            Vector2 _direcao = (_alvo.position - _meuTransform.position).normalized;
            GameObject _bala = Instantiate(_prefabBala, _meuTransform.position, Quaternion.identity);
            Bala _scriptBala = _bala.GetComponent<Bala>();
            _scriptBala._dano += _bonusDano;
            _scriptBala.Definir(_direcao);
        }
    }

    Transform BuscarInimigoMaisProximo()
    {
        GameObject[] _inimigos = GameObject.FindGameObjectsWithTag("Inimigo");
        Transform _maisProximo = null;
        float _menorDistancia = Mathf.Infinity;

        foreach (GameObject _inimigo in _inimigos)
        {
            float _distancia = Vector2.Distance(_meuTransform.position, _inimigo.transform.position);

            if (_distancia < _menorDistancia)
            {
                _menorDistancia = _distancia;
                _maisProximo = _inimigo.transform;
            }
        }

        return _maisProximo;
    }

    public void AumentarDano(float _valor)
    {
        _bonusDano += _valor;
    }

    public void ReduzirIntervalo(float _multiplicador)
    {
        _intervalo = Mathf.Max(_intervalo * _multiplicador, _intervaloMinimo);
    }
}