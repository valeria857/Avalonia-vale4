# CoopAgro El Triunfo — Solicitud de Crédito

Aplicación de escritorio en **Avalonia UI (.NET 8)** para gestionar solicitudes de crédito interno de una cooperativa agropecuaria.

## Características

- 🔍 **Auto-completado de socio** — ingrese el código y el nombre aparece automáticamente
- 📊 **Calculadora en tiempo real** — cuota mensual, total a pagar e intereses (amortización francesa al 12% anual fijo)
- 🎚️ **Slider de monto** — rango $200–$5,000 con paso de $100
- ✅ **Destino del crédito** — 6 categorías con checkboxes
- 📎 **Adjuntar documentos** — lista con eliminación individual
- ⚡ **Validación completa** — mensajes de error en toast al pie
- 💾 **Guardar borrador** y **Enviar solicitud**

## Requisitos

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

## Ejecutar

```bash
cd CoopAgroCredito
dotnet run --project CoopAgroCredito/CoopAgroCredito.csproj
```

## Socios de prueba

| Código     | Nombre                          |
|------------|----------------------------------|
| CAS-00342  | Roberto Antonio Ayala García    |
| CAS-00101  | María Guadalupe Hernández       |
| CAS-00215  | José Miguel Flores Ramos        |
| CAS-00489  | Ana Lucía Martínez Cruz         |
| CAS-00057  | Carlos Alberto Mejía Torres     |

## Estructura del proyecto

```
CoopAgroCredito/
├── Models/
│   ├── Socio.cs            # Entidad socio
│   └── SocioService.cs     # Catálogo de socios (mock)
├── ViewModels/
│   └── MainViewModel.cs    # Toda la lógica y cálculos
├── Views/
│   ├── MainWindow.axaml    # UI principal
│   └── MainWindow.axaml.cs
├── Assets/
│   └── Styles.axaml        # Tokens de diseño y estilos globales
├── App.axaml
└── Program.cs
```

## Fórmula de amortización

Cuota mensual (método francés):

```
M = P × [r(1+r)ⁿ] / [(1+r)ⁿ − 1]
```

Donde:
- `P` = monto solicitado
- `r` = tasa mensual (12% / 12 = 1%)
- `n` = número de cuotas (meses)
