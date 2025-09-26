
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
            Card card = new Card();
            RandomCard.Text = card.ToString();
            CardImage.Source = ImageSource.FromFile(card.GetFileName());
        }
    }
}

