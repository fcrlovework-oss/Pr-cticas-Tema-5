using ItemsOrbeDeseos;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BotonIngrediente : MonoBehaviour
{
    #region Atributos Públicos:
	public ItemLuces ItemLuz
	{
		get
		{
			return _itemLuz;

        }
		set
		{
			_itemLuz = value;
            iconoBoton.sprite = _itemLuz.Icono;
            _descripcionBoton.text = _itemLuz.Cantidad.ToString();

        }
	}
    public event Action <ItemLuces> AlpulsarIngrediente;
	#endregion

	#region Atributos Privados:
	private ItemLuces _itemLuz;
	private Image iconoBoton;
	private TextMeshProUGUI _descripcionBoton;
    private Button _botonIgrediente;
    #endregion

    #region Métodos Básicos:
    private void Awake()
    {
        iconoBoton = transform.Find("Icono").GetComponentInChildren<Image>();
        _descripcionBoton = GetComponentInChildren<TextMeshProUGUI>();
        _botonIgrediente= GetComponent<Button>();
        _botonIgrediente.onClick.AddListener(() =>AlpulsarIngrediente?.Invoke(_itemLuz));
    }
    #endregion

    #region Métodos Personalizados:

    #endregion
}
