namespace AddMaster;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
        Title = "Add Master Pro";
    }

    private void Clear_OnClicked(object sender, EventArgs e)
    {
        txtFirstNum.Text =String.Empty;
        txtSecondNum.Text = String.Empty;
        lblDisplay.Text = "0";

    }

    private void Add_OnClicked(object sender, EventArgs e)
    {
        double dblFirstNum, dblSecondNum;
        Double.TryParse(txtFirstNum.Text, out dblFirstNum);
        Double.TryParse(txtSecondNum.Text, out dblSecondNum);
        lblDisplay.Text = (dblFirstNum + dblSecondNum).ToString();
        
    }
}