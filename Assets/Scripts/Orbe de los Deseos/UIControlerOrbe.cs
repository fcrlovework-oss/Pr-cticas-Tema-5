using ItemsOrbeDeseos;
using System;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class UIControlerOrbe : MonoBehaviour
{
    #region Propiedades:
    public BotonItemInventario[] ArrayBotonesInventario
    {
        get
        {
            return _arrayBotonesInventario;
        }   
    }

    public event Action <ItemLuces, BotonIngrediente, BotonIngredientesMezcla[]> AñadesIngredienteALaOrbe;
    public event Action <BotonIngredientesMezcla, BotonIngredientesMezcla, BotonMezclar, BotonItemInventario[]> AlPulsarbotonMezcla;
    public event Action<ItemsInventario, TextMeshProUGUI, BotonItemInventario[]> AlPulsarBotonUsar;
    public event Action<ItemsInventario, TextMeshProUGUI, BotonItemInventario[]> AlPulsarBotonVender;
    public event Action <TextMeshProUGUI> AlAccederALaTienda;
    public event System.Action <BotonCompra, TextMeshProUGUI, BotonIngrediente[], int, TextMeshProUGUI> ComprandoLuz;
    //public event Action  AlPulsarbotonInventario;

    #endregion

    #region Atributos Privados:
    [Header("Panel Energia y Monedas")]
    [SerializeField] private TextMeshProUGUI _energiaJugador;
    [SerializeField] private TextMeshProUGUI _monedasJugador;

    [Header("Panel Ingredientes")]
    [SerializeField]private BotonIngrediente _prefabBotonIngrediente;
    [SerializeField]private Transform _panelIngredientes;
    private BotonIngrediente[] _lucesIgredientes;

    [Header("Panel Orbe")]
    [SerializeField]private BotonIngredientesMezcla [] _ingredienteMezcla = new BotonIngredientesMezcla[2];
    [SerializeField]private BotonMezclar _mezclamosIngredientes;
    private Button _botonMezclar;

    [Header("Panel Inventario")]
    [SerializeField]private Button _botonAccesoInventario;
    [SerializeField]private Transform _panelInventario;
    [SerializeField]private Transform _panelPrincipalInventario;
    [SerializeField]private BotonItemInventario _prefabBotonInventario;
    [SerializeField]private BotonItemInventario [] _arrayBotonesInventario = new BotonItemInventario[12];
    [SerializeField]private TextMeshProUGUI _descripcionItems;
    [SerializeField]private BotonesUsarYVender _botonUsar;
    [SerializeField]private BotonesUsarYVender _botonVender;
    private ItemsInventario _itemActual;

    [Header("Panel Tienda")]
    [SerializeField]private Button _botonAccesoTienda;
    [SerializeField]private Transform _panelPrincipalTienda;
    [SerializeField]private Transform _panelTienda;
    [SerializeField]private BotonItemTienda _prefabBotonItemTienda;
    [SerializeField]private TextMeshProUGUI _descripcionItemsTienda;
    [SerializeField]private TextMeshProUGUI _descripcionCantidadAComprar;
    [SerializeField]private BotonCompra _botonDeCompra;
    private int _cantidadAComprar;

    #endregion

    #region Métodos Básicos:
    private void Awake()
    {
        _cantidadAComprar = 0;
        _arrayBotonesInventario = new BotonItemInventario[12];
        _lucesIgredientes = new BotonIngrediente[5];
        _botonMezclar = _mezclamosIngredientes.GetComponent<Button>();
        _mezclamosIngredientes.AlMezclar += () => AlPulsarbotonMezcla?.Invoke(_ingredienteMezcla[0], _ingredienteMezcla[1], _mezclamosIngredientes, _arrayBotonesInventario);
        _botonUsar.AlpulsarBoton += () => AlPulsarBotonUsar?.Invoke(_itemActual, _descripcionItems, _arrayBotonesInventario);
        _botonVender.AlpulsarBoton += () => AlPulsarBotonVender?.Invoke(_itemActual, _descripcionItems, _arrayBotonesInventario);
        _botonAccesoTienda.onClick.AddListener(() => CambioInventario_Tienda(_botonAccesoTienda));
        _botonAccesoInventario.onClick.AddListener(() => CambioInventario_Tienda(_botonAccesoInventario));
        _botonDeCompra.AlRealizarCompra += (botonCompra) => ComprandoLuz(botonCompra, _descripcionItemsTienda, _lucesIgredientes, _cantidadAComprar, _descripcionCantidadAComprar);
    }
    #endregion

    #region Métodos Privados:
    private void CambioInventario_Tienda(Button botonPulsado)
    {
        if (botonPulsado == _botonAccesoTienda) //Accedes a la tienda
        {
            if (!_panelPrincipalTienda.gameObject.activeSelf)
            {
                _descripcionItems.text = "";
                _panelPrincipalTienda.gameObject.SetActive(true);
                AlAccederALaTienda?.Invoke(_descripcionItemsTienda);
                _botonMezclar.interactable = false;
                _panelPrincipalInventario.gameObject.SetActive(false);

            }
            else return;
        }
        else if (botonPulsado == _botonAccesoInventario)
        {
            if(!_panelPrincipalInventario.gameObject.activeSelf)
            {
                _descripcionItemsTienda.text = "";
                _panelPrincipalInventario.gameObject.SetActive(true);
                _botonMezclar.interactable = true;
                _panelPrincipalTienda.gameObject.SetActive(false);
            }
            else return;
        }
    }
    
    #endregion

    #region Métodos Públicos:
    public void BotonesIngredientes(ItemLuces[] arrayLuces)
    {
        for (int i = 0; i < arrayLuces.Length; i++)
        {
            for (int j = 0; j < _lucesIgredientes.Length; j++)
            {
                if (_lucesIgredientes[i] == null)
                {
                    BotonIngrediente botonIngrediente = Instantiate(_prefabBotonIngrediente, _panelIngredientes);
                    _lucesIgredientes[i] = botonIngrediente;
                    botonIngrediente.ItemLuz = arrayLuces[i];
                    botonIngrediente.ItemLuz.Cantidad = 5;
                    botonIngrediente.AlpulsarIngrediente += (luz, botonLuz) => AñadesIngredienteALaOrbe?.Invoke(luz, botonLuz, _ingredienteMezcla);

                }
            }
        }
    }
    public void BotonesTienda(ItemLuces[] arrayLuces, TextMeshProUGUI descripcionItemTienda)
    {
       for (int i = 0; i < arrayLuces.Length; i++)
        {
            BotonItemTienda botonTienda = Instantiate(_prefabBotonItemTienda, _panelTienda);
            botonTienda.LuzCompra = arrayLuces[i];
            botonTienda.AlPulsarItemTienda += (luzSeleccionada) =>
            { 
                botonTienda.AñadirDescripcion(descripcionItemTienda);
                _botonDeCompra.LuzCompra = luzSeleccionada;
                _cantidadAComprar += 1;
                _descripcionCantidadAComprar.text = "Estás comprando... " + _cantidadAComprar;

            };
            _cantidadAComprar =0;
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
