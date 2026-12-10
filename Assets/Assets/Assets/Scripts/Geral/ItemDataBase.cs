using System.Collections.Generic;

public static class ItemDatabase
{
    public static List<ItemData> _itens = new List<ItemData>
    {
        new ItemData("Livro da Força", "+5 de dano nos tiros", TipoItem.Forca, 5f),
        new ItemData("Três Livros da Inteligência", "Atira 20% mais rápido", TipoItem.Inteligencia, 0.8f),
        new ItemData("Filme de Suspense", "+1,5 de velocidade", TipoItem.Ansiedade, 1.5f)
    };
}
