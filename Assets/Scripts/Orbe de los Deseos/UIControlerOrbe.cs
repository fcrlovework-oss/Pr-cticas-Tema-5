using ItemsOrbeDeseos;
using System;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class UIControlerOrbe : MonoBehaviour
{
    #region Propiedades:
    public event Action <ItemLuces, BotonIngrediente, BotonIngredientesMezcla[]> AñadesIngredienteALaOrbe;
    public event Action <BotonIngredientesMezcla, BotonIngredientesMezcla, BotonMezclar, BotonItemInventario[]> AlPulsarbotonMezcla;
    public event Action<ItemsInventario, TextMeshProUGUI, BotonItemInventario[]> AlPulsarBotonUsar;
    public event Action<ItemsInventario, TextMeshProUGUI, BotonItemInventario[]> AlPulsarBotonVender;
    //public event Action  AlPulsarbotonInventario;

    #endregion

    #region Atributos Privados:
    [Header("Panel Energia y Monedas")]
    [SerializeField] private TextMeshProUGUI _energiaJugador;
    [SerializeField] private TextMeshProUGUI _monedasJugador;

    [Header("Panel Ingredientes")]
    [SerializeField]private BotonIngrediente _prefabBotonIngrediente;
    [SerializeField]private Transform _panelIngredientes;

    [Header("Panel Orbe")]
    [SerializeField]private BotonIngredientesMezcla [] _ingredienteMezcla = new BotonIngredientesMezcla[2];
    [SerializeField]private BotonMezclar _mezclamosIngredientes;

    [Header("Panel Inventario")]
    [SerializeField]private Transform _panelInventario;
    [SerializeField]private BotonItemInventario _prefabBotonInventario;
    [SerializeField]private BotonItemInventario [] _arrayBotonesInventario = new BotonItemInventario[12];
    [SerializeField]private TextMeshProUGUI _descripcionItems;
    [SerializeField]private BotonesUsarYVender _botonUsar;
    [SerializeField]private BotonesUsarYVender _botonVender;
    private ItemsInventario _itemActual;



    #endregion

    #region Métodos Básicos:
    private void Awake()
    {
        _arrayBotonesInventario = new BotonItemInventario[12];
        _mezclamosIngredientes.AlMezclar += () => AlPulsarbotonMezcla?.Invoke(_ingredienteMezcla[0], _ingredienteMezcla[1], _mezclamosIngredientes, _arrayBotonesInventario);
        _botonUsar.AlpulsarBoton += () => AlPulsarBotonUsar?.Invoke(_itemActual, _descripcionItems, _arrayBotonesInventario);
        _botonVender.AlpulsarBoton += () => AlPulsarBotonVender?.Invoke(_itemActual, _descripcionItems, _arrayBotonesInventario);
    }
    #endregion

    #region Métodos Públicos:
    public void BotonesIngredientes(ItemLuces[] arrayLuces)
    {
        for (int i = 0; i < arrayLuces.Length; i++)
        {
            BotonIngrediente botonIngrediente = Instantiate(_prefabBotonIngrediente, _panelIngredientes);
            botonIngrediente.ItemLuz = arrayLuces[i];
            botonIngrediente.ItemLuz.Cantidad = 5;
            botonIngrediente.AlpulsarIngrediente += (luz, botonLuz) => AñadesIngredienteALaOrbe?.Invoke(luz, botonLuz, _ingredienteMezcla);
            
        }
    }

    public void CreandoBotonesInventario(ItemsInventario itemAdquirido)
    {
        for (int i = 0; i < _arrayBotonesInventario.Length; i++)
        {
            if (_arrayBotonesInventario[i] == null)
            {
                BotonItemInventario nuevoBotonItem = Instantiate(_prefabBotonInventario, _panelInventario);
                _arrayBotonesInventario[i] = nuevoBotonItem;
                nuevoBotonItem.ItemInventario = itemAdquirido;
                nuevoBotonItem.AlPulsarItemInventario += (item) =>
                {
                    _descripcionItems.text = item.Descripcion;
                    _itemActual = item;
                };
                break;
            }
            
        }
    }

    public void CambiarDescripcionGeneral(string texto)
    {
        _descripcionItems.text = texto;
    }

    public void ActualizandoEnergiaYMonedasJugador(int Energia, int Monedas)
    {
        _energiaJugador.text = Energia.ToString();
        _monedasJugador.text = Monedas.ToString();
    }

    public void LimpiarItemSeleccionado()
    {
        _itemActual = null;
    }
    #endregion
}
