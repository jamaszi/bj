
namespace bj
{
    public partial class MainPage : ContentPage
    {


        public MainPage()
        {
            InitializeComponent();
        }
        private void PullRandomCard_Clicked(object sender, EventArgs e)
        {
            card card = new card();
            RandomCard.Text = card.ToString();
        }
    }
}

