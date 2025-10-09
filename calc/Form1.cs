namespace calc;

public partial class Form1 : Form
{
    //TextBox tb = new TextBox();
    public TextBox Tb { get; }
    public Form1(TextBox tb)
    {
        Tb = tb;
        InitializeComponent();
    }
}
