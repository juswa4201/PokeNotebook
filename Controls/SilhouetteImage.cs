using Microsoft.Maui.Controls;

namespace PokeNotebook.Controls;

/// <summary>Image that renders as a solid #11141A silhouette when <see cref="IsSilhouette"/> is true.</summary>
public sealed class SilhouetteImage : Image
{
    public static readonly BindableProperty IsSilhouetteProperty = BindableProperty.Create(
        nameof(IsSilhouette), typeof(bool), typeof(SilhouetteImage), false,
        propertyChanged: (b, _, _) => ((SilhouetteImage)b).ApplySilhouette());

    public bool IsSilhouette
    {
        get => (bool)GetValue(IsSilhouetteProperty);
        set => SetValue(IsSilhouetteProperty, value);
    }

    protected override void OnHandlerChanged()
    {
        base.OnHandlerChanged();
        ApplySilhouette();
    }

    private void ApplySilhouette()
    {
#if ANDROID
        if (Handler?.PlatformView is Android.Widget.ImageView iv)
        {
            if (IsSilhouette)
                iv.SetColorFilter(Android.Graphics.Color.ParseColor("#11141A"), Android.Graphics.PorterDuff.Mode.SrcIn);
            else
                iv.ClearColorFilter();
        }
#endif
    }
}
