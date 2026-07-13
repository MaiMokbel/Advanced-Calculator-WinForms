using System;
using System.Collections.Generic;

using System.Windows.Forms;
using OxyPlot;
using OxyPlot.Series;
using OxyPlot.WindowsForms;
using Button = System.Windows.Forms.Button;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using System.Data;


namespace WinFormsApp211111
{
    public partial class Form1 : Form
    {
        float num1;
        float num2;

        private PlotView plotView;
        private PlotModel model;

        public Form1()
        {
            InitializeComponent();

            InitializePlot();       // Initialize the plot for graphing
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

           
            this.ClientSize = new System.Drawing.Size(1000, 500); 

        }



        // Initialize the PlotView 
        private void InitializePlot()
        {
            
            plotView = new PlotView
            {
                Dock = DockStyle.Right, 
                Width = 400,           
                BackColor = System.Drawing.Color.White
            };
            this.Controls.Add(plotView);

            ///// Initialize model
            model = new PlotModel { Title = " 20 marks graph :) " };
            plotView.Model = model;
        }

        private void PlotFunction(string functionName, string parameter)
        {
            var series = new LineSeries { Title = $"{functionName}({parameter})" };

            for (double x = 0; x <= 20; x += 0.1)
            {
                try
                {
                    double paramValue = EvaluateParameter(parameter, x);
                    double y = EvaluateFunction(functionName, paramValue);
                    series.Points.Add(new DataPoint(x, y));
                }
                catch
                {
                    /* Skip invalid points */
                }
            }

            model.Series.Add(series);
            plotView.InvalidatePlot(true);
        }

        private double EvaluateParameter(string expression, double x)
        {
            
            return Convert.ToDouble(new System.Data.DataTable().Compute(
                expression.Replace("x", x.ToString()), null));
        }

        private double EvaluateFunction(string name, double value)
        {
            name = name.ToLower();
            if (name == "sin")
                return Math.Sin(value);
            else if (name == "cos")
                return Math.Cos(value);
            else if (name == "tan")
                return Math.Tan(value);
            else
                throw new ArgumentException("Unknown function");
        }


       
        void NumberPressed(object x, EventArgs y)
        {
            textBox1.Text = textBox1.Text + ((System.Windows.Forms.Button)x).Text;
        }



        

        
        void Delete(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(textBox1.Text))
            {
                textBox1.Text = textBox1.Text.Substring(0, textBox1.Text.Length - 1);
            }
        }

        
        private void btnSin_Click(object sender, EventArgs e)
        {
            PlotFunction("sin", textBox1.Text); 
        }

        private void btnCos_Click(object sender, EventArgs e)
        {
            PlotFunction("cos", textBox1.Text); 
        }

        private void btnTan_Click(object sender, EventArgs e)
        {
            PlotFunction("tan", textBox1.Text); 
        }


        


        private Stack<char> operationStack = new Stack<char>(); 
        private Stack<float> evaluationStack = new Stack<float>(); 



       
        private int CheckBrackets(Stack<char> s, char[] array, int size)
        {
            s.Clear(); 

            for (int i = 0; i < size; i++)
            {
                char it = array[i];
                if (it == '(')
                {
                    s.Push(array[i]);
                }
                else if (array[i] == ')')
                {
                    if (s.Count == 0)
                    {
                        return -7; 
                    }
                    s.Pop();
                }
            }

            if (s.Count == 0)
            {
                return 0; 
            }
            else
            {
                return -8; 
            }
        }

        
        private int CheckExpression(char[] array, int size)
        {
            int count = 0;

            
            if (size > 0 && (array[0] == '+' || array[0] == '*' || array[0] == '/' || array[0] == '^'))
            {
                return -1;
            }

            for (int i = 0; i < size; i++)
            {
                
                if (array[i] == '/')
                {
                    if (i + 1 < size && array[i + 1] == '0')
                    {
                        return -12;
                    }
                }

                
                if ((array[i] >= 'a' && array[i] <= 'z') || (array[i] >= 'A' && array[i] <= 'Z'))
                {
                    return -11;
                }

                
                if (i + 1 < size && (array[i] == '+' || array[i] == '-' || array[i] == '*' || array[i] == '/' || array[i] == '^'))
                {
                    
                    if (array[i + 1] == '*' || array[i + 1] == '/' || array[i + 1] == '^' || array[i + 1] == '+' || array[i + 1] == '-')
                    {
                        return -1;
                    }

                   
                    else if (array[i] == array[i + 1])
                    {
                        return -1;
                    }

                   
                    else if (array[i + 1] == ')')
                    {
                        return -1;
                    }

                    
                    else if (i + 1 == size)
                    {
                        return -1;
                    }

                    
                    else if (array[i] != '-' && i > 0 && array[i - 1] == '(')
                    {
                        return -1;
                    }
                }

                
                if (array[i] == '(' && i + 1 < size && array[i + 1] == ')')
                {
                    return -6;
                }

               
                if (array[i] == '+' || array[i] == '-' || array[i] == '*' || array[i] == '/' || array[i] == '^')
                {
                    count++;
                }
            }

            
            if (count == 0)
            {
                return -9;
            }

            return 0;
        }

        
        private void ShowError(int errorCode)
        {
            string message = "";
            switch (errorCode)
            {
                case -1:
                    message = "Invalid operator placement";
                    break;
                case -6:
                    message = "Empty parentheses";
                    break;
                case -7:
                    message = "Unmatched closing bracket";
                    break;
                case -8:
                    message = "Unmatched opening bracket";
                    break;
                case -9:
                    message = "No operators found";
                    break;
                case -11:
                    message = "Letters are not allowed";
                    break;
                case -12:
                    message = "Division by zero";
                    break;
                default:
                    message = "Invalid expression";
                    break;
            }

            MessageBox.Show(message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }


       
        private string InfixToPostfix(Stack<char> s, char[] infix, int size, char[] postfix)
        {
            s.Clear();
            int z = 0;

            for (int i = 0; i < size; i++)
            {
                char current = infix[i];

                if (IsOperator(current))
                {
                    
                    if (z > 0 && postfix[z - 1] != ' ') postfix[z++] = ' ';

                    while (s.Count > 0 && s.Peek() != '(' && Priority(s.Peek()) >= Priority(current))
                    {
                        postfix[z++] = ' ';
                        postfix[z++] = s.Pop();
                    }
                    postfix[z++] = ' ';
                    s.Push(current);
                }
                else if (char.IsDigit(current) || current == '.')
                {
                    postfix[z++] = current;
                }
                else if (current == '(')
                {
                    s.Push(current);
                }
                else if (current == ')')
                {
                    
                    if (z > 0 && postfix[z - 1] != ' ') postfix[z++] = ' ';

                    while (s.Count > 0 && s.Peek() != '(')
                    {
                        postfix[z++] = s.Pop();
                        postfix[z++] = ' ';
                    }
                    s.Pop(); 
                }
            }

           
            while (s.Count > 0)
            {
                postfix[z++] = ' ';
                postfix[z++] = s.Pop();
            }

            return new string(postfix, 0, z).Trim();
        }

        
        private bool IsOperator(char c)
        {
            return c == '+' || c == '-' || c == '*' || c == '/' || c == '^';
        }

       
        private int Priority(char op)
        {
            switch (op)
            {
                case '^': return 5;
                case '*':
                case '/': return 4;
                case '+':
                case '-': return 3;
                default: return 0;
            }
        }
        public float EvaluatePostfix(string postfix)
        {
            evaluationStack.Clear();
            int i = 0;

            while (i < postfix.Length)
            {
                char c = postfix[i];

                if (char.IsDigit(c) || c == '.')
                {
                    
                    string numStr = "";
                    while (i < postfix.Length && (char.IsDigit(postfix[i]) || postfix[i] == '.'))
                    {
                        numStr += postfix[i];
                        i++;
                    }

                    if (float.TryParse(numStr, out float num))
                    {
                        evaluationStack.Push(num);
                    }
                    else
                    {
                        MessageBox.Show($"Invalid number format: {numStr}", "Error",
                                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return float.NaN;
                    }
                }
                else if (IsOperator(c))
                {
                    if (evaluationStack.Count < 2)
                    {
                        MessageBox.Show("Not enough operands for operation", "Error",
                                      MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return float.NaN;
                    }

                    float num1 = evaluationStack.Pop();
                    float num2 = evaluationStack.Pop();
                    float result = 0;

                    switch (c)
                    {
                        case '+': result = num2 + num1; break;
                        case '-': result = num2 - num1; break;
                        case '*': result = num2 * num1; break;
                        case '/':
                            if (num1 == 0)
                            {
                                MessageBox.Show("Division by zero error", "Error",
                                              MessageBoxButtons.OK, MessageBoxIcon.Error);
                                return float.NaN;
                            }
                            result = num2 / num1;
                            break;
                        case '^': result = (float)Math.Pow(num2, num1); break;
                    }

                    evaluationStack.Push(result);
                    i++;
                }
                else
                {
                    i++; 
                }
            }

            if (evaluationStack.Count != 1)
            {
                MessageBox.Show("Invalid expression format", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
                return float.NaN;
            }

            return evaluationStack.Pop();
        }
        void Reset(object sender, EventArgs e)
        {
            num1 = 0;
            num2 = 0;

            textBox1.Text = "";
            model.Series.Clear(); 
            plotView.InvalidatePlot(true);
        }

        private void Button_Click(object sender, EventArgs e)
        {
            
            textBox1.Text += (sender as Button).Text;
        }

        private void Equals_Click(object sender, EventArgs e)
        {
            try
            {
                string expression = textBox1.Text.Trim();

                
                char[] charArray = expression.ToCharArray();
                int size = charArray.Length;

                
                int checkResult = CheckExpression(charArray, size);
                if (checkResult != 0)
                {
                    ShowError(checkResult);
                    return;
                }

                
                int bracketResult = CheckBrackets(new Stack<char>(), charArray, size);
                if (bracketResult != 0)
                {
                    ShowError(bracketResult);
                    return;
                }

                
                char[] postfixArray = new char[size * 2];
                string postfix = InfixToPostfix(operationStack, charArray, size, postfixArray);

                
                float result = EvaluatePostfix(postfix);

                
                textBox1.Text = result.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error evaluating expression: {ex.Message}", "Error",
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        
    }
}
