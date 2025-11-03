using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Markup;

namespace TaskManagementWinUI.Infrastructure.Localization
{
    // A markup extension to provide localized strings from resource files in XAML.
    [MarkupExtensionReturnType(ReturnType = typeof(Binding))]
    public partial class TranslateExtension : MarkupExtension
    {
        // The key of the resource string to retrieve.
        public string? Key { get; set; }

        // Provides the binding to the localized resource.
        protected override object ProvideValue()
        {
            return new Binding
            {
                Mode = BindingMode.OneWay,
                Source = TranslationSource.Instance,
                Path = new Microsoft.UI.Xaml.PropertyPath($"[{Key}]")
            };
        }
    }
}