namespace homework12._4
{
    class Presenter
    {
        private readonly Model model;
        private readonly MainWindow view;
        public Presenter(MainWindow view)
        {
            this.view = view;
            model = new Model();
            view.SumClicked += (s, e) => Calculate(Operation.Add);
            view.DiffClicked += (s, e) => Calculate(Operation.Subtract);
            view.ProClicked += (s, e) => Calculate(Operation.Multiply);
            view.DivClicked += (s, e) => Calculate(Operation.Divide);
        }
        private void Calculate(Operation operation)
        {
            double result = 0;
            switch (operation)
            {
                case Operation.Add:
                    result = model.Add(view.FirstNumber, view.SecondNumber);
                    break;
                case Operation.Subtract:
                    result = model.Diff(view.FirstNumber, view.SecondNumber);
                    break;
                case Operation.Multiply:
                    result = model.Pro(view.FirstNumber, view.SecondNumber);
                    break;
                case Operation.Divide:
                    if (view.SecondNumber == 0)
                    {
                        view.SetResult("Помилка: ділення на 0");
                        return;
                    }
                    result = model.Div(view.FirstNumber, view.SecondNumber);
                    break;
                default:
                    result = double.NaN;
                    break;
            }
            view.SetResult($"Результат: {result}");
        }
        enum Operation { Add, Subtract, Multiply, Divide }
    }
}
