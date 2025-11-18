namespace Calculator;

public partial class MainPage : ContentPage
{
    private double firstNumber = 0;
    private double secondNumber = 0;
    private string currentOperator = ""; // + - * / =
    private bool isFirstNumberAfterOperator = true;

    public MainPage()
    {
        InitializeComponent();
    }

    private void OnNumberPressed(object? sender, EventArgs e)
    {
        Button pressedButton = sender as Button;

        if (pressedButton != null)
        {
            // Eğer ekranda 0 varsa veya operatörden hemen sonra sayı giriliyorsa
            if (isFirstNumberAfterOperator || Display.Text == "0" || Display.Text == "Hata")
            {
                Display.Text = pressedButton.Text;
                isFirstNumberAfterOperator = false;
            }
            else
            {
                Display.Text = Display.Text + pressedButton.Text;
            }
        }
    }

    private void OnOperatorPressed(object? sender, EventArgs e)
    {
        Button pressedButton = sender as Button;
        if (pressedButton == null) return;

        // Hiç sayı girilmediyse operatör değiştirme durumu
        if (isFirstNumberAfterOperator)
        {
            currentOperator = pressedButton.Text;
            return;
        }

        isFirstNumberAfterOperator = true;

        if (currentOperator == "")
        {
            // İlk operatöre basış
            currentOperator = pressedButton.Text;
            firstNumber = double.Parse(Display.Text);
        }
        else
        {
            // İkinci sayıyı al ve işlem yap
            secondNumber = double.Parse(Display.Text);

            double result = 0;
            switch (currentOperator)
            {
                case "+": result = firstNumber + secondNumber; break;
                case "-": result = firstNumber - secondNumber; break;
                case "*": result = firstNumber * secondNumber; break;
                case "/": result = firstNumber / secondNumber; break;
            }

            // İşlem geçmişi: sadece "=" e basıldığında göster
            if (pressedButton.Text == "=")
            {
                HistoryLabel.Text = $"{firstNumber}{currentOperator}{secondNumber}";
            }

            Display.Text = result.ToString();
            firstNumber = result;

            currentOperator = pressedButton.Text;
            if (pressedButton.Text == "=")
            {
                // = sonrası yeni işleme hazır
                currentOperator = "";
                isFirstNumberAfterOperator = true;
            }
        }
    }

    // CE: Sadece son rakamı siler (backspace)
    private void OnClearEntryPressed(object? sender, EventArgs e)
    {
        var text = Display.Text ?? string.Empty;

        if (string.IsNullOrEmpty(text) || text == "0" || text == "Hata")
            return;

        // Son karakteri sil
        text = text.Substring(0, text.Length - 1);

        // Boş kaldıysa veya tek "-" kaldıysa 0 yap
        if (string.IsNullOrEmpty(text) || text == "-")
        {
            text = "0";
        }

        Display.Text = text;
    }

    // C: Tüm girilenleri siler
    private void OnClearPressed(object? sender, EventArgs e)
    {
        Display.Text = "0";
        HistoryLabel.Text = string.Empty;
        firstNumber = 0;
        secondNumber = 0;
        currentOperator = "";
        isFirstNumberAfterOperator = true;
    }

    // %: Mevcut sayıyı yüzdeye çevir (ör: 50 -> 0.5)
    private void OnPercentPressed(object? sender, EventArgs e)
    {
        if (double.TryParse(Display.Text, out double value))
        {
            value = value / 100.0;
            Display.Text = value.ToString();
        }
    }

    // √: Karekök
    private void OnSquareRootPressed(object? sender, EventArgs e)
    {
        if (double.TryParse(Display.Text, out double value))
        {
            if (value < 0)
            {
                Display.Text = "Hata";
                return;
            }

            value = Math.Sqrt(value);
            Display.Text = value.ToString();
        }
    }

    // x²: Kare alma
    private void OnSquarePressed(object? sender, EventArgs e)
    {
        if (double.TryParse(Display.Text, out double value))
        {
            value = value * value;
            Display.Text = value.ToString();
        }
    }
}
