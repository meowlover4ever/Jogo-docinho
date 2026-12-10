using System.Collections.Generic;
using UnityEngine;

public class Bau : MonoBehaviour
{
    public int _quantidadeDeOpcoes = 3;
    public float _tempoDeVida = 8f;

    public List<ItemData> _itens = new List<ItemData>
    {
        new ItemData("Livro da Força", "+5 de dano nos tiros", TipoItem.Forca, 5f),
        new ItemData("Três Livros da Inteligência", "Atira 20% mais rápido", TipoItem.Inteligencia, 0.8f),
        new ItemData("Filme de Suspense", "+1,5 de velocidade", TipoItem.Ansiedade, 1.5f)
    };

    private Collider2D _colisor;
    private List<ItemData> _opcoes = new List<ItemData>();
    private AtiradorAutomatico _atirador;
    private StatusPersonagem _status;
    private bool _aberto = false;
    private GUIStyle _estiloBotao;
    private GUIStyle _estiloTitulo;

    void Start()
    {
        _colisor = GetComponent<Collider2D>();
        _colisor.isTrigger = true;
        Destroy(gameObject, _tempoDeVida);
    }

    void OnTriggerEnter2D(Collider2D _outro)
    {
        if (_aberto) return;
        if (!_outro.CompareTag("Player")) return;

        _atirador = _outro.GetComponent<AtiradorAutomatico>();
        _status = _outro.GetComponent<StatusPersonagem>();
        _opcoes = SortearItens();
        _aberto = true;
        Time.timeScale = 0f;
    }

    List<ItemData> SortearItens()
    {
        List<ItemData> _copia = new List<ItemData>(_itens);
        List<ItemData> _resultado = new List<ItemData>();
        int _total = Mathf.Min(_quantidadeDeOpcoes, _copia.Count);

        for (int _i = 0; _i < _total; _i++)
        {
            int _indice = Random.Range(0, _copia.Count);
            _resultado.Add(_copia[_indice]);
            _copia.RemoveAt(_indice);
        }

        return _resultado;
    }

    void OnGUI()
    {
        if (!_aberto) return;

        PrepararEstilos();

        float _larguraBotao = 260f;
        float _alturaBotao = 260f;
        float _tamanhoImagem = 100f;
        float _espaco = 20f;
        float _larguraTotal = _opcoes.Count * _larguraBotao + (_opcoes.Count - 1) * _espaco;
        float _inicioX = (Screen.width - _larguraTotal) / 2f;
        float _y = (Screen.height - _alturaBotao) / 2f;

        GUI.Box(new Rect(0f, 0f, Screen.width, Screen.height), GUIContent.none);
        GUI.Label(new Rect(0f, _y - 70f, Screen.width, 50f), "Escolha um item", _estiloTitulo);

        for (int _i = 0; _i < _opcoes.Count; _i++)
        {
            Rect _area = new Rect(_inicioX + _i * (_larguraBotao + _espaco), _y, _larguraBotao, _alturaBotao);
            string _texto = _opcoes[_i]._nome + "\n\n" + _opcoes[_i]._descricao;

            if (GUI.Button(_area, _texto, _estiloBotao))
            {
                Escolher(_opcoes[_i]);
                return;
            }

            if (_opcoes[_i]._imagem != null)
            {
                Rect _areaImagem = new Rect(_area.x + (_larguraBotao - _tamanhoImagem) / 2f, _area.y + 12f, _tamanhoImagem, _tamanhoImagem);
                DesenharImagem(_opcoes[_i]._imagem, _areaImagem);
            }
        }
    }

    void DesenharImagem(Sprite _sprite, Rect _area)
    {
        Texture2D _textura = _sprite.texture;
        Rect _recorte = _sprite.textureRect;
        Rect _uv = new Rect(_recorte.x / _textura.width, _recorte.y / _textura.height, _recorte.width / _textura.width, _recorte.height / _textura.height);

        float _escala = Mathf.Min(_area.width / _recorte.width, _area.height / _recorte.height);
        float _largura = _recorte.width * _escala;
        float _altura = _recorte.height * _escala;
        Rect _destino = new Rect(_area.x + (_area.width - _largura) / 2f, _area.y + (_area.height - _altura) / 2f, _largura, _altura);

        GUI.DrawTextureWithTexCoords(_destino, _textura, _uv);
    }

    void PrepararEstilos()
    {
        if (_estiloBotao != null) return;

        _estiloBotao = new GUIStyle(GUI.skin.button);
        _estiloBotao.fontSize = 16;
        _estiloBotao.wordWrap = true;
        _estiloBotao.alignment = TextAnchor.MiddleCenter;
        _estiloBotao.padding = new RectOffset(10, 10, 120, 10);

        _estiloTitulo = new GUIStyle(GUI.skin.label);
        _estiloTitulo.fontSize = 30;
        _estiloTitulo.alignment = TextAnchor.MiddleCenter;
        _estiloTitulo.normal.textColor = Color.white;
    }

    void Escolher(ItemData _item)
    {
        AplicarItem(_item);
        _aberto = false;
        Time.timeScale = 1f;
        Destroy(gameObject);
    }

    void AplicarItem(ItemData _item)
    {
        switch (_item._tipo)
        {
            case TipoItem.Forca:
                if (_atirador != null) _atirador.AumentarDano(_item._valor);
                break;
            case TipoItem.Inteligencia:
                if (_atirador != null) _atirador.ReduzirIntervalo(_item._valor);
                break;
            case TipoItem.Ansiedade:
                if (_status != null) _status._velocidade += _item._valor;
                break;
        }
    }
}
