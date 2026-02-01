namespace Maui_Showcase.Custom
{
    public partial class CustomFontAwesome : Label
    {
        #region Properties

        public static readonly BindableProperty IconUnicodeProperty =
           BindableProperty.Create(nameof(IconUnicode), typeof(string), typeof(CustomFontAwesome), defaultBindingMode: BindingMode.TwoWay);
        
        public string IconUnicode
        {
            get { return (string)GetValue(IconUnicodeProperty); }
            set { SetValue(IconUnicodeProperty, value); }
        }

        public static readonly BindableProperty IconStyleProperty =
           BindableProperty.Create(nameof(IconStyle), typeof(string), typeof(CustomFontAwesome), defaultBindingMode: BindingMode.TwoWay);

        public string IconStyle
        {
            get { return (string)GetValue(IconStyleProperty); }
            set { SetValue(IconStyleProperty, value); }
        }

        #endregion

        public CustomFontAwesome()
        {
            FontSize = 28;
            TextColor = Colors.Black;
            FontFamily = "FontAwesomeSolid";


            PropertyChanged += CustomFontAwesome_PropertyChanged;
        }

        private void CustomFontAwesome_PropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(IconUnicode))
            {
                if (IconUnicode != null)
                {
                    int aux = int.Parse(IconUnicode, System.Globalization.NumberStyles.HexNumber);
                    Text = char.ConvertFromUtf32(aux);
                }
            }
            else if (e.PropertyName == nameof(IconStyle))
            {
                if (IconStyle != null)
                {
                    FontFamily = $"FontAwesome{IconStyle}";
                }
            }
        }
    }
}
