namespace Mod2Assignment
{
    public partial class MainPage : ContentPage
    {

        int age;
        public MainPage()
        {
            InitializeComponent();
        }

        private void OnAgeCalc(object? sender, EventArgs e)
        {
            if (CountryPicker.SelectedItem == null)
            {
                ResultLbl.Text = "Please select a country.";
                return;
            }
            DateTime date = DateInp.Date;
            DateTime today = DateTime.Today;
            age = today.Year - date.Year;
            string? country = CountryPicker.SelectedItem as string;
            if (country == null)
            {
                ResultLbl.Text = "Invalid country selection.";
                return;
            }

            int legalAge = country switch
            {
                "United States" => 21,
                "United Kingdom" => 18,
                "Canada" => 19,
                "Japan" => 20,
                _ => 21,
            };

            if (date.Date > today.AddYears(-age))
            {
                age--;
            }

            if (age < legalAge)
            {
                int yearsLeft = legalAge - age;
                ResultLbl.Text = $"Country: {country} \nLegal drinking age: {legalAge} \nYour age: {age} \nYou have {yearsLeft} years left till you can legally drink.";
            }
            else
            {
                ResultLbl.Text = $"Country: {country} \nLegal drinking age: {legalAge} \nYour age: {age} \nYou are old enough to legally drink.";
            }

        }
    }
}
