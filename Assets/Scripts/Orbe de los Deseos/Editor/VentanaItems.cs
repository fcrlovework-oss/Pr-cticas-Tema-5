using ItemsOrbeDeseos;
using UnityEditor;
using UnityEngine;

public class VentanaItems : EditorWindow
{
    #region Fields:
    //Variables comunes:
    private string _nombre;
    private string _descripcion;
    private Sprite _icono;
    private string _dificultadRango;

    //Variables para calcular dificultad:
    private int _dificultad;
    private string[] _dificultades = { "Baja", "Media", "Alta" };

    //Variables para elegir tipo de Item y para crearlo:
    private int tipoItemSeleciconado;
    private string[] _tiposDeItem = { "Luces", "Comida", "Arma", "Contenedor", "Otros" };
    private bool _creacionItem;

    //Variables Luces
    private Sprite _iconoLuzMezcla;
    private int _precioDeCompra;

    //Variables Comida
    private int _energia;

    //Variables Armas y Otros
    private int _daño;

    //Variables para Objetos contenedores:
    private int _numeroObjetosObtenidos;

    //Variables de todos los items Inventario:
    private int _precioDeVenta;
    private bool _combibable;
    private bool _itemEspecial;

    //Para Combinar Items:
    private ItemsInventario _itemCombinable;
    private ItemsInventario _itemResultante;

    //Variables Otros:
    private bool _itemUsable;
    private bool _itemUsableDaña;
    private bool _itemUsableDaVida;
    #endregion

    #region Métodos Personalizados Públicos:
    //Creamos la opcion "Items Orbe Deseos" dentro de la ventana Window de Unity
    [MenuItem("Window/ Items Orbe Deseos")]
    public static void MostrarVentana()
    {
        GetWindow<VentanaItems>("Creacion Item Orbe Deseos");
    }
    #endregion

    #region Métodos Personalizados Privados:
    //ONGUI dibuja todos los detalles graficos de la ventana que hemos creado.
    private void OnGUI()
    {
        //Titulo y tipo de Item:
        GUILayout.Label ("Vamos a crear un Item...", EditorStyles.boldLabel);

        //Esto crea una barra con tantas opciones como nombres tenga el array.
        tipoItemSeleciconado = EditorGUILayout.Popup("Tipo de Item", tipoItemSeleciconado, _tiposDeItem);
        _dificultad = EditorGUILayout.Popup("Difucultad", _dificultad, _dificultades);
        _dificultadRango = _dificultades[_dificultad];

        //Definimos detalles del Item
        _nombre = EditorGUILayout.TextField("Nombre", _nombre);
        _descripcion = EditorGUILayout.TextField("Descripcion", _descripcion);
        _icono = (Sprite)EditorGUILayout.ObjectField("Icono", _icono, typeof(Sprite), false, GUILayout.Height(EditorGUIUtility.singleLineHeight));

        
        if (tipoItemSeleciconado == 0) CreandoItemsLuces();
        if (tipoItemSeleciconado == 1) CreandoItemsComida();
        if (tipoItemSeleciconado == 2) CreandoItemsArmas();
        if (tipoItemSeleciconado == 3) CreandoItemsContenedor();
        if (tipoItemSeleciconado == 4) CreandoItemsOtros();

        if (GUILayout.Button("Crear Item")) _creacionItem = true;
    }

    private void CreandoArchivoYRuta(ItemsOrbe nuevoItem)
    {
        
        if(!AssetDatabase.IsValidFolder("Assets/Items Orbe")) AssetDatabase.CreateFolder("Assets", "Items Orbe");

        AssetDatabase.CreateAsset(nuevoItem, "Assets/Items Orbe/" + _nombre + ".asset");
        AssetDatabase.SaveAssets();

        EditorUtility.FocusProjectWindow();
        Selection.activeObject = nuevoItem;
        _creacionItem = false;
    }

    #region Metodos privados: Creando Items
    private void CreandoItemsLuces()
    {
        _iconoLuzMezcla = (Sprite)EditorGUILayout.ObjectField("Icono Luz Liberada", _iconoLuzMezcla, typeof(Sprite), false, GUILayout.Height(EditorGUIUtility.singleLineHeight));
        _precioDeCompra = EditorGUILayout.IntField("Precio de Compra", _precioDeCompra);

        if(_creacionItem)
        {
            ItemLuces nuevoItem = ScriptableObject.CreateInstance<ItemLuces>();
            PasandoVariables(nuevoItem);
            nuevoItem.PrecioDeCompra = _precioDeCompra;
            nuevoItem.IconoMezcla = _iconoLuzMezcla;
            CreandoArchivoYRuta(nuevoItem);
        }
    }

    private void CreandoItemsComida()
    {
        _energia = EditorGUILayout.IntField("Energía", _energia);
        CreandoDatosItemsInventario();
        if (_creacionItem)
        {
            ItemsComida nuevoItem = ScriptableObject.CreateInstance<ItemsComida>();
            PasandoVariables(nuevoItem);
            nuevoItem.Energia = _energia;
            DatosItemsInventario(nuevoItem);
            CreandoArchivoYRuta(nuevoItem);
        }
    }
    private void CreandoItemsArmas()
    {
        _energia = EditorGUILayout.IntField("Energía", _energia);
        _daño = EditorGUILayout.IntField("Daño", _daño);
        CreandoDatosItemsInventario();
        if (_creacionItem)
        {
            ItemsArmas nuevoItem = ScriptableObject.CreateInstance<ItemsArmas>();
            PasandoVariables(nuevoItem);
            nuevoItem.Energia = _energia;
            nuevoItem.Daño = _daño;
            DatosItemsInventario(nuevoItem);
            CreandoArchivoYRuta(nuevoItem);
        }
    }
    private void CreandoItemsContenedor()
    {
        EditorGUILayout.Space();
        GUILayout.Label("Los objetos contenedores tienen objetos en su interior, elige cuantos obtienes al abrirlo", EditorStyles.boldLabel);
        _numeroObjetosObtenidos = EditorGUILayout.IntField("Nº Objetos Obtenidos", _numeroObjetosObtenidos);
        CreandoDatosItemsInventario();
        if (_creacionItem)
        {
            ItemsContenedores nuevoItem = ScriptableObject.CreateInstance<ItemsContenedores>();
            PasandoVariables(nuevoItem);
            nuevoItem.NumeroObjetosObtenibles = _numeroObjetosObtenidos;
            DatosItemsInventario(nuevoItem);
            CreandoArchivoYRuta(nuevoItem);
        }
    }
    private void CreandoItemsOtros()
    {
        CreandoDatosItemsInventario();

        EditorGUILayout.Space();

        //Definimos si se puede usar o no.
        _itemUsable = EditorGUILayout.Toggle("¿Va a tener algún uso?", _itemUsable);
        if(_itemUsable)
        {
            //Definimos el tipo de Uso, si hace daño o aporta vida.
            _itemUsableDaña = EditorGUILayout.Toggle("¿Hace daño?", _itemUsableDaña);
            if (_itemUsableDaña) _daño = EditorGUILayout.IntField("Daño", _daño);

            _itemUsableDaVida = EditorGUILayout.Toggle("¿Da vida?", _itemUsableDaVida);
            if (_itemUsableDaVida) _energia = EditorGUILayout.IntField("Energía", _energia);
        }

        if (_creacionItem)
        {
            ItemsOtros nuevoItem = ScriptableObject.CreateInstance<ItemsOtros>();
            PasandoVariables(nuevoItem);
            nuevoItem.Usable = _itemUsable;
            nuevoItem.HaceDaño = _itemUsableDaña;
            nuevoItem.DaVida = _itemUsableDaVida;
            nuevoItem.Energia = _energia;
            nuevoItem.Daño = _daño;
            DatosItemsInventario(nuevoItem);
            CreandoArchivoYRuta(nuevoItem);
        }
    }

    private void CreandoDatosItemsInventario()
    {
        _precioDeVenta = EditorGUILayout.IntField("Precio de Venta", _precioDeVenta);
        _itemEspecial = EditorGUILayout.Toggle("Item Especial", _itemEspecial);
        if (_itemEspecial) GUILayout.Label("Este objeto es Usable pero no puede usarse sin otro Objeto.", EditorStyles.boldLabel);
        _combibable = EditorGUILayout.Toggle("Combinable", _combibable);
        if (_combibable == true)
        {
            _itemCombinable = (ItemsInventario)EditorGUILayout.ObjectField("Objeto Combinable", _itemCombinable, typeof(ItemsInventario), false, GUILayout.Height(EditorGUIUtility.singleLineHeight));
            _itemResultante = (ItemsInventario)EditorGUILayout.ObjectField("Objeto Resultante", _itemResultante, typeof(ItemsInventario), false, GUILayout.Height(EditorGUIUtility.singleLineHeight));
        }
    }
    #endregion

    #region Metodos privados para pasar datos a Items:
    private void PasandoVariables(ItemsOrbe DatosItem)
    {
        DatosItem.Nombre = _nombre;
        DatosItem.Descripcion = _descripcion;
        DatosItem.Icono = _icono;
        DatosItem.Dificultad = _dificultadRango;
    }

    private void DatosItemsInventario(ItemsInventario nuevoItem)
    {
        nuevoItem.Precio = _precioDeVenta;
        nuevoItem.Combinable = _combibable;
        nuevoItem.ItemEspecial = _itemEspecial;
        if(_combibable)
        {
            nuevoItem.ObjetoCombible = _itemCombinable;
            nuevoItem.ObjetoResultante = _itemResultante;
        }
        else
        {
            nuevoItem.ObjetoCombible = null;
            nuevoItem.ObjetoResultante = null;
        }
    }
    #endregion
    #endregion
}
