using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Media;

public class PixelCell : INotifyPropertyChanged
{
    public byte R { get; set; }
    public byte G { get; set; }
    public byte B { get; set; }

    public int ChannelCount { get; set; }

    private int _value;
    public int Value
    {
        get => _value;
        set
        {
            _value = value;
            OnPropertyChanged();
        }
    }

    public Brush Background
    {
        get
        {
            if (ChannelCount == 1)
            {
                return new SolidColorBrush(Color.FromRgb(R, R, R));
            }

            return new SolidColorBrush(Color.FromRgb(R, G, B));
        }
    }

    public event PropertyChangedEventHandler PropertyChanged;
    protected void OnPropertyChanged([CallerMemberName] string name = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}