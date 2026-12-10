using ItemsOrbeDeseos;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BotonItemTienda : MonoBehaviour
{
    #region Atributos Públicos:
	public ItemLuces LuzCompra
	{
		get
		{
			return _luzCompra;

        }
		set 
		{
            _luzCompra = value;
            TextoItemTienda.text = _luzCompra.PrecioDeCompra.ToString() + "$";
            iconoLuz.sprite = _luzCompra.Icono;

        }
	}

    public event Action <ItemLuces> AlPulsarItemTienda;
	#endregion

	#region Atributos Privados:
	private ItemLuces _luzCompra;
	private TextMeshProUGUI TextoItemTienda;
    private Image iconoLuz;
    private Button _botonItemTienda;
    #endregion

    #region Métodos Básicos:
    private void Awake()
    {
        TextoItemTienda = GetComponentInChildren<TextMeshProUGUI>();
        iconoLuz = transform.Find("Icono Item Tienda").GetComponentInChildren<Image>();
        _botonItemTienda = GetComponent<Button>();
        _botonItemTienda.onClick.AddListener(() => AlPulsarItemTienda?.Invoke(LuzCompra));
    }
    #endregion

    #region Métodos Personalizados:
    public void AñadirDescripcion(TextMeshProUGUI textoItem)
    {
        textoItem.text = "La " + _luzCompra.Nombre + " cuesta " + _luzCompra.PrecioDeCompra + "$, obtendrás items de dificulad \"" + _luzCompra.Dificultad + "\" si la mezclas.";
    }
    #endregion
}
