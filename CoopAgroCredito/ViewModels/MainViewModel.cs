using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;

namespace CoopAgroCredito.ViewModels;

public partial class MainViewModel : ObservableObject
{
    // ── Datos del socio ──────────────────────────────────────
    [ObservableProperty]
    private string _codigoSocio = "";

    [ObservableProperty]
    private string _nombreSocio = "";

    // ── Monto y plazo ────────────────────────────────────────
    [ObservableProperty]
    private double _montoSolicitado = 2500;

    [ObservableProperty]
    private int _plazoMeses = 24;

    public List<int> PlazoOpciones { get; } = new() { 6, 12, 18, 24, 36, 48 };

    private const double TasaAnual = 0.12;

    // ── Cálculos proyectados ─────────────────────────────────
    [ObservableProperty]
    private double _cuotaMensual;

    [ObservableProperty]
    private double _totalPagar;

    [ObservableProperty]
    private double _totalIntereses;

    // ── Destino del crédito ──────────────────────────────────
    [ObservableProperty] private bool _insumos;
    [ObservableProperty] private bool _maquinaria;
    [ObservableProperty] private bool _capitalTrabajo;
    [ObservableProperty] private bool _ganado;
    [ObservableProperty] private bool _infraestructura;
    [ObservableProperty] private bool _otro;

    [ObservableProperty]
    private string _justificacion = "";

    // ── Documentos adjuntos ──────────────────────────────────
    public ObservableCollection<string> Documentos { get; } = new();

    [ObservableProperty]
    private string _documentosLabel = "Sin archivos adjuntos";

    // ── Aceptación del reglamento ────────────────────────────
    [ObservableProperty]
    private bool _aceptaReglamento = false;

    // ── Toast / estado ───────────────────────────────────────
    [ObservableProperty]
    private string _toastMessage = "";

    [ObservableProperty]
    private bool _toastVisible = false;

    [ObservableProperty]
    private bool _toastIsSuccess = true;

    [ObservableProperty]
    private string _formTitle = "Nueva solicitud de crédito";

    // ── Constructor ──────────────────────────────────────────
    public MainViewModel()
    {
        RecalcularCuota();
    }

    // ── Property change handlers ─────────────────────────────
    partial void OnMontoSolicitadoChanged(double value) => RecalcularCuota();
    partial void OnPlazoMesesChanged(int value) => RecalcularCuota();

    // ── Amortización francesa (cuota fija) ───────────────────
    private void RecalcularCuota()
    {
        double tasaMensual = TasaAnual / 12.0;
        double n = PlazoMeses;
        double P = MontoSolicitado;

        if (n <= 0 || P <= 0)
        {
            CuotaMensual = 0;
            TotalPagar = 0;
            TotalIntereses = 0;
            return;
        }

        // French amortization: M = P * [r(1+r)^n] / [(1+r)^n - 1]
        double cuota = P * (tasaMensual * Math.Pow(1 + tasaMensual, n))
                         / (Math.Pow(1 + tasaMensual, n) - 1);

        CuotaMensual = Math.Round(cuota, 2);
        TotalPagar = Math.Round(cuota * n, 2);
        TotalIntereses = Math.Round(TotalPagar - P, 2);
    }

    // ── Agregar documento (simulado) ─────────────────────────
    [RelayCommand]
    private void AgregarDocumento()
    {
        // In a real app, open file picker. Simulate here.
        var nombres = new[] {
            "DUI_frente.pdf", "Constancia_socio.pdf",
            "Escritura_terreno.pdf", "Recibo_pago.pdf", "Foto_cultivo.jpg"
        };
        var doc = nombres[Documentos.Count % nombres.Length];
        if (!Documentos.Contains(doc))
        {
            Documentos.Add(doc);
            ActualizarDocumentosLabel();
        }
    }

    [RelayCommand]
    private void EliminarDocumento(string doc)
    {
        Documentos.Remove(doc);
        ActualizarDocumentosLabel();
    }

    private void ActualizarDocumentosLabel()
    {
        DocumentosLabel = Documentos.Count == 0
            ? "Sin archivos adjuntos"
            : $"{Documentos.Count} archivo(s) adjunto(s)";
    }

    // ── Guardar borrador ─────────────────────────────────────
    [RelayCommand]
    private void GuardarBorrador()
    {
        MostrarToast("Borrador guardado correctamente.", true);
    }

    // ── Enviar solicitud ─────────────────────────────────────
    [RelayCommand]
    private void EnviarSolicitud()
    {
        var errores = Validar();
        if (errores.Count > 0)
        {
            MostrarToast("⚠ " + errores[0], false);
            return;
        }
        MostrarToast($"✓ Solicitud enviada para {NombreSocio}. Cuota: ${CuotaMensual:N2}/mes.", true);
        FormTitle = "Solicitud enviada";
    }

    // ── Cancelar ─────────────────────────────────────────────
    [RelayCommand]
    private void Cancelar()
    {
        LimpiarFormulario();
        MostrarToast("Formulario limpiado.", true);
    }

    // ── Validaciones ─────────────────────────────────────────
    private List<string> Validar()
    {
        var errores = new List<string>();
        if (string.IsNullOrWhiteSpace(CodigoSocio))
            errores.Add("Ingrese el código de socio.");
        if (string.IsNullOrWhiteSpace(NombreSocio))
            errores.Add("Ingrese el nombre completo del socio.");
        if (MontoSolicitado < 200 || MontoSolicitado > 5000)
            errores.Add("El monto debe estar entre $200 y $5,000.");
        if (!Insumos && !Maquinaria && !CapitalTrabajo && !Ganado && !Infraestructura && !Otro)
            errores.Add("Seleccione al menos un destino del crédito.");
        if (string.IsNullOrWhiteSpace(Justificacion))
            errores.Add("Escriba la justificación del destino.");
        if (!AceptaReglamento)
            errores.Add("Debe aceptar el reglamento de crédito.");
        return errores;
    }

    private void LimpiarFormulario()
    {
        CodigoSocio = "";
        NombreSocio = "";
        MontoSolicitado = 2500;
        PlazoMeses = 24;
        Insumos = Maquinaria = CapitalTrabajo = Ganado = Infraestructura = Otro = false;
        Justificacion = "";
        AceptaReglamento = false;
        Documentos.Clear();
        ActualizarDocumentosLabel();
        FormTitle = "Nueva solicitud de crédito";
    }

    private async void MostrarToast(string mensaje, bool exito)
    {
        ToastMessage = mensaje;
        ToastIsSuccess = exito;
        ToastVisible = true;
        await Task.Delay(3500);
        ToastVisible = false;
    }
}
