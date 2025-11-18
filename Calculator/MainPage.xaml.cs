using System.Globalization;

namespace Calculator;

public partial class MainPage : ContentPage
{
    private double firstNumber = 0;
    private string currentOperator = ""; 
    private bool isFirstNumberAfterOperator = true; 

    public MainPage()
    {
        InitializeComponent();
    }

    private void OnNumberPressed(object? sender, EventArgs e)
    {
        Button pressedButton = sender as Button;
        string pressedValue = pressedButton.Text;

        if (pressedValue == "." && Display.Text.Contains("."))
        {
            return;
        }

        Display.Text += pressedValue;
    }

    private void OnOperatorPressed(object? sender, EventArgs e)
    {
        Button pressedButton = sender as Button;
        string operation = pressedButton.Text;

        if (operation == "C")
        {
            firstNumber = 0;
            currentOperator = "";
            Display.Text = "";
            isFirstNumberAfterOperator = true;
            return;
        }

        if (operation == "CE")
        {
            Display.Text = "";
            return;
        }

        if (string.IsNullOrEmpty(Display.Text)) return;

        double currentNumber = double.Parse(Display.Text, CultureInfo.InvariantCulture);

        if (operation == "x²")
        {
            double result = currentNumber * currentNumber;
            Display.Text = result.ToString(CultureInfo.InvariantCulture);
            return;
        }
        if (operation == "√")
        {
            double result = Math.Sqrt(currentNumber);
            Display.Text = result.ToString(CultureInfo.InvariantCulture);
            return;
        }

        if (operation == "=")
        {
            double secondNumber = currentNumber;
            double result = 0;

            switch (currentOperator)
            {
                case "+": result = firstNumber + secondNumber; break;
                case "-": result = firstNumber - secondNumber; break;
                case "*": result = firstNumber * secondNumber; break;
                case "/": result = firstNumber / secondNumber; break;
            }

            Display.Text = result.ToString(CultureInfo.InvariantCulture);
            currentOperator = "";
            isFirstNumberAfterOperator = true;
        }
        else
        {
            firstNumber = currentNumber;
            currentOperator = operation;
            Display.Text = "";
            isFirstNumberAfterOperator = true;
        }
    }
}