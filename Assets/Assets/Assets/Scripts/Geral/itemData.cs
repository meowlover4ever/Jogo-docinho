using UnityEngine;

public enum TipoItem
{
    Forca,
    Inteligencia,
    Ansiedade
}

[System.Serializable]
public class ItemData
{
    public string _nome;
    public string _descricao;
    public TipoItem _tipo;
    public float _valor;
    public Sprite _imagem;

    public ItemData(string _nomeItem, string _descricaoItem, TipoItem _tipoItem, float _valorItem)
    {
        _nome = _nomeItem;
        _descricao = _descricaoItem;
        _tipo = _tipoItem;
        _valor = _valorItem;
    }
}