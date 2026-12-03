using UnityEngine;
using ItemsOrbeDeseos;

public class CopiasItems : MonoBehaviour
{
	#region Atributos Públicos:
	public ItemLuces[] _lucesPartida { get; set; }
	public ItemsInventario[] ItemsTotalesPartida { get; set; }

	#endregion

	#region Atributos Privados:
	private ItemLuces[] _lucesOriginales;
	private ItemsInventario[] _ItemsOriginales;
    #endregion

    #region Métodos Básicos:
    private void Awake()
    {
        _lucesOriginales = Resources.LoadAll<ItemLuces>("Items Orbe/Luces");
        _ItemsOriginales = Resources.LoadAll<ItemsInventario>("Items Orbe");
        _lucesPartida = new ItemLuces[_lucesOriginales.Length];
        ItemsTotalesPartida = new ItemsInventario[_ItemsOriginales.Length];
    }
    #endregion

    #region Métodos Publicos:
    public void CopiandoItemsLuces(ItemLuces [] lucesArray)
    {
        for(int i = 0; i < _lucesOriginales.Length; i++)
        {
            lucesArray[i] = Instantiate(_lucesOriginales[i]);
        }
    }

    public void CopiandoItemsInventario(ItemsInventario[] itemsArray)
    {
        for (int i = 0; i < _ItemsOriginales.Length; i++)
        {
            itemsArray[i] = Instantiate(_ItemsOriginales[i]);
        }
    }

    #endregion
}
