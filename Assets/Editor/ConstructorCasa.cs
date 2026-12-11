using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.Collections.Generic;

// Menú: Practica VR > Construir escena de la casa
// Crea la escena Assets/Scenes/Casa.unity con casa, muebles, jardín, personaje,
// luces, sonidos y todos los scripts conectados.
public static class ConstructorCasa
{
    const string RutaMat = "Assets/Materiales";
    const string RutaEscena = "Assets/Scenes/Casa.unity";
    static Transform raiz;

    [MenuItem("Practica VR/Construir escena de la casa")]
    public static void Construir()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        var escena = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
        var camVieja = GameObject.Find("Main Camera");
        if (camVieja) Object.DestroyImmediate(camVieja);

        // ---------- Materiales ----------
        var mPasto   = Mat("Pasto",   new Color(0.30f, 0.55f, 0.22f), 0.1f);
        var mPiso    = Mat("PisoMadera", new Color(0.55f, 0.37f, 0.22f), 0.45f);
        var mPared   = Mat("Pared",   new Color(0.93f, 0.89f, 0.80f), 0.2f);
        var mParedInt= Mat("ParedInterior", new Color(0.80f, 0.88f, 0.93f), 0.2f);
        var mTecho   = Mat("Techo",   new Color(0.55f, 0.22f, 0.18f), 0.3f);
        var mPuerta  = Mat("Puerta",  new Color(0.40f, 0.24f, 0.12f), 0.5f);
        var mMarco   = Mat("Marco",   new Color(0.95f, 0.95f, 0.95f), 0.4f);
        var mSofa    = Mat("Sofa",    new Color(0.20f, 0.35f, 0.65f), 0.2f);
        var mMadera  = Mat("Madera",  new Color(0.45f, 0.30f, 0.18f), 0.5f);
        var mTapete  = Mat("Tapete",  new Color(0.75f, 0.30f, 0.30f), 0.05f);
        var mCama    = Mat("Cama",    new Color(0.95f, 0.95f, 0.98f), 0.1f);
        var mCobija  = Mat("Cobija",  new Color(0.45f, 0.25f, 0.55f), 0.1f);
        var mNegro   = Mat("Negro",   new Color(0.05f, 0.05f, 0.05f), 0.8f);
        var mMetal   = Mat("Metal",   new Color(0.7f, 0.7f, 0.72f), 0.8f, 1f);
        var mPiedra  = Mat("Piedra",  new Color(0.6f, 0.6f, 0.58f), 0.2f);
        var mTronco  = Mat("Tronco",  new Color(0.35f, 0.22f, 0.12f), 0.1f);
        var mHojas   = Mat("Hojas",   new Color(0.18f, 0.45f, 0.15f), 0.1f);
        var mPiel    = Mat("Piel",    new Color(0.93f, 0.75f, 0.60f), 0.3f);
        var mCamisa  = Mat("Camisa",  new Color(0.90f, 0.45f, 0.10f), 0.2f);
        var mPantalon= Mat("Pantalon",new Color(0.15f, 0.20f, 0.40f), 0.2f);
        var mFoco    = MatEmisivo("Foco", new Color(1f, 0.85f, 0.6f), 3f);
        var mVidrio  = MatVidrio("Vidrio", new Color(0.6f, 0.8f, 1f, 0.25f));
        var mConcreto= Mat("Concreto", new Color(0.62f, 0.62f, 0.6f), 0.15f);
        var mCoche   = Mat("Coche",   new Color(0.75f, 0.08f, 0.08f), 0.85f, 0.4f);
        var mPorton  = Mat("Porton",  new Color(0.85f, 0.85f, 0.88f), 0.5f, 0.6f);
        var mFaro    = MatEmisivo("Faro", Color.white, 2f);
        var mCalavera= MatEmisivo("Calavera", new Color(1f, 0.1f, 0.05f), 2f);
        var mFluorescente = MatEmisivo("Fluorescente", new Color(0.9f, 0.95f, 1f), 3f);

        // ---------- Exterior ----------
        raiz = new GameObject("Exterior").transform;
        var piso = GameObject.CreatePrimitive(PrimitiveType.Plane);
        piso.name = "Pasto"; piso.transform.SetParent(raiz);
        piso.transform.localScale = new Vector3(6, 1, 6);
        piso.GetComponent<Renderer>().sharedMaterial = mPasto;
        Estatico(piso);

        for (int i = 0; i < 5; i++)   // camino de piedras
            Caja("Piedra" + i, new Vector3(-0.5f, 0f, -9.5f + i * 1.1f), new Vector3(0.5f, 0.04f, -8.9f + i * 1.1f), mPiedra);

        Vector3[] arboles = { new Vector3(-8, 0, -6), new Vector3(12, 0, -8), new Vector3(-9, 0, 5), new Vector3(9, 0, 4), new Vector3(1, 0, 10) };
        for (int i = 0; i < arboles.Length; i++)
        {
            var a = new GameObject("Arbol" + i).transform; a.SetParent(raiz); a.position = arboles[i];
            Prim(PrimitiveType.Cylinder, "Tronco", arboles[i] + Vector3.up * 1.2f, new Vector3(0.4f, 1.2f, 0.4f), mTronco, a, true);
            Prim(PrimitiveType.Sphere, "Copa", arboles[i] + Vector3.up * 3.2f, new Vector3(2.6f, 2.4f, 2.6f), mHojas, a, false);
        }

        // ---------- Casa (10 x 8 m, dos cuartos) ----------
        raiz = new GameObject("Casa").transform;
        float y0 = 0.1f, y1 = 3.1f;
        Caja("Piso", new Vector3(-5.1f, 0f, -4.1f), new Vector3(5.1f, y0, 4.1f), mPiso);

        // Pared frontal (z = -4) con puerta (x -0.6..0.6) y ventana (x 2..3.5)
        Caja("ParedFrente_Izq", new Vector3(-5.1f, y0, -4.1f), new Vector3(-0.6f, y1, -3.9f), mPared);
        Caja("ParedFrente_SobrePuerta", new Vector3(-0.6f, 2.3f, -4.1f), new Vector3(0.6f, y1, -3.9f), mPared);
        Caja("ParedFrente_Centro", new Vector3(0.6f, y0, -4.1f), new Vector3(2f, y1, -3.9f), mPared);
        Caja("ParedFrente_BajoVentana", new Vector3(2f, y0, -4.1f), new Vector3(3.5f, 1f, -3.9f), mPared);
        Caja("ParedFrente_SobreVentana", new Vector3(2f, 2.2f, -4.1f), new Vector3(3.5f, y1, -3.9f), mPared);
        Caja("ParedFrente_Der", new Vector3(3.5f, y0, -4.1f), new Vector3(5.1f, y1, -3.9f), mPared);
        Vidrio("Ventana_Frente", new Vector3(2f, 1f, -4.02f), new Vector3(3.5f, 2.2f, -3.98f), mVidrio);

        // Pared trasera
        Caja("ParedAtras", new Vector3(-5.1f, y0, 3.9f), new Vector3(5.1f, y1, 4.1f), mPared);

        // Pared izquierda con ventana (z -2.25..-0.75)
        Caja("ParedIzq_A", new Vector3(-5.1f, y0, -3.9f), new Vector3(-4.9f, y1, -2.25f), mPared);
        Caja("ParedIzq_Bajo", new Vector3(-5.1f, y0, -2.25f), new Vector3(-4.9f, 1f, -0.75f), mPared);
        Caja("ParedIzq_Sobre", new Vector3(-5.1f, 2.2f, -2.25f), new Vector3(-4.9f, y1, -0.75f), mPared);
        Caja("ParedIzq_B", new Vector3(-5.1f, y0, -0.75f), new Vector3(-4.9f, y1, 3.9f), mPared);
        Vidrio("Ventana_Izq", new Vector3(-5.02f, 1f, -2.25f), new Vector3(-4.98f, 2.2f, -0.75f), mVidrio);

        // Pared derecha con ventana en la recámara (z 2..3.2)
        Caja("ParedDer_A", new Vector3(4.9f, y0, -3.9f), new Vector3(5.1f, y1, 2f), mPared);
        Caja("ParedDer_Bajo", new Vector3(4.9f, y0, 2f), new Vector3(5.1f, 1f, 3.2f), mPared);
        Caja("ParedDer_Sobre", new Vector3(4.9f, 2.2f, 2f), new Vector3(5.1f, y1, 3.2f), mPared);
        Caja("ParedDer_B", new Vector3(4.9f, y0, 3.2f), new Vector3(5.1f, y1, 3.9f), mPared);
        Vidrio("Ventana_Der", new Vector3(4.98f, 1f, 2f), new Vector3(5.02f, 2.2f, 3.2f), mVidrio);

        // Pared interior (z = 1) con paso en x 1.5..2.5
        Caja("ParedInterior_Izq", new Vector3(-4.9f, y0, 0.9f), new Vector3(1.5f, y1, 1.1f), mParedInt);
        Caja("ParedInterior_Sobre", new Vector3(1.5f, 2.3f, 0.9f), new Vector3(2.5f, y1, 1.1f), mParedInt);
        Caja("ParedInterior_Der", new Vector3(2.5f, y0, 0.9f), new Vector3(4.9f, y1, 1.1f), mParedInt);

        // Techo
        Caja("Techo", new Vector3(-5.5f, y1, -4.5f), new Vector3(5.5f, 3.35f, 4.5f), mTecho);
        Caja("Escalon", new Vector3(-0.9f, 0f, -4.7f), new Vector3(0.9f, 0.08f, -4.1f), mPiedra);

        // ---------- Puerta con bisagra ----------
        var bisagra = new GameObject("Puerta_Bisagra").transform;
        bisagra.SetParent(raiz); bisagra.position = new Vector3(-0.6f, y0, -4f);
        var hoja = Caja("Puerta_Hoja", new Vector3(-0.6f, y0, -4.04f), new Vector3(0.6f, 2.3f, -3.96f), mPuerta, bisagra, true, false);
        Prim(PrimitiveType.Sphere, "Manija", new Vector3(0.45f, 1.1f, -4.08f), Vector3.one * 0.08f, mMetal, hoja.transform, false, false);
        var audioPuerta = bisagra.gameObject.AddComponent<AudioSource>();
        Audio3D(audioPuerta, false, 0.9f);
        var puerta = bisagra.gameObject.AddComponent<Puerta>();
        puerta.hoja = hoja.transform; puerta.fuente = audioPuerta;
        puerta.sonidoAbrir = Clip("puerta_abrir"); puerta.sonidoCerrar = Clip("puerta_cerrar");

        // ---------- Muebles: sala ----------
        var sala = new GameObject("Muebles_Sala").transform; sala.SetParent(raiz);
        Caja("Tapete", new Vector3(-3.5f, y0, -3f), new Vector3(0f, y0 + 0.02f, -0.3f), mTapete, sala, false);
        Caja("Sofa_Base", new Vector3(-4.7f, y0, -3.2f), new Vector3(-3.8f, 0.55f, -1f), mSofa, sala);
        Caja("Sofa_Respaldo", new Vector3(-4.85f, y0, -3.2f), new Vector3(-4.55f, 1.1f, -1f), mSofa, sala);
        Caja("Sofa_BrazoA", new Vector3(-4.7f, y0, -3.35f), new Vector3(-3.8f, 0.8f, -3.15f), mSofa, sala);
        Caja("Sofa_BrazoB", new Vector3(-4.7f, y0, -1.05f), new Vector3(-3.8f, 0.8f, -0.85f), mSofa, sala);
        Caja("Mesa_Cubierta", new Vector3(-3.2f, 0.45f, -2.6f), new Vector3(-2.2f, 0.5f, -1.6f), mMadera, sala);
        Caja("Mesa_Base", new Vector3(-2.8f, y0, -2.2f), new Vector3(-2.6f, 0.45f, -2f), mMadera, sala);
        Caja("Mueble_TV", new Vector3(-0.8f, y0, 0.4f), new Vector3(1.0f, 0.6f, 0.85f), mMadera, sala);
        Caja("TV", new Vector3(-0.5f, 0.6f, 0.6f), new Vector3(0.7f, 1.3f, 0.68f), mNegro, sala);

        // ---------- Muebles: recámara ----------
        var rec = new GameObject("Muebles_Recamara").transform; rec.SetParent(raiz);
        Caja("Cama_Base", new Vector3(-4.8f, y0, 1.7f), new Vector3(-3.0f, 0.45f, 3.85f), mMadera, rec);
        Caja("Cama_Colchon", new Vector3(-4.75f, 0.45f, 1.75f), new Vector3(-3.05f, 0.65f, 3.8f), mCama, rec);
        Caja("Cama_Cobija", new Vector3(-4.78f, 0.5f, 1.72f), new Vector3(-3.02f, 0.68f, 3.0f), mCobija, rec);
        Caja("Almohada", new Vector3(-4.5f, 0.65f, 3.3f), new Vector3(-3.3f, 0.8f, 3.7f), mCama, rec);
        Caja("Cabecera", new Vector3(-4.8f, y0, 3.8f), new Vector3(-3.0f, 1.2f, 3.88f), mMadera, rec);
        Caja("Buro", new Vector3(-2.9f, y0, 3.3f), new Vector3(-2.3f, 0.6f, 3.85f), mMadera, rec);
        Caja("Ropero", new Vector3(3.3f, y0, 3.2f), new Vector3(4.85f, 2.2f, 3.85f), mMadera, rec);

        // Radio con música 3D
        var radioGO = Caja("Radio", new Vector3(-2.8f, 0.6f, 3.45f), new Vector3(-2.4f, 0.85f, 3.7f), mNegro, rec, true, false);
        Prim(PrimitiveType.Cylinder, "Bocina", new Vector3(-2.6f, 0.72f, 3.44f), new Vector3(0.15f, 0.01f, 0.15f), mMetal, rec, false, false)
            .transform.rotation = Quaternion.Euler(90, 0, 0);
        var musica = radioGO.AddComponent<AudioSource>();
        musica.clip = Clip("radio_musica"); musica.loop = true; musica.playOnAwake = true;
        Audio3D(musica, true, 0.6f); musica.minDistance = 1f; musica.maxDistance = 12f;
        var clickRadio = radioGO.AddComponent<AudioSource>(); Audio3D(clickRadio, false, 1f);
        var radio = radioGO.AddComponent<Radio>();
        radio.musica = musica; radio.fuenteClick = clickRadio; radio.sonidoClick = Clip("click");

        // ---------- Comedor (modelos .obj de Assets/Modelos/Comedor) ----------
        CrearComedor(mMadera, mCamisa, mVidrio, mNegro);

        // ---------- Cochera ----------
        var cochera = new GameObject("Cochera").transform; cochera.SetParent(raiz);
        Caja("Cochera_Piso", new Vector3(5.1f, 0f, -4.1f), new Vector3(9.5f, 0.03f, 1.8f), mConcreto, cochera);
        Caja("Cochera_ParedDer", new Vector3(9.3f, 0f, -4.1f), new Vector3(9.5f, 2.8f, 1.8f), mPared, cochera);
        Caja("Cochera_ParedAtras", new Vector3(5.1f, 0f, 1.6f), new Vector3(9.3f, 2.8f, 1.8f), mPared, cochera);
        Caja("Cochera_PosteIzq", new Vector3(5.1f, 0f, -4.1f), new Vector3(5.5f, 2.8f, -3.9f), mPared, cochera);
        Caja("Cochera_PosteDer", new Vector3(9.1f, 0f, -4.1f), new Vector3(9.3f, 2.8f, -3.9f), mPared, cochera);
        Caja("Cochera_Dintel", new Vector3(5.5f, 2.4f, -4.1f), new Vector3(9.1f, 2.8f, -3.9f), mPared, cochera);
        Caja("Cochera_Techo", new Vector3(5.1f, 2.8f, -4.3f), new Vector3(9.7f, 2.95f, 2.0f), mTecho, cochera);
        Caja("Entrada_Coche", new Vector3(5.5f, 0f, -9.5f), new Vector3(9.1f, 0.03f, -4.1f), mConcreto, raiz);

        // Portón que sube (gira sobre su borde de arriba)
        var bisagraPorton = new GameObject("Porton_Bisagra").transform;
        bisagraPorton.SetParent(cochera); bisagraPorton.position = new Vector3(7.3f, 2.4f, -4.1f);
        var hojaPorton = Caja("Porton_Hoja", new Vector3(5.5f, 0.05f, -4.15f), new Vector3(9.1f, 2.4f, -4.07f), mPorton, bisagraPorton, true, false);
        for (int i = 1; i < 5; i++)   // líneas del portón
            Caja("Porton_Linea" + i, new Vector3(5.5f, 0.05f + i * 0.47f, -4.17f), new Vector3(9.1f, 0.08f + i * 0.47f, -4.15f), mMetal, hojaPorton.transform, false, false);
        var audioPorton = bisagraPorton.gameObject.AddComponent<AudioSource>(); Audio3D(audioPorton, false, 1f);
        var porton = bisagraPorton.gameObject.AddComponent<Puerta>();
        porton.hoja = hojaPorton.transform; porton.fuente = audioPorton;
        porton.eje = Vector3.right; porton.anguloAbierta = -88f; porton.velocidad = 2f; porton.nombre = "portón";
        porton.sonidoAbrir = Clip("puerta_abrir"); porton.sonidoCerrar = Clip("puerta_cerrar");

        // Coche hecho con primitivas
        var coche = new GameObject("Coche").transform; coche.SetParent(cochera);
        Caja("Carroceria", new Vector3(6.5f, 0.3f, -2.6f), new Vector3(8.1f, 0.95f, 1.2f), mCoche, coche);
        Caja("Cabina", new Vector3(6.65f, 0.95f, -1.5f), new Vector3(7.95f, 1.4f, 0.5f), mNegro, coche);
        Caja("Toldo", new Vector3(6.6f, 1.4f, -1.45f), new Vector3(8.0f, 1.46f, 0.45f), mCoche, coche, false);
        Caja("FaroIzq", new Vector3(6.65f, 0.65f, -2.63f), new Vector3(6.95f, 0.8f, -2.59f), mFaro, coche, false);
        Caja("FaroDer", new Vector3(7.65f, 0.65f, -2.63f), new Vector3(7.95f, 0.8f, -2.59f), mFaro, coche, false);
        Caja("CalaveraIzq", new Vector3(6.65f, 0.65f, 1.19f), new Vector3(6.95f, 0.8f, 1.23f), mCalavera, coche, false);
        Caja("CalaveraDer", new Vector3(7.65f, 0.65f, 1.19f), new Vector3(7.95f, 0.8f, 1.23f), mCalavera, coche, false);
        foreach (float rx in new[] { 6.47f, 8.13f })
            foreach (float rz in new[] { -1.7f, 0.4f })
                Prim(PrimitiveType.Cylinder, "Llanta", new Vector3(rx, 0.32f, rz), new Vector3(0.62f, 0.1f, 0.62f), mNegro, coche, false)
                    .transform.rotation = Quaternion.Euler(0f, 0f, 90f);

        // ---------- Iluminación ----------
        var luces = new GameObject("Iluminacion").transform;
        var sol = GameObject.Find("Directional Light");
        if (!sol) sol = new GameObject("Directional Light", typeof(Light));
        sol.name = "Sol"; sol.transform.SetParent(luces);
        sol.transform.rotation = Quaternion.Euler(45f, -35f, 0f);
        var luzSol = sol.GetComponent<Light>();
        luzSol.type = LightType.Directional; luzSol.shadows = LightShadows.Soft; luzSol.intensity = 1.3f;
        luzSol.color = new Color(1f, 0.95f, 0.85f);

        var luzSala = LuzPunto("Luz_Sala", new Vector3(-1.5f, 2.7f, -1.5f), luces);
        var focoSala = Prim(PrimitiveType.Sphere, "Foco_Sala", new Vector3(-1.5f, 2.95f, -1.5f), Vector3.one * 0.3f, mFoco, luces, false, false);
        var luzComedor = LuzPunto("Luz_Comedor", new Vector3(3f, 2.4f, -1.6f), luces);
        var focoComedor = Prim(PrimitiveType.Sphere, "Foco_Comedor", new Vector3(3f, 2.62f, -1.6f), Vector3.one * 0.25f, mFoco, luces, false, false);
        Prim(PrimitiveType.Cylinder, "Cable_Comedor", new Vector3(3f, 2.9f, -1.6f), new Vector3(0.02f, 0.2f, 0.02f), mNegro, luces, false, false);
        var luzCochera = LuzPunto("Luz_Cochera", new Vector3(7.3f, 2.5f, -1.2f), luces);
        var tubo = Caja("Tubo_Cochera", new Vector3(6.8f, 2.72f, -1.25f), new Vector3(7.8f, 2.78f, -1.15f), mFluorescente, luces, false, false);
        var luzRec = LuzPunto("Luz_Recamara", new Vector3(-1f, 2.7f, 2.5f), luces);
        var focoRec = Prim(PrimitiveType.Sphere, "Foco_Recamara", new Vector3(-1f, 2.95f, 2.5f), Vector3.one * 0.3f, mFoco, luces, false, false);

        var porche = new GameObject("Luz_Porche").AddComponent<Light>();
        porche.transform.SetParent(luces);
        porche.transform.position = new Vector3(0f, 3f, -4.8f);
        porche.transform.rotation = Quaternion.Euler(80f, 0f, 0f);
        porche.type = LightType.Spot; porche.spotAngle = 90f; porche.range = 8f; porche.intensity = 3f;
        porche.color = new Color(1f, 0.8f, 0.5f); porche.shadows = LightShadows.Soft;

        // Interruptores
        var intSala = Caja("Interruptor_Sala", new Vector3(-1.06f, 1.21f, -3.9f), new Vector3(-0.94f, 1.39f, -3.86f), mMarco, raiz, true, false);
        ConfigInterruptor(intSala, "la sala y comedor", new[] { luzSala, luzComedor }, new[] { focoSala, focoComedor });
        var intRec = Caja("Interruptor_Recamara", new Vector3(1.0f, 1.21f, 1.1f), new Vector3(1.12f, 1.39f, 1.14f), mMarco, raiz, true, false);
        ConfigInterruptor(intRec, "la recámara", new[] { luzRec }, new[] { focoRec });
        var intCochera = Caja("Interruptor_Cochera", new Vector3(9.26f, 1.21f, -3.56f), new Vector3(9.3f, 1.39f, -3.44f), mMarco, raiz, true, false);
        ConfigInterruptor(intCochera, "la cochera", new[] { luzCochera }, new[] { tubo });

        // Día / noche
        var dn = new GameObject("DiaNoche").AddComponent<DiaNoche>();
        dn.transform.SetParent(luces);
        dn.sol = luzSol; dn.lucesDeNoche = new[] { porche };

        // Post-procesado (perfil que ya trae el proyecto URP)
        var perfil = AssetDatabase.LoadAssetAtPath<VolumeProfile>("Assets/Settings/SampleSceneProfile.asset");
        if (perfil)
        {
            var vol = new GameObject("PostProcesado").AddComponent<Volume>();
            vol.transform.SetParent(luces);
            vol.isGlobal = true; vol.sharedProfile = perfil;
        }

        // ---------- Sonidos ----------
        var sonidos = new GameObject("Sonidos").transform;
        var amb = new GameObject("Ambiente_Exterior").AddComponent<AudioSource>();
        amb.transform.SetParent(sonidos);
        amb.clip = Clip("ambiente"); amb.loop = true; amb.playOnAwake = true; amb.volume = 0.35f; amb.spatialBlend = 0f;

        var zona = new GameObject("Trigger_Bienvenida");
        zona.transform.SetParent(sonidos);
        zona.transform.position = new Vector3(0f, 1.2f, -3.4f);
        var bc = zona.AddComponent<BoxCollider>(); bc.isTrigger = true; bc.size = new Vector3(1.2f, 2.2f, 0.6f);
        var campana = zona.AddComponent<AudioSource>(); Audio3D(campana, false, 0.8f);
        var st = zona.AddComponent<SonidoTrigger>(); st.fuente = campana; st.sonido = Clip("campana");

        // ---------- Personaje ----------
        CrearPersonaje(mPiel, mCamisa, mPantalon, mNegro);

        // ---------- Guardar ----------
        EditorSceneManager.MarkSceneDirty(escena);
        if (!AssetDatabase.IsValidFolder("Assets/Scenes")) AssetDatabase.CreateFolder("Assets", "Scenes");
        EditorSceneManager.SaveScene(escena, RutaEscena);
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(RutaEscena, true) };
        AssetDatabase.SaveAssets();
        Debug.Log("Escena de la casa creada en " + RutaEscena + ". Dale Play para probar.");
    }

    // ================= Comedor =================
    static void CrearComedor(Material madera, Material tela, Material vidrio, Material negro)
    {
        var mVidrioVerde = MatVidrio("VidrioVerde", new Color(0.2f, 0.6f, 0.25f, 0.55f));
        var mPlastico   = MatVidrio("PlasticoGarrafon", new Color(0.55f, 0.75f, 1f, 0.3f));
        var mAgua       = MatVidrio("Agua", new Color(0.35f, 0.6f, 0.95f, 0.35f));
        var mCeramica   = Mat("Ceramica", new Color(0.97f, 0.97f, 0.95f), 0.85f);
        var mCafe       = Mat("Cafe", new Color(0.23f, 0.12f, 0.05f), 0.9f);
        var mTapaAzul   = Mat("TapaAzul", new Color(0.1f, 0.3f, 0.85f), 0.6f);
        var mTapaRoja   = Mat("TapaRoja", new Color(0.8f, 0.1f, 0.1f), 0.6f);
        var mEtiqueta   = Mat("Etiqueta", new Color(0.95f, 0.85f, 0.3f), 0.3f);
        var mSilla      = Mat("MaderaClara", new Color(0.7f, 0.52f, 0.33f), 0.45f);

        var comedor = new GameObject("Comedor").transform; comedor.SetParent(raiz);
        float piso = 0.1f, mesaY = piso + 0.75f;

        var mesa = Modelo("mesa", comedor, new Vector3(3f, piso, -1.6f), 0f,
            new Dictionary<string, Material> { { "Cubierta", madera }, { "Marco", madera }, { "Patas", madera } }, true);
        Modelo("silla", comedor, new Vector3(3f, piso, -2.35f), 180f,
            new Dictionary<string, Material> { { "Asiento", mSilla }, { "Respaldo", mSilla }, { "Patas", mSilla } }, true);
        Modelo("silla", comedor, new Vector3(3f, piso, -0.85f), 0f,
            new Dictionary<string, Material> { { "Asiento", mSilla }, { "Respaldo", mSilla }, { "Patas", mSilla } }, true);

        Modelo("garrafon", comedor, new Vector3(3.4f, mesaY, -1.55f), 0f,
            new Dictionary<string, Material> { { "Garrafon", mPlastico }, { "Agua", mAgua }, { "Tapa", mTapaAzul } }, false);
        Modelo("botella", comedor, new Vector3(2.95f, mesaY, -1.8f), 0f,
            new Dictionary<string, Material> { { "Botella", mVidrioVerde }, { "Tapa", mTapaRoja }, { "Etiqueta", mEtiqueta } }, false);
        Modelo("vaso", comedor, new Vector3(2.7f, mesaY, -1.45f), 0f,
            new Dictionary<string, Material> { { "Vidrio", vidrio }, { "Agua", mAgua } }, false);
        Modelo("taza", comedor, new Vector3(2.45f, mesaY, -1.75f), 30f,
            new Dictionary<string, Material> { { "Taza", mCeramica }, { "Asa", mCeramica }, { "Cafe", mCafe } }, false);
    }

    static GameObject Modelo(string archivo, Transform padre, Vector3 pos, float giroY,
                             Dictionary<string, Material> materiales, bool conCollider)
    {
        string ruta = "Assets/Modelos/Comedor/" + archivo + ".obj";
        var asset = AssetDatabase.LoadAssetAtPath<GameObject>(ruta);
        if (asset == null) { Debug.LogWarning("No encontré el modelo " + ruta); return null; }
        var go = (GameObject)PrefabUtility.InstantiatePrefab(asset);
        go.name = char.ToUpper(archivo[0]) + archivo.Substring(1);
        go.transform.SetParent(padre, false);
        go.transform.position = pos;
        go.transform.rotation = Quaternion.Euler(0f, giroY, 0f);

        Bounds limites = new Bounds(pos, Vector3.zero);
        bool primero = true;
        foreach (var r in go.GetComponentsInChildren<Renderer>())
        {
            string n = r.gameObject.name;
            Material m = null;
            foreach (var par in materiales) if (n.StartsWith(par.Key)) { m = par.Value; break; }
            if (m != null) r.sharedMaterial = m;
            if (primero) { limites = r.bounds; primero = false; } else limites.Encapsulate(r.bounds);
        }
        if (conCollider)
        {
            var bc = go.AddComponent<BoxCollider>();
            bc.center = go.transform.InverseTransformPoint(limites.center);
            bc.size = limites.size;
        }
        return go;
    }

    // ================= Personaje =================
    static void CrearPersonaje(Material piel, Material camisa, Material pantalon, Material negro)
    {
        var jugador = new GameObject("Jugador");
        jugador.tag = "Player";
        jugador.transform.position = new Vector3(0f, 0.1f, -9f);

        var cc = jugador.AddComponent<CharacterController>();
        cc.height = 1.8f; cc.radius = 0.35f; cc.center = new Vector3(0f, 0.9f, 0f);

        var cuerpo = new GameObject("Cuerpo").transform;
        cuerpo.SetParent(jugador.transform, false);

        var piernaIzq = Pivote("PiernaIzq_Pivote", cuerpo, new Vector3(-0.13f, 0.9f, 0f));
        var piernaDer = Pivote("PiernaDer_Pivote", cuerpo, new Vector3(0.13f, 0.9f, 0f));
        var brazoIzq = Pivote("BrazoIzq_Pivote", cuerpo, new Vector3(-0.36f, 1.5f, 0f));
        var brazoDer = Pivote("BrazoDer_Pivote", cuerpo, new Vector3(0.36f, 1.5f, 0f));

        var partes = new List<Renderer>();
        partes.Add(Parte(PrimitiveType.Capsule, "PiernaIzq", piernaIzq, new Vector3(0, -0.45f, 0), new Vector3(0.22f, 0.45f, 0.22f), pantalon));
        partes.Add(Parte(PrimitiveType.Capsule, "PiernaDer", piernaDer, new Vector3(0, -0.45f, 0), new Vector3(0.22f, 0.45f, 0.22f), pantalon));
        partes.Add(Parte(PrimitiveType.Capsule, "BrazoIzq", brazoIzq, new Vector3(0, -0.33f, 0), new Vector3(0.15f, 0.35f, 0.15f), camisa));
        partes.Add(Parte(PrimitiveType.Capsule, "BrazoDer", brazoDer, new Vector3(0, -0.33f, 0), new Vector3(0.15f, 0.35f, 0.15f), camisa));
        partes.Add(Parte(PrimitiveType.Capsule, "Torso", cuerpo, new Vector3(0, 1.2f, 0), new Vector3(0.5f, 0.4f, 0.3f), camisa));
        partes.Add(Parte(PrimitiveType.Sphere, "Cabeza", cuerpo, new Vector3(0, 1.75f, 0), Vector3.one * 0.34f, piel));
        partes.Add(Parte(PrimitiveType.Sphere, "OjoIzq", cuerpo, new Vector3(-0.07f, 1.79f, 0.15f), Vector3.one * 0.06f, negro));
        partes.Add(Parte(PrimitiveType.Sphere, "OjoDer", cuerpo, new Vector3(0.07f, 1.79f, 0.15f), Vector3.one * 0.06f, negro));
        partes.Add(Parte(PrimitiveType.Cube, "Gorra", cuerpo, new Vector3(0, 1.92f, 0.05f), new Vector3(0.36f, 0.08f, 0.42f), pantalon));

        var pivoteCam = Pivote("PivoteCamara", jugador.transform, new Vector3(0f, 1.7f, 0f));
        var camGO = new GameObject("Main Camera");
        camGO.tag = "MainCamera";
        camGO.transform.SetParent(pivoteCam, false);
        camGO.transform.localPosition = new Vector3(0f, 0f, -3.5f);
        var cam = camGO.AddComponent<Camera>();
        cam.nearClipPlane = 0.05f; cam.fieldOfView = 65f;
        camGO.AddComponent<AudioListener>();
        cam.GetUniversalAdditionalCameraData().renderPostProcessing = true;

        var pasos = jugador.AddComponent<AudioSource>();
        pasos.playOnAwake = false; pasos.spatialBlend = 0f; pasos.volume = 0.5f;

        var mov = jugador.AddComponent<PlayerMovement>();
        mov.pivoteCamara = pivoteCam; mov.camara = camGO.transform;
        mov.cuerpo = partes.ToArray();
        mov.audioPasos = pasos; mov.sonidoPaso = Clip("paso");

        jugador.AddComponent<Interactor>();

        var anim = jugador.AddComponent<AnimacionPersonaje>();
        anim.movimiento = mov;
        anim.piernaIzq = piernaIzq; anim.piernaDer = piernaDer;
        anim.brazoIzq = brazoIzq; anim.brazoDer = brazoDer;
    }

    // ================= Ayudantes =================
    static Material Mat(string nombre, Color color, float suavidad = 0.3f, float metal = 0f)
    {
        if (!AssetDatabase.IsValidFolder(RutaMat)) AssetDatabase.CreateFolder("Assets", "Materiales");
        string ruta = RutaMat + "/" + nombre + ".mat";
        var mat = AssetDatabase.LoadAssetAtPath<Material>(ruta);
        if (mat == null)
        {
            mat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            AssetDatabase.CreateAsset(mat, ruta);
        }
        mat.SetColor("_BaseColor", color);
        mat.SetFloat("_Smoothness", suavidad);
        mat.SetFloat("_Metallic", metal);
        EditorUtility.SetDirty(mat);
        return mat;
    }

    static Material MatEmisivo(string nombre, Color color, float brillo)
    {
        var mat = Mat(nombre, color, 0.5f);
        mat.EnableKeyword("_EMISSION");
        mat.SetColor("_EmissionColor", color * brillo);
        mat.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
        EditorUtility.SetDirty(mat);
        return mat;
    }

    static Material MatVidrio(string nombre, Color color)
    {
        var mat = Mat(nombre, color, 0.95f);
        mat.SetFloat("_Surface", 1f);
        mat.SetFloat("_Blend", 0f);
        mat.SetOverrideTag("RenderType", "Transparent");
        mat.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
        mat.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
        mat.SetFloat("_ZWrite", 0f);
        mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
        mat.renderQueue = (int)RenderQueue.Transparent;
        EditorUtility.SetDirty(mat);
        return mat;
    }

    static GameObject Caja(string nombre, Vector3 min, Vector3 max, Material mat,
                           Transform padre = null, bool conCollider = true, bool estatico = true)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = nombre;
        go.transform.SetParent(padre ? padre : raiz, false);
        go.transform.position = (min + max) * 0.5f;
        SetEscalaMundo(go.transform, max - min);
        go.GetComponent<Renderer>().sharedMaterial = mat;
        if (!conCollider) Object.DestroyImmediate(go.GetComponent<Collider>());
        if (estatico) Estatico(go);
        return go;
    }

    static void Vidrio(string nombre, Vector3 min, Vector3 max, Material mat)
    {
        var go = Caja(nombre, min, max, mat);
        go.GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.Off;
    }

    static GameObject Prim(PrimitiveType tipo, string nombre, Vector3 pos, Vector3 escala, Material mat,
                           Transform padre, bool conCollider, bool estatico = true)
    {
        var go = GameObject.CreatePrimitive(tipo);
        go.name = nombre;
        go.transform.SetParent(padre ? padre : raiz, false);
        go.transform.position = pos;
        SetEscalaMundo(go.transform, escala);
        go.GetComponent<Renderer>().sharedMaterial = mat;
        if (!conCollider) Object.DestroyImmediate(go.GetComponent<Collider>());
        if (estatico) Estatico(go);
        return go;
    }

    static void SetEscalaMundo(Transform t, Vector3 escala)
    {
        Vector3 p = t.parent ? t.parent.lossyScale : Vector3.one;
        t.localScale = new Vector3(escala.x / p.x, escala.y / p.y, escala.z / p.z);
    }

    static Transform Pivote(string nombre, Transform padre, Vector3 posLocal)
    {
        var t = new GameObject(nombre).transform;
        t.SetParent(padre, false);
        t.localPosition = posLocal;
        return t;
    }

    static Renderer Parte(PrimitiveType tipo, string nombre, Transform padre, Vector3 posLocal, Vector3 escala, Material mat)
    {
        var go = GameObject.CreatePrimitive(tipo);
        go.name = nombre;
        go.transform.SetParent(padre, false);
        go.transform.localPosition = posLocal;
        go.transform.localScale = escala;
        Object.DestroyImmediate(go.GetComponent<Collider>());
        var r = go.GetComponent<Renderer>();
        r.sharedMaterial = mat;
        return r;
    }

    static Light LuzPunto(string nombre, Vector3 pos, Transform padre)
    {
        var l = new GameObject(nombre).AddComponent<Light>();
        l.transform.SetParent(padre);
        l.transform.position = pos;
        l.type = LightType.Point; l.range = 9f; l.intensity = 2.5f;
        l.color = new Color(1f, 0.85f, 0.65f);
        l.shadows = LightShadows.None;   // las sombras de luces de punto cuestan 6 mapas cada una
        return l;
    }

    static void ConfigInterruptor(GameObject go, string cuarto, Light[] luces, GameObject[] focos)
    {
        var a = go.AddComponent<AudioSource>(); Audio3D(a, false, 1f);
        var s = go.AddComponent<Interruptor>();
        s.nombreCuarto = cuarto; s.luces = luces;
        s.focos = System.Array.ConvertAll(focos, f => f.GetComponent<Renderer>());
        s.fuente = a; s.sonidoClick = Clip("click");
    }

    static void Audio3D(AudioSource a, bool loop, float volumen)
    {
        a.playOnAwake = false; a.loop = loop; a.volume = volumen;
        a.spatialBlend = 1f; a.rolloffMode = AudioRolloffMode.Linear;
        a.minDistance = 1f; a.maxDistance = 15f;
    }

    static void Estatico(GameObject go)
    {
        GameObjectUtility.SetStaticEditorFlags(go,
            StaticEditorFlags.ContributeGI | StaticEditorFlags.BatchingStatic | StaticEditorFlags.OccluderStatic | StaticEditorFlags.OccludeeStatic);
    }

    static AudioClip Clip(string nombre)
    {
        var c = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/" + nombre + ".wav");
        if (c == null) Debug.LogWarning("No encontré Assets/Audio/" + nombre + ".wav");
        return c;
    }
}
